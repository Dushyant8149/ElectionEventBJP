using System;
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
            if (IsPostBack && Request.HttpMethod == "POST" &&
                !string.IsNullOrEmpty(Request.Form["deleteEvent"]))
            {
                int id;
                if (int.TryParse(Request.Form["deleteEvent"], out id) && id > 0)
                    DeleteEvent(id);
            }
        }

        private void LoadEvents()
        {
            try
            {
                DataSet ds = new Database().getData("sp_GetAllEvents", null);
                DataTable dt = ds != null && ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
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
            string status = Convert.ToString(row["Status"]);
            DateTime date = Convert.ToDateTime(row["EventDate"]);
            string displayStatus = IsEventCompleted(date, status) ? "Completed" : status;
            string statusClass = displayStatus == "Active" ? "active" :
                                 displayStatus == "Completed" ? "completed" : "inactive";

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

        private static bool IsEventCompleted(DateTime date, string status)
        {
            return date.Date < DateTime.Today ||
                   string.Equals(status, "Complete", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase);
        }

        private void LoadEventStatistics(DataTable dt)
        {
            int total = dt.Rows.Count, active = 0, upcoming = 0, completed = 0;
            foreach (DataRow row in dt.Rows)
            {
                DateTime date = Convert.ToDateTime(row["EventDate"]);
                string status = Convert.ToString(row["Status"]);
                if (IsEventCompleted(date, status)) completed++;
                else if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    active++;
                    if (date.Date > DateTime.Today) upcoming++;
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
            string search = txtSearchEvent.Text.Trim();
            string filter = ddlEventStatus.SelectedValue;
            int count = 0;

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["EventID"]);
                string name = Convert.ToString(row["EventName"]);
                string state = Convert.ToString(row["State"]);
                string location = Convert.ToString(row["Location"]);
                string status = Convert.ToString(row["Status"]);
                DateTime date = Convert.ToDateTime(row["EventDate"]);
                string poster = GetPosterPath(row);
                string display = IsEventCompleted(date, status) ? "Completed" : status;

                if (!string.IsNullOrEmpty(search) &&
                    name.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0) continue;

                if (string.Equals(filter, "Upcoming", StringComparison.OrdinalIgnoreCase))
                {
                    if (!(date.Date > DateTime.Today &&
                          string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase)))
                        continue;
                }
                else if (!string.IsNullOrEmpty(filter) &&
                         !string.Equals(display, filter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string statusClass = display == "Active" ? "active" :
                                     display == "Completed" ? "completed" : "inactive";
                string page = ResolveUrl("~/Admin/CreateEvent.aspx");
                string detailsPage = ResolveUrl("~/Admin/EventDetails.aspx");

                string rowClass = count >= 5 ? " class='event-extra-row'" : "";
                html.Append("<tr" + rowClass + "><td><a class='event-row-link' href='" + detailsPage + "?id=" + id +
                    "' title='View Event Details'>" + GetPosterHtml(poster) + "</a></td>");
                html.Append("<td><a class='event-row-link event-row-title' href='" + detailsPage + "?id=" + id +
                    "' title='View Event Details'>" + HttpUtility.HtmlEncode(name) + "</a></td>");
                html.Append("<td>" + HttpUtility.HtmlEncode(state) + "</td>");
                html.Append("<td>" + HttpUtility.HtmlEncode(location) + "</td>");
                html.Append("<td>" + date.ToString("dd MMM yyyy") + "</td>");
                html.Append("<td>" + FormatTime(row["StartTime"]) + "</td>");
                html.Append("<td><span class='event-status " + statusClass + "'>" +
                    HttpUtility.HtmlEncode(display) + "</span></td><td class='event-actions'>");
                html.Append("<a href='" + page + "?mode=view&id=" + id +
                    "' title='View Event' aria-label='View Event'><i class='bi bi-eye'></i></a>");
                html.Append("<a href='" + page + "?mode=edit&id=" + id +
                    "' title='Edit Event' aria-label='Edit Event'><i class='bi bi-pencil-square'></i></a>");
                html.Append("<button type='submit' name='deleteEvent' value='" + id +
                    "' title='Delete Event' aria-label='Delete Event' onclick=\"return confirm('Are you sure you want to delete this event?');\">" +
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

        private void DeleteEvent(int id)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@EventID", SqlDbType.Int)
                    {
                        Value = id
                    }
                };

                // sp_DeleteEvent returns DeletedRows, so read it with getData().
                DataSet ds = new Database().getData("sp_DeleteEvent", parameters);

                int deletedRows = 0;

                if (ds != null &&
                    ds.Tables.Count > 0 &&
                    ds.Tables[0].Rows.Count > 0 &&
                    ds.Tables[0].Columns.Contains("DeletedRows"))
                {
                    deletedRows = Convert.ToInt32(ds.Tables[0].Rows[0]["DeletedRows"]);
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

                ShowMessage("Unable to delete this event. Please check the database connection and sp_DeleteEvent procedure.");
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