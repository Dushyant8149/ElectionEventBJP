using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;

namespace ElectionCampaign.Admin
{
    public partial class AllEvents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAllEvents();
            }
        }

        private void BindAllEvents()
        {
            try
            {
                DataSet ds = new Database().getData("sp_GetAllEvents", null);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    litEventCount.Text = "0 events";
                    litAllEvents.Text =
                        "<div class='all-events-empty'>" +
                        "<i class='bi bi-calendar2-x'></i>" +
                        "<h3>No events available</h3>" +
                        "<p>There are no campaign events to display right now.</p>" +
                        "</div>";
                    return;
                }

                DataTable table = ds.Tables[0];
                DataView view = new DataView(table);

                if (table.Columns.Contains("CreatedDate"))
                    view.Sort = "CreatedDate DESC";
                else if (table.Columns.Contains("EventID"))
                    view.Sort = "EventID DESC";

                StringBuilder html = new StringBuilder();

                foreach (DataRowView item in view)
                {
                    DataRow row = item.Row;
                    int eventId = Convert.ToInt32(row["EventID"]);
                    string eventName = GetColumnValue(row, "EventName");
                    string location = GetColumnValue(row, "Location");
                    string state = GetColumnValue(row, "State");
                    string description = GetColumnValue(row, "EventDescription");
                    string status = GetColumnValue(row, "Status");

                    DateTime eventDate = GetDateValue(row, "EventDate");
                    bool hasEventDate = eventDate != DateTime.MinValue;
                    if (string.IsNullOrWhiteSpace(description))
                        description = "Explore this campaign event and stay updated with the latest information.";

                    string displayStatus = (hasEventDate && eventDate.Date < DateTime.Today) ||
                        string.Equals(status, "Complete", StringComparison.OrdinalIgnoreCase)
                        ? "Completed" : status;
                    if (string.IsNullOrWhiteSpace(displayStatus)) displayStatus = "Active";

                    string statusClass = GetStatusClass(displayStatus);
                    string detailUrl = ResolveUrl("~/Admin/EventDetails.aspx?id=" + eventId);
                    string displayLocation = string.IsNullOrWhiteSpace(state)
                        ? location
                        : (string.IsNullOrWhiteSpace(location) ? state : location + ", " + state);
                    string searchText = (eventName + " " + location + " " + state + " " + description).ToLowerInvariant();

                    html.Append("<article class='all-event-card'");
                    html.Append(" data-status='").Append(HttpUtility.HtmlAttributeEncode(statusClass)).Append("'");
                    html.Append(" data-state='").Append(HttpUtility.HtmlAttributeEncode(state)).Append("'");
                    html.Append(" data-name='").Append(HttpUtility.HtmlAttributeEncode(eventName.ToLowerInvariant())).Append("'");
                    html.Append(" data-event-date='").Append(hasEventDate ? eventDate.ToString("yyyy-MM-dd") : string.Empty).Append("'");
                    html.Append(" data-search='").Append(HttpUtility.HtmlAttributeEncode(searchText)).Append("'>");

                    html.Append("<a class='all-event-poster-link' href='")
                        .Append(HttpUtility.HtmlAttributeEncode(detailUrl))
                        .Append("' aria-label='View ")
                        .Append(HttpUtility.HtmlAttributeEncode(eventName)).Append("'>");
                    html.Append(BuildPoster(row));
                    html.Append("</a>");

                    html.Append("<div class='all-event-body'>");
                    html.Append("<div class='all-event-date'><i class='bi bi-calendar-event'></i>")
                        .Append(hasEventDate ? HttpUtility.HtmlEncode(eventDate.ToString("dd MMM yyyy")) : "Date not specified")
                        .Append("</div>");

                    html.Append("<h3 class='all-event-title'><a href='")
                        .Append(HttpUtility.HtmlAttributeEncode(detailUrl)).Append("'>")
                        .Append(HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(eventName) ? "Untitled Event" : eventName))
                        .Append("</a></h3>");

                    html.Append("<p class='all-event-description'>")
                        .Append(HttpUtility.HtmlEncode(description)).Append("</p>");

                    html.Append("<div class='all-event-location'>");
                    if (!string.IsNullOrWhiteSpace(displayLocation))
                        html.Append("<i class='bi bi-geo-alt'></i>").Append(HttpUtility.HtmlEncode(displayLocation));
                    else
                        html.Append("<i class='bi bi-geo-alt'></i><span>Location not specified</span>");
                    html.Append("</div>");

                    html.Append("<div class='all-event-footer'><span class='all-event-status ")
                        .Append(HttpUtility.HtmlAttributeEncode(statusClass)).Append("'>")
                        .Append("<i class='bi bi-circle-fill' style='font-size:6px;'></i>")
                        .Append(HttpUtility.HtmlEncode(displayStatus)).Append("</span>");

                    html.Append("<a class='all-event-read' href='")
                        .Append(HttpUtility.HtmlAttributeEncode(detailUrl))
                        .Append("'>View Details <i class='bi bi-arrow-right'></i></a>");
                    html.Append("</div></div></article>");
                }

                litEventCount.Text = table.Rows.Count + (table.Rows.Count == 1 ? " event" : " events");
                litAllEvents.Text = html.ToString();
            }
            catch (Exception)
            {
                litEventCount.Text = "Events unavailable";
                litAllEvents.Text =
                    "<div class='all-events-empty'>" +
                    "<i class='bi bi-exclamation-circle'></i>" +
                    "<h3>Unable to load events</h3>" +
                    "<p>Please try again later.</p>" +
                    "</div>";
            }
        }

        private string GetColumnValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(row[columnName]).Trim();
        }

        private DateTime GetDateValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return DateTime.MinValue;

            DateTime value;
            return DateTime.TryParse(Convert.ToString(row[columnName]), out value) ? value : DateTime.MinValue;
        }

        private string GetStatusClass(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "active";

            switch (status.Trim().ToLowerInvariant())
            {
                case "complete":
                case "completed": return "completed";
                case "inactive": return "inactive";
                case "cancelled": return "cancelled";
                case "scheduled": return "scheduled";
                case "upcoming": return "upcoming";
                case "draft": return "draft";
                case "published": return "published";
                default: return "active";
            }
        }

        private string BuildPoster(DataRow row)
        {
            string path = GetColumnValue(row, "PosterPath");
            if (string.IsNullOrWhiteSpace(path)) return GetNoPosterHtml("No event poster");

            try
            {
                string physicalPath = Server.MapPath(path);
                if (!File.Exists(physicalPath)) return GetNoPosterHtml("Poster not found");

                return "<img class='all-event-poster' src='" +
                    HttpUtility.HtmlAttributeEncode(ResolveUrl(path)) +
                    "' alt='Event poster' loading='lazy' />";
            }
            catch
            {
                return GetNoPosterHtml("Poster unavailable");
            }
        }

        private string GetNoPosterHtml(string message)
        {
            return "<div class='all-event-no-poster'><i class='bi bi-image'></i><span>" +
                HttpUtility.HtmlEncode(message) + "</span></div>";
        }
    }
}