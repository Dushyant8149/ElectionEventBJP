using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using ElectionCampaign.Services;

namespace ElectionCampaign.Admin
{
    public partial class HomeMedia : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMedia();
            }
        }

        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            if (IsPostBack && Request.HttpMethod == "POST" && !string.IsNullOrEmpty(Request.Form["deleteBanner"]))
            {
                string path = Request.Form["deleteBanner"];
                if (HomeMediaService.DeleteUploadedBanner(Server, path))
                {
                    ShowFeedback("Banner image deleted successfully.", true);
                }
                else
                {
                    ShowFeedback("Unable to remove the selected banner.", false);
                }

                BindMedia();
            }
        }

        protected void btnUploadBanner_Click(object sender, EventArgs e)
        {
            try
            {
                if (!fuBannerImage.HasFile)
                {
                    ShowFeedback("Please choose an image file to upload.", false);
                    BindMedia();
                    return;
                }

                HomeMediaService.SaveUploadedBanner(
                    Server,
                    fuBannerImage.PostedFile,
                    chkUploadToHero.Checked,
                    chkUploadToSide.Checked);

                ShowFeedback("Image uploaded successfully and added to your Home Page gallery.", true);
            }
            catch (Exception ex)
            {
                ShowFeedback(ex.Message, false);
            }

            BindMedia();
        }

        protected void btnSaveSelection_Click(object sender, EventArgs e)
        {
            try
            {
                string[] heroValues = Request.Form.GetValues("heroSelected") ?? new string[0];
                string[] sideValues = Request.Form.GetValues("sideSelected") ?? new string[0];

                HashSet<string> selectedHero = new HashSet<string>(heroValues, StringComparer.OrdinalIgnoreCase);
                HashSet<string> selectedSide = new HashSet<string>(sideValues, StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> orders = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                foreach (string key in Request.Form.AllKeys)
                {
                    if (key != null && key.StartsWith("order_", StringComparison.Ordinal))
                    {
                        string imagePath = key.Substring("order_".Length);
                        int parsed;
                        if (int.TryParse(Request.Form[key], out parsed) && parsed > 0)
                        {
                            orders[imagePath] = parsed;
                        }
                    }
                }

                HomeMediaService.SaveSelections(Server, selectedHero, selectedSide, orders);
                ShowFeedback("Home Page image selection saved.", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("HomeMedia save error: " + ex);
                ShowFeedback("Unable to save selection. Please try again.", false);
            }

            BindMedia();
        }

        protected void btnRestoreRemoved_Click(object sender, EventArgs e)
        {
            HomeMediaService.RestoreExcludedImages(Server);
            ShowFeedback("Removed images restored to the gallery.", true);
            BindMedia();
        }

        private void BindMedia()
        {
            List<HomeMediaItem> items = HomeMediaService.LoadAllMedia(Server);
            rptMediaItems.DataSource = items;
            rptMediaItems.DataBind();
            btnRestoreRemoved.Visible = HomeMediaService.HasExcludedImages(Server);
        }

        private void ShowFeedback(string message, bool isSuccess)
        {
            pnlFeedback.Visible = true;
            pnlFeedback.CssClass = isSuccess
                ? "media-status-banner media-status-success"
                : "media-status-banner media-status-error";
            lblFeedback.Text = Server.HtmlEncode(message);
        }
    }
}
