using System;
using System.Data;
using System.Data.SqlClient;

namespace ElectionCampaign.Admin
{
    /// <summary>
    /// Shared helper to evaluate and synchronize event completion status across admin and public pages.
    /// </summary>
    public static class EventStatusHelper
    {
        public static bool IsEventCompleted(DataRow row)
        {
            if (row == null)
            {
                return false;
            }

            string status = row.Table.Columns.Contains("Status") && row["Status"] != DBNull.Value
                ? Convert.ToString(row["Status"]).Trim()
                : string.Empty;

            if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Do not auto-complete explicitly Inactive events.
            if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            DateTime eventDate = GetDateValue(row, "EventDate");
            if (eventDate == DateTime.MinValue)
            {
                return false;
            }

            TimeSpan endTime;
            if (TryGetTimeSpan(row, "EndTime", out endTime))
            {
                return DateTime.Now >= eventDate.Date.Add(endTime);
            }

            return eventDate.Date < DateTime.Today;
        }

        public static string GetEffectiveStatus(DataRow row)
        {
            if (row == null)
            {
                return "Active";
            }

            string status = row.Table.Columns.Contains("Status") && row["Status"] != DBNull.Value
                ? Convert.ToString(row["Status"]).Trim()
                : string.Empty;

            if (IsEventCompleted(row))
            {
                return "Completed";
            }

            return string.IsNullOrWhiteSpace(status) ? "Active" : status;
        }

        public static bool IsUpcomingEvent(DataRow row)
        {
            if (row == null || IsEventCompleted(row))
            {
                return false;
            }

            string status = GetEffectiveStatus(row);
            if (!string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            DateTime eventDate = GetDateValue(row, "EventDate");
            if (eventDate == DateTime.MinValue)
            {
                return false;
            }

            if (eventDate.Date > DateTime.Today)
            {
                return true;
            }

            if (eventDate.Date == DateTime.Today)
            {
                TimeSpan startTime;
                if (TryGetTimeSpan(row, "StartTime", out startTime))
                {
                    return DateTime.Now < eventDate.Date.Add(startTime);
                }
                return true;
            }

            return false;
        }

        public static void SyncExpiredEvents(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0 || !dt.Columns.Contains("EventID"))
            {
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                string currentStatus = dt.Columns.Contains("Status") && row["Status"] != DBNull.Value
                    ? Convert.ToString(row["Status"]).Trim()
                    : string.Empty;

                if (string.Equals(currentStatus, "Completed", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(currentStatus, "Inactive", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!IsEventCompleted(row))
                {
                    continue;
                }

                try
                {
                    if (MarkEventRowCompleted(row))
                    {
                        row["Status"] = "Completed";
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Auto-complete event error: " + ex);
                }
            }
        }

        public static bool MarkEventCompletedById(int eventId)
        {
            if (eventId <= 0)
            {
                return false;
            }

            SqlParameter[] parameters =
            {
                new SqlParameter("@EventID", SqlDbType.Int) { Value = eventId }
            };

            DataSet ds = new Database().getData("sp_GetEventByID", parameters);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return false;
            }

            return MarkEventRowCompleted(ds.Tables[0].Rows[0]);
        }

        private static bool MarkEventRowCompleted(DataRow row)
        {
            if (row == null || !row.Table.Columns.Contains("EventID") || row["EventID"] == DBNull.Value)
            {
                return false;
            }

            int eventId = Convert.ToInt32(row["EventID"]);
            DateTime eventDate = GetDateValue(row, "EventDate");
            if (eventId <= 0 || eventDate == DateTime.MinValue)
            {
                return false;
            }

            TimeSpan startTime;
            if (!TryGetTimeSpan(row, "StartTime", out startTime))
            {
                startTime = TimeSpan.Zero;
            }

            TimeSpan endTime;
            object endTimeValue = TryGetTimeSpan(row, "EndTime", out endTime)
                ? (object)endTime
                : DBNull.Value;

            SqlParameter[] parameters =
            {
                new SqlParameter("@EventID", SqlDbType.Int) { Value = eventId },
                new SqlParameter("@EventName", SqlDbType.NVarChar, 200) { Value = GetDbValue(row, "EventName", string.Empty) },
                new SqlParameter("@State", SqlDbType.NVarChar, 100) { Value = GetDbValue(row, "State", string.Empty) },
                new SqlParameter("@Location", SqlDbType.NVarChar, 150) { Value = GetDbValue(row, "Location", string.Empty) },
                new SqlParameter("@EventDescription", SqlDbType.NVarChar, -1) { Value = GetNullableString(row, "EventDescription") },
                new SqlParameter("@EventDate", SqlDbType.Date) { Value = eventDate.Date },
                new SqlParameter("@StartTime", SqlDbType.Time) { Value = startTime },
                new SqlParameter("@EndTime", SqlDbType.Time) { Value = endTimeValue },
                new SqlParameter("@PosterPath", SqlDbType.NVarChar, 300) { Value = DBNull.Value },
                new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = "Completed" },
                new SqlParameter("@MediaType", SqlDbType.NVarChar, 20) { Value = GetDbValue(row, "MediaType", "Image") },
                new SqlParameter("@Platforms", SqlDbType.NVarChar, 150) { Value = GetNullableString(row, "Platforms") },
                new SqlParameter("@ScheduledDate", SqlDbType.DateTime) { Value = GetNullableDateTime(row, "ScheduledDate") },
                new SqlParameter("@PublishingStatus", SqlDbType.NVarChar, 30) { Value = GetDbValue(row, "PublishingStatus", "Draft") }
            };

            new Database().performOperation("sp_UpdateEvent", parameters);
            return true;
        }

        private static DateTime GetDateValue(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return DateTime.MinValue;
            }

            DateTime parsed;
            return DateTime.TryParse(Convert.ToString(row[columnName]), out parsed) ? parsed : DateTime.MinValue;
        }

        private static bool TryGetTimeSpan(DataRow row, string columnName, out TimeSpan result)
        {
            result = TimeSpan.Zero;
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return false;
            }

            object raw = row[columnName];
            if (raw is TimeSpan)
            {
                result = (TimeSpan)raw;
                return result >= TimeSpan.Zero && result < TimeSpan.FromDays(1);
            }

            string text = Convert.ToString(raw).Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            if (TimeSpan.TryParse(text, out result))
            {
                return result >= TimeSpan.Zero && result < TimeSpan.FromDays(1);
            }

            DateTime dt;
            if (DateTime.TryParse(text, out dt))
            {
                result = dt.TimeOfDay;
                return true;
            }

            return false;
        }

        private static object GetDbValue(DataRow row, string columnName, string fallback)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return fallback;
            }

            string text = Convert.ToString(row[columnName]);
            return string.IsNullOrWhiteSpace(text) ? fallback : text;
        }

        private static object GetNullableString(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return DBNull.Value;
            }

            string text = Convert.ToString(row[columnName]);
            return string.IsNullOrWhiteSpace(text) ? (object)DBNull.Value : text;
        }

        private static object GetNullableDateTime(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return DBNull.Value;
            }

            DateTime parsed;
            return DateTime.TryParse(Convert.ToString(row[columnName]), out parsed)
                ? (object)parsed
                : DBNull.Value;
        }
    }
}
