using System;
using System.Web;
using System.Web.Security;

namespace ElectionCampaign.Admin
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (litAccountUsername != null)
            {
                string userName = Convert.ToString(Session["UserName"]);
                litAccountUsername.Text = HttpUtility.HtmlEncode(
                    string.IsNullOrWhiteSpace(userName) ? "Admin" : userName.Trim());
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", string.Empty)
                {
                    Expires = DateTime.UtcNow.AddDays(-1)
                });
            }

            try
            {
                FormsAuthentication.SignOut();
            }
            catch
            {
            }

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected string GetNavClass(string targetPath)
        {
            string currentPath = Request.AppRelativeCurrentExecutionFilePath;

            currentPath = NormalizePath(currentPath);
            targetPath = NormalizePath(targetPath);

            if (string.Equals(
                currentPath,
                targetPath,
                StringComparison.OrdinalIgnoreCase))
            {
                return "sidebar-link active";
            }

            // Keep the Events menu active on its related pages as well.
            if (string.Equals(
                targetPath,
                NormalizePath("~/Admin/Events.aspx"),
                StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(
                    currentPath,
                    NormalizePath("~/Admin/AllEvents.aspx"),
                    StringComparison.OrdinalIgnoreCase)
                    ||
                    string.Equals(
                    currentPath,
                    NormalizePath("~/Admin/CreateEvent.aspx"),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return "sidebar-link active";
                }
            }

            // Keep the Registrations menu active on the EventRegistrations detail page.
            if (string.Equals(
                targetPath,
                NormalizePath("~/Admin/Registrations.aspx"),
                StringComparison.OrdinalIgnoreCase)
                && string.Equals(
                    currentPath,
                    NormalizePath("~/Admin/EventRegistrations.aspx"),
                    StringComparison.OrdinalIgnoreCase))
            {
                return "sidebar-link active";
            }

            // Keep the Attendance menu active on the EventAttendance detail page.
            if (string.Equals(
                targetPath,
                NormalizePath("~/Admin/Attendance.aspx"),
                StringComparison.OrdinalIgnoreCase)
                && string.Equals(
                    currentPath,
                    NormalizePath("~/Admin/EventAttendance.aspx"),
                    StringComparison.OrdinalIgnoreCase))
            {
                return "sidebar-link active";
            }

            return "sidebar-link";
        }

        private string NormalizePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }

            return path.Trim().Replace('\\', '/').TrimEnd('/');
        }
    }
}
