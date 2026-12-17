using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ElectionCampaign.Admin
{
    public partial class Attendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAttendanceSummary();
            }
        }

        private void LoadAttendanceSummary()
        {
            try
            {
                string cs = RegistrationCatalogHelper.GetConnectionString();
                RegistrationCatalogResult catalog = RegistrationCatalogHelper.LoadCatalog(cs);

                List<RegistrationEventSummary> orderedEvents = catalog.Events
                    .OrderByDescending(ev => ev.AttendanceCount)
                    .ThenByDescending(ev => ev.RegistrationCount)
                    .ThenBy(ev => ev.EventName, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                StringBuilder summaryHtml = new StringBuilder();
                string detailsBaseUrl = ResolveUrl("~/Admin/EventAttendance.aspx");
                int rowNum = 1;

                foreach (RegistrationEventSummary ev in orderedEvents)
                {
                    string targetUrl = detailsBaseUrl + "?eventId=" + HttpUtility.UrlEncode(ev.EventId);
                    string regPillClass = ev.RegistrationCount == 0 ? "reg-count-pill zero" : "reg-count-pill";
                    string attPillClass = ev.AttendanceCount == 0 ? "att-count-pill zero" : "att-count-pill";
                    string searchData = string.Join(" ",
                        ev.EventName,
                        ev.EventDateDisplay,
                        ev.Location,
                        ev.State);

                    summaryHtml.Append("<tr class='reg-event-row' data-event-row='true'")
                        .Append(" data-target-url='").Append(HttpUtility.HtmlAttributeEncode(targetUrl)).Append("'")
                        .Append(" data-event-name='").Append(HttpUtility.HtmlAttributeEncode(ev.EventName)).Append("'")
                        .Append(" data-event-date='").Append(HttpUtility.HtmlAttributeEncode(ev.EventDateDisplay)).Append("'")
                        .Append(" data-event-location='").Append(HttpUtility.HtmlAttributeEncode(string.IsNullOrWhiteSpace(ev.Location) ? "-" : ev.Location)).Append("'")
                        .Append(" data-event-state='").Append(HttpUtility.HtmlAttributeEncode(string.IsNullOrWhiteSpace(ev.State) ? "-" : ev.State)).Append("'")
                        .Append(" data-reg-count='").Append(ev.RegistrationCount).Append("'")
                        .Append(" data-att-count='").Append(ev.AttendanceCount).Append("'")
                        .Append(" data-search='").Append(HttpUtility.HtmlAttributeEncode(searchData)).Append("'>");

                    summaryHtml.Append("<td class='reg-row-index'>").Append(rowNum++).Append("</td>");
                    summaryHtml.Append("<td><div class='reg-event-title'>").Append(HttpUtility.HtmlEncode(ev.EventName)).Append("</div></td>");
                    summaryHtml.Append("<td class='reg-nowrap'><span class='reg-date-badge'><i class='bi bi-calendar3'></i> ")
                        .Append(HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(ev.EventDateDisplay) ? "-" : ev.EventDateDisplay))
                        .Append("</span></td>");
                    summaryHtml.Append("<td>").Append(HtmlOrDash(ev.Location)).Append("</td>");
                    summaryHtml.Append("<td>").Append(HtmlOrDash(ev.State)).Append("</td>");
                    summaryHtml.Append("<td><span class='").Append(regPillClass).Append("'>")
                        .Append(ev.RegistrationCount)
                        .Append(" <span>Users</span></span></td>");
                    summaryHtml.Append("<td><span class='").Append(attPillClass).Append("'>")
                        .Append(ev.AttendanceCount)
                        .Append(" <span>Attended</span></span></td>");
                    summaryHtml.Append("<td><a class='reg-view-btn' href='").Append(HttpUtility.HtmlAttributeEncode(targetUrl))
                        .Append("'><i class='bi bi-person-check'></i> <span>View Attended</span> <i class='bi bi-arrow-right'></i></a></td>");
                    summaryHtml.Append("</tr>");
                }

                if (orderedEvents.Count == 0)
                {
                    summaryHtml.Append("<tr class='events-empty-row'><td colspan='8'><div class='events-empty-state'>" +
                        "<i class='bi bi-calendar2-x'></i><h5>No Events Found</h5>" +
                        "<p>Events and their attendance counts will appear here.</p></div></td></tr>");
                }

                litAttendanceSummaryRows.Text = summaryHtml.ToString();

                DateTime today = DateTime.Today;
                lblTotalAttended.Text = catalog.Registrations.Count(r => r.IsAttended).ToString();
                lblTotalRegistered.Text = catalog.Registrations.Count.ToString();
                lblActiveAttendedEvents.Text = orderedEvents.Count(ev => ev.AttendanceCount > 0).ToString();
                lblTodayAttended.Text = catalog.Registrations
                    .Count(r => r.IsAttended && r.AttendedAt.HasValue && r.AttendedAt.Value.Date == today)
                    .ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Load Attendance Summary Error: " + ex);
                pnlError.Visible = true;
                lblError.Text = HttpUtility.HtmlEncode("Unable to load attendance right now. Please check the database connection.");
            }
        }

        private static string HtmlOrDash(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : HttpUtility.HtmlEncode(value);
        }
    }
}
