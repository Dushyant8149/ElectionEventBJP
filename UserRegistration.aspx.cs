using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectionCampaign
{
  

    public partial class UserRegistration : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ElectionDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string mode = (Request.QueryString["mode"] ?? "").ToLower();

                if (mode == "qr")
                {
                    // Load the latest QR Code shared by Admin
                    LoadActiveQRCode();
                }
                else if (mode == "join" || mode == "attend")
                {
                    int eventId;

                    if (int.TryParse(Request.QueryString["eventId"], out eventId)
                        && eventId > 0)
                    {
                        if (mode == "attend")
                        {
                            LoadAttendanceEventDetails(eventId);
                        }
                        else
                        {
                            hfFormMode.Value = "join";
                            // Load event details into registration form
                            LoadEventDetails(eventId, true);
                        }
                    }
                    else
                    {
                        Response.Redirect("~/Home.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                }
                else
                {
                    Response.Redirect("~/Home.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
        }

        // ==========================================
        // LOAD LATEST QR CODE SHARED BY ADMIN
        // ==========================================
        private void LoadActiveQRCode()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT TOP 1 q.QRCodeID
                        FROM dbo.QRCodeManagment q
                        WHERE q.IsHomePage = 1
                          AND (
                              EXISTS (SELECT 1 FROM dbo.Events e WHERE e.EventID = q.EventID)
                              OR (
                                  q.EventID IS NULL
                                  AND EXISTS (
                                      SELECT 1
                                      FROM dbo.Events e
                                      WHERE LOWER(LTRIM(RTRIM(e.EventName))) = LOWER(LTRIM(RTRIM(q.EventName)))
                                        AND e.EventDate = q.EventDate
                                  )
                              )
                          )
                        ORDER BY q.QRCodeID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            phQR.Visible = false;
                            phJoin.Visible = false;

                            lblQRMessage.Text =
                                "No QR Code has been shared by Admin yet.";

                            return;
                        }

                        int eventId = Convert.ToInt32(result);

                        // Load selected event and generate its QR Code
                        LoadEventDetails(eventId, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Unable to load QR Code: " +
                    Server.HtmlEncode(ex.Message));
            }
        }

        // ==========================================
        // LOAD EVENT DETAILS
        // isJoin = true  : Show registration form
        // isJoin = false : Show QR Code
        // ==========================================
        private void LoadEventDetails(int eventId, bool isJoin)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string eventName = string.Empty;
                    DateTime eventDate = DateTime.MinValue;
                    string eventLocation = string.Empty;
                    string eventState = string.Empty;
                    int? qrMasterEventId = null;
                    bool found = false;

                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT QRCodeID, EventID, EventName, EventDate,
                                 EventLocation, EventState
                          FROM dbo.QRCodeManagment
                          WHERE QRCodeID = @QRCodeID", con))
                    {
                        cmd.Parameters.Add("@QRCodeID", SqlDbType.Int).Value = eventId;

                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                found = true;
                                if (dr["EventID"] != DBNull.Value)
                                {
                                    qrMasterEventId = Convert.ToInt32(dr["EventID"]);
                                }
                                eventName = Convert.ToString(dr["EventName"]);
                                eventDate = Convert.ToDateTime(dr["EventDate"]);
                                eventLocation = Convert.ToString(dr["EventLocation"]);
                                eventState = Convert.ToString(dr["EventState"]);
                            }
                        }
                    }

                    if (!found)
                    {
                        ShowError("Event not found. Please contact the administrator.");
                        return;
                    }

                    int masterEventId = ResolveExistingMasterEventId(
                        con,
                        qrMasterEventId,
                        eventName,
                        eventDate,
                        eventLocation);

                    if (masterEventId <= 0)
                    {
                        ShowError("This event has been removed and is no longer accepting registrations.");
                        return;
                    }

                    hfEventID.Value = eventId.ToString();

                    if (isJoin)
                    {
                        string eventTimeDisplay = LoadEventTimeDisplay(
                            con,
                            masterEventId,
                            eventName,
                            eventDate,
                            eventLocation);

                        PopulateJoinFormEventHeader(
                            eventName,
                            eventDate,
                            eventTimeDisplay,
                            eventLocation,
                            eventState);
                    }
                    else
                    {
                        // Show QR Code page
                        phQR.Visible = true;
                        phJoin.Visible = false;

                        string registrationUrl =
                            Request.Url.GetLeftPart(UriPartial.Authority) +
                            ResolveUrl(
                                "~/UserRegistration.aspx?mode=join&eventId=" +
                                eventId);

                        hfJoinUrl.Value = registrationUrl;

                        lnkJoin.NavigateUrl = registrationUrl;
                        lnkJoin.Text = registrationUrl;

                        // Do not display Event Name, Date or State
                        lblQRMessage.Text = "";

                        // Generate QR Code after page loads
                        ClientScript.RegisterStartupScript(
                            GetType(),
                            "GenerateEventQR",
                            "window.addEventListener('load', function () {" +
                            "if (typeof generateQR === 'function') {" +
                            "generateQR();" +
                            "}" +
                            "});",
                            true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(
                    "Unable to load event details: " +
                    Server.HtmlEncode(ex.Message));
            }
        }

        private void LoadAttendanceEventDetails(int masterEventId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string eventName = string.Empty;
                    DateTime eventDate = DateTime.MinValue;
                    string eventLocation = string.Empty;
                    string eventState = string.Empty;
                    string eventTimeDisplay = string.Empty;
                    bool found = false;

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 EventID, EventName, EventDate, StartTime, EndTime, Location, State
                        FROM dbo.Events
                        WHERE EventID = @EventID", con))
                    {
                        cmd.Parameters.Add("@EventID", SqlDbType.Int).Value = masterEventId;
                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                found = true;
                                eventName = Convert.ToString(dr["EventName"]).Trim();
                                eventDate = Convert.ToDateTime(dr["EventDate"]);
                                eventLocation = Convert.ToString(dr["Location"]).Trim();
                                eventState = Convert.ToString(dr["State"]).Trim();

                                string startText = FormatTimeValue(dr["StartTime"]);
                                string endText = FormatTimeValue(dr["EndTime"]);
                                if (!string.IsNullOrEmpty(startText) && !string.IsNullOrEmpty(endText))
                                    eventTimeDisplay = startText + " - " + endText;
                                else if (!string.IsNullOrEmpty(startText))
                                    eventTimeDisplay = startText;
                                else
                                    eventTimeDisplay = endText;
                            }
                        }
                    }

                    if (!found)
                    {
                        ShowError("This event has been removed and is no longer accepting attendance.");
                        return;
                    }

                    hfFormMode.Value = "attend";
                    hfEventID.Value = masterEventId.ToString();
                    hfAttendanceOutcome.Value = "marked_attended";

                    PopulateJoinFormEventHeader(
                        eventName,
                        eventDate,
                        eventTimeDisplay,
                        eventLocation,
                        eventState);
                }
            }
            catch (Exception ex)
            {
                ShowError("Unable to load attendance event details: " + Server.HtmlEncode(ex.Message));
            }
        }

        private void PopulateJoinFormEventHeader(
            string eventName,
            DateTime eventDate,
            string eventTimeDisplay,
            string eventLocation,
            string eventState)
        {
            phQR.Visible = false;
            phJoin.Visible = true;

            litHeaderEventName.Text = Server.HtmlEncode(eventName);
            litHeaderEventDate.Text = Server.HtmlEncode(eventDate.ToString("dd MMM yyyy"));
            litHeaderEventTime.Text = Server.HtmlEncode(eventTimeDisplay);
            chipHeaderEventTime.Visible = !string.IsNullOrWhiteSpace(eventTimeDisplay);
            litHeaderEventLocation.Text = Server.HtmlEncode(eventLocation);
            litHeaderEventState.Text = Server.HtmlEncode(eventState);

            hfEventName.Value = eventName;
            hfEventDate.Value = eventDate.ToString("yyyy-MM-dd");
            hfEventLocation.Value = eventLocation;
            hfEventState.Value = eventState;
        }

        private int ResolveExistingMasterEventId(
            SqlConnection con,
            int? linkedEventId,
            string eventName,
            DateTime eventDate,
            string eventLocation)
        {
            if (linkedEventId.HasValue && linkedEventId.Value > 0)
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 EventID FROM dbo.Events WHERE EventID = @EventID", con))
                {
                    cmd.Parameters.Add("@EventID", SqlDbType.Int).Value = linkedEventId.Value;
                    object foundId = cmd.ExecuteScalar();
                    if (foundId != null && foundId != DBNull.Value)
                    {
                        return Convert.ToInt32(foundId);
                    }
                }

                // Linked master event was deleted.
                return 0;
            }

            if (string.IsNullOrWhiteSpace(eventName))
            {
                return 0;
            }

            const string fallbackSql = @"
                SELECT TOP 1 EventID
                FROM dbo.Events
                WHERE LOWER(LTRIM(RTRIM(EventName))) = LOWER(LTRIM(RTRIM(@EventName)))
                  AND (@EventDate IS NULL OR EventDate = @EventDate)
                ORDER BY
                    CASE
                        WHEN @Location <> N'' AND LOWER(LTRIM(RTRIM(Location))) = LOWER(LTRIM(RTRIM(@Location))) THEN 0
                        ELSE 1
                    END,
                    EventID DESC";

            using (SqlCommand cmd = new SqlCommand(fallbackSql, con))
            {
                cmd.Parameters.Add("@EventName", SqlDbType.NVarChar, 200).Value = eventName.Trim();
                cmd.Parameters.Add("@EventDate", SqlDbType.Date).Value =
                    eventDate > DateTime.MinValue ? (object)eventDate.Date : DBNull.Value;
                cmd.Parameters.Add("@Location", SqlDbType.NVarChar, 250).Value = (eventLocation ?? string.Empty).Trim();

                object result = cmd.ExecuteScalar();
                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
        }

        private string LoadEventTimeDisplay(
            SqlConnection con,
            int masterEventId,
            string eventName,
            DateTime eventDate,
            string eventLocation)
        {
            try
            {
                const string timeQuery = @"
                    SELECT TOP 1 StartTime, EndTime
                    FROM dbo.Events
                    WHERE (@MasterEventID > 0 AND EventID = @MasterEventID)
                       OR (LOWER(LTRIM(RTRIM(EventName))) = LOWER(LTRIM(RTRIM(@EventName))) AND EventDate = @EventDate)
                       OR (EventDate = @EventDate AND LOWER(LTRIM(RTRIM(Location))) = LOWER(LTRIM(RTRIM(@Location))))
                       OR (LOWER(LTRIM(RTRIM(EventName))) = LOWER(LTRIM(RTRIM(@EventName))))
                    ORDER BY
                        CASE
                            WHEN @MasterEventID > 0 AND EventID = @MasterEventID THEN 0
                            WHEN LOWER(LTRIM(RTRIM(EventName))) = LOWER(LTRIM(RTRIM(@EventName))) AND EventDate = @EventDate THEN 1
                            WHEN EventDate = @EventDate AND LOWER(LTRIM(RTRIM(Location))) = LOWER(LTRIM(RTRIM(@Location))) THEN 2
                            ELSE 3
                        END,
                        EventID DESC";

                using (SqlCommand cmd = new SqlCommand(timeQuery, con))
                {
                    cmd.Parameters.Add("@MasterEventID", SqlDbType.Int).Value = masterEventId;
                    cmd.Parameters.Add("@EventName", SqlDbType.NVarChar, 200).Value = eventName ?? string.Empty;
                    cmd.Parameters.Add("@EventDate", SqlDbType.Date).Value = eventDate.Date;
                    cmd.Parameters.Add("@Location", SqlDbType.NVarChar, 250).Value = eventLocation ?? string.Empty;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string startText = FormatTimeValue(dr["StartTime"]);
                            string endText = FormatTimeValue(dr["EndTime"]);

                            if (!string.IsNullOrEmpty(startText) && !string.IsNullOrEmpty(endText))
                                return startText + " - " + endText;

                            if (!string.IsNullOrEmpty(startText))
                                return startText;

                            return endText;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("LoadEventTimeDisplay warning: " + ex.Message);
            }

            return string.Empty;
        }

        private static string FormatTimeValue(object rawTime)
        {
            if (rawTime == null || rawTime == DBNull.Value)
                return string.Empty;

            if (rawTime is TimeSpan)
            {
                return DateTime.Today.Add((TimeSpan)rawTime).ToString("hh:mm tt");
            }

            TimeSpan parsedSpan;
            if (TimeSpan.TryParse(Convert.ToString(rawTime), out parsedSpan))
            {
                return DateTime.Today.Add(parsedSpan).ToString("hh:mm tt");
            }

            DateTime parsedDt;
            if (DateTime.TryParse(Convert.ToString(rawTime), out parsedDt))
            {
                return parsedDt.ToString("hh:mm tt");
            }

            return string.Empty;
        }

        // ==========================================
        // SHOW ERROR
        // ==========================================
        private void ShowError(string message)
        {
            phQR.Visible = true;
            phJoin.Visible = false;

            lblQRMessage.Text = message;
        }

        // ==========================================
        // REGISTRATION SUBMIT
        // ==========================================
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            pnlSuccessModal.Visible = false;
            lblMessage.Text = string.Empty;

            if (!Page.IsValid)
                return;

            int eventId;

            if (!int.TryParse(hfEventID.Value, out eventId) || eventId <= 0)
            {
                lblMessage.Text = hfLanguage.Value == "hi"
                    ? "अमान्य कार्यक्रम आईडी। कृपया कार्यक्रम का क्यूआर कोड फिर से स्कैन करें।"
                    : "Invalid Event ID. Please scan the event QR Code again.";

                return;
            }

            if (!chkConsent.Checked)
            {
                lblMessage.Text = hfLanguage.Value == "hi"
                    ? "कृपया पंजीकरण के लिए सहमति दें।"
                    : "Please accept registration consent.";

                return;
            }

            string fullName = TxtFullName.Text.Trim();
            string mobileDigits = Regex.Replace(TxtMobile.Text.Trim(), @"\D", "");

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(mobileDigits))
            {
                lblMessage.Text = hfLanguage.Value == "hi"
                    ? "कृपया पूरा नाम और मोबाइल नंबर दर्ज करें।"
                    : "Please enter Full Name and Mobile Number.";

                return;
            }

            if (!Regex.IsMatch(mobileDigits, @"^\d{10}$"))
            {
                lblMessage.Text = hfLanguage.Value == "hi"
                    ? "कृपया सही 10 अंकों का मोबाइल नंबर दर्ज करें।"
                    : "Please enter a valid 10-digit mobile number.";

                return;
            }

            bool isAttendanceMode = string.Equals(hfFormMode.Value, "attend", StringComparison.OrdinalIgnoreCase);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    if (isAttendanceMode)
                    {
                        int masterEventId = eventId;
                        string evName = string.Empty;
                        DateTime evDate = DateTime.MinValue;
                        string evLocation = string.Empty;
                        string evState = string.Empty;

                        using (SqlCommand evCmd = new SqlCommand(
                            "SELECT TOP 1 EventName, EventDate, Location, State FROM dbo.Events WHERE EventID = @EventID",
                            con))
                        {
                            evCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = masterEventId;
                            using (SqlDataReader dr = evCmd.ExecuteReader())
                            {
                                if (!dr.Read())
                                {
                                    lblMessage.Text = hfLanguage.Value == "hi"
                                        ? "यह कार्यक्रम अब उपलब्ध नहीं है या हटा दिया गया है।"
                                        : "This event is no longer available or has been deleted.";
                                    return;
                                }

                                evName = Convert.ToString(dr["EventName"]).Trim();
                                evDate = Convert.ToDateTime(dr["EventDate"]);
                                evLocation = Convert.ToString(dr["Location"]).Trim();
                                evState = Convert.ToString(dr["State"]).Trim();
                            }
                        }

                        if (!Admin.RegistrationCatalogHelper.EnsureAttendanceColumns(con))
                        {
                            throw new InvalidOperationException("Attendance tracking columns (IsAttended, AttendedOn) are not available on dbo.CampaignMembers.");
                        }

                        int existingMemberId = 0;
                        bool alreadyAttended = false;

                        const string findExistingMemberSql = @"
                            SELECT TOP 1 m.MemberID, ISNULL(m.IsAttended, 0) AS IsAttended
                            FROM dbo.CampaignMembers m
                            WHERE RIGHT(REPLACE(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(ISNULL(m.Mobile, N''))), N' ', N''), N'-', N''), N'+', N''), N'(', N''), 10) = @Mobile
                              AND (
                                  m.EventID = @MasterEventID
                                  OR m.QRCodeID IN (
                                      SELECT q.QRCodeID
                                      FROM dbo.QRCodeManagment q
                                      WHERE q.EventID = @MasterEventID
                                         OR (
                                             q.EventID IS NULL
                                             AND LOWER(LTRIM(RTRIM(q.EventName))) = LOWER(LTRIM(RTRIM(@EventName)))
                                             AND q.EventDate = @EventDate
                                         )
                                  )
                                  OR (
                                      LOWER(LTRIM(RTRIM(ISNULL(m.EventName, N'')))) = LOWER(LTRIM(RTRIM(@EventName)))
                                      AND (m.EventDate IS NULL OR m.EventDate = @EventDate)
                                  )
                              )
                            ORDER BY m.MemberID DESC";

                        using (SqlCommand findCmd = new SqlCommand(findExistingMemberSql, con))
                        {
                            findCmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 15).Value = mobileDigits;
                            findCmd.Parameters.Add("@MasterEventID", SqlDbType.Int).Value = masterEventId;
                            findCmd.Parameters.Add("@EventName", SqlDbType.NVarChar, 200).Value = evName;
                            findCmd.Parameters.Add("@EventDate", SqlDbType.Date).Value = evDate.Date;

                            using (SqlDataReader dr = findCmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    existingMemberId = Convert.ToInt32(dr["MemberID"]);
                                    alreadyAttended = Convert.ToBoolean(dr["IsAttended"]);
                                }
                            }
                        }

                        if (existingMemberId > 0)
                        {
                            string districtValue = !string.IsNullOrWhiteSpace(hfDistrict.Value)
                                ? hfDistrict.Value.Trim()
                                : (Request.Form["ddlDistrict"] ?? string.Empty).Trim();
                            string stateValue = ddlState.SelectedValue.Trim();
                            string postValue = (ddlPost.SelectedValue ?? string.Empty).Trim();

                            using (SqlCommand markCmd = new SqlCommand(@"
                                UPDATE dbo.CampaignMembers
                                SET IsAttended = 1,
                                    AttendedOn = COALESCE(AttendedOn, GETDATE()),
                                    EventID = @MasterEventID,
                                    Email = CASE WHEN (Email IS NULL OR LTRIM(RTRIM(Email)) = N'') AND @Email IS NOT NULL THEN @Email ELSE Email END,
                                    Address = CASE WHEN (Address IS NULL OR LTRIM(RTRIM(Address)) = N'') AND @Address IS NOT NULL THEN @Address ELSE Address END,
                                    District = CASE WHEN (District IS NULL OR LTRIM(RTRIM(District)) = N'') AND @District IS NOT NULL THEN @District ELSE District END,
                                    State = CASE WHEN (State IS NULL OR LTRIM(RTRIM(State)) = N'') AND @State IS NOT NULL THEN @State ELSE State END,
                                    Position = CASE WHEN (Position IS NULL OR LTRIM(RTRIM(Position)) = N'') AND @Position IS NOT NULL THEN @Position ELSE Position END
                                WHERE MemberID = @MemberID", con))
                            {
                                markCmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = existingMemberId;
                                markCmd.Parameters.Add("@MasterEventID", SqlDbType.Int).Value = masterEventId;
                                markCmd.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = string.IsNullOrWhiteSpace(TxtEmail.Text) ? (object)DBNull.Value : TxtEmail.Text.Trim();
                                markCmd.Parameters.Add("@Address", SqlDbType.NVarChar, 300).Value = string.IsNullOrWhiteSpace(TxtAddress.Text) ? (object)DBNull.Value : TxtAddress.Text.Trim();
                                markCmd.Parameters.Add("@District", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(districtValue) ? (object)DBNull.Value : districtValue;
                                markCmd.Parameters.Add("@State", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(stateValue) ? (object)DBNull.Value : stateValue;
                                markCmd.Parameters.Add("@Position", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(postValue) ? (object)DBNull.Value : (postValue.Length > 50 ? postValue.Substring(0, 50) : postValue);
                                markCmd.ExecuteNonQuery();
                            }

                            hfAttendanceOutcome.Value = alreadyAttended ? "already_attended" : "marked_attended";
                        }
                        else
                        {
                            InsertMemberRecord(
                                con,
                                masterEventId,
                                null,
                                fullName,
                                mobileDigits,
                                evName,
                                evDate.ToString("yyyy-MM-dd"),
                                evLocation,
                                evState,
                                true);

                            hfAttendanceOutcome.Value = "registered_and_attended";
                        }

                        lblMessage.Text = string.Empty;
                        pnlSuccessModal.Visible = true;
                        ClearForm();
                        return;
                    }

                    int? linkedEventId = null;
                    string qrEventName = hfEventName.Value ?? string.Empty;
                    DateTime qrEventDate = DateTime.MinValue;
                    DateTime.TryParse(hfEventDate.Value, out qrEventDate);
                    string qrEventLocation = hfEventLocation.Value ?? string.Empty;

                    using (SqlCommand qrLookupCmd = new SqlCommand(
                        "SELECT TOP 1 EventID, EventName, EventDate, EventLocation FROM dbo.QRCodeManagment WHERE QRCodeID = @QRCodeID",
                        con))
                    {
                        qrLookupCmd.Parameters.Add("@QRCodeID", SqlDbType.Int).Value = eventId;
                        using (SqlDataReader dr = qrLookupCmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                lblMessage.Text = hfLanguage.Value == "hi"
                                    ? "यह कार्यक्रम अब उपलब्ध नहीं है या हटा दिया गया है।"
                                    : "This event is no longer available or has been deleted.";
                                return;
                            }

                            if (dr["EventID"] != DBNull.Value)
                                linkedEventId = Convert.ToInt32(dr["EventID"]);
                            if (dr["EventName"] != DBNull.Value)
                                qrEventName = Convert.ToString(dr["EventName"]);
                            if (dr["EventDate"] != DBNull.Value)
                                qrEventDate = Convert.ToDateTime(dr["EventDate"]);
                            if (dr["EventLocation"] != DBNull.Value)
                                qrEventLocation = Convert.ToString(dr["EventLocation"]);
                        }
                    }

                    int joinMasterEventId = ResolveExistingMasterEventId(
                        con,
                        linkedEventId,
                        qrEventName,
                        qrEventDate,
                        qrEventLocation);

                    if (joinMasterEventId <= 0)
                    {
                        lblMessage.Text = hfLanguage.Value == "hi"
                            ? "यह कार्यक्रम अब उपलब्ध नहीं है या हटा दिया गया है।"
                            : "This event is no longer available or has been deleted.";
                        return;
                    }

                    InsertMemberRecord(
                        con,
                        joinMasterEventId,
                        eventId,
                        fullName,
                        mobileDigits,
                        hfEventName.Value,
                        hfEventDate.Value,
                        hfEventLocation.Value,
                        hfEventState.Value,
                        false);

                    hfAttendanceOutcome.Value = "registered";
                }

                lblMessage.Text = string.Empty;
                pnlSuccessModal.Visible = true;

                ClearForm();
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    (hfLanguage.Value == "hi" ? "पंजीकरण त्रुटि: " : "Registration Error: ") +
                    Server.HtmlEncode(ex.Message);
            }
        }

        private void InsertMemberRecord(
            SqlConnection con,
            int masterEventId,
            int? qrCodeId,
            string fullName,
            string mobileDigits,
            string rawEventName,
            string rawEventDate,
            string rawEventLocation,
            string rawEventState,
            bool markAttended)
        {
            using (SqlCommand cmd = new SqlCommand("dbo.insert_CampaignMembers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 15).Value = mobileDigits;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = string.IsNullOrWhiteSpace(TxtEmail.Text)
                    ? (object)DBNull.Value
                    : TxtEmail.Text.Trim();
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 300).Value = string.IsNullOrWhiteSpace(TxtAddress.Text)
                    ? (object)DBNull.Value
                    : TxtAddress.Text.Trim();

                string districtValue = !string.IsNullOrWhiteSpace(hfDistrict.Value)
                    ? hfDistrict.Value.Trim()
                    : (Request.Form["ddlDistrict"] ?? string.Empty).Trim();
                string stateValue = ddlState.SelectedValue.Trim();

                cmd.Parameters.Add("@District", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(districtValue)
                    ? (object)DBNull.Value
                    : districtValue;
                cmd.Parameters.Add("@State", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(stateValue)
                    ? (object)DBNull.Value
                    : stateValue;

                string postValue = (ddlPost.SelectedValue ?? string.Empty).Trim();
                cmd.Parameters.Add("@Position", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(postValue)
                    ? (object)DBNull.Value
                    : (postValue.Length > 50 ? postValue.Substring(0, 50) : postValue);

                string eventNameValue = (rawEventName ?? string.Empty).Trim();
                cmd.Parameters.Add("@EventName", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(eventNameValue)
                    ? (object)DBNull.Value
                    : (eventNameValue.Length > 50 ? eventNameValue.Substring(0, 50) : eventNameValue);

                cmd.Parameters.Add("@EventDate", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(rawEventDate)
                    ? (object)DBNull.Value
                    : rawEventDate.Trim();

                string eventLocValue = (rawEventLocation ?? string.Empty).Trim();
                cmd.Parameters.Add("@EventLocation", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(eventLocValue)
                    ? (object)DBNull.Value
                    : (eventLocValue.Length > 50 ? eventLocValue.Substring(0, 50) : eventLocValue);

                string eventStateValue = (rawEventState ?? string.Empty).Trim();
                cmd.Parameters.Add("@EventState", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(eventStateValue)
                    ? (object)DBNull.Value
                    : (eventStateValue.Length > 50 ? eventStateValue.Substring(0, 50) : eventStateValue);

                object insertedIdObj = cmd.ExecuteScalar();
                int insertedMemberId;
                if (insertedIdObj != null &&
                    insertedIdObj != DBNull.Value &&
                    int.TryParse(Convert.ToString(insertedIdObj), out insertedMemberId) &&
                    insertedMemberId > 0)
                {
                    string updateSql = markAttended
                        ? "UPDATE dbo.CampaignMembers SET EventID = @EventID, QRCodeID = @QRCodeID, IsAttended = 1, AttendedOn = GETDATE() WHERE MemberID = @MemberID"
                        : "UPDATE dbo.CampaignMembers SET EventID = @EventID, QRCodeID = @QRCodeID WHERE MemberID = @MemberID";

                    using (SqlCommand updateCmd = new SqlCommand(updateSql, con))
                    {
                        updateCmd.Parameters.Add("@EventID", SqlDbType.Int).Value = masterEventId;
                        updateCmd.Parameters.Add("@QRCodeID", SqlDbType.Int).Value = qrCodeId.HasValue ? (object)qrCodeId.Value : DBNull.Value;
                        updateCmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = insertedMemberId;
                        updateCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // ==========================================
        // CLEAR FORM
        // ==========================================
        private void ClearForm()
        {
            TxtFullName.Text = "";

            ddlPost.SelectedIndex = 0;

            TxtMobile.Text = "";
            TxtEmail.Text = "";
            TxtAddress.Text = "";

            ddlState.SelectedIndex = 0;
            hfDistrict.Value = "";

            chkConsent.Checked = true;

            // Keep Event Name, Date, Location,
            // State and Event ID unchanged.
        }
    }
}
