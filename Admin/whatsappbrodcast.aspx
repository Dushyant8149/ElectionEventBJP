<%@ Page Title="Whatsapp" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" Async="true"
    CodeBehind="whatsappbrodcast.aspx.cs" Inherits="ElectionCampaign.Admin.whatsappbrodcast" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <style>
            .dashboard {
                padding: 20px;
            }

            .welcome {
                background: linear-gradient(135deg, #1e3a5f, #2874a6);
                color: white;
                padding: 30px;
                border-radius: 10px;
                margin-bottom: 25px;
            }

            .welcome h1 {
                font-size: 28px;
                margin-bottom: 10px;
            }

            .welcome p {
                color: #eaf2f8;
            }

            .section-title {
                font-size: 21px;
                color: #1e3a5f;
                margin-bottom: 18px;
            }

            .card-container {
                display: grid;
                grid-template-columns: repeat(3, 1fr);
                gap: 20px;
                margin-bottom: 30px;
            }

            .dashboard-card {
                background: white;
                padding: 22px;
                border-radius: 10px;
                box-shadow: 0 2px 8px rgba(0, 0, 0, .08);
                border-left: 5px solid #2874a6;
            }

            .dashboard-card h3 {
                font-size: 15px;
                color: #777;
            }

            .dashboard-card h2 {
                color: #1e3a5f;
                font-size: 28px;
            }

            .quick-actions {
                display: flex;
                flex-wrap: wrap;
                gap: 15px;
                margin-bottom: 30px;
            }

            .action-button {
                background: #2874a6;
                color: white;
                padding: 11px 20px;
                border: none;
                border-radius: 6px;
                cursor: pointer;
                font-size: 14px;
                margin: 4px 6px 4px 0;
            }

            .action-button:hover {
                background: #1e5b85;
            }

            .activity-box,
            .whatsapp-box {
                background: white;
                padding: 25px;
                border-radius: 10px;
                box-shadow: 0 2px 8px rgba(0, 0, 0, .08);
                margin-bottom: 30px;
            }

            .activity-box p {
                padding: 12px 0;
                border-bottom: 1px solid #eee;
            }

            .whatsapp-input {
                display: block;
                width: 100%;
                padding: 10px 12px;
                border: 1px solid #ccc;
                border-radius: 6px;
                margin: 8px 0 14px;
                box-sizing: border-box;
                font-size: 14px;
            }

            .whatsapp-button {
                background: #25D366;
                color: white;
                padding: 12px 22px;
                border: none;
                border-radius: 6px;
                cursor: pointer;
                margin: 6px 8px 6px 0;
                font-size: 15px;
                font-weight: 600;
            }

            .whatsapp-button:hover {
                background: #128C7E;
            }

            .whatsapp-status {
                display: block;
                margin-top: 12px;
                font-weight: bold;
                white-space: pre-line;
            }

            .status-ok {
                color: #155724;
            }

            .status-error {
                color: #721c24;
            }

            .sub-panel {
                background: #f8fafc;
                border: 1px solid #dce6ed;
                border-radius: 8px;
                padding: 16px;
                margin: 15px 0;
            }

            .sub-panel h3,
            .sub-panel h4 {
                color: #1e3a5f;
                margin-bottom: 10px;
            }

            .form-grid-2 {
                display: grid;
                grid-template-columns: repeat(2, 1fr);
                gap: 12px;
            }

            .field-label {
                display: block;
                font-size: 13px;
                font-weight: 600;
                color: #334e68;
                margin-bottom: 4px;
            }

            .helper-text {
                font-size: 13px;
                color: #52606d;
                margin: 4px 0 10px;
                display: block;
            }

            .badge {
                display: inline-block;
                padding: 4px 10px;
                border-radius: 12px;
                font-size: 12px;
                font-weight: 600;
                margin-left: 8px;
            }

            .badge-ok {
                background: #d4edda;
                color: #155724;
            }

            .badge-warn {
                background: #fff3cd;
                color: #856404;
            }

            .translation-preview {
                display: none;
                background: #f4f8fb;
                border: 1px solid #dce6ed;
                border-radius: 6px;
                padding: 15px;
                margin-top: 15px;
            }

            .grid {
                width: 100%;
                border-collapse: collapse;
                margin-top: 15px;
            }

            .grid th,
            .grid td {
                border: 1px solid #ddd;
                padding: 10px;
                text-align: left;
            }

            .grid th {
                background: #1769aa;
                color: white;
            }

            .inline-row {
                display: flex;
                flex-wrap: wrap;
                gap: 10px;
                align-items: center;
            }

            .inline-row .whatsapp-input {
                width: auto;
                min-width: 200px;
                margin: 0;
            }

            @media(max-width:900px) {

                .card-container,
                .form-grid-2 {
                    grid-template-columns: 1fr;
                }
            }
        </style>
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="dashboard">

            <!-- WELCOME -->

            <div class="welcome">
                <h1>Welcome to SBJP Dashboard!</h1>
                <p>
                    Manage your application and send WhatsApp messages and attachments directly.
                </p>
            </div>


            <!-- DASHBOARD OVERVIEW -->

            <h2 class="section-title">Dashboard Overview</h2>

            <div class="card-container">

                <div class="dashboard-card">
                    <h3>Total Member</h3>
                    <h2>150</h2>
                </div>

                <div class="dashboard-card">
                    <h3>Party Worker</h3>
                    <h2>45</h2>
                </div>

                <div class="dashboard-card">
                    <h3>Party Member</h3>
                    <h2>25</h2>
                </div>

            </div>


            <!-- QUICK ACTIONS -->

            <h2 class="section-title">Quick Actions</h2>

            <div class="quick-actions">

                <asp:Button ID="btnAddUser" runat="server" Text="Add Member" CssClass="action-button" />

                <asp:Button ID="btnViewUsers" runat="server" Text="View Member" CssClass="action-button" />

                <asp:Button ID="btnReports" runat="server" Text="Reports" CssClass="action-button" />

            </div>


            <!-- RECENT ACTIVITY -->

            <h2 class="section-title">Recent Activity</h2>

            <div class="activity-box">
                <p>Welcome to SBJP Application.</p>
                <p>Dashboard is ready to use.</p>
                <p>Manage your users and application activities.</p>
            </div>


            <!-- WHATSAPP FREE + OPTIONAL CLOUD API SECTION -->

            <h2 class="section-title">Send WhatsApp Message &amp; Attachment (Free)</h2>

            <div class="whatsapp-box">

                <!-- 1. IMPORT EXCEL & MANUAL NUMBER SELECTION -->

                <div class="sub-panel">
                    <h3>1. Import Excel Contacts or Enter Number(s) Manually</h3>
                    <span class="helper-text">
                        Upload an Excel file (.xls / .xlsx) with <strong>Name</strong> and <strong>MobileNumber</strong>
                        columns.
                        All valid numbers are automatically selected right away — you can uncheck any contact below
                        before sending.
                    </span>

                    <asp:FileUpload ID="fuHomeExcel" runat="server" CssClass="whatsapp-input" />

                    <asp:Button ID="btnImportExcelHome" runat="server" Text="Import Excel &amp; Select Numbers"
                        CssClass="action-button" OnClick="btnImportExcelHome_Click" />

                    <asp:HyperLink ID="lnkContactManagement" runat="server" NavigateUrl="~/ContactImport.aspx"
                        Text="Open Full Contact Search / Import Page"
                        style="margin-left: 10px; font-weight: 600; color: #1769aa;" />

                    <asp:Label ID="lblHomeImportStatus" runat="server" CssClass="whatsapp-status" />

                    <hr style="margin: 15px 0; border: 0; border-top: 1px solid #dce6ed;" />

                    <span class="helper-text">
                        Enter one number or multiple numbers separated by commas or new lines (Name is optional).
                    </span>

                    <div class="form-grid-2">
                        <div>
                            <label class="field-label" for="<%= txtManualName.ClientID %>">Contact Name
                                (Optional)</label>
                            <asp:TextBox ID="txtManualName" runat="server" CssClass="whatsapp-input"
                                placeholder="Enter contact name (optional)" />
                        </div>
                        <div>
                            <label class="field-label" for="<%= txtManualNumber.ClientID %>">Mobile Number(s)</label>
                            <asp:TextBox ID="txtManualNumber" runat="server" TextMode="MultiLine" Rows="2"
                                CssClass="whatsapp-input" placeholder="e.g. 9876543210, 919876543211" />
                        </div>
                    </div>

                    <asp:Button ID="btnAddManualContact" runat="server" Text="Add Number(s)" CssClass="action-button"
                        OnClick="btnAddManualContact_Click" />

                    <asp:Button ID="btnClearContacts" runat="server" Text="Clear Contact List" CssClass="action-button"
                        style="background: #c82333;" OnClick="btnClearContacts_Click" />

                    <br />

                    <asp:Label ID="lblRecipientCount" runat="server" Font-Bold="true" />

                    <asp:GridView ID="gvRecipients" runat="server" AutoGenerateColumns="False" CssClass="grid"
                        DataKeyNames="MobileNumber" OnRowDataBound="gvRecipients_RowDataBound"
                        OnRowCommand="gvRecipients_RowCommand"
                        EmptyDataText="No contacts added yet. Import an Excel file or enter mobile number(s) manually above.">

                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAllRecipients" runat="server" Text=" Select All"
                                        onclick="toggleAllRecipients(this);" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectRecipient" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="Name" HeaderText="Name" />
                            <asp:BoundField DataField="MobileNumber" HeaderText="Mobile Number" />
                            <asp:BoundField DataField="DeliveryStatus" HeaderText="Status" />

                            <asp:TemplateField HeaderText="Free WhatsApp">
                                <ItemTemplate>
                                    <a href='<%# Eval("WhatsAppUrl") %>' data-mobile='<%# Eval("MobileNumber") %>'
                                        onclick="return openManualWhatsApp(this);" target="_blank" rel="noopener"
                                        style="display:inline-block; background:#25D366; color:#fff; padding:6px 12px; border-radius:4px; text-decoration:none; font-weight:600;">
                                        Open WhatsApp
                                    </a>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkRemoveContact" runat="server" CommandName="RemoveContact"
                                        CommandArgument='<%# Eval("MobileNumber") %>' Text="Remove"
                                        style="color: #c82333; font-weight: 600;" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                    </asp:GridView>
                </div>


                <!-- 2. COMPOSE MESSAGE & ATTACHMENT -->

                <div class="sub-panel">
                    <h3>2. Compose Message &amp; Attachment (Optional)</h3>

                    <label class="field-label" for="<%= txtMessage.ClientID %>">Message Text</label>
                    <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5" CssClass="whatsapp-input"
                        placeholder="Enter your message (optional if sending an attachment only)" />

                    <!-- TRANSLATION BUTTON -->
                    <button type="button" class="action-button" onclick="translateMessage();">
                        Translate into Hindi
                    </button>

                    <!-- TRANSLATION PREVIEW -->
                    <div id="translationPreview" class="translation-preview">

                        <h4>Hindi Translation:</h4>
                        <div id="hindiMessage"></div>

                        <button type="button" class="action-button" onclick="useHindiMessage();">
                            Use Hindi Message
                        </button>

                    </div>

                    <br /><br />

                    <label class="field-label" for="<%= fuAttachment.ClientID %>">Attachment (PDF, Image, Video, Audio,
                        Word, Excel, PowerPoint)</label>
                    <asp:FileUpload ID="fuAttachment" runat="server" CssClass="whatsapp-input" />
                    <span class="helper-text">
                        Supported: .pdf, .jpg, .jpeg, .png, .gif, .mp4, .3gp, .mp3, .aac, .ogg, .doc, .docx, .xls,
                        .xlsx, .ppt, .pptx, .txt (max 25 MB).
                        Click <strong>Prepare Free WhatsApp Links</strong> below after selecting a file to generate a
                        shareable download link for every contact.
                    </span>

                    <asp:Panel ID="pnlActiveAttachment" runat="server" Visible="false"
                        style="background: #e8f5e9; border: 1px solid #a5d6a7; padding: 10px 14px; border-radius: 6px; margin-top: 10px;">
                        <asp:Label ID="lblActiveAttachment" runat="server" Font-Bold="true" style="color: #1b5e20;" />
                        &nbsp;
                        <asp:HyperLink ID="lnkPreviewAttachment" runat="server" Target="_blank" rel="noopener"
                            Text="Download / Verify File" style="color: #1769aa; font-weight: 600; margin-left: 8px;" />
                        &nbsp;
                        <asp:Button ID="btnRemoveAttachment" runat="server" Text="Remove Attachment"
                            CssClass="action-button" style="background: #c82333; padding: 6px 12px; font-size: 12px;"
                            OnClick="btnRemoveAttachment_Click" />
                    </asp:Panel>

                    <asp:HiddenField ID="hdnAttachmentUrl" runat="server" />
                    <asp:HiddenField ID="hdnAttachmentName" runat="server" />
                </div>


                <!-- 3. SEND FREE VIA WHATSAPP -->

                <div class="sub-panel">
                    <h3>3. Send Free via WhatsApp</h3>
                    <span class="helper-text">
                        100% Free using your own WhatsApp Web / WhatsApp App. Click <strong>Prepare Free WhatsApp
                            Links</strong> to attach your message and file link to all selected numbers, or click
                        <strong>Open WhatsApp &amp; Select Contact</strong> to pick a contact directly inside WhatsApp.
                    </span>

                    <asp:Button ID="btnPrepareWhatsApp" runat="server"
                        Text="Prepare Free WhatsApp Links (with Attachment Link)" CssClass="whatsapp-button"
                        OnClick="btnPrepareWhatsApp_Click" />

                    <button type="button" class="whatsapp-button" style="background: #128C7E;"
                        onclick="openWhatsAppContactPicker();">
                        Open WhatsApp &amp; Select Contact
                    </button>

                    <asp:Label ID="lblWhatsAppStatus" runat="server" CssClass="whatsapp-status" />

                    <div id="whatsappPickerStatus" class="whatsapp-status"></div>
                    <a id="whatsappPickerFallback" href="https://wa.me/" target="_blank" rel="noopener"
                        style="display: none; margin-top: 8px; color: #128C7E; font-weight: bold;">
                        Click here to open WhatsApp and select contact
                    </a>
                </div>


                <!-- OPTIONAL: AUTOMATED META CLOUD API -->

                <details class="sub-panel" style="margin-top: 18px;">
                    <summary style="cursor: pointer; font-weight: 600; color: #1e3a5f; font-size: 16px;">
                        Optional: Automated Meta WhatsApp Cloud API (Free for 5 Sandbox Test Numbers / Paid for Live
                        Bulk)
                        <asp:Label ID="lblApiBadge" runat="server" CssClass="badge badge-warn" Text="Not Configured" />
                    </summary>

                    <div style="margin-top: 14px;">
                        <span class="helper-text">
                            If you have Meta WhatsApp Cloud API credentials, you can send messages and media attachments
                            directly from the server without opening WhatsApp manually.
                        </span>

                        <div class="form-grid-2">
                            <div>
                                <label class="field-label" for="<%= txtPhoneNumberId.ClientID %>">Phone Number
                                    ID</label>
                                <asp:TextBox ID="txtPhoneNumberId" runat="server" CssClass="whatsapp-input"
                                    placeholder="e.g. 123456789012345" />
                            </div>
                            <div>
                                <label class="field-label" for="<%= txtAccessToken.ClientID %>">Access Token</label>
                                <asp:TextBox ID="txtAccessToken" runat="server" CssClass="whatsapp-input"
                                    TextMode="Password" placeholder="Paste Meta Graph API Bearer Token" />
                            </div>
                            <div>
                                <label class="field-label" for="<%= txtDefaultCountryCode.ClientID %>">Default Country
                                    Code (for 10-digit numbers)</label>
                                <asp:TextBox ID="txtDefaultCountryCode" runat="server" CssClass="whatsapp-input"
                                    placeholder="91" />
                            </div>
                            <div>
                                <label class="field-label" for="<%= txtApiVersion.ClientID %>">Graph API Version</label>
                                <asp:TextBox ID="txtApiVersion" runat="server" CssClass="whatsapp-input"
                                    placeholder="v21.0" />
                            </div>
                            <div>
                                <label class="field-label" for="<%= txtTemplateName.ClientID %>">Approved Template Name
                                    (Optional)</label>
                                <asp:TextBox ID="txtTemplateName" runat="server" CssClass="whatsapp-input"
                                    placeholder="Leave blank for direct message + attachment" />
                            </div>
                            <div>
                                <label class="field-label" for="<%= txtTemplateLanguage.ClientID %>">Template Language
                                    Code</label>
                                <asp:TextBox ID="txtTemplateLanguage" runat="server" CssClass="whatsapp-input"
                                    Text="en_US" />
                            </div>
                        </div>

                        <asp:Button ID="btnSaveApiSettings" runat="server" Text="Save API Settings"
                            CssClass="action-button" OnClick="btnSaveApiSettings_Click" />

                        <asp:Button ID="btnTestConnection" runat="server" Text="Test WhatsApp Connection"
                            CssClass="action-button" OnClick="btnTestConnection_Click" />

                        <asp:Button ID="btnSendWhatsApp" runat="server" Text="Send Automatically via Meta Cloud API"
                            CssClass="whatsapp-button" OnClick="btnSendWhatsApp_Click" />

                        <asp:Label ID="lblApiStatus" runat="server" CssClass="whatsapp-status" />
                    </div>
                </details>

            </div>

        </div>

    </asp:Content>
    <asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">











        <!-- JAVASCRIPT -->

        <script type="text/javascript">

            function getMessageTextbox() {
                return document.getElementById('<%= txtMessage.ClientID %>');
            }

            function buildComposedWhatsAppText() {
                var messageInput = getMessageTextbox();
                var message = messageInput ? messageInput.value.trim() : "";
                var hdnUrl = document.getElementById('<%= hdnAttachmentUrl.ClientID %>');
                var hdnName = document.getElementById('<%= hdnAttachmentName.ClientID %>');
                var attachUrl = hdnUrl ? hdnUrl.value.trim() : "";
                var attachName = hdnName ? hdnName.value.trim() : "";

                if (attachUrl) {
                    var label = attachName ? "Attachment (" + attachName + "): " : "Attachment: ";
                    return message ? (message + "\n\n" + label + attachUrl) : (label + attachUrl);
                }

                return message;
            }

            function openManualWhatsApp(anchor, mobileNumber) {
                var targetMobile = mobileNumber || (anchor ? anchor.getAttribute("data-mobile") : "") || "";
                var fullText = buildComposedWhatsAppText();
                var url = "https://wa.me/" + encodeURIComponent(targetMobile);

                if (fullText) {
                    url += "?text=" + encodeURIComponent(fullText);
                }

                anchor.href = url;
                anchor.textContent = "Opened (Re-open)";
                anchor.style.background = "#128C7E";

                var row = anchor.closest ? anchor.closest("tr") : null;
                if (row && row.cells && row.cells.length > 3) {
                    row.cells[3].textContent = "Opened in WhatsApp";
                }

                return true;
            }

            async function openWhatsAppContactPicker() {
                var fileInput = document.getElementById('<%= fuAttachment.ClientID %>');
                var statusEl = document.getElementById("whatsappPickerStatus");
                var fallbackEl = document.getElementById("whatsappPickerFallback");

                var fullText = buildComposedWhatsAppText();
                var file = (fileInput && fileInput.files && fileInput.files.length > 0)
                    ? fileInput.files[0]
                    : null;

                var whatsappUrl = fullText
                    ? "https://wa.me/?text=" + encodeURIComponent(fullText)
                    : "https://wa.me/";

                if (fallbackEl) {
                    fallbackEl.href = whatsappUrl;
                    fallbackEl.style.display = "none";
                }

                if (file && navigator.share && navigator.canShare) {
                    try {
                        if (navigator.canShare({ files: [file] })) {
                            if (statusEl) {
                                statusEl.textContent = "Opening share sheet — choose WhatsApp and select your contact...";
                                statusEl.className = "whatsapp-status status-ok";
                            }

                            await navigator.share({
                                title: "WhatsApp Message",
                                text: fullText,
                                files: [file]
                            });

                            if (statusEl) {
                                statusEl.textContent = "Share completed.";
                            }
                            return;
                        }
                    }
                    catch (err) {
                        if (err && err.name === "AbortError") {
                            if (statusEl) {
                                statusEl.textContent = "Share cancelled.";
                                statusEl.className = "whatsapp-status status-error";
                            }
                            return;
                        }
                    }
                }

                var opened = window.open(whatsappUrl, "_blank", "noopener");
                if (opened) {
                    if (statusEl) {
                        var hdnUrl = document.getElementById('<%= hdnAttachmentUrl.ClientID %>');
                        var hasPreparedLink = hdnUrl && hdnUrl.value.trim().length > 0;
                        if (file && !hasPreparedLink) {
                            statusEl.textContent = "WhatsApp opened for contact selection. Tip: click 'Prepare Free WhatsApp Links' first to include your attachment's download link in the message.";
                        } else {
                            statusEl.textContent = "WhatsApp opened — select your contact(s) inside WhatsApp to send.";
                        }
                        statusEl.className = "whatsapp-status status-ok";
                    }
                }
                else {
                    if (statusEl) {
                        statusEl.textContent = "Popup blocked by browser. Click the link below to open WhatsApp and select contact:";
                        statusEl.className = "whatsapp-status status-error";
                    }
                    if (fallbackEl) {
                        fallbackEl.style.display = "inline-block";
                    }
                }
            }

            function toggleAllRecipients(source) {
                var grid = document.getElementById('<%= gvRecipients.ClientID %>');
                if (!grid) {
                    return;
                }

                var inputs = grid.getElementsByTagName('input');
                for (var i = 0; i < inputs.length; i++) {
                    if (inputs[i].type === 'checkbox' && inputs[i] !== source) {
                        inputs[i].checked = source.checked;
                    }
                }
            }

            async function translateMessage() {
                var messageInput = getMessageTextbox();
                if (!(messageInput instanceof HTMLTextAreaElement)) {
                    alert("Message textbox not found.");
                    return;
                }

                var message = messageInput.value.trim();
                if (!message) {
                    alert("Please enter a message.");
                    return;
                }

                var preview = document.getElementById("translationPreview");
                var hindiDiv = document.getElementById("hindiMessage");
                if (!preview || !hindiDiv) {
                    alert("Translation elements not found.");
                    return;
                }

                preview.style.display = "none";

                try {
                    var url =
                        "https://translate.googleapis.com/translate_a/single" +
                        "?client=gtx&sl=auto&tl=hi&dt=t&q=" +
                        encodeURIComponent(message);

                    var response = await fetch(url);
                    if (!response.ok) {
                        throw new Error("Translation failed.");
                    }

                    var data = await response.json();
                    var segments = data[0];
                    var hindi = "";

                    for (var i = 0; i < segments.length; i++) {
                        hindi += segments[i][0] || "";
                    }

                    if (!hindi.trim()) {
                        throw new Error("Translation is empty.");
                    }

                    hindiDiv.textContent = hindi;
                    preview.style.display = "block";
                }
                catch (error) {
                    alert("Translation error: " + String(error));
                }
            }

            function useHindiMessage() {
                var hindiDiv = document.getElementById("hindiMessage");
                var messageInput = getMessageTextbox();

                if (!hindiDiv || !(messageInput instanceof HTMLTextAreaElement)) {
                    alert("Message elements not found.");
                    return;
                }

                messageInput.value = hindiDiv.textContent || "";
                alert("Hindi message selected successfully.");
            }

        </script>

    </asp:Content>