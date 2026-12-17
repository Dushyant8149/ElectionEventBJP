using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace ElectionCampaign.Admin
{
    public partial class EventAttendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSelectedEventAttendance();
            }
        }

        private void LoadSelectedEventAttendance()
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

                ddlSwitchEvent.Items.Clear();
                foreach (RegistrationEventSummary ev in orderedEvents)
                {
                    ddlSwitchEvent.Items.Add(new ListItem(
                        ev.EventName + " (" + ev.AttendanceCount + ")",
                        ev.EventId));
                }

                if (orderedEvents.Count == 0)
                {
                    pnlEventBanner.Visible = false;
                    lnkOpenAttendanceQR.NavigateUrl = ResolveUrl("~/Admin/AttendanceQR.aspx");
                    ddlSwitchEvent.Items.Add(new ListItem("No Events Found", ""));
                    litEventAttendedRows.Text = "<tr class='events-empty-row'><td colspan='9'><div class='events-empty-state'>" +
                        "<i class='bi bi-calendar2-x'></i><h5>No Events Found</h5>" +
                        "<p>Events and their attendance counts will appear here.</p></div></td></tr>";
                    return;
                }

                string requestedId = (Request.QueryString["eventId"] ?? string.Empty).Trim();
                RegistrationEventSummary selectedEvent = null;

                if (!string.IsNullOrEmpty(requestedId))
                {
                    selectedEvent = orderedEvents.FirstOrDefault(
                        ev => string.Equals(ev.EventId, requestedId, StringComparison.OrdinalIgnoreCase));
                }

                if (selectedEvent == null)
                {
                    selectedEvent = orderedEvents[0];
                }

                if (ddlSwitchEvent.Items.FindByValue(selectedEvent.EventId) != null)
                {
                    ddlSwitchEvent.SelectedValue = selectedEvent.EventId;
                }

                lnkOpenAttendanceQR.NavigateUrl = ResolveUrl("~/Admin/AttendanceQR.aspx?eventId=" + HttpUtility.UrlEncode(selectedEvent.EventId));

                litEventName.Text = HttpUtility.HtmlEncode(selectedEvent.EventName);
                litEventDate.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(selectedEvent.EventDateDisplay) ? "-" : selectedEvent.EventDateDisplay);
                litEventLocation.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(selectedEvent.Location) ? "-" : selectedEvent.Location);
                litEventState.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(selectedEvent.State) ? "-" : selectedEvent.State);
                litEventAttendedCount.Text = selectedEvent.AttendanceCount.ToString();
                litEventRegisteredCount.Text = selectedEvent.RegistrationCount.ToString();

                hfEventNameForCsv.Value = selectedEvent.EventName ?? string.Empty;
                hfEventDateForCsv.Value = selectedEvent.EventDateDisplay ?? string.Empty;

                List<RegistrationMemberRecord> attendedUsers = catalog.Registrations
                    .Where(r => r.IsAttended && string.Equals(r.EventId, selectedEvent.EventId, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(r => r.AttendedAt ?? r.RegisteredAt ?? DateTime.MinValue)
                    .ToList();

                DateTime today = DateTime.Today;
                int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
                DateTime weekStart = today.AddDays(-daysSinceMonday);

                int todayCount = 0;
                int weekCount = 0;
                int monthCount = 0;

                foreach (RegistrationMemberRecord user in attendedUsers)
                {
                    DateTime? attTime = user.AttendedAt ?? user.RegisteredAt;
                    if (!attTime.HasValue)
                    {
                        continue;
                    }

                    DateTime attDate = attTime.Value.Date;
                    if (attDate == today)
                    {
                        todayCount++;
                    }
                    if (attDate >= weekStart && attDate <= today)
                    {
                        weekCount++;
                    }
                    if (attDate.Year == today.Year && attDate.Month == today.Month)
                    {
                        monthCount++;
                    }
                }

                litAttendedTodayCount.Text = todayCount.ToString();
                litAttendedWeekCount.Text = weekCount.ToString();
                litAttendedMonthCount.Text = monthCount.ToString();

                StringBuilder rowsHtml = new StringBuilder();
                int rowNum = 1;

                foreach (RegistrationMemberRecord user in attendedUsers)
                {
                    string dateDisp = !string.IsNullOrWhiteSpace(user.AttendedDateDisplay) && user.AttendedDateDisplay != "-"
                        ? user.AttendedDateDisplay
                        : user.RegisteredDateDisplay;
                    string timeDisp = !string.IsNullOrWhiteSpace(user.AttendedTimeDisplay)
                        ? user.AttendedTimeDisplay
                        : user.RegisteredTimeDisplay;

                    string searchData = string.Join(" ",
                        user.FullName,
                        user.Post,
                        user.Mobile,
                        user.Email,
                        user.Address,
                        user.District,
                        user.State,
                        dateDisp,
                        timeDisp);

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
                    rowsHtml.Append("<td class='reg-nowrap'><span class='reg-date-badge'><i class='bi bi-check2-circle'></i> ")
                        .Append(HttpUtility.HtmlEncode(dateDisp))
                        .Append("</span>");
                    if (!string.IsNullOrWhiteSpace(timeDisp))
                    {
                        rowsHtml.Append("<span class='reg-time-sub'>")
                            .Append(HttpUtility.HtmlEncode(timeDisp))
                            .Append("</span>");
                    }
                    rowsHtml.Append("</td>");
                    rowsHtml.Append("</tr>");
                }

                if (attendedUsers.Count == 0)
                {
                    rowsHtml.Append("<tr class='events-empty-row'><td colspan='9'><div class='events-empty-state'>" +
                        "<i class='bi bi-person-check'></i><h5>No Attendance Marked Yet</h5>" +
                        "<p>Users who mark attendance via the Attendance QR will appear here.</p></div></td></tr>");
                }

                litEventAttendedRows.Text = rowsHtml.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Load EventAttendance Error: " + ex);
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
