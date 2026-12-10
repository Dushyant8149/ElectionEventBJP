using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ElectionCampaign.Services;

namespace ElectionCampaign.Admin
{
    public partial class whatsappbrodcast : System.Web.UI.Page
    {      


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateApiSettingsFields();
                RefreshAttachmentUi();
                BindRecipientsGrid();
            }
        }

        private void PopulateApiSettingsFields()
        {
            WhatsAppSettings settings = WhatsAppCloudService.LoadSettings();

            txtPhoneNumberId.Text = settings.PhoneNumberId;
            txtDefaultCountryCode.Text = string.IsNullOrWhiteSpace(settings.DefaultCountryCode) ? "91" : settings.DefaultCountryCode;
            txtApiVersion.Text = string.IsNullOrWhiteSpace(settings.ApiVersion) ? "v21.0" : settings.ApiVersion;

            if (!string.IsNullOrWhiteSpace(settings.AccessToken))
            {
                txtAccessToken.Attributes["placeholder"] = "Token saved (leave blank to keep existing, or paste new token)";
            }

            UpdateApiBadge(settings);
        }

        private void UpdateApiBadge(WhatsAppSettings settings)
        {
            if (settings != null && settings.IsConfigured)
            {
                lblApiBadge.Text = "Configured (Phone ID: " + settings.PhoneNumberId + ")";
                lblApiBadge.CssClass = "badge badge-ok";
            }
            else
            {
                lblApiBadge.Text = "Not Configured";
                lblApiBadge.CssClass = "badge badge-warn";
            }
        }

        private WhatsAppSettings BuildSettingsFromForm()
        {
            WhatsAppSettings existing = WhatsAppCloudService.LoadSettings();

            string phoneId = txtPhoneNumberId.Text.Trim();
            string tokenInput = txtAccessToken.Text.Trim();
            string countryCode = ExcelContactHelper.GetDigitsOnly(txtDefaultCountryCode.Text.Trim());
            string apiVersion = txtApiVersion.Text.Trim();

            return new WhatsAppSettings
            {
                PhoneNumberId = phoneId,
                AccessToken = string.IsNullOrEmpty(tokenInput) ? existing.AccessToken : tokenInput,
                DefaultCountryCode = string.IsNullOrEmpty(countryCode) ? "91" : countryCode,
                ApiVersion = string.IsNullOrEmpty(apiVersion) ? "v21.0" : apiVersion
            };
        }

        protected void btnSaveApiSettings_Click(object sender, EventArgs e)
        {
            WhatsAppSettings settings = BuildSettingsFromForm();

            if (string.IsNullOrWhiteSpace(settings.PhoneNumberId) ||
                string.IsNullOrWhiteSpace(settings.AccessToken))
            {
                lblApiStatus.Text = "Please provide both Phone Number ID and Access Token.";
                lblApiStatus.CssClass = "whatsapp-status status-error";
                UpdateApiBadge(settings);
                return;
            }

            WhatsAppCloudService.SaveSettings(settings);
            UpdateApiBadge(settings);
            txtAccessToken.Attributes["placeholder"] = "Token saved (leave blank to keep existing, or paste new token)";

            lblApiStatus.Text = "WhatsApp Cloud API settings saved successfully.";
            lblApiStatus.CssClass = "whatsapp-status status-ok";
        }

        protected void btnTestConnection_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                WhatsAppSettings settings = BuildSettingsFromForm();
                var service = new WhatsAppCloudService();
                Tuple<bool, string> testResult = await service.TestConnectionAsync(settings);

                lblApiStatus.Text = testResult.Item2;
                lblApiStatus.CssClass = testResult.Item1
                    ? "whatsapp-status status-ok"
                    : "whatsapp-status status-error";

                if (testResult.Item1)
                {
                    WhatsAppCloudService.SaveSettings(settings);
                }

                UpdateApiBadge(settings);
            }));
        }

        protected void btnImportExcelHome_Click(object sender, EventArgs e)
        {
            lblHomeImportStatus.Text = string.Empty;
            lblWhatsAppStatus.Text = string.Empty;

            if (!fuHomeExcel.HasFile)
            {
                lblHomeImportStatus.Text = "Please choose an Excel (.xls / .xlsx) file to import.";
                lblHomeImportStatus.CssClass = "whatsapp-status status-error";
                return;
            }

            string extension = Path.GetExtension(fuHomeExcel.FileName).ToLowerInvariant();
            if (extension != ".xls" && extension != ".xlsx")
            {
                lblHomeImportStatus.Text = "Only .xls and .xlsx files are allowed.";
                lblHomeImportStatus.CssClass = "whatsapp-status status-error";
                return;
            }

            if (fuHomeExcel.PostedFile.ContentLength > 10 * 1024 * 1024)
            {
                lblHomeImportStatus.Text = "Maximum Excel file size is 10 MB.";
                lblHomeImportStatus.CssClass = "whatsapp-status status-error";
                return;
            }

            try
            {
                WhatsAppSettings settings = WhatsAppCloudService.LoadSettings();
                ExcelImportResult importResult;

                using (Stream stream = fuHomeExcel.PostedFile.InputStream)
                {
                    importResult = ExcelContactHelper.ParseExcel(stream, settings.DefaultCountryCode);
                }

                if (!importResult.Success)
                {
                    lblHomeImportStatus.Text = importResult.ErrorMessage;
                    lblHomeImportStatus.CssClass = "whatsapp-status status-error";
                    return;
                }

                Session["Contacts"] = importResult.Contacts;
                // Auto-select all valid imported numbers immediately
                Session["SelectedContacts"] = importResult.SelectedNumbers;
                Session.Remove("WhatsAppSendStatuses");

                BindRecipientsGrid();

                lblHomeImportStatus.Text = string.Format(
                    "Excel imported and all {0} numbers auto-selected! (Duplicates skipped: {1}, Invalid skipped: {2})",
                    importResult.ImportedCount,
                    importResult.DuplicatesCount,
                    importResult.InvalidCount);
                lblHomeImportStatus.CssClass = "whatsapp-status status-ok";
            }
            catch (Exception ex)
            {
                lblHomeImportStatus.Text = "Import error: " + Server.HtmlEncode(ex.Message);
                lblHomeImportStatus.CssClass = "whatsapp-status status-error";
            }
        }

        protected void btnAddManualContact_Click(object sender, EventArgs e)
        {
            lblHomeImportStatus.Text = string.Empty;

            string rawInput = txtManualNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                lblHomeImportStatus.Text = "Please enter one or more mobile numbers.";
                lblHomeImportStatus.CssClass = "whatsapp-status status-error";
                return;
            }

            SyncRecipientsFromGrid();

            WhatsAppSettings settings = WhatsAppCloudService.LoadSettings();
            int addedCount;
            int invalidCount;
            AddManualNumbersToSession(txtManualName.Text.Trim(), rawInput, settings.DefaultCountryCode, out addedCount, out invalidCount);

            if (addedCount == 0 && invalidCount > 0)
            {
                lblHomeImportStatus.Text = "No valid mobile numbers found. Enter 10-15 digits (e.g. 9876543210 or 919876543210).";
                lblHomeImportStatus.CssClass = "whatsapp-status status-error";
                BindRecipientsGrid();
                return;
            }

            txtManualName.Text = string.Empty;
            txtManualNumber.Text = string.Empty;

            BindRecipientsGrid();

            lblHomeImportStatus.Text = string.Format(
                "Added/selected {0} manual number(s).{1}",
                addedCount,
                invalidCount > 0 ? " Invalid entries skipped: " + invalidCount : string.Empty);
            lblHomeImportStatus.CssClass = "whatsapp-status status-ok";
        }

        protected void btnClearContacts_Click(object sender, EventArgs e)
        {
            Session.Remove("Contacts");
            Session.Remove("SelectedContacts");
            Session.Remove("WhatsAppSendStatuses");

            txtManualName.Text = string.Empty;
            txtManualNumber.Text = string.Empty;
            lblHomeImportStatus.Text = "Contact list cleared.";
            lblHomeImportStatus.CssClass = "whatsapp-status status-ok";
            lblWhatsAppStatus.Text = string.Empty;

            BindRecipientsGrid();
        }

        protected void gvRecipients_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveContact")
                return;

            SyncRecipientsFromGrid();

            string targetMobile = ExcelContactHelper.GetDigitsOnly(Convert.ToString(e.CommandArgument));
            DataTable contacts = Session["Contacts"] as DataTable;

            if (contacts != null && !string.IsNullOrEmpty(targetMobile))
            {
                for (int i = contacts.Rows.Count - 1; i >= 0; i--)
                {
                    string rowMobile = ExcelContactHelper.GetDigitsOnly(Convert.ToString(contacts.Rows[i]["MobileNumber"]));
                    if (rowMobile == targetMobile)
                    {
                        contacts.Rows.RemoveAt(i);
                    }
                }
                Session["Contacts"] = contacts;
            }

            List<string> selected = Session["SelectedContacts"] as List<string>;
            if (selected != null)
            {
                selected.RemoveAll(x => ExcelContactHelper.GetDigitsOnly(x) == targetMobile);
                Session["SelectedContacts"] = selected;
            }

            var statuses = Session["WhatsAppSendStatuses"] as Dictionary<string, string>;
            if (statuses != null && statuses.ContainsKey(targetMobile))
            {
                statuses.Remove(targetMobile);
                Session["WhatsAppSendStatuses"] = statuses;
            }

            BindRecipientsGrid();
        }

        private void AddManualNumbersToSession(
            string defaultName,
            string rawNumbersInput,
            string defaultCountryCode,
            out int addedOrSelectedCount,
            out int invalidCount)
        {
            addedOrSelectedCount = 0;
            invalidCount = 0;

            DataTable contacts = Session["Contacts"] as DataTable ?? ExcelContactHelper.CreateContactsTable();
            List<string> selected = Session["SelectedContacts"] as List<string> ?? new List<string>();
            var selectedSet = new HashSet<string>(selected);

            string[] tokens = rawNumbersInput.Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                string trimmed = token.Trim();
                if (string.IsNullOrEmpty(trimmed))
                    continue;

                string normalized = ExcelContactHelper.NormalizePhoneNumber(trimmed, defaultCountryCode);
                if (string.IsNullOrEmpty(normalized))
                {
                    invalidCount++;
                    continue;
                }

                bool exists = contacts.AsEnumerable().Any(r =>
                    ExcelContactHelper.GetDigitsOnly(Convert.ToString(r["MobileNumber"])) == normalized);

                if (!exists)
                {
                    string contactName = (tokens.Length == 1 && !string.IsNullOrWhiteSpace(defaultName))
                        ? defaultName
                        : normalized;

                    contacts.Rows.Add(contactName, normalized);
                }

                selectedSet.Add(normalized);
                addedOrSelectedCount++;
            }

            Session["Contacts"] = contacts;
            Session["SelectedContacts"] = new List<string>(selectedSet);
        }

        protected void btnSendWhatsApp_Click(object sender, EventArgs e)
        {
            lblWhatsAppStatus.Text = string.Empty;

            WhatsAppSettings settings = BuildSettingsFromForm();
            List<string> checkedNumbers = SyncRecipientsFromGrid();

            // If user typed number(s) into the manual box and clicked Send directly, add & select them automatically
            if (!string.IsNullOrWhiteSpace(txtManualNumber.Text))
            {
                int addedCount;
                int invalidCount;
                AddManualNumbersToSession(
                    txtManualName.Text.Trim(),
                    txtManualNumber.Text.Trim(),
                    settings.DefaultCountryCode,
                    out addedCount,
                    out invalidCount);

                txtManualName.Text = string.Empty;
                txtManualNumber.Text = string.Empty;
                checkedNumbers = Session["SelectedContacts"] as List<string> ?? checkedNumbers;
            }

            if (checkedNumbers.Count == 0)
            {
                lblWhatsAppStatus.Text = "Please import Excel or enter/select at least one mobile number.";
                lblWhatsAppStatus.CssClass = "whatsapp-status status-error";
                BindRecipientsGrid();
                return;
            }

            string message = txtMessage.Text.Trim();
            string templateName = txtTemplateName.Text.Trim();
            string templateLanguage = txtTemplateLanguage.Text.Trim();
            bool hasAttachment = fuAttachment.HasFile;

            if (string.IsNullOrWhiteSpace(message) && !hasAttachment && string.IsNullOrWhiteSpace(templateName))
            {
                lblWhatsAppStatus.Text = "Please enter a message, select an attachment, or specify a template name.";
                lblWhatsAppStatus.CssClass = "whatsapp-status status-error";
                BindRecipientsGrid();
                return;
            }

            if (!settings.IsConfigured)
            {
                lblWhatsAppStatus.Text = "Meta WhatsApp Cloud API is not configured. Enter your Phone Number ID and Access Token in Step 1 above.";
                lblWhatsAppStatus.CssClass = "whatsapp-status status-error";
                BindRecipientsGrid();
                return;
            }

            // Read uploaded file bytes before entering async task so PostedFile stream stays valid
            byte[] attachmentBytes = null;
            string attachmentName = null;
            string attachmentContentType = null;

            if (hasAttachment)
            {
                attachmentName = fuAttachment.FileName;
                attachmentContentType = fuAttachment.PostedFile.ContentType;
                using (var ms = new MemoryStream())
                {
                    fuAttachment.PostedFile.InputStream.CopyTo(ms);
                    attachmentBytes = ms.ToArray();
                }
            }

            List<Tuple<string, string>> targets = ResolveCheckedContacts(checkedNumbers, settings.DefaultCountryCode);

            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                var service = new WhatsAppCloudService();
                MediaUploadResult uploadedMedia = null;

                if (attachmentBytes != null)
                {
                    uploadedMedia = await service.UploadMediaAsync(
                        settings,
                        attachmentBytes,
                        attachmentName,
                        attachmentContentType);

                    if (!uploadedMedia.Success)
                    {
                        lblWhatsAppStatus.Text = "Attachment upload failed: " + uploadedMedia.ErrorMessage;
                        lblWhatsAppStatus.CssClass = "whatsapp-status status-error";
                        BindRecipientsGrid();
                        return;
                    }
                }

                var statuses = Session["WhatsAppSendStatuses"] as Dictionary<string, string>
                    ?? new Dictionary<string, string>();

                int sentCount = 0;
                int failedCount = 0;

                foreach (Tuple<string, string> target in targets)
                {
                    WhatsAppSendResult sendResult = await service.SendMessageAsync(
                        settings,
                        target.Item1,
                        target.Item2,
                        message,
                        uploadedMedia,
                        templateName,
                        templateLanguage);

                    statuses[target.Item2] = sendResult.StatusText;

                    if (sendResult.Success)
                        sentCount++;
                    else
                        failedCount++;
                }

                Session["WhatsAppSendStatuses"] = statuses;
                BindRecipientsGrid();

                lblWhatsAppStatus.Text = string.Format(
                    "WhatsApp batch finished. Sent: {0} | Failed: {1}",
                    sentCount,
                    failedCount);

                lblWhatsAppStatus.CssClass = failedCount == 0
                    ? "whatsapp-status status-ok"
                    : "whatsapp-status status-error";
            }));
        }

        protected void btnRemoveAttachment_Click(object sender, EventArgs e)
        {
            Session.Remove("CurrentAttachment");
            RefreshAttachmentUi();
            BindRecipientsGrid();

            lblWhatsAppStatus.Text = "Attachment removed from WhatsApp links.";
            lblWhatsAppStatus.CssClass = "whatsapp-status status-ok";
        }

        protected void btnPrepareWhatsApp_Click(object sender, EventArgs e)
        {
            lblWhatsAppStatus.Text = string.Empty;

            WhatsAppSettings settings = WhatsAppCloudService.LoadSettings();
            List<string> checkedNumbers = SyncRecipientsFromGrid();

            // Auto-add any manual number(s) typed in the manual box
            if (!string.IsNullOrWhiteSpace(txtManualNumber.Text))
            {
                int addedCount;
                int invalidCount;
                AddManualNumbersToSession(
                    txtManualName.Text.Trim(),
                    txtManualNumber.Text.Trim(),
                    settings.DefaultCountryCode,
                    out addedCount,
                    out invalidCount);

                txtManualName.Text = string.Empty;
                txtManualNumber.Text = string.Empty;
                checkedNumbers = Session["SelectedContacts"] as List<string> ?? checkedNumbers;
            }

            // Save uploaded attachment if selected
            if (fuAttachment.HasFile)
            {
                try
                {
                    if (fuAttachment.PostedFile.ContentLength > 25 * 1024 * 1024)
                    {
                        lblWhatsAppStatus.Text = "Maximum attachment size is 25 MB.";
                        lblWhatsAppStatus.CssClass = "whatsapp-status status-error";
                        RefreshAttachmentUi();
                        BindRecipientsGrid();
                        return;
                    }

                    byte[] bytes;
                    using (var ms = new MemoryStream())
                    {
                        fuAttachment.PostedFile.InputStream.CopyTo(ms);
                        bytes = ms.ToArray();
                    }

                    StoredAttachmentInfo saved = AttachmentStorageHelper.SaveAttachment(bytes, fuAttachment.FileName);
                    Session["CurrentAttachment"] = saved;
                }
                catch (Exception ex)
                {
                    lblWhatsAppStatus.Text = "Attachment error: " + Server.HtmlEncode(ex.Message);
                    lblWhatsAppStatus.CssClass = "whatsapp-status status-error";
                    RefreshAttachmentUi();
                    BindRecipientsGrid();
                    return;
                }
            }

            RefreshAttachmentUi();
            BindRecipientsGrid();

            StoredAttachmentInfo currentAttachment = Session["CurrentAttachment"] as StoredAttachmentInfo;
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(message) && currentAttachment == null)
            {
                lblWhatsAppStatus.Text = "Please enter a message or upload an attachment first.";
                lblWhatsAppStatus.CssClass = "whatsapp-status status-error";
                return;
            }

            if (checkedNumbers.Count == 0)
            {
                lblWhatsAppStatus.Text = currentAttachment != null
                    ? "Attachment saved! Now import Excel / add a number, or click 'Open WhatsApp & Select Contact' below."
                    : "Message ready! Now import Excel / add a number, or click 'Open WhatsApp & Select Contact' below.";
                lblWhatsAppStatus.CssClass = "whatsapp-status status-ok";
                return;
            }

            string extraNote = string.Empty;
            if (currentAttachment != null)
            {
                extraNote = Request.Url.IsLoopback
                    ? "\nNote: You are running on localhost, so the attachment link works on this PC. When hosted on a public domain, anyone can download it; on desktop WhatsApp Web you can also attach the file directly."
                    : "\nAttachment download link is included automatically in every Open WhatsApp button.";
            }

            lblWhatsAppStatus.Text = string.Format(
                "Ready! Click 'Open WhatsApp' next to each of the {0} selected contact(s) to send{1}.{2}",
                checkedNumbers.Count,
                currentAttachment != null ? " message + attachment link" : " message",
                extraNote);
            lblWhatsAppStatus.CssClass = "whatsapp-status status-ok";
        }

        private void RefreshAttachmentUi()
        {
            StoredAttachmentInfo attachment = Session["CurrentAttachment"] as StoredAttachmentInfo;
            if (attachment != null && !string.IsNullOrWhiteSpace(attachment.Id))
            {
                string downloadUrl = AttachmentStorageHelper.BuildDownloadUrl(Request, attachment.Id);
                double sizeKb = Math.Round(attachment.FileSizeBytes / 1024.0, 1);

                pnlActiveAttachment.Visible = true;
                lblActiveAttachment.Text = string.Format("Attached: {0} ({1} KB)", attachment.OriginalFileName, sizeKb);
                lnkPreviewAttachment.NavigateUrl = "~/DownloadAttachment.ashx?id=" + HttpUtility.UrlEncode(attachment.Id);
                hdnAttachmentUrl.Value = downloadUrl;
                hdnAttachmentName.Value = attachment.OriginalFileName;
            }
            else
            {
                pnlActiveAttachment.Visible = false;
                lblActiveAttachment.Text = string.Empty;
                lnkPreviewAttachment.NavigateUrl = string.Empty;
                hdnAttachmentUrl.Value = string.Empty;
                hdnAttachmentName.Value = string.Empty;
            }
        }

        private string BuildWhatsAppTextWithAttachment(string message)
        {
            StoredAttachmentInfo attachment = Session["CurrentAttachment"] as StoredAttachmentInfo;
            string cleanMessage = (message ?? string.Empty).Trim();

            if (attachment != null && !string.IsNullOrWhiteSpace(attachment.Id))
            {
                string url = AttachmentStorageHelper.BuildDownloadUrl(Request, attachment.Id);
                string label = "Attachment (" + attachment.OriginalFileName + "): ";
                return string.IsNullOrEmpty(cleanMessage)
                    ? label + url
                    : cleanMessage + "\n\n" + label + url;
            }

            return cleanMessage;
        }

        protected void gvRecipients_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chk = e.Row.FindControl("chkSelectRecipient") as CheckBox;
                object key = gvRecipients.DataKeys[e.Row.RowIndex].Value;

                if (chk != null && key != null)
                {
                    List<string> selected = Session["SelectedContacts"] as List<string>;
                    string mobile = key.ToString();
                    chk.Checked = selected != null && selected.Contains(mobile);
                }
            }
            else if (e.Row.RowType == DataControlRowType.Header)
            {
                CheckBox chkAll = e.Row.FindControl("chkSelectAllRecipients") as CheckBox;
                DataTable contacts = Session["Contacts"] as DataTable;
                List<string> selected = Session["SelectedContacts"] as List<string>;

                if (chkAll != null && contacts != null && selected != null && contacts.Rows.Count > 0)
                {
                    chkAll.Checked = selected.Count >= contacts.Rows.Count;
                }
            }
        }

        private void BindRecipientsGrid()
        {
            var result = new DataTable();
            result.Columns.Add("Name", typeof(string));
            result.Columns.Add("MobileNumber", typeof(string));
            result.Columns.Add("DeliveryStatus", typeof(string));
            result.Columns.Add("WhatsAppUrl", typeof(string));

            DataTable allContacts = Session["Contacts"] as DataTable;
            List<string> selectedContacts = Session["SelectedContacts"] as List<string>;
            var statuses = Session["WhatsAppSendStatuses"] as Dictionary<string, string>;

            if (allContacts == null ||
                !allContacts.Columns.Contains("MobileNumber") ||
                !allContacts.Columns.Contains("Name"))
            {
                gvRecipients.DataSource = result;
                gvRecipients.DataBind();
                lblRecipientCount.Text = "Total Contacts: 0 | Selected for Sending: 0";
                return;
            }

            WhatsAppSettings settings = WhatsAppCloudService.LoadSettings();
            string fullWhatsAppText = BuildWhatsAppTextWithAttachment(txtMessage.Text);
            int selectedCount = 0;

            var selectedSet = selectedContacts != null
                ? new HashSet<string>(selectedContacts.Select(x => ExcelContactHelper.NormalizePhoneNumber(x, settings.DefaultCountryCode)))
                : new HashSet<string>();

            foreach (DataRow row in allContacts.Rows)
            {
                string mobile = ExcelContactHelper.NormalizePhoneNumber(
                    Convert.ToString(row["MobileNumber"]),
                    settings.DefaultCountryCode);

                if (string.IsNullOrEmpty(mobile))
                    continue;

                if (selectedSet.Contains(mobile))
                    selectedCount++;

                string name = Convert.ToString(row["Name"]);
                string status = (statuses != null && statuses.ContainsKey(mobile))
                    ? statuses[mobile]
                    : (selectedSet.Contains(mobile) ? "Selected - Ready" : "Unchecked");

                string whatsappUrl = "https://wa.me/" + mobile;
                if (!string.IsNullOrWhiteSpace(fullWhatsAppText))
                {
                    whatsappUrl += "?text=" + Uri.EscapeDataString(fullWhatsAppText);
                }

                result.Rows.Add(name, mobile, status, whatsappUrl);
            }

            gvRecipients.DataSource = result;
            gvRecipients.DataBind();

            lblRecipientCount.Text = string.Format(
                "Total Contacts: {0} | Selected for Sending: {1}",
                result.Rows.Count,
                selectedCount);
        }

        private List<string> SyncRecipientsFromGrid()
        {
            List<string> existingSelected = Session["SelectedContacts"] as List<string> ?? new List<string>();
            if (gvRecipients.Rows.Count == 0)
            {
                return existingSelected;
            }

            var selectedSet = new HashSet<string>(existingSelected);

            foreach (GridViewRow row in gvRecipients.Rows)
            {
                if (row.RowIndex < 0 || row.RowIndex >= gvRecipients.DataKeys.Count)
                    continue;

                CheckBox chk = row.FindControl("chkSelectRecipient") as CheckBox;
                string mobile = gvRecipients.DataKeys[row.RowIndex].Value.ToString();

                if (chk != null)
                {
                    if (chk.Checked)
                        selectedSet.Add(mobile);
                    else
                        selectedSet.Remove(mobile);
                }
            }

            var updated = new List<string>(selectedSet);
            Session["SelectedContacts"] = updated;
            return updated;
        }

        private List<Tuple<string, string>> ResolveCheckedContacts(List<string> checkedNumbers, string defaultCountryCode)
        {
            var targets = new List<Tuple<string, string>>();
            var nameLookup = new Dictionary<string, string>();

            DataTable allContacts = Session["Contacts"] as DataTable;
            if (allContacts != null)
            {
                foreach (DataRow row in allContacts.Rows)
                {
                    string num = ExcelContactHelper.NormalizePhoneNumber(
                        Convert.ToString(row["MobileNumber"]),
                        defaultCountryCode);

                    if (!string.IsNullOrEmpty(num) && !nameLookup.ContainsKey(num))
                    {
                        nameLookup[num] = Convert.ToString(row["Name"]);
                    }
                }
            }

            foreach (string raw in checkedNumbers)
            {
                string num = ExcelContactHelper.NormalizePhoneNumber(raw, defaultCountryCode);
                if (string.IsNullOrEmpty(num))
                    continue;

                string name = nameLookup.ContainsKey(num) ? nameLookup[num] : num;
                targets.Add(Tuple.Create(name, num));
            }

            return targets;
        }
    }
}
