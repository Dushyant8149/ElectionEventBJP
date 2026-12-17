using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ElectionCampaign.Services;

namespace ElectionCampaign.Admin
{
    public partial class whatsappbrodcast : System.Web.UI.Page
    {
        private const string BroadcastStatusesSessionKey = "WhatsAppBroadcastStatuses";
        private const string BroadcastAttachmentSessionKey = "CurrentAttachment";
        private const int MaxAttachmentBytes = 25 * 1024 * 1024;

        private sealed class EventRecipientItem
        {
            public string FullName { get; set; }
            public string Post { get; set; }
            public string DisplayMobile { get; set; }
            public string MobileNumber { get; set; }
            public string District { get; set; }
            public string DeliveryStatus { get; set; }
            public string StatusCssClass { get; set; }
            public string WhatsAppUrl { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove(BroadcastStatusesSessionKey);
                PopulateApiSettingsFields();
                RefreshAttachmentUi();
                LoadEventsAndBindUsers((Request.QueryString["eventId"] ?? string.Empty).Trim());
            }
        }

        protected void ddlBroadcastEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session.Remove(BroadcastStatusesSessionKey);
            HideStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus);
            BindSelectedEventUsers(ddlBroadcastEvent.SelectedValue, null);
        }

        protected void btnRemoveAttachment_Click(object sender, EventArgs e)
        {
            Session.Remove(BroadcastAttachmentSessionKey);
            RefreshAttachmentUi();
            BindSelectedEventUsers(ddlBroadcastEvent.SelectedValue, null);
            ShowStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus, "Attachment removed.", "status-ok");
        }

        protected void btnSaveApiSettings_Click(object sender, EventArgs e)
        {
            WhatsAppSettings settings = BuildSettingsFromForm();

            if (string.IsNullOrWhiteSpace(settings.PhoneNumberId) ||
                string.IsNullOrWhiteSpace(settings.AccessToken))
            {
                ShowStatusBanner(pnlApiStatus, lblApiStatus, "Please enter both Phone Number ID and Access Token.", "status-error");
                UpdateApiBadge(settings);
                waApiDetails.Attributes["open"] = "open";
                return;
            }

            WhatsAppCloudService.SaveSettings(settings);
            UpdateApiBadge(settings);
            txtAccessToken.Attributes["placeholder"] = "Token saved (leave blank to keep existing)";
            waApiDetails.Attributes["open"] = "open";
            ShowStatusBanner(pnlApiStatus, lblApiStatus, "WhatsApp Cloud API settings saved successfully.", "status-ok");
        }

        protected void btnTestConnection_Click(object sender, EventArgs e)
        {
            waApiDetails.Attributes["open"] = "open";

            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                WhatsAppSettings settings = BuildSettingsFromForm();
                var service = new WhatsAppCloudService();
                Tuple<bool, string> testResult = await service.TestConnectionAsync(settings);

                ShowStatusBanner(
                    pnlApiStatus,
                    lblApiStatus,
                    testResult.Item2,
                    testResult.Item1 ? "status-ok" : "status-error");

                if (testResult.Item1)
                {
                    WhatsAppCloudService.SaveSettings(settings);
                }

                UpdateApiBadge(settings);
            }));
        }

        protected void btnSendBroadcast_Click(object sender, EventArgs e)
        {
            HideStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus);

            string selectedEventId = (ddlBroadcastEvent.SelectedValue ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(selectedEventId))
            {
                ShowStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus, "Please select an event first.", "status-error");
                BindSelectedEventUsers(selectedEventId, null);
                return;
            }

            HashSet<string> checkedMobiles = GetCheckedMobilesFromGrid();
            List<EventRecipientItem> recipients = LoadEventRecipients(selectedEventId, null)
                .Where(u => checkedMobiles.Count == 0 || checkedMobiles.Contains(u.MobileNumber))
                .ToList();

            if (checkedMobiles.Count == 0)
            {
                ShowStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus, "Please select at least one registered user for this event.", "status-error");
                BindSelectedEventUsers(selectedEventId, checkedMobiles);
                return;
            }

            string message = (txtMessage.Text ?? string.Empty).Trim();
            string templateName = (txtTemplateName.Text ?? string.Empty).Trim();
            string templateLanguage = string.IsNullOrWhiteSpace(txtTemplateLanguage.Text) ? "en_US" : txtTemplateLanguage.Text.Trim();

            byte[] attachmentBytes = null;
            string attachmentName = null;
            string attachmentContentType = null;

            if (fuAttachment.HasFile)
            {
                if (fuAttachment.PostedFile.ContentLength > MaxAttachmentBytes)
                {
                    ShowStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus, "Maximum document size is 25 MB.", "status-error");
                    BindSelectedEventUsers(selectedEventId, checkedMobiles);
                    return;
                }

                try
                {
                    attachmentName = fuAttachment.FileName;
                    attachmentContentType = fuAttachment.PostedFile.ContentType;
                    using (var ms = new MemoryStream())
                    {
                        fuAttachment.PostedFile.InputStream.CopyTo(ms);
                        attachmentBytes = ms.ToArray();
                    }

                    StoredAttachmentInfo saved = AttachmentStorageHelper.SaveAttachment(attachmentBytes, attachmentName);
                    Session[BroadcastAttachmentSessionKey] = saved;
                    RefreshAttachmentUi();
                }
                catch (Exception ex)
                {
                    ShowStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus, "Attachment error: " + Server.HtmlEncode(ex.Message), "status-error");
                    BindSelectedEventUsers(selectedEventId, checkedMobiles);
                    return;
                }
            }
            else
            {
                StoredAttachmentInfo activeAttachment = Session[BroadcastAttachmentSessionKey] as StoredAttachmentInfo;
                if (activeAttachment != null && !string.IsNullOrWhiteSpace(activeAttachment.StoredFileName))
                {
                    string filePath = Path.Combine(AttachmentStorageHelper.GetStorageDirectory(), activeAttachment.StoredFileName);
                    if (File.Exists(filePath))
                    {
                        attachmentBytes = File.ReadAllBytes(filePath);
                        attachmentName = activeAttachment.OriginalFileName;
                        attachmentContentType = activeAttachment.ContentType;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(message) && attachmentBytes == null && string.IsNullOrWhiteSpace(templateName))
            {
                ShowStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus, "Please enter a custom message or attach a document.", "status-error");
                BindSelectedEventUsers(selectedEventId, checkedMobiles);
                return;
            }

            WhatsAppSettings settings = BuildSettingsFromForm();
            UpdateApiBadge(settings);

            if (!settings.IsConfigured)
            {
                var fallbackStatuses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (EventRecipientItem item in recipients)
                {
                    fallbackStatuses[item.MobileNumber] = "Ready (WhatsApp Web)";
                }
                Session[BroadcastStatusesSessionKey] = fallbackStatuses;
                BindSelectedEventUsers(selectedEventId, checkedMobiles);

                ShowStatusBanner(
                    pnlWhatsAppStatus,
                    lblWhatsAppStatus,
                    string.Format(
                        "Message prepared for {0} registered user(s). To deliver automatically in one click without opening WhatsApp Web, configure Phone Number ID & Access Token under 'WhatsApp Cloud API Settings' below — or use the WhatsApp button on any row.",
                        recipients.Count),
                    "status-warn");
                return;
            }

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
                        ShowStatusBanner(
                            pnlWhatsAppStatus,
                            lblWhatsAppStatus,
                            "Document upload failed: " + uploadedMedia.ErrorMessage,
                            "status-error");
                        BindSelectedEventUsers(selectedEventId, checkedMobiles);
                        return;
                    }
                }

                var statuses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                int sentCount = 0;
                int failedCount = 0;

                foreach (EventRecipientItem target in recipients)
                {
                    WhatsAppSendResult sendResult = await service.SendMessageAsync(
                        settings,
                        target.FullName,
                        target.MobileNumber,
                        message,
                        uploadedMedia,
                        templateName,
                        templateLanguage);

                    statuses[target.MobileNumber] = sendResult.StatusText;
                    if (sendResult.Success)
                        sentCount++;
                    else
                        failedCount++;
                }

                Session[BroadcastStatusesSessionKey] = statuses;
                BindSelectedEventUsers(selectedEventId, checkedMobiles);

                ShowStatusBanner(
                    pnlWhatsAppStatus,
                    lblWhatsAppStatus,
                    string.Format("Broadcast completed! Delivered: {0} | Failed: {1}", sentCount, failedCount),
                    failedCount == 0 ? "status-ok" : "status-error");
            }));
        }

        protected void gvEventUsers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            CheckBox chk = e.Row.FindControl("chkSelectRecipient") as CheckBox;
            object key = gvEventUsers.DataKeys[e.Row.RowIndex] != null
                ? gvEventUsers.DataKeys[e.Row.RowIndex].Value
                : null;

            HashSet<string> preservedChecked = ViewState["CheckedMobiles"] as HashSet<string>;
            if (chk != null && key != null && preservedChecked != null)
            {
                chk.Checked = preservedChecked.Contains(Convert.ToString(key));
            }
        }

        private void LoadEventsAndBindUsers(string requestedEventId)
        {
            ddlBroadcastEvent.Items.Clear();

            try
            {
                string cs = RegistrationCatalogHelper.GetConnectionString();
                RegistrationCatalogResult catalog = RegistrationCatalogHelper.LoadCatalog(cs);

                if (catalog.Events.Count == 0)
                {
                    ddlBroadcastEvent.Items.Add(new ListItem("-- No Events Available --", ""));
                    BindSelectedEventUsers(string.Empty, null);
                    return;
                }

                foreach (RegistrationEventSummary ev in catalog.Events)
                {
                    ddlBroadcastEvent.Items.Add(new ListItem(
                        ev.EventName + " (" + ev.RegistrationCount + ")",
                        ev.EventId));
                }

                string selectedId = !string.IsNullOrEmpty(requestedEventId) && ddlBroadcastEvent.Items.FindByValue(requestedEventId) != null
                    ? requestedEventId
                    : catalog.Events[0].EventId;

                ddlBroadcastEvent.SelectedValue = selectedId;
                BindSelectedEventUsers(selectedId, null, catalog);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("WhatsApp LoadEvents Error: " + ex);
                ddlBroadcastEvent.Items.Add(new ListItem("-- Unable to Load Events --", ""));
                ShowStatusBanner(pnlWhatsAppStatus, lblWhatsAppStatus, "Unable to load events. Please check the database connection.", "status-error");
                BindSelectedEventUsers(string.Empty, null);
            }
        }

        private void BindSelectedEventUsers(string selectedEventId, HashSet<string> preservedChecked, RegistrationCatalogResult preloadedCatalog = null)
        {
            ViewState["CheckedMobiles"] = preservedChecked;

            if (string.IsNullOrWhiteSpace(selectedEventId))
            {
                litEventDate.Text = "-";
                litEventLocation.Text = "-";
                litEventState.Text = "-";
                litEventUserCount.Text = "0";
                gvEventUsers.DataSource = new List<EventRecipientItem>();
                gvEventUsers.DataBind();
                lblRecipientCount.Text = "Selected: 0 of 0 users";
                return;
            }

            RegistrationCatalogResult catalog = preloadedCatalog ??
                RegistrationCatalogHelper.LoadCatalog(RegistrationCatalogHelper.GetConnectionString());

            RegistrationEventSummary ev = catalog.Events.FirstOrDefault(
                x => string.Equals(x.EventId, selectedEventId, StringComparison.OrdinalIgnoreCase));

            if (ev != null)
            {
                litEventDate.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(ev.EventDateDisplay) ? "-" : ev.EventDateDisplay);
                litEventLocation.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(ev.Location) ? "-" : ev.Location);
                litEventState.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(ev.State) ? "-" : ev.State);
                litEventUserCount.Text = ev.RegistrationCount.ToString();
            }

            List<EventRecipientItem> recipients = LoadEventRecipients(selectedEventId, catalog);
            gvEventUsers.DataSource = recipients;
            gvEventUsers.DataBind();

            int checkedCount = preservedChecked != null
                ? recipients.Count(r => preservedChecked.Contains(r.MobileNumber))
                : recipients.Count;

            lblRecipientCount.Text = string.Format("Selected: {0} of {1} users", checkedCount, recipients.Count);
        }

        private List<EventRecipientItem> LoadEventRecipients(string selectedEventId, RegistrationCatalogResult preloadedCatalog)
        {
            var items = new List<EventRecipientItem>();
            if (string.IsNullOrWhiteSpace(selectedEventId))
                return items;

            RegistrationCatalogResult catalog = preloadedCatalog ??
                RegistrationCatalogHelper.LoadCatalog(RegistrationCatalogHelper.GetConnectionString());

            WhatsAppSettings settings = WhatsAppCloudService.LoadSettings();
            var statuses = Session[BroadcastStatusesSessionKey] as Dictionary<string, string>;
            string fullWhatsAppText = BuildWhatsAppTextWithAttachment(txtMessage.Text);
            var seenMobiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            IEnumerable<RegistrationMemberRecord> eventUsers = catalog.Registrations
                .Where(r => string.Equals(r.EventId, selectedEventId, StringComparison.OrdinalIgnoreCase));

            foreach (RegistrationMemberRecord user in eventUsers)
            {
                string normalizedMobile = ExcelContactHelper.NormalizePhoneNumber(user.Mobile, settings.DefaultCountryCode);
                if (string.IsNullOrEmpty(normalizedMobile) || !seenMobiles.Add(normalizedMobile))
                    continue;

                string status = (statuses != null && statuses.ContainsKey(normalizedMobile))
                    ? statuses[normalizedMobile]
                    : "Ready";

                string statusClass = "wa-delivery-badge";
                if (status.StartsWith("Sent", StringComparison.OrdinalIgnoreCase))
                    statusClass += " sent";
                else if (status.StartsWith("Failed", StringComparison.OrdinalIgnoreCase))
                    statusClass += " failed";

                string whatsappUrl = "https://wa.me/" + normalizedMobile;
                if (!string.IsNullOrWhiteSpace(fullWhatsAppText))
                    whatsappUrl += "?text=" + Uri.EscapeDataString(fullWhatsAppText);

                items.Add(new EventRecipientItem
                {
                    FullName = string.IsNullOrWhiteSpace(user.FullName) ? "-" : user.FullName,
                    Post = string.IsNullOrWhiteSpace(user.Post) ? "-" : user.Post,
                    DisplayMobile = string.IsNullOrWhiteSpace(user.Mobile) ? normalizedMobile : user.Mobile,
                    MobileNumber = normalizedMobile,
                    District = string.IsNullOrWhiteSpace(user.District) ? "-" : user.District,
                    DeliveryStatus = status,
                    StatusCssClass = statusClass,
                    WhatsAppUrl = whatsappUrl
                });
            }

            return items;
        }

        private HashSet<string> GetCheckedMobilesFromGrid()
        {
            var checkedSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (GridViewRow row in gvEventUsers.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow || row.RowIndex >= gvEventUsers.DataKeys.Count)
                    continue;

                CheckBox chk = row.FindControl("chkSelectRecipient") as CheckBox;
                object key = gvEventUsers.DataKeys[row.RowIndex].Value;
                if (chk != null && chk.Checked && key != null)
                {
                    checkedSet.Add(Convert.ToString(key));
                }
            }
            return checkedSet;
        }

        private void PopulateApiSettingsFields()
        {
            WhatsAppSettings settings = WhatsAppCloudService.LoadSettings();

            txtPhoneNumberId.Text = settings.PhoneNumberId;
            txtDefaultCountryCode.Text = string.IsNullOrWhiteSpace(settings.DefaultCountryCode) ? "91" : settings.DefaultCountryCode;
            txtApiVersion.Text = string.IsNullOrWhiteSpace(settings.ApiVersion) ? "v21.0" : settings.ApiVersion;

            if (!string.IsNullOrWhiteSpace(settings.AccessToken))
            {
                txtAccessToken.Attributes["placeholder"] = "Token saved (leave blank to keep existing)";
            }

            UpdateApiBadge(settings);
        }

        private void UpdateApiBadge(WhatsAppSettings settings)
        {
            if (settings != null && settings.IsConfigured)
            {
                lblApiBadge.Text = "API Connected (" + settings.PhoneNumberId + ")";
                lblApiBadge.CssClass = "wa-api-pill connected";
            }
            else
            {
                lblApiBadge.Text = "API Not Configured";
                lblApiBadge.CssClass = "wa-api-pill";
            }
        }

        private WhatsAppSettings BuildSettingsFromForm()
        {
            WhatsAppSettings existing = WhatsAppCloudService.LoadSettings();
            string phoneId = (txtPhoneNumberId.Text ?? string.Empty).Trim();
            string tokenInput = (txtAccessToken.Text ?? string.Empty).Trim();
            string countryCode = ExcelContactHelper.GetDigitsOnly((txtDefaultCountryCode.Text ?? string.Empty).Trim());
            string apiVersion = (txtApiVersion.Text ?? string.Empty).Trim();

            return new WhatsAppSettings
            {
                PhoneNumberId = string.IsNullOrEmpty(phoneId) ? existing.PhoneNumberId : phoneId,
                AccessToken = string.IsNullOrEmpty(tokenInput) ? existing.AccessToken : tokenInput,
                DefaultCountryCode = string.IsNullOrEmpty(countryCode) ? (string.IsNullOrEmpty(existing.DefaultCountryCode) ? "91" : existing.DefaultCountryCode) : countryCode,
                ApiVersion = string.IsNullOrEmpty(apiVersion) ? (string.IsNullOrEmpty(existing.ApiVersion) ? "v21.0" : existing.ApiVersion) : apiVersion
            };
        }

        private void RefreshAttachmentUi()
        {
            StoredAttachmentInfo attachment = Session[BroadcastAttachmentSessionKey] as StoredAttachmentInfo;
            if (attachment != null && !string.IsNullOrWhiteSpace(attachment.Id))
            {
                string downloadUrl = AttachmentStorageHelper.BuildDownloadUrl(Request, attachment.Id);
                double sizeKb = Math.Round(attachment.FileSizeBytes / 1024.0, 1);

                pnlActiveAttachment.Visible = true;
                lblActiveAttachment.Text = Server.HtmlEncode(string.Format("Attached: {0} ({1} KB)", attachment.OriginalFileName, sizeKb));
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
            StoredAttachmentInfo attachment = Session[BroadcastAttachmentSessionKey] as StoredAttachmentInfo;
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

        private static void ShowStatusBanner(Panel panel, Label label, string text, string statusClass)
        {
            panel.Visible = true;
            panel.CssClass = "wa-status-banner " + statusClass;
            label.Text = HttpUtility.HtmlEncode(text);
        }

        private static void HideStatusBanner(Panel panel, Label label)
        {
            panel.Visible = false;
            label.Text = string.Empty;
        }
    }
}
