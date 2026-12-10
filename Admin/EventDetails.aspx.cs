using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;

namespace ElectionCampaign.Admin
{
    public partial class EventDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int eventId;

                if (!int.TryParse(Request.QueryString["id"], out eventId) || eventId <= 0)
                {
                    ShowNotFound();
                    return;
                }

                LoadEventDetails(eventId);
            }
        }

        private void LoadEventDetails(int eventId)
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
                    ShowNotFound();
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];

                string eventName = GetColumnValue(row, "EventName");
                string state = GetColumnValue(row, "State");
                string location = GetColumnValue(row, "Location");
                string description = GetColumnValue(row, "EventDescription");
                string status = GetColumnValue(row, "Status");
                DateTime eventDate = GetDateValue(row, "EventDate");

                if (string.IsNullOrWhiteSpace(description))
                {
                    description = "No event description has been added.";
                }

                if (eventDate.Date < DateTime.Today ||
                    string.Equals(status, "Complete", StringComparison.OrdinalIgnoreCase))
                {
                    status = "Completed";
                }
                else if (string.IsNullOrWhiteSpace(status))
                {
                    status = "Active";
                }

                string statusClass = GetStatusClass(status);
                string startTime = FormatTime(GetColumnObject(row, "StartTime"));
                string endTime = FormatTime(GetColumnObject(row, "EndTime"));
                string posterHtml = BuildPosterHtml(GetColumnValue(row, "PosterPath"));

                string encodedEventName = HttpUtility.HtmlEncode(eventName);
                string encodedDescription = HttpUtility.HtmlEncode(description);
                string encodedDate = HttpUtility.HtmlEncode(eventDate.ToString("dd MMM yyyy"));
                string encodedLocation = HttpUtility.HtmlEncode(location);
                string encodedState = HttpUtility.HtmlEncode(state);
                string encodedStartTime = HttpUtility.HtmlEncode(startTime);
                string encodedEndTime = HttpUtility.HtmlEncode(endTime);
                string encodedStatus = HttpUtility.HtmlEncode(status);

                string eventUrl = Request.Url.GetLeftPart(UriPartial.Authority) +
                    ResolveUrl("~/Admin/EventDetails.aspx?id=" + eventId);

                string shareUrl = HttpUtility.UrlEncode(eventUrl);
                string shareText = HttpUtility.UrlEncode(eventName);

                StringBuilder html = new StringBuilder();

                html.Append("<div class='event-heading'>");
                html.Append("<div>");
                html.Append("<h1>" + encodedEventName + "</h1>");
                html.Append("<p>A campaign event and programme. View event information and details below.</p>");
                html.Append("</div>");
                html.Append("<a class='event-back-button' href='" +
                    HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Admin/Events.aspx")) + "'>");
                html.Append("<i class='bi bi-arrow-left'></i> Back to Events");
                html.Append("</a>");
                html.Append("</div>");

                html.Append("<div class='event-details-layout'>");

                // Main column: event poster and description.
                html.Append("<section class='event-main-column'>");
                html.Append("<article class='event-card event-poster-card'>");
                html.Append("<div class='event-poster-wrap'>");
                html.Append(posterHtml);
                html.Append("</div>");
                html.Append("</article>");

                html.Append("<article class='event-card event-about-card'>");
                html.Append("<h2 class='event-section-heading'>");
                html.Append("<span class='event-section-icon'><i class='bi bi-file-text'></i></span>");
                html.Append("About This Event");
                html.Append("</h2>");
                html.Append("<p class='event-description'>" + encodedDescription + "</p>");
                html.Append("</article>");
                html.Append("</section>");

                // Side column: event information and sharing actions.
                html.Append("<aside class='event-side-column'>");
                html.Append("<section class='event-card event-info-card'>");
                html.Append("<h2 class='event-section-heading'>");
                html.Append("<span class='event-section-icon'><i class='bi bi-info-circle'></i></span>");
                html.Append("Event Information");
                html.Append("</h2>");

                html.Append(BuildInfoRow("bi-calendar-event", "Event Date", encodedDate));

                string timeValue = encodedStartTime;
                if (string.IsNullOrWhiteSpace(endTime) == false && endTime != "-")
                {
                    timeValue += " - " + encodedEndTime;
                }
                html.Append(BuildInfoRow("bi-clock", "Event Time", timeValue));

                string venue = string.IsNullOrWhiteSpace(location) ? "Not specified" : encodedLocation;
                html.Append(BuildInfoRow("bi-geo-alt", "Venue / Location", venue));

                html.Append(BuildInfoRow("bi-map", "State",
                    string.IsNullOrWhiteSpace(state) ? "Not specified" : encodedState));

                html.Append("<div class='event-info-row'>");
                html.Append("<span class='event-info-icon'><i class='bi bi-flag'></i></span>");
                html.Append("<span class='event-info-label'>Status</span>");
                html.Append("<span class='event-status " +
                    HttpUtility.HtmlAttributeEncode(statusClass) + "'>" + encodedStatus + "</span>");
                html.Append("</div>");
                html.Append("</section>");

                html.Append("<section class='event-card event-share-card'>");
                html.Append("<h2 class='event-section-heading'>");
                html.Append("<span class='event-section-icon'><i class='bi bi-share'></i></span>");
                html.Append("Share Event");
                html.Append("</h2>");
                html.Append("<div class='event-share-links'>");

                html.Append("<a class='event-share-link event-share-facebook' target='_blank' rel='noopener noreferrer' ");
                html.Append("href='https://www.facebook.com/sharer/sharer.php?u=" + shareUrl + "' ");
                html.Append("aria-label='Share on Facebook' title='Share on Facebook'><i class='bi bi-facebook'></i></a>");

                html.Append("<a class='event-share-link event-share-twitter' target='_blank' rel='noopener noreferrer' ");
                html.Append("href='https://twitter.com/intent/tweet?url=" + shareUrl + "&amp;text=" + shareText + "' ");
                html.Append("aria-label='Share on X' title='Share on X'><i class='bi bi-twitter'></i></a>");

                html.Append("<a class='event-share-link event-share-whatsapp' target='_blank' rel='noopener noreferrer' ");
                html.Append("href='https://wa.me/?text=" + shareText + "%20" + shareUrl + "' ");
                html.Append("aria-label='Share on WhatsApp' title='Share on WhatsApp'><i class='bi bi-whatsapp'></i></a>");

                html.Append("<a class='event-share-link event-share-copy' href='#' ");
                html.Append("onclick='copyEventLink(\"" + HttpUtility.JavaScriptStringEncode(eventUrl) + "\"); return false;' ");
                html.Append("aria-label='Copy event link' title='Copy event link'><i class='bi bi-link-45deg'></i></a>");

                html.Append("<a class='event-share-link event-share-email' ");
                html.Append("href='mailto:?subject=" + shareText + "&amp;body=" + shareUrl + "' ");
                html.Append("aria-label='Share by email' title='Share by email'><i class='bi bi-envelope'></i></a>");

                html.Append("</div>");
                html.Append("</section>");
                html.Append("</aside>");
                html.Append("</div>");

                litEventDetails.Text = html.ToString();
                Page.Title = eventName + " - Event Details";
            }
            catch (Exception)
            {
                litEventDetails.Text =
                    "<div class='event-details-empty'>" +
                    "<i class='bi bi-exclamation-circle'></i>" +
                    "<h4>Unable to load event</h4>" +
                    "<p>Please try again later.</p>" +
                    "</div>";
            }
        }

        private string BuildInfoRow(string icon, string label, string value)
        {
            return "<div class='event-info-row'>" +
                   "<span class='event-info-icon'><i class='bi " +
                   HttpUtility.HtmlAttributeEncode(icon) + "'></i></span>" +
                   "<span class='event-info-label'>" + HttpUtility.HtmlEncode(label) + "</span>" +
                   "<span class='event-info-value'>" + value + "</span>" +
                   "</div>";
        }

        private string GetColumnValue(DataRow row, string columnName)
        {
            object value = GetColumnObject(row, columnName);
            return value == null || value == DBNull.Value
                ? string.Empty
                : Convert.ToString(value).Trim();
        }

        private object GetColumnObject(DataRow row, string columnName)
        {
            if (row == null || row.Table == null ||
                !row.Table.Columns.Contains(columnName) ||
                row[columnName] == DBNull.Value)
            {
                return null;
            }

            return row[columnName];
        }

        private DateTime GetDateValue(DataRow row, string columnName)
        {
            object value = GetColumnObject(row, columnName);
            DateTime date;

            if (value != null && DateTime.TryParse(Convert.ToString(value), out date))
            {
                return date;
            }

            return DateTime.Today;
        }

        private string GetStatusClass(string status)
        {
            switch ((status ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "complete":
                case "completed": return "completed";
                case "inactive": return "inactive";
                case "cancelled": return "cancelled";
                case "scheduled": return "scheduled";
                case "upcoming": return "upcoming";
                case "draft": return "draft";
                default: return "active";
            }
        }

        private string BuildPosterHtml(string posterPath)
        {
            if (string.IsNullOrWhiteSpace(posterPath))
            {
                return GetNoPosterHtml("No event poster available");
            }

            try
            {
                string physicalPath = Server.MapPath(posterPath);

                if (!File.Exists(physicalPath))
                {
                    return GetNoPosterHtml("Event poster not found");
                }

                string imageUrl = HttpUtility.HtmlAttributeEncode(ResolveUrl(posterPath));

                return "<img class='event-poster' src='" + imageUrl +
                       "' alt='Event poster' loading='lazy' />";
            }
            catch
            {
                return GetNoPosterHtml("Event poster unavailable");
            }
        }

        private string GetNoPosterHtml(string message)
        {
            return "<div class='event-no-poster'>" +
                   "<i class='bi bi-image'></i>" +
                   "<span>" + HttpUtility.HtmlEncode(message) + "</span>" +
                   "</div>";
        }

        private string FormatTime(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return "-";
            }

            TimeSpan time;
            if (value is TimeSpan)
            {
                time = (TimeSpan)value;
            }
            else if (!TimeSpan.TryParse(Convert.ToString(value), out time))
            {
                DateTime dateTime;
                if (DateTime.TryParse(Convert.ToString(value), out dateTime))
                {
                    return dateTime.ToString("hh:mm tt");
                }

                return "-";
            }

            if (time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
            {
                return "-";
            }

            return DateTime.Today.Add(time).ToString("hh:mm tt");
        }

        private void ShowNotFound()
        {
            litEventDetails.Text =
                "<div class='event-details-empty'>" +
                "<i class='bi bi-calendar2-x'></i>" +
                "<h4>Event not found</h4>" +
                "<p>The event may have been removed or the link is invalid.</p>" +
                "<a href='" +
                HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Admin/Events.aspx")) +
                "'><i class='bi bi-arrow-left'></i>&nbsp; Return to Events</a>" +
                "</div>";
        }
    }
}
