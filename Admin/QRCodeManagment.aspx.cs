using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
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
            }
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
                        ).Value = txtEventName.Text.Trim();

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
                    Server.HtmlEncode(txtEventName.Text.Trim()) +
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
