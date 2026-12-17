using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectionCampaign.Admin
{
    public partial class QRCodeManagment : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["ElectionDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlQR.Visible = false;
                hfQRUrl.Value = "";
                lblMessage.Text = "";
                LoadCreatedEventsDropdown();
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
                System.Diagnostics.Trace.TraceError("LoadCreatedEventsDropdown error: " + ex);
            }

            hfEventDataJson.Value = new JavaScriptSerializer().Serialize(eventMap);
        }

        private string ResolveSelectedEventName()
        {
            string selectedId = (ddlEvent.SelectedValue ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(selectedId) && !string.IsNullOrWhiteSpace(hfEventDataJson.Value))
            {
                try
                {
                    var map = new JavaScriptSerializer()
                        .Deserialize<Dictionary<string, Dictionary<string, string>>>(hfEventDataJson.Value);
                    Dictionary<string, string> details;
                    string name;
                    if (map != null && map.TryGetValue(selectedId, out details) &&
                        details != null && details.TryGetValue("name", out name) &&
                        !string.IsNullOrWhiteSpace(name))
                    {
                        return name.Trim();
                    }
                }
                catch
                {
                }
            }

            return ddlEvent.SelectedItem != null ? ddlEvent.SelectedItem.Text.Trim() : string.Empty;
        }

        // Create QR Code
        protected void btnCreateQR_Click(object sender, EventArgs e)
        {
            Page.Validate("QR");

            if (!Page.IsValid)
            {
                pnlQR.Visible = false;
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(ddlEvent.SelectedValue))
                {
                    lblMessage.Text = "Please select an Event.";
                    pnlQR.Visible = false;
                    return;
                }

                int selectedEventId;
                if (!int.TryParse(ddlEvent.SelectedValue, out selectedEventId) || selectedEventId <= 0)
                {
                    lblMessage.Text = "Please select a valid Event.";
                    pnlQR.Visible = false;
                    return;
                }

                string selectedEventName = ResolveSelectedEventName();
                if (string.IsNullOrWhiteSpace(selectedEventName))
                {
                    lblMessage.Text = "Please select an Event.";
                    pnlQR.Visible = false;
                    return;
                }
                // Validate Event Date
                DateTime eventDate;

                if (!DateTime.TryParseExact(
                    txtEventDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out eventDate))
                {
                    lblMessage.Text = "Please enter a valid Event Date.";
                    pnlQR.Visible = false;
                    return;
                }

                // Validate Event State
                if (string.IsNullOrWhiteSpace(ddlEventState.SelectedValue))
                {
                    lblMessage.Text = "Please select Event State.";
                    pnlQR.Visible = false;
                    return;
                }

                int qrCodeID = 0;

                // Save Event Details in Database
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "dbo.insert_QRCodeManagment", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(
                            "@EventName",
                            SqlDbType.NVarChar,
                            150
                        ).Value = selectedEventName;

                        cmd.Parameters.Add(
                            "@EventDate",
                            SqlDbType.Date
                        ).Value = eventDate.Date;

                        cmd.Parameters.Add(
                            "@EventLocation",
                            SqlDbType.NVarChar,
                            250
                        ).Value = txtEventLocation.Text.Trim();

                        cmd.Parameters.Add(
                            "@EventState",
                            SqlDbType.NVarChar,
                            100
                        ).Value = ddlEventState.SelectedValue;

                        con.Open();

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception(
                                "Event ID was not returned by stored procedure."
                            );
                        }

                        qrCodeID = Convert.ToInt32(result);
                        hfEventID.Value = qrCodeID.ToString();
                    }

                    // Persist canonical dbo.Events.EventID link on QRCodeManagment.
                    using (SqlCommand linkCmd = new SqlCommand(
                        "UPDATE dbo.QRCodeManagment SET EventID = @EventID WHERE QRCodeID = @QRCodeID",
                        con))
                    {
                        linkCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = selectedEventId;
                        linkCmd.Parameters.Add("@QRCodeID", SqlDbType.Int).Value = qrCodeID;
                        linkCmd.ExecuteNonQuery();
                    }
                }

                // Generate Registration URL
                string baseUrl =
                    Request.Url.GetLeftPart(UriPartial.Authority);

                string qrUrl =
                    baseUrl +
                    ResolveUrl("~/UserRegistration.aspx?mode=join") +
                    "&state=" +
                    HttpUtility.UrlEncode(ddlEventState.SelectedValue) +
                    "&eventId=" +
                    qrCodeID;

                // Store QR URL in Hidden Field
                hfQRUrl.Value = qrUrl;

                // Display Event Details
                lblQRDetails.Text =
                    "Event Name: " +
                    Server.HtmlEncode(selectedEventName) +
                    " | Event State: " +
                    Server.HtmlEncode(ddlEventState.SelectedValue) +
                    " | Event ID: " +
                    qrCodeID;

                // Show QR Panel
                pnlQR.Visible = true;

                lblMessage.Text =
                    "QR Code created successfully!";

                // Generate QR after postback
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "GenerateQR",
                    "generateQR();",
                    true
                );
            }
            catch (Exception ex)
            {
                pnlQR.Visible = false;

                lblMessage.Text =
                    "Error: " + Server.HtmlEncode(ex.Message);
            }
        }

        // Share to Home Page
        // Share QR Code to User Registration Page

        protected void btnShareHome_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(hfEventID.Value, out id) || id <= 0)
                {
                    lblMessage.Text = "Please create QR Code first.";
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            // Verify QR Code belongs to an active master event before sharing on Home Page
                            using (SqlCommand verifyCmd = new SqlCommand(@"
                                SELECT COUNT(1)
                                FROM dbo.QRCodeManagment q
                                WHERE q.QRCodeID = @QRCodeID
                                  AND (
                                      EXISTS (SELECT 1 FROM dbo.Events e WHERE e.EventID = q.EventID)
                                      OR (
                                          q.EventID IS NULL
                                          AND EXISTS (
                                              SELECT 1
                                              FROM dbo.Events e
                                              WHERE LOWER(LTRIM(RTRIM(e.EventName))) = LOWER(LTRIM(RTRIM(q.EventName)))
                                                AND e.EventDate = q.EventDate
                                          )
                                      )
                                  )", con, tran))
                            {
                                verifyCmd.Parameters.Add("@QRCodeID", SqlDbType.Int).Value = id;
                                if (Convert.ToInt32(verifyCmd.ExecuteScalar()) == 0)
                                    throw new Exception("Selected event was deleted or not found.");
                            }

                            // Deactivate previous QR Code
                            using (SqlCommand cmd = new SqlCommand(
                                "UPDATE dbo.QRCodeManagment SET IsHomePage = 0",
                                con, tran))
                            {
                                cmd.ExecuteNonQuery();
                            }

                            // Activate newly created QR Code
                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE dbo.QRCodeManagment
                          SET IsHomePage = 1
                          WHERE QRCodeID = @QRCodeID",
                                con, tran))
                            {
                                cmd.Parameters.Add("@QRCodeID", SqlDbType.Int).Value = id;

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new Exception("QR Code not found.");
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

                // Admin returns to Home Page
                Response.Redirect("~/Home.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + Server.HtmlEncode(ex.Message);
            }
        }

    }
}
