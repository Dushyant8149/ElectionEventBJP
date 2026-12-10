using System;
using System.Web;

namespace ElectionCampaign.Admin
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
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
