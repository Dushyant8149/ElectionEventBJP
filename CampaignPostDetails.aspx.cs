using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectionCampaign.Admin
{
    public partial class CampaignPostDetails : System.Web.UI.Page
    {
        private const string DatabaseName = "ElectionDB";
        private const int MaxFileSize = 20 * 1024 * 1024;
        private static readonly object DuePostsLock = new object();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RunSchedulerAndReload(false, false);
            }
        }

        protected void tmrScheduler_Tick(object sender, EventArgs e)
        {
            RunSchedulerAndReload(false, true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RunSchedulerAndReload(true, true);
        }

        private void RunSchedulerAndReload(bool showManualSyncMessage, bool isPartialUpdate)
        {
            string schedulerNotice;
            int publishedCount = ProcessDueScheduledPosts(out schedulerNotice);

            if (publishedCount > 0 || showManualSyncMessage || !IsPostBack)
            {
                LoadData();
            }

            if (publishedCount > 0)
            {
                ShowAlert("Auto-published " + publishedCount + " scheduled post(s). " + schedulerNotice, "alert-success");
            }
            else if (!string.IsNullOrWhiteSpace(schedulerNotice))
            {
                ShowAlert(schedulerNotice, "alert-warning");
            }
            else if (showManualSyncMessage)
            {
                ShowAlert("Post list synced with database.", "alert-info");
            }

            if (isPartialUpdate)
            {
                Control gridPanel = FindControl("upPostsGrid");

                if (gridPanel is UpdatePanel)
                {
                    ((UpdatePanel)gridPanel).Update();
                }

                Control alertPanel = FindControl("upSchedulerAlert");

                if (alertPanel is UpdatePanel)
                {
                    ((UpdatePanel)alertPanel).Update();
                }
            }
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            SaveCampaignPost("Published");
        }

        protected void btnDraft_Click(object sender, EventArgs e)
        {
            SaveCampaignPost("Draft");
        }

        protected void btnSchedule_Click(object sender, EventArgs e)
        {
            SaveCampaignPost("Scheduled");
        }

        private int ProcessDueScheduledPosts(out string notice)
        {
            notice = "";

            lock (DuePostsLock)
            {
                int publishedCount = 0;

                try
                {
                    Database db = new Database(DatabaseName);

                    SqlParameter[] getParams =
                    {
                        new SqlParameter("@CurrentTime", DateTime.Now)
                    };

                    DataSet ds = db.getData("sp_GetDueScheduledPosts", getParams);

                    if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    {
                        return 0;
                    }

                    List<string> statusNotes = new List<string>();

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        int postId = Convert.ToInt32(row["PostID"], CultureInfo.InvariantCulture);
                        string title = Convert.ToString(row["Title"]);
                        string content = Convert.ToString(row["Content"]);

                        string mediaType = row.Table.Columns.Contains("MediaType") && row["MediaType"] != DBNull.Value
                            ? Convert.ToString(row["MediaType"])
                            : "Image";

                        string imagePath = row.Table.Columns.Contains("ImagePath") && row["ImagePath"] != DBNull.Value
                            ? Convert.ToString(row["ImagePath"])
                            : "";

                        string platforms = row.Table.Columns.Contains("Platforms") && row["Platforms"] != DBNull.Value
                            ? Convert.ToString(row["Platforms"])
                            : "";

                        string webhookResult = SendToWebhook(title, content, mediaType, imagePath, platforms);

                        if (string.IsNullOrWhiteSpace(webhookResult) || webhookResult.StartsWith("✅"))
                        {
                            SqlParameter[] markParams =
                            {
                                new SqlParameter("@PostID", postId)
                            };

                            db.performOperation("sp_MarkCampaignPostPublished", markParams);
                            publishedCount++;

                            if (!string.IsNullOrWhiteSpace(webhookResult))
                            {
                                statusNotes.Add("#" + postId + ": " + webhookResult);
                            }
                        }
                        else
                        {
                            MarkPostFailedSafe(db, postId, webhookResult);
                            statusNotes.Add("#" + postId + " Failed: " + webhookResult);
                        }
                    }

                    notice = string.Join(" | ", statusNotes);
                }
                catch (Exception ex)
                {
                    notice = "Scheduler error: " + ex.Message;
                }

                return publishedCount;
            }
        }

        private void MarkPostFailedSafe(Database db, int postId, string errorMessage)
        {
            try
            {
                string safeError = string.IsNullOrWhiteSpace(errorMessage)
                    ? "Publishing failed"
                    : errorMessage.Trim();

                if (safeError.Length > 950)
                {
                    safeError = safeError.Substring(0, 950);
                }

                SqlParameter[] failParams =
                {
                    new SqlParameter("@PostID", postId),
                    new SqlParameter("@ErrorMessage", safeError)
                };

                db.performOperation("sp_MarkCampaignPostFailed", failParams);
            }
            catch
            {
            }
        }

        private void SaveCampaignPost(string status)
        {
            string newImagePath = "";

            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    ShowAlert("Please enter Post Title.", "alert-warning");
                    upSchedulerAlert.Update();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContent.Text))
                {
                    ShowAlert("Please enter Post Caption.", "alert-warning");
                    upSchedulerAlert.Update();
                    return;
                }

                if (txtContent.Text.Trim().Length > 1000)
                {
                    ShowAlert("Caption cannot exceed 1000 characters.", "alert-warning");
                    upSchedulerAlert.Update();
                    return;
                }

                int postId = 0;

                if (!string.IsNullOrWhiteSpace(hdnPostId.Value) && !int.TryParse(hdnPostId.Value, out postId))
                {
                    ShowAlert("Invalid Post ID.", "alert-danger");
                    upSchedulerAlert.Update();
                    return;
                }

                List<string> selectedPlatforms = new List<string>();

                foreach (ListItem item in cblPlatforms.Items)
                {
                    if (item.Selected)
                    {
                        selectedPlatforms.Add(item.Value);
                    }
                }

                object scheduledDateTime = DBNull.Value;

                if (status == "Scheduled")
                {
                    if (string.IsNullOrWhiteSpace(txtScheduleDate.Text) || string.IsNullOrWhiteSpace(txtScheduleTime.Text))
                    {
                        ShowAlert("Please select both Schedule Date and Time.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    DateTime scheduleDateTime;
                    string dateTimeText = txtScheduleDate.Text.Trim() + " " + txtScheduleTime.Text.Trim();

                    if (!DateTime.TryParseExact(
                        dateTimeText,
                        "yyyy-MM-dd HH:mm",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out scheduleDateTime))
                    {
                        ShowAlert("Invalid schedule date or time.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    if (scheduleDateTime <= DateTime.Now)
                    {
                        ShowAlert("Schedule date and time must be in the future.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    scheduledDateTime = scheduleDateTime;
                }

                string mediaType = rblMediaType.SelectedValue;
                string imagePath = hdnExistingImage.Value;

                if (fuBanner.HasFile)
                {
                    string extension = Path.GetExtension(fuBanner.FileName).ToLowerInvariant();

                    bool isImage = extension == ".jpg" ||
                                   extension == ".jpeg" ||
                                   extension == ".png" ||
                                   extension == ".webp";

                    bool isVideo = extension == ".mp4";

                    if (!isImage && !isVideo)
                    {
                        ShowAlert("Only JPG, JPEG, PNG, WEBP images or MP4 videos are allowed.", "alert-danger");
                        upSchedulerAlert.Update();
                        return;
                    }

                    if (mediaType == "Image" && !isImage)
                    {
                        ShowAlert("You selected Image. Please upload an image file.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    if (mediaType == "Video" && !isVideo)
                    {
                        ShowAlert("You selected Video. Please upload an MP4 file.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    if (fuBanner.PostedFile.ContentLength > MaxFileSize)
                    {
                        ShowAlert("File size cannot exceed 20 MB.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    string folderPath = Server.MapPath("~/Uploads/");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string fileName = Guid.NewGuid().ToString("N") + extension;
                    string physicalPath = Path.Combine(folderPath, fileName);

                    fuBanner.SaveAs(physicalPath);

                    newImagePath = "~/Uploads/" + fileName;
                    imagePath = newImagePath;
                }
                else if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    string existingExt = Path.GetExtension(imagePath).ToLowerInvariant();
                    bool existingIsVideo = existingExt == ".mp4";
                    bool existingIsImage = existingExt == ".jpg" ||
                                           existingExt == ".jpeg" ||
                                           existingExt == ".png" ||
                                           existingExt == ".webp";

                    if (mediaType == "Video" && !existingIsVideo)
                    {
                        ShowAlert("Selected media is not an MP4 video. Please upload an MP4 file or switch Media Type to Image.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    if (mediaType == "Image" && !existingIsImage)
                    {
                        ShowAlert("Selected media is not an image. Please upload an image file or switch Media Type to Video.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }
                }

                string platformsStr = string.Join(",", selectedPlatforms);
                string titleText = txtTitle.Text.Trim();
                string contentText = txtContent.Text.Trim();

                Database db = new Database(DatabaseName);
                string successMessage = "";

                if (postId == 0)
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@Title", titleText),
                        new SqlParameter("@Content", contentText),
                        new SqlParameter("@Category", "General"),
                        new SqlParameter("@MediaType", mediaType),
                        new SqlParameter("@ImagePath", imagePath),
                        new SqlParameter("@Platforms", platformsStr),
                        new SqlParameter("@Status", status),
                        new SqlParameter("@ScheduledDate", scheduledDateTime),
                        new SqlParameter("@CreatedBy", DBNull.Value)
                    };

                    db.performOperation("sp_InsertCampaignPost", parameters);
                    successMessage = "New campaign post saved as " + status + "!";
                }
                else
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@PostID", postId),
                        new SqlParameter("@Title", titleText),
                        new SqlParameter("@Content", contentText),
                        new SqlParameter("@Category", "General"),
                        new SqlParameter("@MediaType", mediaType),
                        new SqlParameter("@ImagePath", imagePath),
                        new SqlParameter("@Platforms", platformsStr),
                        new SqlParameter("@Status", status),
                        new SqlParameter("@ScheduledDate", scheduledDateTime)
                    };

                    db.performOperation("sp_UpdateCampaignPost", parameters);
                    successMessage = "Campaign post #" + postId + " updated successfully.";
                }

                string webhookStatus = "";

                if (status == "Published")
                {
                    webhookStatus = SendToWebhook(titleText, contentText, mediaType, imagePath, platformsStr);
                }

                ResetForm();
                LoadData();

                ShowAlert((successMessage + " " + webhookStatus).Trim(), "alert-success");
                upSchedulerAlert.Update();
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(newImagePath))
                {
                    TryDeleteFile(newImagePath);
                }

                ShowAlert("Error: " + ex.Message, "alert-danger");
                upSchedulerAlert.Update();
            }
        }

        private string SendToWebhook(string title, string caption, string mediaType, string relativeImagePath, string platforms)
        {
            string webhookUrl = ConfigurationManager.AppSettings["SocialWebhookUrl"];

            if (string.IsNullOrWhiteSpace(webhookUrl))
            {
                return "";
            }

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                string base64Media = "";
                string fileName = "poster.jpg";

                if (!string.IsNullOrWhiteSpace(relativeImagePath))
                {
                    string physicalPath = ResolvePhysicalFilePath(relativeImagePath);

                    if (!string.IsNullOrWhiteSpace(physicalPath) && File.Exists(physicalPath))
                    {
                        string ext = Path.GetExtension(physicalPath).ToLowerInvariant();

                        if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp")
                        {
                            base64Media = ConvertAndCompressImageToBase64(physicalPath, 1080, 75L);
                            fileName = Path.GetFileNameWithoutExtension(physicalPath) + ".jpg";
                        }
                        else
                        {
                            byte[] fileBytes = File.ReadAllBytes(physicalPath);
                            base64Media = Convert.ToBase64String(fileBytes);
                            fileName = Path.GetFileName(physicalPath);
                        }
                    }
                    else
                    {
                        return "⚠️ Image file not found at: " + relativeImagePath;
                    }
                }

                string safePlatforms = platforms ?? "";
                bool sendFacebook = safePlatforms.Split(',').Any(p => p.Trim().Equals("Facebook", StringComparison.OrdinalIgnoreCase));
                bool sendInstagram = safePlatforms.Split(',').Any(p => p.Trim().Equals("Instagram", StringComparison.OrdinalIgnoreCase));

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(120);

                    var payload = new
                    {
                        title = title,
                        caption = caption,
                        mediaType = mediaType,
                        platforms = safePlatforms,
                        websiteOnly = string.IsNullOrWhiteSpace(safePlatforms),
                        postFacebook = sendFacebook,
                        postInstagram = sendInstagram,
                        fileName = fileName,
                        imageBase64 = base64Media
                    };

                    JavaScriptSerializer serializer = new JavaScriptSerializer
                    {
                        MaxJsonLength = int.MaxValue
                    };

                    string json = serializer.Serialize(payload);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = client.PostAsync(webhookUrl, content).Result;

                    return response.IsSuccessStatusCode
                        ? "✅ Pushed to Make.com!"
                        : "⚠️ Webhook returned: " + response.StatusCode;
                }
            }
            catch (Exception ex)
            {
                return "⚠️ Webhook sync failed: " + ex.Message;
            }
        }

        private string ResolvePhysicalFilePath(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
            {
                return "";
            }

            try
            {
                string mapped = Server.MapPath(relativeImagePath);

                if (File.Exists(mapped))
                {
                    return mapped;
                }
            }
            catch
            {
            }

            string cleanRel = relativeImagePath.TrimStart('~', '/').Replace('/', Path.DirectorySeparatorChar);
            string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cleanRel);

            if (File.Exists(basePath))
            {
                return basePath;
            }

            string fileOnly = Path.GetFileName(cleanRel);
            string uploadsFallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads", fileOnly);

            if (File.Exists(uploadsFallback))
            {
                return uploadsFallback;
            }

            return "";
        }

        private string ConvertAndCompressImageToBase64(string physicalPath, int maxWidth, long quality)
        {
            byte[] rawBytes = File.ReadAllBytes(physicalPath);

            using (var inputStream = new MemoryStream(rawBytes))
            using (var originalImage = System.Drawing.Image.FromStream(inputStream))
            {
                int newWidth = originalImage.Width;
                int newHeight = originalImage.Height;

                if (originalImage.Width > maxWidth)
                {
                    newWidth = maxWidth;
                    newHeight = (int)((double)originalImage.Height * maxWidth / originalImage.Width);
                }

                using (var resizedBitmap = new Bitmap(newWidth, newHeight))
                using (var graphics = Graphics.FromImage(resizedBitmap))
                {
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.HighQuality;

                    graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);

                    var jpegEncoder = Array.Find(
                        ImageCodecInfo.GetImageEncoders(),
                        c => c.FormatID == ImageFormat.Jpeg.Guid);

                    var encoderParams = new EncoderParameters(1);
                    encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);

                    using (var ms = new MemoryStream())
                    {
                        resizedBitmap.Save(ms, jpegEncoder, encoderParams);
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        private void LoadData()
        {
            try
            {
                Database db = new Database(DatabaseName);
                DataSet ds = db.getData("sp_GetAllCampaignPosts", new SqlParameter[0]);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    rptPosts.DataSource = ds.Tables[0];
                    rptPosts.DataBind();

                    lblPostCount.Text = ds.Tables[0].Rows.Count.ToString();
                    pnlEmptyState.Visible = false;
                }
                else
                {
                    rptPosts.DataSource = null;
                    rptPosts.DataBind();

                    lblPostCount.Text = "0";
                    pnlEmptyState.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Unable to load campaign posts. " + ex.Message, "alert-danger");
                upSchedulerAlert.Update();
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
            pnlAlert.Visible = false;
            upSchedulerAlert.Update();
        }

        private void ResetForm()
        {
            txtTitle.Text = "";
            txtContent.Text = "";

            if (rblMediaType.Items.Count > 0)
            {
                rblMediaType.SelectedIndex = 0;
            }

            foreach (ListItem item in cblPlatforms.Items)
            {
                item.Selected = true;
            }

            txtScheduleDate.Text = "";
            txtScheduleTime.Text = "";

            hdnPostId.Value = "";
            hdnExistingImage.Value = "";

            lblFormHeading.Text = "Create Campaign Post";
            badgeMode.InnerText = "New Post";
            lblPublishBtnText.Text = "Publish Now";

            imgFormThumb.ImageUrl = "";
            imgFormThumb.Visible = false;
            iconDefaultThumb.Visible = true;

            prevTitle.InnerText = "Your post title";
            prevCaption.InnerText = "Your campaign message will appear here.";

            prevBannerImg.ImageUrl = "";
            prevBannerImg.Visible = false;
            prevMediaEmpty.Visible = true;

            previewStatusTag.InnerText = "Draft";
        }

        private void ShowAlert(string message, string cssClass)
        {
            pnlAlert.Visible = true;

            pnlAlert.CssClass =
                "alert " + cssClass +
                " alert-dismissible fade show rounded-3 shadow-sm mb-2 py-2 px-3 flex-shrink-0";

            lblAlertMessage.Text = Server.HtmlEncode(message);
        }

        protected string GetStatusBadgeClass(string status)
        {
            switch (status)
            {
                case "Published":
                    return "bg-success-subtle text-success border border-success-subtle";

                case "Scheduled":
                    return "bg-warning-subtle text-warning-emphasis border border-warning-subtle";

                case "Draft":
                    return "bg-primary-subtle text-primary border border-primary-subtle";

                case "Failed":
                    return "bg-danger-subtle text-danger border border-danger-subtle";

                default:
                    return "bg-secondary-subtle text-secondary border";
            }
        }

        protected string RenderGridMediaThumb(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return "<div class='media-empty-thumb'><i class='bi bi-image'></i><span>No media</span></div>";
            }

            string resolvedUrl = ResolveUrl(imagePath);

            if (imagePath.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
            {
                return "<div class='mini-video-badge' title='Video Post'><i class='bi bi-play-circle-fill'></i></div>";
            }

            return "<img src='" + resolvedUrl + "' alt='Post Media' />";
        }

        protected string RenderPlatformIcons(string platforms)
        {
            if (string.IsNullOrWhiteSpace(platforms))
            {
                return "-";
            }

            StringBuilder sb = new StringBuilder();

            foreach (string platform in platforms.Split(','))
            {
                string item = platform.Trim();

                if (item == "Facebook")
                {
                    sb.Append("<i class='bi bi-facebook me-1' style='font-size:.86rem; color:#1877f2;' title='Facebook'></i>");
                }
                else if (item == "Instagram")
                {
                    sb.Append("<i class='bi bi-instagram me-1' style='font-size:.86rem; color:#dd2a7b;' title='Instagram'></i>");
                }
            }

            return sb.ToString();
        }

        protected void rptPosts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int postId;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out postId))
            {
                ShowAlert("Invalid post selected.", "alert-danger");
                upSchedulerAlert.Update();
                return;
            }

            try
            {
                Database db = new Database(DatabaseName);

                if (e.CommandName == "ViewPost" || e.CommandName == "EditPost")
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@PostID", postId)
                    };

                    DataSet ds = db.getData("sp_GetCampaignPostByID", parameters);

                    if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    {
                        ShowAlert("Campaign post not found.", "alert-warning");
                        upSchedulerAlert.Update();
                        return;
                    }

                    DataRow row = ds.Tables[0].Rows[0];

                    if (e.CommandName == "ViewPost")
                    {
                        txtTitle.Text = "";
                        txtContent.Text = "";
                        txtScheduleDate.Text = "";
                        txtScheduleTime.Text = "";
                        hdnPostId.Value = "";
                        hdnExistingImage.Value = "";
                        cblPlatforms.ClearSelection();

                        if (rblMediaType.Items.FindByValue("Image") != null)
                        {
                            rblMediaType.SelectedValue = "Image";
                        }

                        lblFormHeading.Text = "Create Campaign Post";
                        badgeMode.InnerText = "New Post";
                        lblPublishBtnText.Text = "Publish Now";
                        imgFormThumb.ImageUrl = "";
                        imgFormThumb.Visible = false;
                        iconDefaultThumb.Visible = true;

                        string postTitle = row.Table.Columns.Contains("Title") && row["Title"] != DBNull.Value
                            ? Convert.ToString(row["Title"])
                            : "";
                        string postContent = row.Table.Columns.Contains("Content") && row["Content"] != DBNull.Value
                            ? Convert.ToString(row["Content"])
                            : "";
                        string postStatus = row.Table.Columns.Contains("Status") && row["Status"] != DBNull.Value
                            ? Convert.ToString(row["Status"])
                            : "Draft";
                        string imagePath = row.Table.Columns.Contains("ImagePath") && row["ImagePath"] != DBNull.Value
                            ? Convert.ToString(row["ImagePath"]).Trim()
                            : "";
                        string mediaType = row.Table.Columns.Contains("MediaType") && row["MediaType"] != DBNull.Value
                            ? Convert.ToString(row["MediaType"]).Trim()
                            : "Image";

                        string displayTitle = string.IsNullOrWhiteSpace(postTitle) ? "Your post title" : postTitle;
                        string displayCaption = string.IsNullOrWhiteSpace(postContent) ? "Your campaign message will appear here." : postContent;
                        string mediaUrl = string.IsNullOrWhiteSpace(imagePath) ? "" : ResolveUrl(imagePath);
                        bool isVideo = string.Equals(mediaType, "Video", StringComparison.OrdinalIgnoreCase) ||
                                       imagePath.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase);

                        prevTitle.InnerText = displayTitle;
                        prevCaption.InnerText = displayCaption;
                        previewStatusTag.InnerText = postStatus;

                        string lastErr = row.Table.Columns.Contains("LastError") && row["LastError"] != DBNull.Value
                            ? Convert.ToString(row["LastError"])
                            : "";

                        if (!string.IsNullOrWhiteSpace(lastErr))
                        {
                            ShowAlert("Loaded post #" + postId + " in preview. Last error: " + lastErr, "alert-warning");
                        }
                        else
                        {
                            ShowAlert("Loaded post #" + postId + " in preview.", "alert-info");
                        }

                        upSchedulerAlert.Update();

                        object previewData = new
                        {
                            title = displayTitle,
                            caption = displayCaption,
                            status = postStatus,
                            mediaUrl = mediaUrl,
                            isVideo = isVideo
                        };

                        string previewJson = new JavaScriptSerializer().Serialize(previewData);

                        string script =
                            "window.campaignPreviewMode = 'view';" +
                            "var previewData = " + previewJson + ";" +
                            "function applyViewNow() {" +
                                "if (window.setCampaignPostView) { window.setCampaignPostView(previewData); }" +
                                "var pt = document.getElementById('" + prevTitle.ClientID + "') || document.getElementById('prevTitle');" +
                                "if (pt) pt.innerText = previewData.title || 'Your post title';" +
                                "var pc = document.getElementById('" + prevCaption.ClientID + "') || document.getElementById('prevCaption');" +
                                "if (pc) pc.innerText = previewData.caption || 'Your campaign message will appear here.';" +
                                "var ps = document.getElementById('" + previewStatusTag.ClientID + "') || document.getElementById('previewStatusTag');" +
                                "if (ps) ps.innerText = previewData.status || 'Draft';" +
                            "}" +
                            "applyViewNow();" +
                            "setTimeout(applyViewNow, 150);" +
                            "if (window.scrollCampaignPostTo) {" +
                                "window.scrollCampaignPostTo('postPreviewCard');" +
                            "}";

                        ScriptManager.RegisterStartupScript(
                            upPostsGrid,
                            upPostsGrid.GetType(),
                            "viewSync_" + postId + "_" + Guid.NewGuid().ToString("N"),
                            script,
                            true);
                    }
                    else
                    {
                        LoadPostForEdit(row, postId);
                    }
                }
                else if (e.CommandName == "RetryPost")
                {
                    SqlParameter[] retryParams =
                    {
                        new SqlParameter("@PostID", postId)
                    };

                    db.performOperation("sp_RetryCampaignPost", retryParams);
                    RunSchedulerAndReload(true, true);
                }
                else if (e.CommandName == "DeletePost")
                {
                    DeleteCampaignPost(db, postId);
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Unable to process post. " + ex.Message, "alert-danger");
                upSchedulerAlert.Update();
            }
        }

        private void LoadPostForEdit(DataRow row, int postId)
        {
            string titleVal = row.Table.Columns.Contains("Title") && row["Title"] != DBNull.Value
                ? Convert.ToString(row["Title"])
                : "";
            string contentVal = row.Table.Columns.Contains("Content") && row["Content"] != DBNull.Value
                ? Convert.ToString(row["Content"])
                : "";

            txtTitle.Text = titleVal;
            txtContent.Text = contentVal;

            string mediaType = row.Table.Columns.Contains("MediaType") && row["MediaType"] != DBNull.Value
                ? Convert.ToString(row["MediaType"]).Trim()
                : "Image";

            if (rblMediaType.Items.FindByValue(mediaType) != null)
            {
                rblMediaType.SelectedValue = mediaType;
            }

            string scheduleDate = "";
            string scheduleTime = "";

            if (row.Table.Columns.Contains("ScheduledDate") && row["ScheduledDate"] != DBNull.Value)
            {
                DateTime scheduleDateTime = Convert.ToDateTime(row["ScheduledDate"]);
                scheduleDate = scheduleDateTime.ToString("yyyy-MM-dd");
                scheduleTime = scheduleDateTime.ToString("HH:mm");

                txtScheduleDate.Text = scheduleDate;
                txtScheduleTime.Text = scheduleTime;
            }
            else
            {
                txtScheduleDate.Text = "";
                txtScheduleTime.Text = "";
            }

            cblPlatforms.ClearSelection();

            string platforms = row.Table.Columns.Contains("Platforms") && row["Platforms"] != DBNull.Value
                ? Convert.ToString(row["Platforms"])
                : "";

            List<string> selectedPlatforms = new List<string>();

            foreach (string platform in platforms.Split(','))
            {
                string selectedPlatform = platform.Trim();

                if (string.IsNullOrWhiteSpace(selectedPlatform))
                {
                    continue;
                }

                ListItem item = cblPlatforms.Items.FindByValue(selectedPlatform);

                if (item != null)
                {
                    item.Selected = true;
                    selectedPlatforms.Add(selectedPlatform);
                }
            }

            string imagePath = row.Table.Columns.Contains("ImagePath") && row["ImagePath"] != DBNull.Value
                ? Convert.ToString(row["ImagePath"]).Trim()
                : "";

            hdnExistingImage.Value = imagePath;
            hdnPostId.Value = postId.ToString();

            bool isVideo = string.Equals(mediaType, "Video", StringComparison.OrdinalIgnoreCase) ||
                           imagePath.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase);
            string mediaUrl = string.IsNullOrWhiteSpace(imagePath) ? "" : ResolveUrl(imagePath);

            if (!string.IsNullOrWhiteSpace(imagePath) && !isVideo)
            {
                imgFormThumb.ImageUrl = ResolveUrl(imagePath);
                imgFormThumb.Visible = true;
                iconDefaultThumb.Visible = false;
                prevMediaEmpty.Visible = false;
                prevBannerImg.ImageUrl = ResolveUrl(imagePath);
                prevBannerImg.Visible = true;
            }
            else
            {
                imgFormThumb.ImageUrl = "";
                imgFormThumb.Visible = false;
                iconDefaultThumb.Visible = string.IsNullOrWhiteSpace(imagePath);
                prevBannerImg.ImageUrl = "";
                prevBannerImg.Visible = false;
                prevMediaEmpty.Visible = string.IsNullOrWhiteSpace(imagePath);
            }

            prevTitle.InnerText = string.IsNullOrWhiteSpace(titleVal) ? "Your post title" : titleVal;
            prevCaption.InnerText = string.IsNullOrWhiteSpace(contentVal) ? "Your campaign message will appear here." : contentVal;
            previewStatusTag.InnerText = "Editing #" + postId;

            lblFormHeading.Text = "Edit Campaign Post #" + postId;
            badgeMode.InnerText = "Edit Mode";
            lblPublishBtnText.Text = "Update & Publish";

            pnlAlert.Visible = false;
            upSchedulerAlert.Update();

            object editData = new
            {
                postId = postId.ToString(),
                title = titleVal,
                caption = contentVal,
                mediaType = mediaType,
                mediaUrl = mediaUrl,
                existingImagePath = imagePath,
                isVideo = isVideo,
                platforms = selectedPlatforms,
                scheduleDate = scheduleDate,
                scheduleTime = scheduleTime,
                status = "Editing #" + postId
            };

            string editJson = new JavaScriptSerializer().Serialize(editData);

            string editScript =
                "window.campaignPreviewMode = 'edit';" +
                "window._lastEditMediaData = " + editJson + ";" +
                "function applyEditNow() {" +
                    "if (window.applyCampaignPostEdit) { window.applyCampaignPostEdit(window._lastEditMediaData); }" +
                "}" +
                "applyEditNow();" +
                "setTimeout(applyEditNow, 150);" +
                "if (window.scrollCampaignPostTo) { window.scrollCampaignPostTo('postFormCard'); }";

            ScriptManager.RegisterStartupScript(
                upPostsGrid,
                upPostsGrid.GetType(),
                "editSync_" + postId + "_" + Guid.NewGuid().ToString("N"),
                editScript,
                true);
        }

        private void DeleteCampaignPost(Database db, int postId)
        {
            string imagePath = "";

            SqlParameter[] getParameters =
            {
                new SqlParameter("@PostID", postId)
            };

            DataSet ds = db.getData("sp_GetCampaignPostByID", getParameters);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                imagePath = Convert.ToString(ds.Tables[0].Rows[0]["ImagePath"]);
            }

            SqlParameter[] deleteParameters =
            {
                new SqlParameter("@PostID", postId)
            };

            db.performOperation("sp_DeleteCampaignPost", deleteParameters);

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                TryDeleteFile(imagePath);
            }

            ResetForm();
            LoadData();

            ShowAlert("Campaign post deleted successfully.", "alert-warning");
            upSchedulerAlert.Update();
        }

        private void TryDeleteFile(string relativePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(relativePath))
                {
                    return;
                }

                string uploadFolder = Path.GetFullPath(Server.MapPath("~/Uploads/"));
                string filePath = Path.GetFullPath(Server.MapPath(relativePath));

                if (filePath.StartsWith(uploadFolder, StringComparison.OrdinalIgnoreCase) &&
                    File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch
            {
            }
        }
    }
}