using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;

namespace ElectionCampaign
{
    public partial class Events : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPublicEvents();
            }
        }

        private void LoadPublicEvents()
        {
            try
            {
                DataSet ds = new Database().getData("sp_GetAllEvents", null);
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    litPublicEvents.Text = GetEmptyMarkup("No events available", "Upcoming campaign events will appear here.");
                    return;
                }

                DataTable table = ds.Tables[0];
                Admin.EventStatusHelper.SyncExpiredEvents(table);

                DataView view = new DataView(table);
                if (table.Columns.Contains("EventDate"))
                {
                    view.Sort = "EventDate DESC";
                }

                StringBuilder html = new StringBuilder();
                int count = 0;

                foreach (DataRowView item in view)
                {
                    DataRow row = item.Row;
                    string status = Admin.EventStatusHelper.GetEffectiveStatus(row);

                    if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    int eventId = Convert.ToInt32(row["EventID"]);
                    string eventName = GetColumnValue(row, "EventName");
                    string location = GetColumnValue(row, "Location");
                    string state = GetColumnValue(row, "State");
                    string description = GetColumnValue(row, "EventDescription");
                    DateTime eventDate = GetDateValue(row, "EventDate");

                    if (string.IsNullOrWhiteSpace(description))
                    {
                        description = "Explore this campaign event and view full schedule and venue details.";
                    }

                    string statusClass = string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase)
                        ? "completed"
                        : "active";

                    string detailsUrl = ResolveUrl("~/EventDetails.aspx?id=" + eventId);
                    string displayLocation = string.IsNullOrWhiteSpace(state)
                        ? location
                        : (string.IsNullOrWhiteSpace(location) ? state : location + ", " + state);

                    string searchData = string.Join(" ", eventName, location, state, description, status).ToLowerInvariant();

                    html.Append("<article class='public-event-card' data-status='")
                        .Append(HttpUtility.HtmlAttributeEncode(statusClass))
                        .Append("' data-search='")
                        .Append(HttpUtility.HtmlAttributeEncode(searchData))
                        .Append("'>");

                    html.Append("<a class='public-event-poster-link' href='")
                        .Append(HttpUtility.HtmlAttributeEncode(detailsUrl))
                        .Append("' aria-label='View ")
                        .Append(HttpUtility.HtmlAttributeEncode(eventName))
                        .Append("'>");
                    html.Append(BuildPoster(GetColumnValue(row, "PosterPath"), eventName));
                    html.Append("</a>");

                    html.Append("<div class='public-event-body'>");
                    html.Append("<div class='public-event-date'><i class='bi bi-calendar-event'></i>")
                        .Append(eventDate != DateTime.MinValue ? HttpUtility.HtmlEncode(eventDate.ToString("dd MMM yyyy")) : "Date not specified")
                        .Append("</div>");
                    html.Append("<h2 class='public-event-title'>")
                        .Append(HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(eventName) ? "Untitled Event" : eventName))
                        .Append("</h2>");
                    html.Append("<p class='public-event-desc'>").Append(HttpUtility.HtmlEncode(description)).Append("</p>");
                    html.Append("<div class='public-event-location'><i class='bi bi-geo-alt'></i>")
                        .Append(HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(displayLocation) ? "Location not specified" : displayLocation))
                        .Append("</div>");
                    html.Append("<div class='public-event-footer'>");
                    html.Append("<span class='public-event-status ").Append(HttpUtility.HtmlAttributeEncode(statusClass)).Append("'>")
                        .Append(HttpUtility.HtmlEncode(status))
                        .Append("</span>");
                    html.Append("<a class='public-event-details-link' href='")
                        .Append(HttpUtility.HtmlAttributeEncode(detailsUrl))
                        .Append("'>View Event Details <i class='bi bi-arrow-right'></i></a>");
                    html.Append("</div></div></article>");
                    count++;
                }

                litPublicEvents.Text = count > 0
                    ? html.ToString()
                    : GetEmptyMarkup("No events available", "Upcoming campaign events will appear here.");
            }
            catch (Exception)
            {
                litPublicEvents.Text = GetEmptyMarkup("Unable to load events", "Please try again later.");
            }
        }

        private string GetColumnValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return string.Empty;
            }
            return Convert.ToString(row[columnName]).Trim();
        }

        private DateTime GetDateValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return DateTime.MinValue;
            }
            DateTime value;
            return DateTime.TryParse(Convert.ToString(row[columnName]), out value) ? value : DateTime.MinValue;
        }

        private string BuildPoster(string path, string eventName)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return "<div class='public-event-no-poster'><i class='bi bi-calendar-event'></i><span>Event Poster</span></div>";
            }

            try
            {
                if (!File.Exists(Server.MapPath(path)))
                {
                    return "<div class='public-event-no-poster'><i class='bi bi-calendar-event'></i><span>Event Poster</span></div>";
                }

                return "<img class='public-event-poster' src='" +
                    HttpUtility.HtmlAttributeEncode(ResolveUrl(path)) +
                    "' alt='" + HttpUtility.HtmlAttributeEncode(eventName) + "' loading='lazy' />";
            }
            catch
            {
                return "<div class='public-event-no-poster'><i class='bi bi-calendar-event'></i><span>Event Poster</span></div>";
            }
        }

        private string GetEmptyMarkup(string heading, string message)
        {
            return "<div class='public-events-empty' style='grid-column:1/-1;'>" +
                   "<i class='bi bi-calendar2-x'></i>" +
                   "<h3>" + HttpUtility.HtmlEncode(heading) + "</h3>" +
                   "<p>" + HttpUtility.HtmlEncode(message) + "</p>" +
                   "</div>";
        }
    }
}
