using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectionCampaign.Admin
{
    public partial class AttendanceQR : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlQR.Visible = false;
                hfQRUrl.Value = string.Empty;
                lblMessage.Text = string.Empty;
                LoadCreatedEventsDropdown();

                int requestedEventId;
                if (int.TryParse(Request.QueryString["eventId"], out requestedEventId) &&
                    requestedEventId > 0 &&
                    ddlEvent.Items.FindByValue(requestedEventId.ToString()) != null)
                {
                    ddlEvent.SelectedValue = requestedEventId.ToString();
                    GenerateQrForSelectedEvent();
                }
            }
        }

        private void LoadCreatedEventsDropdown()
        {
            ddlEvent.Items.Clear();
            ddlEvent.Items.Add(new ListItem("-- Select Event --", ""));

            var eventMap = new Dictionary<string, Dictionary<string, string>>();

            try
            {
                DataSet ds = new Database().getData("sp_GetAllEvents", null);
                DataTable dt = ds != null && ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();

                DataView view = new DataView(dt);
                if (dt.Columns.Contains("CreatedDate"))
                    view.Sort = "CreatedDate DESC";
                else if (dt.Columns.Contains("EventID"))
                    view.Sort = "EventID DESC";

                foreach (DataRowView rowView in view)
                {
                    DataRow row = rowView.Row;
                    string eventId = Convert.ToString(row["EventID"]).Trim();
                    string eventName = Convert.ToString(row["EventName"]).Trim();
                    if (string.IsNullOrEmpty(eventId) || string.IsNullOrEmpty(eventName))
                        continue;

                    string dateValue = string.Empty;
                    string dateLabel = string.Empty;
                    if (row.Table.Columns.Contains("EventDate") && row["EventDate"] != DBNull.Value)
                    {
                        DateTime parsedDate;
                        if (DateTime.TryParse(Convert.ToString(row["EventDate"]), out parsedDate))
                        {
                            dateValue = parsedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                            dateLabel = parsedDate.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                        }
                    }

                    string location = row.Table.Columns.Contains("Location") && row["Location"] != DBNull.Value
                        ? Convert.ToString(row["Location"]).Trim()
                        : string.Empty;

                    string state = row.Table.Columns.Contains("State") && row["State"] != DBNull.Value
                        ? Convert.ToString(row["State"]).Trim()
                        : string.Empty;

                    if (!string.IsNullOrEmpty(state) && ddlEventState.Items.FindByValue(state) == null)
                    {
                        ddlEventState.Items.Add(new ListItem(state, state));
                    }

                    string displayText = string.IsNullOrEmpty(dateLabel)
                        ? eventName
                        : eventName + " (" + dateLabel + ")";

                    ddlEvent.Items.Add(new ListItem(displayText, eventId));

                    eventMap[eventId] = new Dictionary<string, string>
                    {
                        { "name", eventName },
                        { "date", dateValue },
                        { "location", location },
                        { "state", state }
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("AttendanceQR LoadCreatedEventsDropdown error: " + ex);
            }

            hfEventDataJson.Value = new JavaScriptSerializer().Serialize(eventMap);
        }

        protected void btnGenerateAttendanceQR_Click(object sender, EventArgs e)
        {
            Page.Validate("AttendanceQR");
            if (!Page.IsValid)
            {
                pnlQR.Visible = false;
                return;
            }

            GenerateQrForSelectedEvent();
        }

        private void GenerateQrForSelectedEvent()
        {
            try
            {
                int selectedEventId;
                if (!int.TryParse(ddlEvent.SelectedValue, out selectedEventId) || selectedEventId <= 0)
                {
                    lblMessage.Text = "Please select an Event.";
                    pnlQR.Visible = false;
                    return;
                }

                Dictionary<string, string> info = ResolveEventInfo(selectedEventId.ToString());
                string eventName = info != null && info.ContainsKey("name") ? info["name"] : string.Empty;
                string eventDate = info != null && info.ContainsKey("date") ? info["date"] : txtEventDate.Text.Trim();
                string eventLocation = info != null && info.ContainsKey("location") ? info["location"] : txtEventLocation.Text.Trim();
                string eventState = info != null && info.ContainsKey("state") ? info["state"] : ddlEventState.SelectedValue;

                if (!string.IsNullOrEmpty(eventDate))
                    txtEventDate.Text = eventDate;
                if (!string.IsNullOrEmpty(eventLocation))
                    txtEventLocation.Text = eventLocation;
                if (!string.IsNullOrEmpty(eventState) && ddlEventState.Items.FindByValue(eventState) != null)
                    ddlEventState.SelectedValue = eventState;

                string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
                string attendanceUrl = baseUrl + ResolveUrl("~/UserRegistration.aspx?mode=attend&eventId=" + selectedEventId);

                hfEventID.Value = selectedEventId.ToString();
                hfQRUrl.Value = attendanceUrl;

                lnkAttendanceScan.NavigateUrl = attendanceUrl;
                lnkAttendanceScan.Text = attendanceUrl;
                lnkViewAttendance.NavigateUrl = ResolveUrl("~/Admin/EventAttendance.aspx?eventId=" + selectedEventId);

                lblQRDetails.Text =
                    "Event Name: " + Server.HtmlEncode(eventName) +
                    " | Date: " + Server.HtmlEncode(string.IsNullOrWhiteSpace(eventDate) ? "-" : eventDate) +
                    " | State: " + Server.HtmlEncode(string.IsNullOrWhiteSpace(eventState) ? "-" : eventState);

                pnlQR.Visible = true;
                lblMessage.Text = "Attendance QR Code generated successfully!";

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "GenerateAttendanceQR",
                    "generateQR();",
                    true);
            }
            catch (Exception ex)
            {
                pnlQR.Visible = false;
                lblMessage.Text = "Error: " + Server.HtmlEncode(ex.Message);
            }
        }

        private Dictionary<string, string> ResolveEventInfo(string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId) || string.IsNullOrWhiteSpace(hfEventDataJson.Value))
                return null;

            try
            {
                var map = new JavaScriptSerializer()
                    .Deserialize<Dictionary<string, Dictionary<string, string>>>(hfEventDataJson.Value);
                Dictionary<string, string> details;
                if (map != null && map.TryGetValue(eventId, out details))
                    return details;
            }
            catch
            {
            }

            return null;
        }
    }
}
