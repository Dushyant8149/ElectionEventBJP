using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectionCampaign
{
  

    public partial class UserRegistration : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ElectionDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string mode = (Request.QueryString["mode"] ?? "").ToLower();

                if (mode == "qr")
                {
                    // Load the latest QR Code shared by Admin
                    LoadActiveQRCode();
                }
                else if (mode == "join")
                {
                    int eventId;

                    if (int.TryParse(Request.QueryString["eventId"], out eventId)
                        && eventId > 0)
                    {
                        // Load event details into registration form
                        LoadEventDetails(eventId, true);
                    }
                    else
                    {
                        Response.Redirect("~/Home.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                }
                else
                {
                    Response.Redirect("~/Home.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
        }

        // ==========================================
        // LOAD LATEST QR CODE SHARED BY ADMIN
        // ==========================================
        private void LoadActiveQRCode()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT TOP 1 QRCodeID
                        FROM dbo.QRCodeManagment
                        WHERE IsHomePage = 1
                        ORDER BY QRCodeID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            phQR.Visible = false;
                            phJoin.Visible = false;

                            lblQRMessage.Text =
                                "No QR Code has been shared by Admin yet.";

                            return;
                        }

                        int eventId = Convert.ToInt32(result);

                        // Load selected event and generate its QR Code
                        LoadEventDetails(eventId, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Unable to load QR Code: " +
                    Server.HtmlEncode(ex.Message));
            }
        }

        // ==========================================
        // LOAD EVENT DETAILS
        // isJoin = true  : Show registration form
        // isJoin = false : Show QR Code
        // ==========================================
        private void LoadEventDetails(int eventId, bool isJoin)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT QRCodeID, EventName, EventDate,
                             EventLocation, EventState
                      FROM dbo.QRCodeManagment
                      WHERE QRCodeID = @QRCodeID", con))
                {
                    cmd.Parameters.Add("@QRCodeID", SqlDbType.Int).Value = eventId;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            ShowError(
                                "Event not found. Please contact the administrator.");

                            return;
                        }

                        string eventName =
                            Convert.ToString(dr["EventName"]);

                        DateTime eventDate =
                            Convert.ToDateTime(dr["EventDate"]);

                        string eventLocation =
                            Convert.ToString(dr["EventLocation"]);

                        string eventState =
                            Convert.ToString(dr["EventState"]);

                        hfEventID.Value = eventId.ToString();

                        if (isJoin)
                        {
                            // Show registration form
                            phQR.Visible = false;
                            phJoin.Visible = true;

                            TxtEventName.Text = eventName;

                            // For HTML input type=date use yyyy-MM-dd
                            TxtEventDate.Text =
                                eventDate.ToString("yyyy-MM-dd");

                            TxtEventLocation.Text = eventLocation;
                            TxtEventState.Text = eventState;
                        }
                        else
                        {
                            // Show QR Code page
                            phQR.Visible = true;
                            phJoin.Visible = false;

                            string registrationUrl =
                                Request.Url.GetLeftPart(UriPartial.Authority) +
                                ResolveUrl(
                                    "~/UserRegistration.aspx?mode=join&eventId=" +
                                    eventId);

                            hfJoinUrl.Value = registrationUrl;

                            lnkJoin.NavigateUrl = registrationUrl;
                            lnkJoin.Text = registrationUrl;

                            // Do not display Event Name, Date or State
                            lblQRMessage.Text = "";

                            // Generate QR Code after page loads
                            ClientScript.RegisterStartupScript(
                                GetType(),
                                "GenerateEventQR",
                                "window.addEventListener('load', function () {" +
                                "if (typeof generateQR === 'function') {" +
                                "generateQR();" +
                                "}" +
                                "});",
                                true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(
                    "Unable to load event details: " +
                    Server.HtmlEncode(ex.Message));
            }
        }

        // ==========================================
        // SHOW ERROR
        // ==========================================
        private void ShowError(string message)
        {
            phQR.Visible = true;
            phJoin.Visible = false;

            lblQRMessage.Text = message;
        }

        // ==========================================
        // REGISTRATION SUBMIT
        // ==========================================
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            int eventId;

            if (!int.TryParse(hfEventID.Value, out eventId) || eventId <= 0)
            {
                lblMessage.Text =
                    "Invalid Event ID. Please scan the event QR Code again.";

                return;
            }

            if (!chkConsent.Checked)
            {
                lblMessage.Text = hfLanguage.Value == "hi"
                    ? "कृपया पंजीकरण के लिए सहमति दें।"
                    : "Please accept registration consent.";

                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "dbo.insert_CampaignMembers", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100)
                        .Value = TxtFullName.Text.Trim();

                    cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 15)
                        .Value = TxtMobile.Text.Trim();

                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 254)
                        .Value = string.IsNullOrWhiteSpace(TxtEmail.Text)
                            ? (object)DBNull.Value
                            : TxtEmail.Text.Trim();

                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 300)
                        .Value = string.IsNullOrWhiteSpace(TxtAddress.Text)
                            ? (object)DBNull.Value
                            : TxtAddress.Text.Trim();

                    cmd.Parameters.Add("@District", SqlDbType.NVarChar, 100)
                        .Value = string.IsNullOrWhiteSpace(TxtDistrict.Text)
                            ? (object)DBNull.Value
                            : TxtDistrict.Text.Trim();

                    cmd.Parameters.Add("@State", SqlDbType.NVarChar, 100)
                        .Value = string.IsNullOrWhiteSpace(TxtState.Text)
                            ? (object)DBNull.Value
                            : TxtState.Text.Trim();

                    // Save registration against selected Event ID
                    cmd.Parameters.Add("@EventID", SqlDbType.Int)
                        .Value = eventId;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = hfLanguage.Value == "hi"
                    ? "आपका पंजीकरण सफलतापूर्वक हो गया है!"
                    : "Registration Submitted Successfully!";

                ClearForm();
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "Registration Error: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        // ==========================================
        // CLEAR FORM
        // ==========================================
        private void ClearForm()
        {
            TxtFullName.Text = "";

            ddlPost.SelectedIndex = 0;

            TxtMobile.Text = "";
            TxtEmail.Text = "";
            TxtAddress.Text = "";

            TxtPoliticalParty.Text = "";
            TxtMunicipalityName.Text = "";

            TxtDistrict.Text = "";
            TxtState.Text = "";

            chkConsent.Checked = false;

            // Keep Event Name, Date, Location,
            // State and Event ID unchanged.
        }
    }
}
