using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;

namespace ElectionCampaign.Admin
{
    public partial class Events : System.Web.UI.Page
    {
        private const int MaxUploadBytes = 20 * 1024 * 1024;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Form != null)
                Page.Form.Enctype = "multipart/form-data";

            if (!IsPostBack)
            {
                LoadEvents();
                Page.Title = "Events Management - Election Campaign";
            }
        }

        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            if (IsPostBack && Request.HttpMethod == "POST")
            {
                int id;
                if (!string.IsNullOrEmpty(Request.Form["completeEvent"]) &&
                    int.TryParse(Request.Form["completeEvent"], out id) && id > 0)
                {
                    CompleteEvent(id);
                    return;
                }

                if (!string.IsNullOrEmpty(Request.Form["deleteEvent"]) &&
                    int.TryParse(Request.Form["deleteEvent"], out id) && id > 0)
                {
                    DeleteEvent(id);
                }
            }
        }

        private void LoadEvents()
        {
            try
            {
                DataSet ds = new Database().getData("sp_GetAllEvents", null);
                DataTable dt = ds != null && ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
                EventStatusHelper.SyncExpiredEvents(dt);
                LoadEventStatistics(dt);
                BindLatestEvents(dt);
                BindEvents(dt);
            }
            catch (Exception)
            {
                LoadEventStatistics(new DataTable());
                litLatestEvents.Text = GetLatestEventsEmptyState();
                litEventsRows.Text = "<tr><td colspan='8'>Unable to load events. Please try again.</td></tr>";
            }
        }

        private void BindLatestEvents(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                litLatestEvents.Text = GetLatestEventsEmptyState();
                return;
            }

            DataView view = new DataView(dt);
            if (dt.Columns.Contains("CreatedDate")) view.Sort = "CreatedDate DESC";
            else if (dt.Columns.Contains("EventID")) view.Sort = "EventID DESC";

            StringBuilder carousel = new StringBuilder();
            string detailsUrl = ResolveUrl("~/Admin/EventDetails.aspx");
            int index = 0;

            foreach (DataRowView item in view)
            {
                if (index % 3 == 0)
                {
                    if (index > 0) carousel.Append("</div>");
                    carousel.Append("<div class='event-carousel-slide'>");
                }
                string card = BuildEventCard(item.Row, detailsUrl);
                carousel.Append(card);
                index++;
            }
            if (index > 0) carousel.Append("</div>");

            litLatestEvents.Text = index == 0 ? GetLatestEventsEmptyState() : carousel.ToString();
        }

        private string BuildEventCard(DataRow row, string pageUrl)
        {
            int id = Convert.ToInt32(row["EventID"]);
            string name = Convert.ToString(row["EventName"]);
            string location = Convert.ToString(row["Location"]);
            DateTime date = Convert.ToDateTime(row["EventDate"]);
            string displayStatus = EventStatusHelper.GetEffectiveStatus(row);
            string statusClass = string.Equals(displayStatus, "Active", StringComparison.OrdinalIgnoreCase) ? "active" :
                                 string.Equals(displayStatus, "Completed", StringComparison.OrdinalIgnoreCase) ? "completed" : "inactive";

            StringBuilder html = new StringBuilder();
            html.Append("<article class='latest-event-card'>");
            html.Append("<a class='latest-event-poster-link' href='" + pageUrl + "?id=" + id +
                "' aria-label='View " + HttpUtility.HtmlAttributeEncode(name) + "'>");
            html.Append(GetPosterHtml(GetPosterPath(row)));
            html.Append("</a><div class='latest-event-card-body'>");
            html.Append("<div class='latest-event-meta'><i class='bi bi-calendar-event'></i>" +
                date.ToString("dd MMM yyyy") + "</div>");
            html.Append("<h5><a class='latest-event-title-link' href='" + pageUrl + "?id=" + id + "'>" +
                HttpUtility.HtmlEncode(name) + "</a></h5>");
            html.Append("<div class='latest-event-meta'><i class='bi bi-geo-alt'></i>" +
                HttpUtility.HtmlEncode(location) + "</div>");
            html.Append("<div class='latest-event-footer'><span class='event-status " + statusClass + "'>" +
                HttpUtility.HtmlEncode(displayStatus) + "</span><a class='latest-event-view' href='" +
                pageUrl + "?id=" + id + "'>Read More</a></div></div></article>");
            return html.ToString();
        }

        private string GetLatestEventsEmptyState()
        {
            return "<div class='latest-events-empty'><i class='bi bi-calendar2-x'></i>" +
                   "<p class='mb-0'>No events available yet.</p></div>";
        }

        private void LoadEventStatistics(DataTable dt)
        {
            int total = dt.Rows.Count, active = 0, upcoming = 0, completed = 0;
            foreach (DataRow row in dt.Rows)
            {
                string effectiveStatus = EventStatusHelper.GetEffectiveStatus(row);
                if (string.Equals(effectiveStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                {
                    completed++;
                }
                else if (string.Equals(effectiveStatus, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    active++;
                    if (EventStatusHelper.IsUpcomingEvent(row))
                    {
                        upcoming++;
                    }
                }
            }
            lblTotalEvents.Text = total.ToString();
            lblActiveEvents.Text = active.ToString();
            lblUpcomingEvents.Text = upcoming.ToString();
            lblCompletedEvents.Text = completed.ToString();
        }

        private void BindEvents(DataTable dt)
        {
            StringBuilder html = new StringBuilder();
            int count = 0;

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["EventID"]);
                string name = Convert.ToString(row["EventName"]);
                string state = Convert.ToString(row["State"]);
                string location = Convert.ToString(row["Location"]);
                DateTime date = Convert.ToDateTime(row["EventDate"]);
                string formattedDate = date.ToString("dd MMM yyyy");
                string formattedTime = FormatTime(row["StartTime"]);
                string poster = GetPosterPath(row);
                string display = EventStatusHelper.GetEffectiveStatus(row);
                string searchText = string.Join(" ", name, state, location, formattedDate, formattedTime, display);

                string statusClass = string.Equals(display, "Active", StringComparison.OrdinalIgnoreCase) ? "active" :
                                     string.Equals(display, "Completed", StringComparison.OrdinalIgnoreCase) ? "completed" : "inactive";
                string page = ResolveUrl("~/Admin/CreateEvent.aspx");

                string rowClass = count >= 5 ? " class='event-extra-row'" : "";
                html.Append("<tr" + rowClass + " data-event-row='true' data-event-status='" +
                    HttpUtility.HtmlAttributeEncode(display) + "' data-event-search='" +
                    HttpUtility.HtmlAttributeEncode(searchText) + "'><td>" + GetPosterHtml(poster) + "</td>");
                html.Append("<td>" + HttpUtility.HtmlEncode(name) + "</td>");
                html.Append("<td>" + HttpUtility.HtmlEncode(state) + "</td>");
                html.Append("<td>" + HttpUtility.HtmlEncode(location) + "</td>");
                html.Append("<td>" + formattedDate + "</td>");
                html.Append("<td>" + formattedTime + "</td>");
                html.Append("<td><span class='event-status " + statusClass + "'>" +
                    HttpUtility.HtmlEncode(display) + "</span></td><td class='event-actions'>");
                html.Append("<a href='" + page + "?mode=view&id=" + id +
                    "' title='View Event'><i class='bi bi-eye'></i></a>");
                html.Append("<a href='" + page + "?mode=edit&id=" + id +
                    "' title='Edit Event'><i class='bi bi-pencil-square'></i></a>");
                if (!string.Equals(display, "Completed", StringComparison.OrdinalIgnoreCase))
                {
                    html.Append("<button type='submit' name='completeEvent' value='" + id +
                        "' class='event-complete-btn' title='Mark as Completed' onclick=\"return confirm('Are you sure you want to mark this event as completed?');\">" +
                        "<i class='bi bi-check2-circle'></i></button>");
                }
                html.Append("<button type='submit' name='deleteEvent' value='" + id +
                    "' title='Delete Event' onclick=\"return confirm('Are you sure you want to delete this event?');\">" +
                    "<i class='bi bi-trash'></i></button></td></tr>");
                count++;
            }
            litEventsRows.Text = count == 0 ? GetEmptyRow() : html.ToString();
        }

        private string GetPosterPath(DataRow row)
        {
            return row == null || !row.Table.Columns.Contains("PosterPath") || row["PosterPath"] == DBNull.Value
                ? "" : Convert.ToString(row["PosterPath"]).Trim();
        }

        private string GetPosterHtml(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return "<span class='event-no-poster'>No Poster</span>";
            try
            {
                if (!File.Exists(Server.MapPath(path)))
                    return "<span class='event-no-poster'>Poster not found</span>";
                return "<img class='event-poster-thumb' src='" +
                    HttpUtility.HtmlAttributeEncode(ResolveUrl(path)) + "' alt='Event media' />";
            }
            catch { return "<span class='event-no-poster'>Poster unavailable</span>"; }
        }

        private string FormatTime(object value)
        {
            if (value == null || value == DBNull.Value) return "-";
            TimeSpan time;
            if (value is TimeSpan) time = (TimeSpan)value;
            else if (!TimeSpan.TryParse(Convert.ToString(value), out time))
            {
                DateTime dt;
                return DateTime.TryParse(Convert.ToString(value), out dt) ? dt.ToString("hh:mm tt") : "-";
            }
            return DateTime.Today.Add(time).ToString("hh:mm tt");
        }

        private string FormatTimeForInput(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            TimeSpan time;
            if (value is TimeSpan) time = (TimeSpan)value;
            else if (!TimeSpan.TryParse(Convert.ToString(value), out time))
            {
                DateTime dt;
                return DateTime.TryParse(Convert.ToString(value), out dt) ? dt.ToString("HH:mm") : "";
            }
            return time.ToString(@"hh\:mm");
        }

        private string GetEmptyRow()
        {
            return "<tr class='events-empty-row'><td colspan='8'><div class='events-empty-state'>" +
                "<i class='bi bi-calendar2-x'></i><h5>No Events Available</h5>" +
                "<p>Your campaign events will appear here.</p></div></td></tr>";
        }

        private void CompleteEvent(int id)
        {
            try
            {
                if (EventStatusHelper.MarkEventCompletedById(id))
                {
                    Response.Redirect(ResolveUrl("~/Admin/Events.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                ShowMessage("Event not found.");
                LoadEvents();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Complete Event Error: " + ex);
                ShowMessage("Unable to mark this event as completed. Please check the database connection.");
                LoadEvents();
            }
        }

        private void DeleteEvent(int id)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["ElectionDB"] != null
                    ? ConfigurationManager.ConnectionStrings["ElectionDB"].ConnectionString
                    : string.Empty;

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("Database connection string is not configured.");
                }

                int deletedRows = 0;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            string eventName = string.Empty;
                            DateTime? eventDate = null;
                            bool eventExists = false;

                            using (SqlCommand lookupCmd = new SqlCommand(
                                "SELECT EventName, EventDate FROM dbo.Events WHERE EventID = @EventID",
                                con, tran))
                            {
                                lookupCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = id;
                                using (SqlDataReader dr = lookupCmd.ExecuteReader())
                                {
                                    if (dr.Read())
                                    {
                                        eventExists = true;
                                        eventName = Convert.ToString(dr["EventName"]).Trim();
                                        if (dr["EventDate"] != DBNull.Value)
                                        {
                                            eventDate = Convert.ToDateTime(dr["EventDate"]).Date;
                                        }
                                    }
                                }
                            }

                            if (!eventExists)
                            {
                                tran.Rollback();
                                ShowMessage("Event not found or it has already been deleted.");
                                LoadEvents();
                                return;
                            }

                            // Collect all QR codes belonging to this event (linked by EventID or legacy EventName+EventDate).
                            List<int> matchingQrIds = new List<int>();
                            using (SqlCommand qrLookupCmd = new SqlCommand(@"
                                SELECT QRCodeID
                                FROM dbo.QRCodeManagment
                                WHERE EventID = @EventID
                                   OR (
                                       EventID IS NULL
                                       AND LOWER(LTRIM(RTRIM(EventName))) = LOWER(LTRIM(RTRIM(@EventName)))
                                       AND (@EventDate IS NULL OR EventDate = @EventDate)
                                   )", con, tran))
                            {
                                qrLookupCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = id;
                                qrLookupCmd.Parameters.Add("@EventName", SqlDbType.NVarChar, 200).Value = eventName;
                                qrLookupCmd.Parameters.Add("@EventDate", SqlDbType.Date).Value =
                                    eventDate.HasValue ? (object)eventDate.Value : DBNull.Value;

                                using (SqlDataReader qrDr = qrLookupCmd.ExecuteReader())
                                {
                                    while (qrDr.Read())
                                    {
                                        if (qrDr["QRCodeID"] != DBNull.Value)
                                        {
                                            matchingQrIds.Add(Convert.ToInt32(qrDr["QRCodeID"]));
                                        }
                                    }
                                }
                            }

                            // 1. Delete registrations belonging to this event (or its QR codes).
                            if (matchingQrIds.Count > 0)
                            {
                                List<string> qrParamNames = new List<string>();
                                using (SqlCommand delMembersByQrCmd = new SqlCommand())
                                {
                                    delMembersByQrCmd.Connection = con;
                                    delMembersByQrCmd.Transaction = tran;

                                    for (int i = 0; i < matchingQrIds.Count; i++)
                                    {
                                        string paramName = "@QR_" + i;
                                        qrParamNames.Add(paramName);
                                        delMembersByQrCmd.Parameters.Add(paramName, SqlDbType.Int).Value = matchingQrIds[i];
                                    }

                                    delMembersByQrCmd.CommandText =
                                        "DELETE FROM dbo.CampaignMembers WHERE QRCodeID IN (" +
                                        string.Join(",", qrParamNames) + ")";
                                    delMembersByQrCmd.ExecuteNonQuery();
                                }
                            }

                            using (SqlCommand delMembersCmd = new SqlCommand(@"
                                DELETE FROM dbo.CampaignMembers
                                WHERE (
                                    EventID = @EventID
                                    AND (
                                        QRCodeID IS NULL
                                        OR QRCodeID <> EventID
                                        OR LOWER(LTRIM(RTRIM(ISNULL(EventName, N'')))) = LOWER(LTRIM(RTRIM(@EventName)))
                                        OR (LEN(LTRIM(RTRIM(ISNULL(EventName, N'')))) >= 40
                                            AND LOWER(LTRIM(RTRIM(@EventName))) LIKE LOWER(LTRIM(RTRIM(EventName))) + N'%')
                                    )
                                )
                                OR (
                                    EventID IS NULL
                                    AND QRCodeID IS NULL
                                    AND LOWER(LTRIM(RTRIM(ISNULL(EventName, N'')))) = LOWER(LTRIM(RTRIM(@EventName)))
                                    AND (@EventDate IS NULL OR EventDate = @EventDate)
                                )", con, tran))
                            {
                                delMembersCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = id;
                                delMembersCmd.Parameters.Add("@EventName", SqlDbType.NVarChar, 200).Value = eventName;
                                delMembersCmd.Parameters.Add("@EventDate", SqlDbType.Date).Value =
                                    eventDate.HasValue ? (object)eventDate.Value : DBNull.Value;
                                delMembersCmd.ExecuteNonQuery();
                            }

                            // 2. Delete QR codes associated with this event.
                            if (matchingQrIds.Count > 0)
                            {
                                List<string> qrParamNames = new List<string>();
                                using (SqlCommand delQrByIdCmd = new SqlCommand())
                                {
                                    delQrByIdCmd.Connection = con;
                                    delQrByIdCmd.Transaction = tran;

                                    for (int i = 0; i < matchingQrIds.Count; i++)
                                    {
                                        string paramName = "@DelQR_" + i;
                                        qrParamNames.Add(paramName);
                                        delQrByIdCmd.Parameters.Add(paramName, SqlDbType.Int).Value = matchingQrIds[i];
                                    }

                                    delQrByIdCmd.CommandText =
                                        "DELETE FROM dbo.QRCodeManagment WHERE EventID = @EventID OR QRCodeID IN (" +
                                        string.Join(",", qrParamNames) + ")";
                                    delQrByIdCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = id;
                                    delQrByIdCmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (SqlCommand delQrCmd = new SqlCommand(
                                    "DELETE FROM dbo.QRCodeManagment WHERE EventID = @EventID", con, tran))
                                {
                                    delQrCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = id;
                                    delQrCmd.ExecuteNonQuery();
                                }
                            }

                            // 3. Delete master event record.
                            using (SqlCommand delEventCmd = new SqlCommand(
                                "DELETE FROM dbo.Events WHERE EventID = @EventID", con, tran))
                            {
                                delEventCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = id;
                                deletedRows = delEventCmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                if (deletedRows > 0)
                {
                    Response.Redirect(ResolveUrl("~/Admin/Events.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                ShowMessage("Event not found or it has already been deleted.");
                LoadEvents();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Delete Event Error: " + ex);

                ShowMessage("Unable to delete this event. Please check the database connection.");
                LoadEvents();
            }
        }

        protected void txtSearchEvent_TextChanged(object sender, EventArgs e) { LoadEvents(); }
        protected void ddlEventStatus_SelectedIndexChanged(object sender, EventArgs e) { LoadEvents(); }

        private void ShowMessage(string message)
        {
            string safe = HttpUtility.JavaScriptStringEncode(message);
            ClientScript.RegisterStartupScript(GetType(), "EventMessage" + Guid.NewGuid().ToString("N"),
                "alert('" + safe + "');", true);
        }
    }
}