using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectionCampaign
{
    public partial class Login : System.Web.UI.Page
    {
        private const string RememberCookieName = "ElectionCampaignAdminUser";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HttpCookie remembered = Request.Cookies[RememberCookieName];
                if (remembered != null && !string.IsNullOrWhiteSpace(remembered.Value))
                {
                    txtUsername.Text = remembered.Value;
                    chkRememberMe.Checked = true;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter username and password.";
                return;
            }

            var csSetting = ConfigurationManager.ConnectionStrings["SBJPConnection"]
                ?? ConfigurationManager.ConnectionStrings["ElectionDB"];
            if (csSetting == null || string.IsNullOrWhiteSpace(csSetting.ConnectionString))
            {
                lblMessage.Text = "Database connection string is not configured.";
                return;
            }
            string connectionString = csSetting.ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT TOP 1 loginid, UserName
                                 FROM dbo.login
                                 WHERE UserName = @UserName
                                 AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserName", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    try
                    {
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session["loginid"] = reader["loginid"];
                                Session["UserName"] = reader["UserName"].ToString();

                                if (chkRememberMe.Checked)
                                {
                                    var cookie = new HttpCookie(RememberCookieName, username)
                                    {
                                        Expires = DateTime.Now.AddDays(30),
                                        HttpOnly = true
                                    };
                                    Response.Cookies.Add(cookie);
                                }
                                else if (Request.Cookies[RememberCookieName] != null)
                                {
                                    Response.Cookies.Add(new HttpCookie(RememberCookieName)
                                    {
                                        Expires = DateTime.Now.AddDays(-1)
                                    });
                                }

                                Response.Redirect("~/Admin/Dashboard.aspx");
                            }
                            else
                            {
                                lblMessage.Text = "Invalid Username or Password.";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = "Login error: " + ex.Message;
                    }
                }
            }
        }
    }
}
