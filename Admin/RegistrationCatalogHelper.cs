using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace ElectionCampaign.Admin
{
    public sealed class RegistrationEventSummary
    {
        public string EventId { get; set; }
        public string EventName { get; set; }
        public string EventDateDisplay { get; set; }
        public string RawDate { get; set; }
        public string Location { get; set; }
        public string State { get; set; }
        public int RegistrationCount { get; set; }
        public int AttendanceCount { get; set; }
    }

    public sealed class RegistrationMemberRecord
    {
        public string EventId { get; set; }
        public string EventName { get; set; }
        public string EventDateDisplay { get; set; }
        public string FullName { get; set; }
        public string Post { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string District { get; set; }
        public string State { get; set; }
        public string RegisteredDateDisplay { get; set; }
        public string RegisteredTimeDisplay { get; set; }
        public DateTime? RegisteredAt { get; set; }
        public bool IsAttended { get; set; }
        public string AttendedDateDisplay { get; set; }
        public string AttendedTimeDisplay { get; set; }
        public DateTime? AttendedAt { get; set; }
    }

    public sealed class RegistrationCatalogResult
    {
        public List<RegistrationEventSummary> Events { get; set; }
        public List<RegistrationMemberRecord> Registrations { get; set; }
        public int DistinctDistrictCount { get; set; }
    }

    public static class RegistrationCatalogHelper
    {
        private static readonly object AttendanceSchemaLock = new object();
        private static bool _attendanceSchemaChecked;

        public static string GetConnectionString()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["ElectionDB"];
            return setting != null ? setting.ConnectionString : string.Empty;
        }

        public static bool EnsureAttendanceColumns(SqlConnection con)
        {
            if (con == null)
            {
                return false;
            }

            if (_attendanceSchemaChecked)
            {
                return true;
            }

            lock (AttendanceSchemaLock)
            {
                if (_attendanceSchemaChecked)
                {
                    return true;
                }

                try
                {
                    if (con.State != ConnectionState.Open)
                    {
                        con.Open();
                    }

                    const string checkSql = @"
                        SELECT
                            CASE WHEN COL_LENGTH('dbo.CampaignMembers', 'IsAttended') IS NOT NULL THEN 1 ELSE 0 END AS HasIsAttended,
                            CASE WHEN COL_LENGTH('dbo.CampaignMembers', 'AttendedOn') IS NOT NULL THEN 1 ELSE 0 END AS HasAttendedOn";

                    bool hasIsAttended = false;
                    bool hasAttendedOn = false;

                    using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                    using (SqlDataReader dr = checkCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hasIsAttended = Convert.ToInt32(dr["HasIsAttended"]) == 1;
                            hasAttendedOn = Convert.ToInt32(dr["HasAttendedOn"]) == 1;
                        }
                    }

                    if (!hasIsAttended)
                    {
                        using (SqlCommand alterCmd = new SqlCommand(@"
                            ALTER TABLE dbo.CampaignMembers
                            ADD IsAttended BIT NOT NULL CONSTRAINT DF_CampaignMembers_IsAttended DEFAULT (0)", con))
                        {
                            alterCmd.ExecuteNonQuery();
                        }
                        hasIsAttended = true;
                    }

                    if (!hasAttendedOn)
                    {
                        using (SqlCommand alterCmd = new SqlCommand(@"
                            ALTER TABLE dbo.CampaignMembers
                            ADD AttendedOn DATETIME NULL", con))
                        {
                            alterCmd.ExecuteNonQuery();
                        }
                        hasAttendedOn = true;
                    }

                    _attendanceSchemaChecked = hasIsAttended && hasAttendedOn;
                    return _attendanceSchemaChecked;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceWarning("EnsureAttendanceColumns warning: " + ex.Message);
                    return false;
                }
            }
        }

        public static RegistrationCatalogResult LoadCatalog(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Database connection string is not configured.");
            }

            Dictionary<string, string> qrToEventId;
            Dictionary<string, RegistrationEventSummary> eventsById = LoadEventCatalog(connectionString, out qrToEventId);
            DataTable membersTable = LoadCampaignMembersTable(connectionString);

            HashSet<string> distinctDistricts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<RegistrationMemberRecord> records = new List<RegistrationMemberRecord>();

            foreach (DataRow row in membersTable.Rows)
            {
                string eventId = GetColumnString(row, "EventID");
                string qrCodeId = GetColumnString(row, "QRCodeID");
                string regEventName = GetColumnString(row, "EventName");
                string regRawDate = FormatRawDate(row, "EventDate");
                string regLocation = GetColumnString(row, "EventLocation", "Location");
                string regState = GetColumnString(row, "EventState", "State");

                RegistrationEventSummary meta = ResolveEventForRegistration(
                    eventsById,
                    qrToEventId,
                    eventId,
                    qrCodeId,
                    regEventName,
                    regRawDate,
                    regLocation,
                    regState);

                // Exclude deleted events or legacy orphaned rows with no active parent event in dbo.Events.
                if (meta == null)
                {
                    continue;
                }

                string district = GetColumnString(row, "District");
                if (!string.IsNullOrWhiteSpace(district))
                {
                    distinctDistricts.Add(district);
                }

                meta.RegistrationCount++;

                DateTime? regAt;
                string regOnDate;
                string regOnTime;
                FormatDateTimeColumns(row, out regAt, out regOnDate, out regOnTime, "CreatedOn", "CreatedDate", "RegisteredOn");

                bool isAttended = row.Table.Columns.Contains("IsAttended") &&
                    row["IsAttended"] != DBNull.Value &&
                    Convert.ToBoolean(row["IsAttended"]);

                DateTime? attendedAt;
                string attendedOnDate;
                string attendedOnTime;
                FormatDateTimeColumns(row, out attendedAt, out attendedOnDate, out attendedOnTime, "AttendedOn");

                if (!isAttended && attendedAt.HasValue)
                {
                    isAttended = true;
                }

                if (isAttended)
                {
                    meta.AttendanceCount++;
                    if (!attendedAt.HasValue)
                    {
                        attendedAt = regAt;
                        attendedOnDate = regOnDate;
                        attendedOnTime = regOnTime;
                    }
                }

                records.Add(new RegistrationMemberRecord
                {
                    EventId = meta.EventId,
                    EventName = meta.EventName,
                    EventDateDisplay = meta.EventDateDisplay,
                    FullName = GetColumnString(row, "FullName", "Name"),
                    Post = GetColumnString(row, "Position", "Post", "Designation"),
                    Mobile = GetColumnString(row, "Mobile", "MobileNumber", "Phone"),
                    Email = GetColumnString(row, "Email", "EmailAddress"),
                    Address = GetColumnString(row, "Address"),
                    District = district,
                    State = GetColumnString(row, "State"),
                    RegisteredDateDisplay = regOnDate,
                    RegisteredTimeDisplay = regOnTime,
                    RegisteredAt = regAt,
                    IsAttended = isAttended,
                    AttendedDateDisplay = attendedOnDate,
                    AttendedTimeDisplay = attendedOnTime,
                    AttendedAt = attendedAt
                });
            }

            List<RegistrationEventSummary> orderedEvents = eventsById.Values
                .OrderByDescending(e => e.RegistrationCount)
                .ThenBy(e => e.EventName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new RegistrationCatalogResult
            {
                Events = orderedEvents,
                Registrations = records,
                DistinctDistrictCount = distinctDistricts.Count
            };
        }

        private static Dictionary<string, RegistrationEventSummary> LoadEventCatalog(
            string connectionString,
            out Dictionary<string, string> qrToEventId)
        {
            var map = new Dictionary<string, RegistrationEventSummary>(StringComparer.OrdinalIgnoreCase);
            qrToEventId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Load existing master events from dbo.Events so deleted events never appear.
                try
                {
                    const string eventsSql = @"
                        SELECT EventID, EventName, EventDate, Location, State
                        FROM dbo.Events
                        ORDER BY EventDate DESC, EventID DESC";

                    using (SqlCommand cmd = new SqlCommand(eventsSql, con))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable eventsTable = new DataTable();
                        da.Fill(eventsTable);

                        foreach (DataRow row in eventsTable.Rows)
                        {
                            string id = GetColumnString(row, "EventID");
                            if (string.IsNullOrWhiteSpace(id) || map.ContainsKey(id))
                            {
                                continue;
                            }

                            map[id] = new RegistrationEventSummary
                            {
                                EventId = id,
                                EventName = GetColumnString(row, "EventName"),
                                EventDateDisplay = FormatDate(row, "EventDate"),
                                RawDate = FormatRawDate(row, "EventDate"),
                                Location = GetColumnString(row, "Location", "EventLocation"),
                                State = GetColumnString(row, "State", "EventState")
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Events catalog load warning: " + ex);
                }

                // Map QRCodeManagment entries strictly to existing dbo.Events rows.
                try
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.QRCodeManagment ORDER BY QRCodeID DESC", con))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable qrTable = new DataTable();
                        da.Fill(qrTable);

                        foreach (DataRow row in qrTable.Rows)
                        {
                            string qrId = GetColumnString(row, "QRCodeID");
                            if (string.IsNullOrWhiteSpace(qrId) || qrToEventId.ContainsKey(qrId))
                            {
                                continue;
                            }

                            string linkedEventId = GetColumnString(row, "EventID");
                            if (!string.IsNullOrWhiteSpace(linkedEventId) && map.ContainsKey(linkedEventId))
                            {
                                qrToEventId[qrId] = linkedEventId;
                                continue;
                            }

                            RegistrationEventSummary matched = MatchExistingEvent(
                                map.Values,
                                GetColumnString(row, "EventName"),
                                FormatRawDate(row, "EventDate"),
                                GetColumnString(row, "EventLocation", "Location"),
                                GetColumnString(row, "EventState", "State"));

                            if (matched != null)
                            {
                                qrToEventId[qrId] = matched.EventId;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("QRCodeManagment load warning: " + ex);
                }
            }

            return map;
        }

        private static DataTable LoadCampaignMembersTable(string connectionString)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string tableName = ResolveCampaignMembersTableName(con);
                if (string.IsNullOrWhiteSpace(tableName))
                {
                    return dt;
                }

                string query = "SELECT * FROM " + tableName;
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            DataView view = new DataView(dt);
            if (dt.Columns.Contains("CreatedOn"))
                view.Sort = "CreatedOn DESC";
            else if (dt.Columns.Contains("CreatedDate"))
                view.Sort = "CreatedDate DESC";
            else if (dt.Columns.Contains("MemberID"))
                view.Sort = "MemberID DESC";
            else if (dt.Columns.Contains("CampaignMemberID"))
                view.Sort = "CampaignMemberID DESC";
            else if (dt.Columns.Contains("ID"))
                view.Sort = "ID DESC";

            return view.ToTable();
        }

        private static string ResolveCampaignMembersTableName(SqlConnection con)
        {
            const string checkDefaultSql = @"
                SELECT TOP 1 QUOTENAME(TABLE_SCHEMA) + '.' + QUOTENAME(TABLE_NAME)
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_NAME IN ('CampaignMembers', 'CampaignMember')
                ORDER BY CASE WHEN TABLE_NAME = 'CampaignMembers' THEN 0 ELSE 1 END";

            using (SqlCommand cmd = new SqlCommand(checkDefaultSql, con))
            {
                object found = cmd.ExecuteScalar();
                if (found != null && found != DBNull.Value)
                {
                    return Convert.ToString(found);
                }
            }

            const string discoverSql = @"
                SELECT TOP 1 QUOTENAME(TABLE_SCHEMA) + '.' + QUOTENAME(TABLE_NAME)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME IN ('FullName', 'Mobile', 'District', 'EventID')
                GROUP BY TABLE_SCHEMA, TABLE_NAME
                HAVING COUNT(DISTINCT COLUMN_NAME) >= 3";

            using (SqlCommand cmd = new SqlCommand(discoverSql, con))
            {
                object discovered = cmd.ExecuteScalar();
                return discovered != null && discovered != DBNull.Value
                    ? Convert.ToString(discovered)
                    : string.Empty;
            }
        }

        private static RegistrationEventSummary ResolveEventForRegistration(
            Dictionary<string, RegistrationEventSummary> eventsById,
            Dictionary<string, string> qrToEventId,
            string eventId,
            string qrCodeId,
            string regEventName,
            string regRawDate,
            string regLocation,
            string regState)
        {
            RegistrationEventSummary meta;
            string mappedEventId;

            // Prefer QRCodeID -> existing dbo.Events mapping when available.
            if (!string.IsNullOrWhiteSpace(qrCodeId) &&
                qrToEventId.TryGetValue(qrCodeId, out mappedEventId) &&
                eventsById.TryGetValue(mappedEventId, out meta))
            {
                return meta;
            }

            // Guard against legacy rows where CampaignMembers.EventID mistakenly stored QRCodeID.
            if (!string.IsNullOrWhiteSpace(eventId) && eventsById.TryGetValue(eventId, out meta))
            {
                bool legacySameAsQr = !string.IsNullOrWhiteSpace(qrCodeId) &&
                    string.Equals(eventId, qrCodeId, StringComparison.OrdinalIgnoreCase);

                if (!legacySameAsQr ||
                    string.IsNullOrWhiteSpace(regEventName) ||
                    string.Equals(meta.EventName, regEventName, StringComparison.OrdinalIgnoreCase))
                {
                    return meta;
                }
            }

            if (string.IsNullOrWhiteSpace(qrCodeId) &&
                !string.IsNullOrWhiteSpace(eventId) &&
                qrToEventId.TryGetValue(eventId, out mappedEventId) &&
                eventsById.TryGetValue(mappedEventId, out meta))
            {
                return meta;
            }

            return MatchExistingEvent(eventsById.Values, regEventName, regRawDate, regLocation, regState);
        }

        private static RegistrationEventSummary MatchExistingEvent(
            IEnumerable<RegistrationEventSummary> candidates,
            string eventName,
            string rawDate,
            string location,
            string state)
        {
            if (candidates == null)
            {
                return null;
            }

            RegistrationEventSummary meta;

            if (!string.IsNullOrWhiteSpace(eventName) && !string.IsNullOrWhiteSpace(rawDate) && !string.IsNullOrWhiteSpace(location))
            {
                meta = candidates.FirstOrDefault(e =>
                    string.Equals(e.EventName, eventName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.RawDate, rawDate, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.Location, location, StringComparison.OrdinalIgnoreCase));
                if (meta != null) return meta;
            }

            if (!string.IsNullOrWhiteSpace(eventName) && !string.IsNullOrWhiteSpace(rawDate))
            {
                meta = candidates.FirstOrDefault(e =>
                    string.Equals(e.EventName, eventName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.RawDate, rawDate, StringComparison.OrdinalIgnoreCase));
                if (meta != null) return meta;
            }

            if (!string.IsNullOrWhiteSpace(rawDate) && !string.IsNullOrWhiteSpace(location) && !string.IsNullOrWhiteSpace(state))
            {
                meta = candidates.FirstOrDefault(e =>
                    string.Equals(e.RawDate, rawDate, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.Location, location, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.State, state, StringComparison.OrdinalIgnoreCase));
                if (meta != null) return meta;
            }

            if (!string.IsNullOrWhiteSpace(rawDate) && !string.IsNullOrWhiteSpace(location))
            {
                meta = candidates.FirstOrDefault(e =>
                    string.Equals(e.RawDate, rawDate, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.Location, location, StringComparison.OrdinalIgnoreCase));
                if (meta != null) return meta;
            }

            if (!string.IsNullOrWhiteSpace(eventName))
            {
                meta = candidates.FirstOrDefault(e =>
                    string.Equals(e.EventName, eventName, StringComparison.OrdinalIgnoreCase));
                if (meta != null) return meta;

                // Handle legacy truncated CampaignMembers.EventName (old proc truncated at 50 chars).
                string trimmedName = eventName.Trim();
                if (trimmedName.Length >= 40)
                {
                    meta = candidates.FirstOrDefault(e =>
                        !string.IsNullOrWhiteSpace(e.EventName) &&
                        e.EventName.StartsWith(trimmedName, StringComparison.OrdinalIgnoreCase) &&
                        (string.IsNullOrWhiteSpace(rawDate) || string.Equals(e.RawDate, rawDate, StringComparison.OrdinalIgnoreCase)));
                    if (meta != null) return meta;
                }
            }

            return null;
        }

        private static string GetColumnString(DataRow row, params string[] candidates)
        {
            if (row == null || row.Table == null || candidates == null)
            {
                return string.Empty;
            }

            foreach (string col in candidates)
            {
                if (row.Table.Columns.Contains(col) && row[col] != DBNull.Value)
                {
                    return Convert.ToString(row[col]).Trim();
                }
            }

            return string.Empty;
        }

        private static string FormatRawDate(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return string.Empty;
            }

            DateTime dt;
            return DateTime.TryParse(Convert.ToString(row[columnName]), out dt)
                ? dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                : string.Empty;
        }

        private static string FormatDate(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return "-";
            }

            DateTime dt;
            return DateTime.TryParse(Convert.ToString(row[columnName]), out dt)
                ? dt.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)
                : "-";
        }

        private static void FormatDateTimeColumns(
            DataRow row,
            out DateTime? parsedAt,
            out string dateDisplay,
            out string timeDisplay,
            params string[] dateColumns)
        {
            parsedAt = null;
            dateDisplay = "-";
            timeDisplay = string.Empty;

            if (row == null || row.Table == null || dateColumns == null)
            {
                return;
            }

            foreach (string col in dateColumns)
            {
                if (row.Table.Columns.Contains(col) && row[col] != DBNull.Value)
                {
                    DateTime dt;
                    if (DateTime.TryParse(Convert.ToString(row[col]), out dt))
                    {
                        parsedAt = dt;
                        dateDisplay = dt.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                        if (dt.TimeOfDay.TotalSeconds > 0)
                        {
                            timeDisplay = dt.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                        }
                        return;
                    }
                }
            }
        }
    }
}
