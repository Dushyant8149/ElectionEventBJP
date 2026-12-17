using System;
using System.Data;

namespace ElectionCampaign.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            SetDashboardDate();
            SetDefaultValues();
            LoadDashboardCounts();
            LoadRecentEvents();
        }

        private void SetDashboardDate()
        {
            lblDashboardDate.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        private void SetDefaultValues()
        {
            lblTotalEvents.Text = "0";
            lblActiveEvents.Text = "0";
            lblUpcomingEvents.Text = "0";
            lblCompletedEvents.Text = "0";

            pnlNoRecentEvents.Visible = false;
            lblRecentEventsError.Text = string.Empty;
            lblRecentEventsError.Visible = false;
        }

        private void LoadDashboardCounts()
        {
            try
            {
                Database db = new Database();
                DataSet allEventsDs = db.getData("sp_GetAllEvents", null);

                if (allEventsDs != null && allEventsDs.Tables.Count > 0)
                {
                    DataTable dt = allEventsDs.Tables[0];
                    EventStatusHelper.SyncExpiredEvents(dt);

                    int total = dt.Rows.Count;
                    int active = 0;
                    int upcoming = 0;
                    int completed = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        string effectiveStatus = EventStatusHelper.GetEffectiveStatus(row);
                        if (string.Equals(effectiveStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                        {
                            completed++;
                        }
                        else if (string.Equals(effectiveStatus, "Active", StringComparison.OrdinalIgnoreCase))
                        {
                            active++;
                            if (EventStatusHelper.IsUpcomingEvent(row))
                            {
                                upcoming++;
                            }
                        }
                    }

                    lblTotalEvents.Text = total.ToString();
                    lblActiveEvents.Text = active.ToString();
                    lblUpcomingEvents.Text = upcoming.ToString();
                    lblCompletedEvents.Text = completed.ToString();
                    return;
                }

                DataSet ds = db.getData("sp_GetDashboardCounts", null);

                if (ds == null || ds.Tables.Count == 0 ||
                    ds.Tables[0].Rows.Count == 0)
                {
                    return;
                }

                DataTable table = ds.Tables[0];
                DataRow countRow = table.Rows[0];

                SetCountLabel(table, countRow, "TotalEvents", lblTotalEvents);
                SetCountLabel(table, countRow, "ActiveEvents", lblActiveEvents);
                SetCountLabel(table, countRow, "UpcomingEvents", lblUpcomingEvents);
                SetCountLabel(table, countRow, "CompletedEvents", lblCompletedEvents);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Dashboard counts error: " + ex);
            }
        }

        private void SetCountLabel(
            DataTable table,
            DataRow row,
            string columnName,
            System.Web.UI.WebControls.Label label)
        {
            if (table.Columns.Contains(columnName) &&
                row[columnName] != DBNull.Value)
            {
                label.Text = Convert.ToString(row[columnName]);
            }
        }

        private void LoadRecentEvents()
        {
            try
            {
                Database db = new Database();
                DataSet ds = db.getData("sp_GetDashboardRecentEvents", null);

                if (ds != null &&
                    ds.Tables.Count > 0 &&
                    ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    ApplyEventDisplayStatus(dt);

                    rptRecentEvents.DataSource = dt;
                    rptRecentEvents.DataBind();

                    pnlNoRecentEvents.Visible = false;
                    lblRecentEventsError.Visible = false;
                }
                else
                {
                    rptRecentEvents.DataSource = null;
                    rptRecentEvents.DataBind();

                    pnlNoRecentEvents.Visible = true;
                    lblRecentEventsError.Visible = false;
                }
            }
            catch (Exception ex)
            {
                rptRecentEvents.DataSource = null;
                rptRecentEvents.DataBind();

                pnlNoRecentEvents.Visible = false;
                lblRecentEventsError.Text = "Unable to load recent events. Please try again.";
                lblRecentEventsError.Visible = true;

                System.Diagnostics.Trace.TraceError("Dashboard recent events error: " + ex);
            }
        }

        private void ApplyEventDisplayStatus(DataTable dt)
        {
            if (dt == null || !dt.Columns.Contains("Status"))
            {
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                row["Status"] = EventStatusHelper.GetEffectiveStatus(row);
            }
        }

        protected string GetEventStatusClass(object statusValue)
        {
            string status = Convert.ToString(statusValue).Trim();

            if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                return "published";
            }

            if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                return "completed";
            }

            return "draft";
        }
    }
}
