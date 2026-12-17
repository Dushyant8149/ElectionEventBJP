using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace ElectionCampaign.Admin
{
    public partial class CreateEvent : System.Web.UI.Page
    {
        private const int MaxUploadBytes = 20 * 1024 * 1024;
        private static readonly object SchedulerLock = new object();
        private static DateTime _lastSchedulerRun = DateTime.MinValue;

        private string CurrentMode
        {
            get
            {
                if (Request == null || Request.QueryString == null)
                    return string.Empty;

                string raw = Request.QueryString["mode"];
                return raw == null ? string.Empty : raw.Trim().ToLowerInvariant();
            }
        }

        private bool IsViewMode
        {
            get { return CurrentMode == "view"; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Form != null)
                Page.Form.Enctype = "multipart/form-data";

            if (!IsPostBack)
            {
                string mode = CurrentMode;
                int eventId;

                if (mode == "view" || mode == "edit")
                {
                    if (!int.TryParse(Request.QueryString["id"], out eventId) || eventId <= 0)
                    {
                        ShowMessage("A valid event ID is required.");
                        return;
                    }

                    LoadEventForPage(eventId, mode == "view");
                }
                else if (mode == "" || mode == "add")
                {
                    hfEventID.Value = string.Empty;
                    lblEventModalTitle.Text = "Create Campaign Event";
                    SetFormReadOnly(false);
                    SetPublishingButtons(true);
                    lblNoPoster.Visible = false;
                    imgCurrentPoster.Visible = false;
                }
                else
                {
                    ShowMessage("Invalid event mode.");
                }

                Page.Title = IsViewMode ? "View Event - Election Campaign" :
                    (mode == "edit" ? "Edit Event - Election Campaign" :
                    "Create Campaign Event - Election Campaign");
            }
        }

        private void LoadEventForPage(int eventId, bool readOnly)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@EventID", SqlDbType.Int) { Value = eventId }
                };

                DataSet ds = new Database().getData("sp_GetEventByID", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    ShowMessage("Event not found.");
                    SetPublishingButtons(false);
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];

                hfEventID.Value = eventId.ToString();
                txtEventName.Text = Convert.ToString(row["EventName"]);
                txtEventDescription.Text = row["EventDescription"] == DBNull.Value
                    ? string.Empty : Convert.ToString(row["EventDescription"]);
                string savedState = Convert.ToString(row["State"]).Trim();
                string savedLocation = Convert.ToString(row["Location"]).Trim();
                string venuePart;
                string districtPart;
                SplitLocationAndDistrict(savedState, savedLocation, out venuePart, out districtPart);

                SelectOrAddDropDownValue(ddlEventState, savedState);
                hfEventDistrict.Value = districtPart;
                txtLocation.Text = venuePart;
                txtEventDate.Text = Convert.ToDateTime(row["EventDate"]).ToString("yyyy-MM-dd");
                txtStartTime.Text = FormatTimeForInput(row["StartTime"]);
                txtEndTime.Text = FormatTimeForInput(row["EndTime"]);

                SelectDropDownValue(ddlNewEventStatus, Convert.ToString(row["Status"]));
                SelectDropDownValue(ddlMediaType, Convert.ToString(row["MediaType"]));

                string platforms = row["Platforms"] == DBNull.Value
                    ? string.Empty : Convert.ToString(row["Platforms"]);

                chkFacebook.Checked = platforms.IndexOf("Facebook", StringComparison.OrdinalIgnoreCase) >= 0;
                chkInstagram.Checked = platforms.IndexOf("Instagram", StringComparison.OrdinalIgnoreCase) >= 0;

                txtScheduledDate.Text = row["ScheduledDate"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToDateTime(row["ScheduledDate"]).ToString("yyyy-MM-ddTHH:mm");

                LoadCurrentPoster(
                    row["PosterPath"] == DBNull.Value ? string.Empty : Convert.ToString(row["PosterPath"]),
                    Convert.ToString(row["MediaType"]));

                lblEventModalTitle.Text = readOnly ? "View Event" : "Edit Event";
                SetFormReadOnly(readOnly);
                SetPublishingButtons(!readOnly);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Load event error: " + ex);
                ShowMessage("Unable to load event details. Check the sp_GetEventByID procedure.");
            }
        }

        private void SelectDropDownValue(System.Web.UI.WebControls.DropDownList list, string value)
        {
            if (list.Items.FindByValue(value) != null)
                list.SelectedValue = value;
        }

        private void SelectOrAddDropDownValue(System.Web.UI.WebControls.DropDownList list, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            System.Web.UI.WebControls.ListItem existing = null;
            foreach (System.Web.UI.WebControls.ListItem item in list.Items)
            {
                if (string.Equals(item.Value, value, StringComparison.OrdinalIgnoreCase))
                {
                    existing = item;
                    break;
                }
            }

            if (existing == null)
            {
                existing = new System.Web.UI.WebControls.ListItem(value, value);
                list.Items.Add(existing);
            }

            list.ClearSelection();
            existing.Selected = true;
        }

        private static void SplitLocationAndDistrict(string state, string rawLocation, out string venue, out string district)
        {
            venue = rawLocation ?? string.Empty;
            district = string.Empty;

            if (string.IsNullOrWhiteSpace(rawLocation))
                return;

            string[] knownDistricts = GetDistrictsForState(state);
            int lastComma = rawLocation.LastIndexOf(',');
            if (lastComma >= 0 && lastComma < rawLocation.Length - 1)
            {
                string tail = rawLocation.Substring(lastComma + 1).Trim();
                foreach (string item in knownDistricts)
                {
                    if (string.Equals(item, tail, StringComparison.OrdinalIgnoreCase))
                    {
                        district = item;
                        venue = rawLocation.Substring(0, lastComma).Trim();
                        if (string.IsNullOrWhiteSpace(venue))
                            venue = item;
                        return;
                    }
                }
            }

            foreach (string item in knownDistricts)
            {
                if (string.Equals(item, rawLocation.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    district = item;
                    venue = item;
                    return;
                }
            }
        }

        private static string[] GetDistrictsForState(string state)
        {
            if (string.Equals(state, "Uttarakhand", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Almora", "Bageshwar", "Chamoli", "Champawat", "Dehradun", "Haridwar",
                    "Nainital", "Pauri Garhwal", "Pithoragarh", "Rudraprayag",
                    "Tehri Garhwal", "Udham Singh Nagar", "Uttarkashi"
                };
            }

            if (string.Equals(state, "Uttar Pradesh", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Agra", "Aligarh", "Ambedkar Nagar", "Amethi", "Amroha", "Auraiya", "Ayodhya",
                    "Azamgarh", "Baghpat", "Bahraich", "Ballia", "Balrampur", "Banda", "Barabanki",
                    "Bareilly", "Basti", "Bhadohi", "Bijnor", "Budaun", "Bulandshahr", "Chandauli",
                    "Chitrakoot", "Deoria", "Etah", "Etawah", "Farrukhabad", "Fatehpur", "Firozabad",
                    "Gautam Buddha Nagar", "Ghaziabad", "Ghazipur", "Gonda", "Gorakhpur", "Hamirpur",
                    "Hapur", "Hardoi", "Hathras", "Jalaun", "Jaunpur", "Jhansi", "Kannauj",
                    "Kanpur Dehat", "Kanpur Nagar", "Kasganj", "Kaushambi", "Kushinagar",
                    "Lakhimpur Kheri", "Lalitpur", "Lucknow", "Maharajganj", "Mahoba", "Mainpuri",
                    "Mathura", "Mau", "Meerut", "Mirzapur", "Moradabad", "Muzaffarnagar", "Pilibhit",
                    "Pratapgarh", "Prayagraj", "Raebareli", "Rampur", "Saharanpur", "Sambhal",
                    "Sant Kabir Nagar", "Shahjahanpur", "Shamli", "Shravasti", "Siddharthnagar",
                    "Sitapur", "Sonbhadra", "Sultanpur", "Unnao", "Varanasi"
                };
            }

            return new string[0];
        }

        private string FormatTimeForInput(object value)
        {
            if (value == null || value == DBNull.Value)
                return string.Empty;

            TimeSpan time;
            if (value is TimeSpan)
                time = (TimeSpan)value;
            else if (!TimeSpan.TryParse(Convert.ToString(value), out time))
            {
                DateTime dateTime;
                return DateTime.TryParse(Convert.ToString(value), out dateTime)
                    ? dateTime.ToString("HH:mm") : string.Empty;
            }

            return time.ToString(@"hh\:mm");
        }

        private string FormatDisplayTime(string rawTime)
        {
            if (string.IsNullOrWhiteSpace(rawTime))
                return string.Empty;

            TimeSpan ts;
            if (TimeSpan.TryParse(rawTime, out ts))
            {
                return DateTime.Today.Add(ts).ToString("hh:mm tt", CultureInfo.InvariantCulture);
            }

            DateTime dt;
            if (DateTime.TryParse(rawTime, out dt))
            {
                return dt.ToString("hh:mm tt", CultureInfo.InvariantCulture);
            }

            return rawTime;
        }

        private void LoadCurrentPoster(string path, string mediaType)
        {
            imgCurrentPoster.Visible = false;
            lblNoPoster.Visible = false;
            imgCurrentPoster.ImageUrl = string.Empty;

            if (string.IsNullOrWhiteSpace(path))
            {
                lblNoPoster.Text = "No media uploaded.";
                lblNoPoster.Visible = true;
                return;
            }

            string physicalPath = Server.MapPath(path);
            if (!File.Exists(physicalPath))
            {
                lblNoPoster.Text = "Media file was not found: " + Path.GetFileName(path);
                lblNoPoster.Visible = true;
                return;
            }

            if (string.Equals(mediaType, "Image", StringComparison.OrdinalIgnoreCase))
            {
                imgCurrentPoster.ImageUrl = ResolveUrl(path);
                imgCurrentPoster.Visible = true;
            }
            else
            {
                lblNoPoster.Text = "Existing video: " + Path.GetFileName(path);
                lblNoPoster.Visible = true;
            }
        }

        private void SetFormReadOnly(bool readOnly)
        {
            txtEventName.ReadOnly = readOnly;
            txtEventDescription.ReadOnly = readOnly;
            ddlEventState.Enabled = !readOnly;
            txtLocation.ReadOnly = readOnly;
            txtEventDate.ReadOnly = readOnly;
            txtStartTime.ReadOnly = readOnly;
            txtEndTime.ReadOnly = readOnly;
            txtScheduledDate.ReadOnly = readOnly;

            ddlNewEventStatus.Enabled = !readOnly;
            ddlMediaType.Enabled = !readOnly;
            chkFacebook.Enabled = !readOnly;
            chkInstagram.Enabled = !readOnly;
            fuEventPoster.Enabled = !readOnly;

            fuEventPoster.Visible = !readOnly;
        }

        private void SetPublishingButtons(bool visible)
        {
            btnSaveDraft.Visible = visible;
            btnSchedule.Visible = visible;
            btnSaveEvent.Visible = visible;
        }

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            if (!IsViewMode)
                SaveEvent("Draft");
        }

        protected void btnSchedule_Click(object sender, EventArgs e)
        {
            if (!IsViewMode)
                SaveEvent("Scheduled");
        }

        protected void btnSaveEvent_Click(object sender, EventArgs e)
        {
            if (!IsViewMode)
                SaveEvent("Published");
        }

        private void SaveEvent(string publishingStatus)
        {
            string newlyUploadedPath = null;

            try
            {
                if (IsViewMode)
                {
                    ShowMessage("View mode is read-only. Use Edit to change this event.");
                    return;
                }

                string eventName = txtEventName.Text.Trim();
                string description = txtEventDescription.Text.Trim();
                string state = ddlEventState.SelectedValue.Trim();
                string district = !string.IsNullOrWhiteSpace(hfEventDistrict.Value)
                    ? hfEventDistrict.Value.Trim()
                    : (Request.Form["ddlEventDistrict"] ?? string.Empty).Trim();
                string venue = txtLocation.Text.Trim();

                if (string.IsNullOrWhiteSpace(eventName) ||
                    string.IsNullOrWhiteSpace(state) ||
                    string.IsNullOrWhiteSpace(district) ||
                    string.IsNullOrWhiteSpace(venue))
                {
                    ShowMessage("Please enter Event Title, State, District and Location.");
                    return;
                }

                string location = venue.IndexOf(district, StringComparison.OrdinalIgnoreCase) >= 0
                    ? venue
                    : venue + ", " + district;
                if (location.Length > 150)
                {
                    location = location.Substring(0, 150);
                }

                DateTime eventDate;
                if (!DateTime.TryParseExact(txtEventDate.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out eventDate))
                {
                    ShowMessage("Please select a valid event date.");
                    return;
                }

                TimeSpan startTime;
                if (!TimeSpan.TryParse(txtStartTime.Text, CultureInfo.InvariantCulture, out startTime) ||
                    startTime < TimeSpan.Zero || startTime >= TimeSpan.FromDays(1))
                {
                    ShowMessage("Please select a valid start time.");
                    return;
                }

                object endTimeValue = DBNull.Value;
                if (!string.IsNullOrWhiteSpace(txtEndTime.Text))
                {
                    TimeSpan endTime;
                    if (!TimeSpan.TryParse(txtEndTime.Text, CultureInfo.InvariantCulture, out endTime) ||
                        endTime <= startTime || endTime >= TimeSpan.FromDays(1))
                    {
                        ShowMessage("End time must be later than start time.");
                        return;
                    }
                    endTimeValue = endTime;
                }

                string eventStatus = ddlNewEventStatus.SelectedValue;
                if (eventStatus != "Active" && eventStatus != "Inactive")
                {
                    ShowMessage("Please select a valid event status.");
                    return;
                }

                string mediaType = ddlMediaType.SelectedValue;
                if (mediaType != "Image" && mediaType != "Video")
                {
                    ShowMessage("Please select a valid media type.");
                    return;
                }

                string platforms = string.Empty;
                if (chkFacebook.Checked)
                    platforms = "Facebook";
                if (chkInstagram.Checked)
                    platforms += (platforms.Length > 0 ? "," : string.Empty) + "Instagram";

                object scheduledDateValue = DBNull.Value;
                if (publishingStatus == "Scheduled")
                {
                    DateTime scheduledDate;
                    if (!DateTime.TryParseExact(txtScheduledDate.Text, "yyyy-MM-ddTHH:mm",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out scheduledDate) ||
                        scheduledDate <= DateTime.Now)
                    {
                        ShowMessage("Please select a future schedule date and time.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(platforms))
                    {
                        ShowMessage("Select Facebook or Instagram before scheduling.");
                        return;
                    }

                    scheduledDateValue = scheduledDate;
                }

                if (publishingStatus == "Published" && string.IsNullOrWhiteSpace(platforms))
                {
                    ShowMessage("Select Facebook or Instagram before saving as Published.");
                    return;
                }

                bool isEdit = !string.IsNullOrWhiteSpace(hfEventID.Value);
                int eventId = 0;
                if (isEdit && (!int.TryParse(hfEventID.Value, out eventId) || eventId <= 0))
                {
                    ShowMessage("Invalid event selected.");
                    return;
                }

                if (!isEdit && !fuEventPoster.HasFile)
                {
                    ShowMessage("Please upload event media.");
                    return;
                }

                if (fuEventPoster.HasFile)
                {
                    string extension = Path.GetExtension(fuEventPoster.FileName).ToLowerInvariant();
                    string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
                    bool validExtension = mediaType == "Image"
                        ? Array.IndexOf(imageExtensions, extension) >= 0
                        : extension == ".mp4";

                    if (!validExtension)
                    {
                        ShowMessage(mediaType == "Image"
                            ? "Select a JPG, JPEG, PNG or WEBP image."
                            : "Select an MP4 video.");
                        return;
                    }

                    if (fuEventPoster.PostedFile.ContentLength > MaxUploadBytes)
                    {
                        ShowMessage("Media size cannot exceed 20 MB.");
                        return;
                    }

                    string uploadFolder = Server.MapPath("~/Uploads/");
                    Directory.CreateDirectory(uploadFolder);

                    string fileName = Guid.NewGuid().ToString("N") + extension;
                    newlyUploadedPath = "~/Uploads/" + fileName;
                    fuEventPoster.SaveAs(Path.Combine(uploadFolder, fileName));
                }

                SqlParameter posterParameter = new SqlParameter("@PosterPath", SqlDbType.NVarChar, 300)
                {
                    Value = (object)newlyUploadedPath ?? DBNull.Value
                };

                int savedEventId = eventId;

                if (isEdit)
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@EventID", SqlDbType.Int) { Value = eventId },
                        new SqlParameter("@EventName", SqlDbType.NVarChar, 200) { Value = eventName },
                        new SqlParameter("@State", SqlDbType.NVarChar, 100) { Value = state },
                        new SqlParameter("@Location", SqlDbType.NVarChar, 150) { Value = location },
                        new SqlParameter("@EventDescription", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description },
                        new SqlParameter("@EventDate", SqlDbType.Date) { Value = eventDate.Date },
                        new SqlParameter("@StartTime", SqlDbType.Time) { Value = startTime },
                        new SqlParameter("@EndTime", SqlDbType.Time) { Value = endTimeValue },
                        posterParameter,
                        new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = eventStatus },
                        new SqlParameter("@MediaType", SqlDbType.NVarChar, 20) { Value = mediaType },
                        new SqlParameter("@Platforms", SqlDbType.NVarChar, 150) { Value = string.IsNullOrWhiteSpace(platforms) ? (object)DBNull.Value : platforms },
                        new SqlParameter("@ScheduledDate", SqlDbType.DateTime) { Value = scheduledDateValue },
                        new SqlParameter("@PublishingStatus", SqlDbType.NVarChar, 30) { Value = publishingStatus }
                    };

                    new Database().performOperation("sp_UpdateEvent", parameters);
                    SyncEventDetailsToQRCodeManagment(savedEventId, eventName, eventDate.Date, location, state);
                }
                else
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@EventName", SqlDbType.NVarChar, 200) { Value = eventName },
                        new SqlParameter("@State", SqlDbType.NVarChar, 100) { Value = state },
                        new SqlParameter("@Location", SqlDbType.NVarChar, 150) { Value = location },
                        new SqlParameter("@EventDescription", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description },
                        new SqlParameter("@EventDate", SqlDbType.Date) { Value = eventDate.Date },
                        new SqlParameter("@StartTime", SqlDbType.Time) { Value = startTime },
                        new SqlParameter("@EndTime", SqlDbType.Time) { Value = endTimeValue },
                        posterParameter,
                        new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = eventStatus },
                        new SqlParameter("@CreatedBy", SqlDbType.Int) { Value = DBNull.Value },
                        new SqlParameter("@MediaType", SqlDbType.NVarChar, 20) { Value = mediaType },
                        new SqlParameter("@Platforms", SqlDbType.NVarChar, 150) { Value = string.IsNullOrWhiteSpace(platforms) ? (object)DBNull.Value : platforms },
                        new SqlParameter("@ScheduledDate", SqlDbType.DateTime) { Value = scheduledDateValue },
                        new SqlParameter("@PublishingStatus", SqlDbType.NVarChar, 30) { Value = publishingStatus }
                    };

                    DataSet insertDs = new Database().getData("sp_InsertEvent", parameters);
                    if (insertDs != null && insertDs.Tables.Count > 0 && insertDs.Tables[0].Rows.Count > 0)
                    {
                        savedEventId = Convert.ToInt32(insertDs.Tables[0].Rows[0][0]);
                    }
                }

                if (string.Equals(publishingStatus, "Published", StringComparison.OrdinalIgnoreCase))
                {
                    PublishEventById(savedEventId);
                }
                else if (string.Equals(publishingStatus, "Scheduled", StringComparison.OrdinalIgnoreCase))
                {
                    ProcessDueScheduledEvents(10);
                }

                Response.Redirect(ResolveUrl("~/Admin/Events.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Save event error: " + ex);

                if (!string.IsNullOrWhiteSpace(newlyUploadedPath))
                {
                    try
                    {
                        string physicalPath = Server.MapPath(newlyUploadedPath);
                        if (File.Exists(physicalPath))
                            File.Delete(physicalPath);
                    }
                    catch (Exception cleanupException)
                    {
                        System.Diagnostics.Trace.TraceError("Event media cleanup error: " + cleanupException);
                    }
                }

                ShowMessage("Unable to save the event. Please check the database connection and Event stored procedures.");
            }
        }

        private string GetWebhookUrl()
        {
            string url = ConfigurationManager.AppSettings["SocialWebhookUrl"];
            if (string.IsNullOrWhiteSpace(url) ||
                url.IndexOf("YOUR_NEW_MAKE_WEBHOOK_URL", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return string.Empty;
            }
            return url.Trim();
        }

        private string BuildPublicMediaUrl(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return string.Empty;

            string cleanRel = relativePath.Trim();
            if (!cleanRel.StartsWith("~/", StringComparison.Ordinal))
            {
                cleanRel = "~/" + cleanRel.TrimStart('/');
            }

            string baseUrl = ConfigurationManager.AppSettings["PublicSiteBaseUrl"];
            if (!string.IsNullOrWhiteSpace(baseUrl))
            {
                return baseUrl.TrimEnd('/') + VirtualPathUtility.ToAbsolute(cleanRel);
            }

            if (HttpContext.Current != null && HttpContext.Current.Request != null)
            {
                Uri reqUrl = HttpContext.Current.Request.Url;
                return reqUrl.GetLeftPart(UriPartial.Authority) + VirtualPathUtility.ToAbsolute(cleanRel);
            }

            return VirtualPathUtility.ToAbsolute(cleanRel);
        }

        private string TryReadMediaBase64(string relativePath, out string fileName, out string mimeType)
        {
            fileName = string.Empty;
            mimeType = string.Empty;

            if (string.IsNullOrWhiteSpace(relativePath))
                return string.Empty;

            try
            {
                string physicalPath = Server.MapPath(relativePath);
                if (!File.Exists(physicalPath))
                    return string.Empty;

                FileInfo info = new FileInfo(physicalPath);
                if (info.Length > 15 * 1024 * 1024)
                    return string.Empty;

                fileName = info.Name;
                string ext = info.Extension.ToLowerInvariant();
                switch (ext)
                {
                    case ".jpg":
                    case ".jpeg":
                        mimeType = "image/jpeg";
                        break;
                    case ".png":
                        mimeType = "image/png";
                        break;
                    case ".webp":
                        mimeType = "image/webp";
                        break;
                    case ".mp4":
                        mimeType = "video/mp4";
                        break;
                    default:
                        mimeType = "application/octet-stream";
                        break;
                }

                return Convert.ToBase64String(File.ReadAllBytes(physicalPath));
            }
            catch
            {
                return string.Empty;
            }
        }

        private void PublishEventById(int eventId)
        {
            if (eventId <= 0)
                return;

            string webhookUrl = GetWebhookUrl();
            if (string.IsNullOrWhiteSpace(webhookUrl))
            {
                System.Diagnostics.Trace.TraceWarning("SocialWebhookUrl is not configured in Web.config.");
                return;
            }

            try
            {
                SqlParameter[] p =
                {
                    new SqlParameter("@EventID", SqlDbType.Int) { Value = eventId }
                };

                DataSet ds = new Database().getData("sp_GetEventByID", p);
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return;

                DataRow row = ds.Tables[0].Rows[0];

                string eventName = row.Table.Columns.Contains("EventName") && row["EventName"] != DBNull.Value
                    ? Convert.ToString(row["EventName"]) : string.Empty;
                string eventDesc = row.Table.Columns.Contains("EventDescription") && row["EventDescription"] != DBNull.Value
                    ? Convert.ToString(row["EventDescription"]) : string.Empty;
                string evState = row.Table.Columns.Contains("State") && row["State"] != DBNull.Value
                    ? Convert.ToString(row["State"]) : string.Empty;
                string evLocation = row.Table.Columns.Contains("Location") && row["Location"] != DBNull.Value
                    ? Convert.ToString(row["Location"]) : string.Empty;
                string evMediaType = row.Table.Columns.Contains("MediaType") && row["MediaType"] != DBNull.Value
                    ? Convert.ToString(row["MediaType"]) : "Image";
                string evPosterPath = row.Table.Columns.Contains("PosterPath") && row["PosterPath"] != DBNull.Value
                    ? Convert.ToString(row["PosterPath"]) : string.Empty;
                string evPlatforms = row.Table.Columns.Contains("Platforms") && row["Platforms"] != DBNull.Value
                    ? Convert.ToString(row["Platforms"]) : string.Empty;
                string evPubStatus = row.Table.Columns.Contains("PublishingStatus") && row["PublishingStatus"] != DBNull.Value
                    ? Convert.ToString(row["PublishingStatus"]) : "Published";

                string evDateStr = string.Empty;
                string evDisplayDate = string.Empty;
                if (row.Table.Columns.Contains("EventDate") && row["EventDate"] != DBNull.Value)
                {
                    DateTime parsedDate = Convert.ToDateTime(row["EventDate"]);
                    evDateStr = parsedDate.ToString("yyyy-MM-dd");
                    evDisplayDate = parsedDate.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                }

                string evStartStr = row.Table.Columns.Contains("StartTime") && row["StartTime"] != DBNull.Value
                    ? Convert.ToString(row["StartTime"]) : string.Empty;
                string evEndStr = row.Table.Columns.Contains("EndTime") && row["EndTime"] != DBNull.Value
                    ? Convert.ToString(row["EndTime"]) : string.Empty;

                string displayStartTime = FormatDisplayTime(evStartStr);
                string displayEndTime = FormatDisplayTime(evEndStr);
                string timeLine = displayStartTime;
                if (!string.IsNullOrWhiteSpace(displayEndTime))
                {
                    timeLine += " - " + displayEndTime;
                }

                string venueLine = evLocation;
                if (!string.IsNullOrWhiteSpace(evState))
                {
                    venueLine = string.IsNullOrWhiteSpace(venueLine) ? evState : (venueLine + ", " + evState);
                }

                StringBuilder captionBuilder = new StringBuilder();
                if (!string.IsNullOrWhiteSpace(eventName))
                {
                    captionBuilder.AppendLine("📢 " + eventName);
                }
                if (!string.IsNullOrWhiteSpace(eventDesc))
                {
                    captionBuilder.AppendLine();
                    captionBuilder.AppendLine(eventDesc);
                }
                captionBuilder.AppendLine();
                if (!string.IsNullOrWhiteSpace(evDisplayDate))
                {
                    captionBuilder.AppendLine("📅 Date: " + evDisplayDate);
                }
                if (!string.IsNullOrWhiteSpace(timeLine))
                {
                    captionBuilder.AppendLine("⏰ Time: " + timeLine);
                }
                if (!string.IsNullOrWhiteSpace(venueLine))
                {
                    captionBuilder.AppendLine("📍 Venue: " + venueLine);
                }

                string formattedCaption = captionBuilder.ToString().Trim();

                string posterUrl = BuildPublicMediaUrl(evPosterPath);
                string fileName;
                string mimeType;
                string base64Data = TryReadMediaBase64(evPosterPath, out fileName, out mimeType);

                bool publishFb = evPlatforms.IndexOf("Facebook", StringComparison.OrdinalIgnoreCase) >= 0;
                bool publishIg = evPlatforms.IndexOf("Instagram", StringComparison.OrdinalIgnoreCase) >= 0;
                bool publishX = evPlatforms.IndexOf("X", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                evPlatforms.IndexOf("Twitter", StringComparison.OrdinalIgnoreCase) >= 0;
                bool publishYt = evPlatforms.IndexOf("YouTube", StringComparison.OrdinalIgnoreCase) >= 0;

                var payload = new
                {
                    EventID = eventId,
                    title = eventName,
                    Title = eventName,
                    caption = formattedCaption,
                    Content = formattedCaption,
                    EventName = eventName,
                    EventDescription = eventDesc,
                    State = evState,
                    Location = evLocation,
                    EventDate = evDateStr,
                    StartTime = evStartStr,
                    EndTime = evEndStr,
                    mediaType = evMediaType,
                    MediaType = evMediaType,
                    PosterPath = evPosterPath,
                    PosterUrl = posterUrl,
                    MediaUrl = posterUrl,
                    fileName = fileName,
                    FileName = fileName,
                    MimeType = mimeType,
                    imageBase64 = base64Data,
                    MediaBase64 = base64Data,
                    platforms = evPlatforms,
                    Platforms = evPlatforms,
                    postFacebook = publishFb,
                    postInstagram = publishIg,
                    postX = publishX,
                    postYouTube = publishYt,
                    PublishFacebook = publishFb,
                    PublishInstagram = publishIg,
                    PublishingStatus = evPubStatus
                };

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = int.MaxValue;
                string json = serializer.Serialize(payload);

                ServicePointManager.Expect100Continue = false;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(webhookUrl);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.Timeout = 30000;

                byte[] bytes = Encoding.UTF8.GetBytes(json);
                request.ContentLength = bytes.Length;

                using (Stream reqStream = request.GetRequestStream())
                {
                    reqStream.Write(bytes, 0, bytes.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    int code = (int)response.StatusCode;
                    if (code >= 200 && code < 300)
                    {
                        MarkEventPublished(eventId);
                    }
                    else
                    {
                        MarkEventFailed(eventId);
                        Session["LastWebhookError"] = "Webhook returned HTTP status " + code;
                    }
                }
            }
            catch (WebException wex)
            {
                MarkEventFailed(eventId);
                string detail = wex.Message;
                if (wex.Response != null)
                {
                    using (var resp = (HttpWebResponse)wex.Response)
                    using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    {
                        detail = "HTTP " + (int)resp.StatusCode + ": " + sr.ReadToEnd();
                    }
                }
                Session["LastWebhookError"] = detail;
                System.Diagnostics.Trace.TraceError("PublishEventById WebException for EventID " + eventId + ": " + wex);
            }
            catch (Exception ex)
            {
                MarkEventFailed(eventId);
                Session["LastWebhookError"] = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                System.Diagnostics.Trace.TraceError("PublishEventById webhook error for EventID " + eventId + ": " + ex);
            }
        }

        private void MarkEventPublished(int eventId)
        {
            try
            {
                SqlParameter[] p =
                {
                    new SqlParameter("@EventID", SqlDbType.Int) { Value = eventId }
                };
                new Database().performOperation("sp_MarkEventPublished", p);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("sp_MarkEventPublished error: " + ex);
            }
        }

        private void MarkEventFailed(int eventId)
        {
            try
            {
                SqlParameter[] p =
                {
                    new SqlParameter("@EventID", SqlDbType.Int) { Value = eventId }
                };
                new Database().performOperation("sp_MarkEventFailed", p);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("sp_MarkEventFailed error: " + ex);
            }
        }

        private void ProcessDueScheduledEvents(int minIntervalSeconds)
        {
            lock (SchedulerLock)
            {
                if ((DateTime.UtcNow - _lastSchedulerRun).TotalSeconds < minIntervalSeconds)
                    return;

                _lastSchedulerRun = DateTime.UtcNow;
            }

            try
            {
                SqlParameter[] p =
                {
                    new SqlParameter("@CurrentTime", SqlDbType.DateTime) { Value = DateTime.Now }
                };

                DataSet ds = new Database().getData("sp_GetDueScheduledEvents", p);
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return;

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    int dueEventId = row.Table.Columns.Contains("EventID") && row["EventID"] != DBNull.Value
                        ? Convert.ToInt32(row["EventID"]) : 0;

                    if (dueEventId > 0)
                    {
                        PublishEventById(dueEventId);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ProcessDueScheduledEvents error: " + ex);
            }
        }

        private void SyncEventDetailsToQRCodeManagment(
            int eventId,
            string eventName,
            DateTime eventDate,
            string location,
            string state)
        {
            if (eventId <= 0)
                return;

            try
            {
                string cs = ConfigurationManager.ConnectionStrings["ElectionDB"] != null
                    ? ConfigurationManager.ConnectionStrings["ElectionDB"].ConnectionString
                    : string.Empty;

                if (string.IsNullOrWhiteSpace(cs))
                    return;

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE dbo.QRCodeManagment
                    SET EventName = @EventName,
                        EventDate = @EventDate,
                        EventLocation = @EventLocation,
                        EventState = @EventState
                    WHERE EventID = @EventID", con))
                {
                    cmd.Parameters.Add("@EventID", SqlDbType.Int).Value = eventId;
                    cmd.Parameters.Add("@EventName", SqlDbType.NVarChar, 150).Value = eventName ?? string.Empty;
                    cmd.Parameters.Add("@EventDate", SqlDbType.Date).Value = eventDate.Date;
                    cmd.Parameters.Add("@EventLocation", SqlDbType.NVarChar, 250).Value = location ?? string.Empty;
                    cmd.Parameters.Add("@EventState", SqlDbType.NVarChar, 100).Value = state ?? string.Empty;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("SyncEventDetailsToQRCodeManagment warning: " + ex.Message);
            }
        }

        private void ShowMessage(string message)
        {
            string safeMessage = HttpUtility.JavaScriptStringEncode(message);
            ClientScript.RegisterStartupScript(
                GetType(),
                "EventMessage" + Guid.NewGuid().ToString("N"),
                "alert('" + safeMessage + "');",
                true);
        }
    }
}     