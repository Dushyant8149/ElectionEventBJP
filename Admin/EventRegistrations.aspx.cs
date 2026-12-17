using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace ElectionCampaign.Admin
{
    public partial class EventRegistrations : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSelectedEventRegistrations();
            }
        }

        private void LoadSelectedEventRegistrations()
        {
            try
            {
                string cs = RegistrationCatalogHelper.GetConnectionString();
                RegistrationCatalogResult catalog = RegistrationCatalogHelper.LoadCatalog(cs);

                ddlSwitchEvent.Items.Clear();
                foreach (RegistrationEventSummary ev in catalog.Events)
                {
                    ddlSwitchEvent.Items.Add(new ListItem(
                        ev.EventName + " (" + ev.RegistrationCount + ")",
                        ev.EventId));
                }

                if (catalog.Events.Count == 0)
                {
                    pnlEventBanner.Visible = false;
                    ddlSwitchEvent.Items.Add(new ListItem("No Events Found", ""));
                    litEventUserRows.Text = "<tr class='events-empty-row'><td colspan='9'><div class='events-empty-state'>" +
                        "<i class='bi bi-calendar2-x'></i><h5>No Events Found</h5>" +
                        "<p>Events and their registration counts will appear here.</p></div></td></tr>";
                    return;
                }

                string requestedId = (Request.QueryString["eventId"] ?? string.Empty).Trim();
                RegistrationEventSummary selectedEvent = null;

                if (!string.IsNullOrEmpty(requestedId))
                {
                    selectedEvent = catalog.Events.FirstOrDefault(
                        ev => string.Equals(ev.EventId, requestedId, StringComparison.OrdinalIgnoreCase));
                }

                if (selectedEvent == null)
                {
                    selectedEvent = catalog.Events[0];
                }

                if (ddlSwitchEvent.Items.FindByValue(selectedEvent.EventId) != null)
                {
                    ddlSwitchEvent.SelectedValue = selectedEvent.EventId;
                }

                litEventName.Text = HttpUtility.HtmlEncode(selectedEvent.EventName);
                litEventDate.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(selectedEvent.EventDateDisplay) ? "-" : selectedEvent.EventDateDisplay);
                litEventLocation.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(selectedEvent.Location) ? "-" : selectedEvent.Location);
                litEventState.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(selectedEvent.State) ? "-" : selectedEvent.State);
                litEventUserCount.Text = selectedEvent.RegistrationCount.ToString();

                hfEventNameForCsv.Value = selectedEvent.EventName ?? string.Empty;
                hfEventDateForCsv.Value = selectedEvent.EventDateDisplay ?? string.Empty;

                List<RegistrationMemberRecord> eventUsers = catalog.Registrations
                    .Where(r => string.Equals(r.EventId, selectedEvent.EventId, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                DateTime today = DateTime.Today;
                int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
                DateTime weekStart = today.AddDays(-daysSinceMonday);

                int todayCount = 0;
                int weekCount = 0;
                int monthCount = 0;

                foreach (RegistrationMemberRecord user in eventUsers)
                {
                    if (!user.RegisteredAt.HasValue)
                    {
                        continue;
                    }

                    DateTime regDate = user.RegisteredAt.Value.Date;
                    if (regDate == today)
                    {
                        todayCount++;
                    }
                    if (regDate >= weekStart && regDate <= today)
                    {
                        weekCount++;
                    }
                    if (regDate.Year == today.Year && regDate.Month == today.Month)
                    {
                        monthCount++;
                    }
                }

                litEventTodayCount.Text = todayCount.ToString();
                litEventWeekCount.Text = weekCount.ToString();
                litEventMonthCount.Text = monthCount.ToString();

                StringBuilder rowsHtml = new StringBuilder();
                int rowNum = 1;

                foreach (RegistrationMemberRecord user in eventUsers)
                {
                    string searchData = string.Join(" ",
                        user.FullName,
                        user.Post,
                        user.Mobile,
                        user.Email,
                        user.Address,
                        user.District,
                        user.State,
                        user.RegisteredDateDisplay,
                        user.RegisteredTimeDisplay);

                    rowsHtml.Append("<tr data-user-row='true'")
                        .Append(" data-post='").Append(HttpUtility.HtmlAttributeEncode(user.Post)).Append("'")
                        .Append(" data-district='").Append(HttpUtility.HtmlAttributeEncode(user.District)).Append("'")
                        .Append(" data-state='").Append(HttpUtility.HtmlAttributeEncode(user.State)).Append("'")
                        .Append(" data-search='").Append(HttpUtility.HtmlAttributeEncode(searchData)).Append("'>");

                    rowsHtml.Append("<td class='reg-row-index'>").Append(rowNum++).Append("</td>");
                    rowsHtml.Append("<td><div class='reg-user-name'>").Append(HtmlOrDash(user.FullName)).Append("</div></td>");
                    rowsHtml.Append("<td><span class='reg-post-badge'>").Append(HtmlOrDash(user.Post)).Append("</span></td>");
                    rowsHtml.Append("<td class='reg-nowrap'>").Append(HtmlOrDash(user.Mobile)).Append("</td>");
                    rowsHtml.Append("<td>").Append(HtmlOrDash(user.Email)).Append("</td>");
                    rowsHtml.Append("<td class='reg-address-cell'>").Append(HtmlOrDash(user.Address)).Append("</td>");
                    rowsHtml.Append("<td>").Append(HtmlOrDash(user.District)).Append("</td>");
                    rowsHtml.Append("<td>").Append(HtmlOrDash(user.State)).Append("</td>");
                    rowsHtml.Append("<td class='reg-nowrap'><span class='reg-date-badge'><i class='bi bi-calendar3'></i> ")
                        .Append(HttpUtility.HtmlEncode(user.RegisteredDateDisplay))
                        .Append("</span>");
                    if (!string.IsNullOrWhiteSpace(user.RegisteredTimeDisplay))
                    {
                        rowsHtml.Append("<span class='reg-time-sub'>")
                            .Append(HttpUtility.HtmlEncode(user.RegisteredTimeDisplay))
                            .Append("</span>");
                    }
                    rowsHtml.Append("</td>");
                    rowsHtml.Append("</tr>");
                }

                if (eventUsers.Count == 0)
                {
                    rowsHtml.Append("<tr class='events-empty-row'><td colspan='9'><div class='events-empty-state'>" +
                        "<i class='bi bi-people'></i><h5>No Registrations Yet</h5>" +
                        "<p>Registrations for this event will appear here once users register.</p></div></td></tr>");
                }

                litEventUserRows.Text = rowsHtml.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Load EventRegistrations Error: " + ex);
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
