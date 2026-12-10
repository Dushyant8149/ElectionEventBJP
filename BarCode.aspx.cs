using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace ElectionCampaign
{
    public partial class BarCode : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isJoin = Request.QueryString["mode"] == "join";

            phQR.Visible = !isJoin;
            phJoin.Visible = isJoin;

            if (!IsPostBack && !isJoin)
            {
                string url = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/BarCode.aspx?mode=join");

                hfJoinUrl.Value = url;
                lnkJoin.NavigateUrl = url;
                lnkJoin.Text = url;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool isHindi = hfLanguage.Value == "hi";
            string name = TxtFullName.Text.Trim();
            string mobile = TxtMobile.Text.Trim();
            string email = TxtEmail.Text.Trim();
            string address = TxtAddress.Text.Trim();
            string district = TxtDistrict.Text.Trim();
            string state = TxtState.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(mobile) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(district) ||
                string.IsNullOrWhiteSpace(state))
            {
                ShowAlert(isHindi ? "कृपया सभी जानकारी भरें।" : "Please fill all details.");
                return;
            }

            string textPattern = isHindi ? @"^[\u0900-\u097F\uA8E0-\uA8FF ]+$" : @"^[A-Za-z ]+$";

            if (!Regex.IsMatch(name, textPattern))
            {
                ShowAlert(isHindi ? "कृपया नाम हिंदी अक्षरों में दर्ज करें।" : "Please enter name in English letters only.");
                return;
            }

            if (!Regex.IsMatch(mobile, @"^[0-9]{10,11}$"))
            {
                ShowAlert(isHindi ? "कृपया सही 10 या 11 अंकों का मोबाइल नंबर दर्ज करें।" : "Please enter a valid 10 or 11 digit mobile number.");
                return;
            }

            if (!Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            {
                ShowAlert(isHindi
                    ? "कृपया सही ईमेल दर्ज करें।"
                    : "Please enter a valid email address.");

                return;
            }

            if (!Regex.IsMatch(district, textPattern))
            {
                ShowAlert(isHindi ? "कृपया जिला का नाम हिंदी अक्षरों में दर्ज करें।" : "Please enter district in English letters only.");
                return;
            }

            if (!Regex.IsMatch(state, textPattern))
            {
                ShowAlert(isHindi ? "कृपया राज्य का नाम हिंदी अक्षरों में दर्ज करें।" : "Please enter state in English letters only.");
                return;
            }

            if (!chkConsent.Checked)
            {
                lblMessage.Text = isHindi ? "कृपया पंजीकरण के लिए सहमति दें।" : "Please accept registration consent.";
                lblMessage.ForeColor = System.Drawing.Color.Red;

                return;
            }

            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 100)
                    {
                        Value = name
                    },

                    new SqlParameter("@Mobile", SqlDbType.NVarChar, 15)
                    {
                        Value = mobile
                    },

                    new SqlParameter("@Email", SqlDbType.NVarChar, 50)
                    {
                        Value = email
                    },

                    new SqlParameter("@Address", SqlDbType.NVarChar, 300)
                    {
                        Value = address
                    },

                    new SqlParameter("@District", SqlDbType.NVarChar, 100)
                    {
                        Value = district
                    },

                    new SqlParameter("@State", SqlDbType.NVarChar, 100)
                    {
                        Value = state
                    }
                };

                Database db = new Database();

                db.performOperation("insert_CampaignMembers", param);

                lblMessage.Text = isHindi ? "आपका पंजीकरण सफलतापूर्वक हो गया है!" : "Registration Submitted Successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                TxtFullName.Text = "";
                TxtMobile.Text = "";
                TxtEmail.Text = "";
                TxtAddress.Text = "";
                TxtDistrict.Text = "";
                TxtState.Text = "";

                chkConsent.Checked = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                lblMessage.Text = isHindi ? "पंजीकरण असफल रहा। कृपया दोबारा प्रयास करें।" : "Registration Failed. Please Try Again.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void ShowAlert(string message)
        {
            string safeMessage = HttpUtility.JavaScriptStringEncode(message);
            string script = "alert('" + safeMessage + "');";

            ClientScript.RegisterStartupScript(this.GetType(),"ValidationAlert",script,true);
        }
    }
}
