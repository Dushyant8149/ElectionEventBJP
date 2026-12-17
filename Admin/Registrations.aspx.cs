using System;
using System.Linq;
using System.Text;
using System.Web;

namespace ElectionCampaign.Admin
{
    public partial class Registrations : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadRegistrations();
            }
        }

        private void LoadRegistrations()
        {
            try
            {
                string cs = RegistrationCatalogHelper.GetConnectionString();
                RegistrationCatalogResult catalog = RegistrationCatalogHelper.LoadCatalog(cs);

                StringBuilder summaryHtml = new StringBuilder();
                string detailsBaseUrl = ResolveUrl("~/Admin/EventRegistrations.aspx");
                int rowNum = 1;

                foreach (RegistrationEventSummary ev in catalog.Events)
                {
                    string targetUrl = detailsBaseUrl + "?eventId=" + HttpUtility.UrlEncode(ev.EventId);
                    string pillClass = ev.RegistrationCount == 0 ? "reg-count-pill zero" : "reg-count-pill";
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
                        .Append(" data-event-count='").Append(ev.RegistrationCount).Append("'")
                        .Append(" data-search='").Append(HttpUtility.HtmlAttributeEncode(searchData)).Append("'>");

                    summaryHtml.Append("<td class='reg-row-index'>").Append(rowNum++).Append("</td>");
                    summaryHtml.Append("<td><div class='reg-event-title'>").Append(HttpUtility.HtmlEncode(ev.EventName)).Append("</div></td>");
                    summaryHtml.Append("<td class='reg-nowrap'><span class='reg-date-badge'><i class='bi bi-calendar3'></i> ")
                        .Append(HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(ev.EventDateDisplay) ? "-" : ev.EventDateDisplay))
                        .Append("</span></td>");
                    summaryHtml.Append("<td>").Append(HtmlOrDash(ev.Location)).Append("</td>");
                    summaryHtml.Append("<td>").Append(HtmlOrDash(ev.State)).Append("</td>");
                    summaryHtml.Append("<td><span class='").Append(pillClass).Append("'>")
                        .Append(ev.RegistrationCount)
                        .Append(" <span>Users</span></span></td>");
                    summaryHtml.Append("<td><a class='reg-view-btn' href='").Append(HttpUtility.HtmlAttributeEncode(targetUrl))
                        .Append("'><i class='bi bi-people'></i> <span>View Users</span> <i class='bi bi-arrow-right'></i></a></td>");
                    summaryHtml.Append("</tr>");
                }

                if (catalog.Events.Count == 0)
                {
                    summaryHtml.Append("<tr class='events-empty-row'><td colspan='7'><div class='events-empty-state'>" +
                        "<i class='bi bi-calendar2-x'></i><h5>No Events Found</h5>" +
                        "<p>Events and their registration counts will appear here.</p></div></td></tr>");
                }

                litEventSummaryRows.Text = summaryHtml.ToString();

                lblTotalRegistrations.Text = catalog.Registrations.Count.ToString();
                lblTotalEvents.Text = catalog.Events.Count.ToString();
                lblActiveEventsCount.Text = catalog.Events.Count(ev => ev.RegistrationCount > 0).ToString();
                lblDistrictsCount.Text = catalog.DistinctDistrictCount.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Load Registrations Error: " + ex);
                pnlError.Visible = true;
                lblError.Text = HttpUtility.HtmlEncode("Unable to load registrations right now. Please check the database connection.");
            }
        }

        private static string HtmlOrDash(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : HttpUtility.HtmlEncode(value);
        }
    }
}
