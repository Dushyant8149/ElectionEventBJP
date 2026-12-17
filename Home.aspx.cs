using System;
using System.Data;
using System.Linq;

namespace ElectionCampaign
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHomeMedia();
                LoadLatestEvents();
            }
        }

        private void LoadHomeMedia()
        {
            try
            {
                rptHeroBanners.DataSource = Services.HomeMediaService.GetHeroSlides(Server);
                rptHeroBanners.DataBind();

                rptSidePosters.DataSource = Services.HomeMediaService.GetSidePosters(Server);
                rptSidePosters.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Home Page Media Error: " + ex);
            }
        }

        private void LoadLatestEvents()
        {
            try
            {
                Database db = new Database();
                DataSet ds = db.getData("sp_GetAllEvents", null);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    ShowNoEvents();
                    return;
                }

                DataTable source = ds.Tables[0];
                Admin.EventStatusHelper.SyncExpiredEvents(source);

                if (!source.Columns.Contains("EventID") ||
                    !source.Columns.Contains("EventName") ||
                    !source.Columns.Contains("EventDate") ||
                    !source.Columns.Contains("Status"))
                {
                    System.Diagnostics.Trace.TraceError(
                        "Home Page: sp_GetAllEvents returned an unexpected column structure.");
                    ShowNoEvents();
                    return;
                }

                DataTable upcoming = source.Clone();

                var rows = source.AsEnumerable()
                    .Where(row =>
                        row["EventDate"] != DBNull.Value &&
                        !Admin.EventStatusHelper.IsEventCompleted(row) &&
                        Convert.ToDateTime(row["EventDate"]).Date >= DateTime.Today &&
                        string.Equals(Admin.EventStatusHelper.GetEffectiveStatus(row), "Active",
                            StringComparison.OrdinalIgnoreCase))
                    .OrderBy(row => Convert.ToDateTime(row["EventDate"]));

                foreach (DataRow row in rows)
                {
                    upcoming.ImportRow(row);
                }

                if (upcoming.Rows.Count > 0)
                {
                    rptLatestEvents.DataSource = upcoming;
                    rptLatestEvents.DataBind();
                    pnlNoEvents.Visible = false;
                }
                else
                {
                    ShowNoEvents();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Home Page Events Error: " + ex);
                ShowNoEvents();
            }
        }

        private void ShowNoEvents()
        {
            rptLatestEvents.DataSource = null;
            rptLatestEvents.DataBind();
            pnlNoEvents.Visible = true;
        }

        protected string GetEventImageUrl(object imagePath)
        {
            string path = Convert.ToString(imagePath);

            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }

            path = path.Trim();

            if (path.StartsWith("~/", StringComparison.Ordinal))
            {
                return ResolveUrl(path);
            }

            if (path.StartsWith("/", StringComparison.Ordinal))
            {
                return ResolveUrl("~" + path);
            }

            return ResolveUrl("~/" + path.TrimStart('/'));
        }

        protected bool HasEventImage(object imagePath)
        {
            return !string.IsNullOrWhiteSpace(Convert.ToString(imagePath));
        }
    }
}
