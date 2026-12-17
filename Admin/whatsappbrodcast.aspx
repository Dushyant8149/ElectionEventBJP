<%@ Page Title="WhatsApp Broadcast" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" Async="true"
    CodeBehind="whatsappbrodcast.aspx.cs" Inherits="ElectionCampaign.Admin.whatsappbrodcast" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet"
        href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/events.css?v=20261210") %>" rel="stylesheet" />
    <style>
        .whatsapp-broadcast-page {
            width: 100%;
            max-width: 1700px;
            margin: 0 auto;
            padding: 22px 26px 36px;
            color: #0f172a;
        }

        .reg-header {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: space-between;
            gap: 16px;
            margin-bottom: 20px;
        }

        .reg-header h2 {
            margin: 0 0 5px;
            font-size: 25px;
            font-weight: 800;
            color: #0f172a;
            letter-spacing: -0.35px;
        }

        .reg-header p {
            margin: 0;
            color: #475569;
            font-size: 13px;
            font-weight: 500;
        }

        .wa-api-pill {
            display: inline-flex;
            align-items: center;
            gap: 7px;
            padding: 7px 14px;
            border-radius: 999px;
            font-size: 12.5px;
            font-weight: 700;
            border: 1px solid #fed7aa;
            background: #fff7ed;
            color: #9a3412;
        }

        .wa-api-pill.connected {
            border-color: #bbf7d0;
            background: #dcfce7;
            color: #15803d;
        }

        .wa-event-selector-card {
            background: #ffffff;
            border: 1px solid #cbd5e1;
            border-left: 5px solid #f45100;
            border-radius: 12px;
            padding: 18px 20px;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(15, 23, 42, .05);
        }

        .wa-event-selector-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            justify-content: space-between;
            gap: 16px;
        }

        .wa-event-select-group {
            flex: 1 1 360px;
            min-width: 240px;
        }

        .wa-field-label {
            display: block;
            margin-bottom: 6px;
            font-size: 13px;
            font-weight: 700;
            color: #1e293b;
        }

        .wa-input,
        .wa-select,
        .wa-textarea {
            width: 100%;
            padding: 10px 13px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            background: #ffffff;
            color: #0f172a;
            font-family: inherit;
            font-size: 13.5px;
            font-weight: 600;
            outline: none;
            box-sizing: border-box;
            transition: border-color .16s ease, box-shadow .16s ease;
        }

        .wa-textarea {
            min-height: 140px;
            resize: vertical;
            font-weight: 500;
            line-height: 1.55;
        }

        .wa-input:focus,
        .wa-select:focus,
        .wa-textarea:focus {
            border-color: #f45100;
            box-shadow: 0 0 0 3px rgba(244, 81, 0, .14);
        }

        .wa-event-meta {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 8px;
        }

        .wa-meta-pill {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 6px 12px;
            border-radius: 999px;
            border: 1px solid #e2e8f0;
            background: #f8fafc;
            color: #334155;
            font-size: 12.5px;
            font-weight: 700;
            white-space: nowrap;
        }

        .wa-count-pill {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 7px 15px;
            border-radius: 999px;
            background: #f45100;
            color: #ffffff;
            font-size: 13px;
            font-weight: 800;
            white-space: nowrap;
        }

        .wa-workspace {
            display: grid;
            grid-template-columns: minmax(340px, 440px) minmax(0, 1fr);
            gap: 20px;
            align-items: start;
        }

        .reg-panel {
            background: #ffffff;
            border: 1px solid #cbd5e1;
            border-radius: 12px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(15, 23, 42, .05);
        }

        .reg-panel-header {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 16px;
        }

        .reg-panel-header h4 {
            margin: 0 0 3px;
            font-size: 17px;
            font-weight: 800;
            color: #0f172a;
        }

        .reg-panel-header p {
            margin: 0;
            font-size: 12.5px;
            color: #475569;
        }

        .wa-form-group {
            margin-bottom: 16px;
        }

        .wa-helper-text {
            display: block;
            margin-top: 6px;
            font-size: 12px;
            color: #64748b;
            line-height: 1.45;
        }

        .wa-attachment-card {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: space-between;
            gap: 8px;
            margin-top: 10px;
            padding: 10px 12px;
            border-radius: 9px;
            border: 1px solid #bbf7d0;
            background: #f0fdf4;
            color: #166534;
            font-size: 12.5px;
            font-weight: 700;
        }

        .wa-attachment-actions {
            display: inline-flex;
            align-items: center;
            gap: 8px;
        }

        .wa-remove-attach-btn {
            padding: 4px 10px;
            border: 1px solid #fecaca;
            border-radius: 7px;
            background: #fef2f2;
            color: #b91c1c;
            font-size: 12px;
            font-weight: 700;
            cursor: pointer;
        }

        .wa-send-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            width: 100%;
            min-height: 44px;
            padding: 11px 20px;
            border: 0;
            border-radius: 10px;
            background: linear-gradient(100deg, #f45100, #ff6900);
            color: #ffffff;
            font-family: inherit;
            font-size: 14px;
            font-weight: 800;
            cursor: pointer;
            box-shadow: 0 4px 14px rgba(244, 81, 0, .25);
            transition: filter .16s ease, transform .16s ease;
        }

        .wa-send-btn:hover {
            filter: brightness(.95);
            transform: translateY(-1px);
        }

        .wa-status-banner {
            margin-top: 14px;
            padding: 11px 14px;
            border-radius: 9px;
            font-size: 13px;
            font-weight: 600;
            line-height: 1.5;
            white-space: pre-line;
        }

        .wa-status-banner.status-ok {
            background: #f0fdf4;
            border: 1px solid #bbf7d0;
            color: #166534;
        }

        .wa-status-banner.status-error {
            background: #fef2f2;
            border: 1px solid #fecaca;
            color: #b91c1c;
        }

        .wa-status-banner.status-warn {
            background: #fff7ed;
            border: 1px solid #fed7aa;
            color: #9a3412;
        }

        .wa-search-wrap {
            position: relative;
            flex: 0 1 280px;
            min-width: 200px;
        }

        .wa-search-wrap i {
            position: absolute;
            left: 13px;
            top: 50%;
            transform: translateY(-50%);
            color: #9a5a31;
            font-size: 14px;
        }

        .wa-search-input {
            width: 100%;
            height: 39px;
            padding: 0 12px 0 36px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            background: #ffffff;
            color: #0f172a;
            font-size: 13px;
            font-weight: 600;
            outline: none;
        }

        .wa-search-input:focus {
            border-color: #f45100;
            box-shadow: 0 0 0 3px rgba(244, 81, 0, .14);
        }

        .wa-user-name {
            font-weight: 700;
            color: #0f172a;
        }

        .wa-delivery-badge {
            display: inline-flex;
            align-items: center;
            padding: 4px 10px;
            border-radius: 999px;
            font-size: 11.5px;
            font-weight: 700;
            white-space: nowrap;
            background: #fff7ed;
            color: #c2410c;
            border: 1px solid #fed7aa;
        }

        .wa-delivery-badge.sent {
            background: #dcfce7;
            color: #15803d;
            border-color: #bbf7d0;
        }

        .wa-delivery-badge.failed {
            background: #fef2f2;
            color: #b91c1c;
            border-color: #fecaca;
        }

        .wa-open-link {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 5px 11px;
            border-radius: 7px;
            border: 1px solid #bbf7d0;
            background: #f0fdf4;
            color: #15803d !important;
            font-size: 12px;
            font-weight: 700;
            text-decoration: none !important;
            white-space: nowrap;
        }

        .wa-open-link:hover {
            background: #16a34a;
            border-color: #16a34a;
            color: #ffffff !important;
        }

        .wa-api-details {
            margin-top: 18px;
            padding-top: 14px;
            border-top: 1px solid #e2e8f0;
        }

        .wa-api-details summary {
            cursor: pointer;
            font-size: 13px;
            font-weight: 700;
            color: #475569;
            user-select: none;
        }

        .wa-api-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 10px;
            margin-top: 12px;
        }

        .wa-api-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin-top: 12px;
        }

        .wa-secondary-btn {
            padding: 8px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            background: #f8fafc;
            color: #1e293b;
            font-size: 12.5px;
            font-weight: 700;
            cursor: pointer;
        }

        .wa-secondary-btn:hover {
            background: #fff7ed;
            border-color: #f45100;
            color: #c2410c;
        }

        .reg-table-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            padding-top: 12px;
            font-size: 12.5px;
            font-weight: 700;
            color: #334155;
        }

        #waRecipientsTable tbody tr:nth-child(even) td {
            background: #f8fafc;
        }

        #waRecipientsTable tbody tr:hover td {
            background: #fff7ed;
        }

        @media (max-width: 1080px) {
            .wa-workspace {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 700px) {
            .whatsapp-broadcast-page {
                padding: 16px 12px 26px;
            }

            .wa-api-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="whatsapp-broadcast-page">
        <div class="reg-header">
            <div>
                <h2>WhatsApp Broadcast</h2>
                <p>Select an event, write a custom message or attach a document, and send it to all registered users in one click.</p>
            </div>
            <asp:Label ID="lblApiBadge" runat="server" CssClass="wa-api-pill" Text="API Not Configured" />
        </div>

        <!-- SELECT EVENT CARD -->
        <section class="wa-event-selector-card">
            <div class="wa-event-selector-row">
                <div class="wa-event-select-group">
                    <label class="wa-field-label" for="ddlBroadcastEvent">Select Event</label>
                    <asp:DropDownList ID="ddlBroadcastEvent" runat="server" ClientIDMode="Static"
                        CssClass="wa-select" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlBroadcastEvent_SelectedIndexChanged" />
                </div>

                <asp:Panel ID="pnlSelectedEventMeta" runat="server" CssClass="wa-event-meta">
                    <span class="wa-meta-pill">
                        <i class="bi bi-calendar3"></i>
                        <asp:Literal ID="litEventDate" runat="server" Text="-" />
                    </span>
                    <span class="wa-meta-pill">
                        <i class="bi bi-geo-alt"></i>
                        <asp:Literal ID="litEventLocation" runat="server" Text="-" />
                    </span>
                    <span class="wa-meta-pill">
                        <i class="bi bi-map"></i>
                        <asp:Literal ID="litEventState" runat="server" Text="-" />
                    </span>
                    <span class="wa-count-pill">
                        <i class="bi bi-people-fill"></i>
                        <asp:Literal ID="litEventUserCount" runat="server" Text="0" />
                        <span>Registered</span>
                    </span>
                </asp:Panel>
            </div>
        </section>

        <div class="wa-workspace">
            <!-- COMPOSE & SEND CARD -->
            <section class="reg-panel">
                <div class="reg-panel-header">
                    <div>
                        <h4>Compose Message &amp; Attachment</h4>
                        <p>Your message and attached document will be sent to all selected event users.</p>
                    </div>
                </div>

                <div class="wa-form-group">
                    <label class="wa-field-label" for="<%= txtMessage.ClientID %>">Custom Message</label>
                    <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5"
                        CssClass="wa-textarea"
                        placeholder="Write your custom WhatsApp message here..." />
                </div>

                <div class="wa-form-group">
                    <label class="wa-field-label" for="<%= fuAttachment.ClientID %>">Attach Document (Optional)</label>
                    <asp:FileUpload ID="fuAttachment" runat="server" CssClass="wa-input" />
                    <span class="wa-helper-text">
                        Supported formats: PDF, DOC, DOCX, XLS, XLSX, PPT, PPTX, TXT, JPG, PNG, MP4 (max 25 MB).
                    </span>

                    <asp:Panel ID="pnlActiveAttachment" runat="server" Visible="false" CssClass="wa-attachment-card">
                        <asp:Label ID="lblActiveAttachment" runat="server" />
                        <div class="wa-attachment-actions">
                            <asp:HyperLink ID="lnkPreviewAttachment" runat="server" Target="_blank" rel="noopener"
                                Text="Preview" style="color:#15803d; text-decoration:underline;" />
                            <asp:Button ID="btnRemoveAttachment" runat="server" Text="Remove"
                                CssClass="wa-remove-attach-btn" OnClick="btnRemoveAttachment_Click" CausesValidation="false" />
                        </div>
                    </asp:Panel>
                </div>

                <asp:Button ID="btnSendBroadcast" runat="server"
                    Text="Send Broadcast to All Event Users"
                    CssClass="wa-send-btn"
                    OnClick="btnSendBroadcast_Click"
                    OnClientClick="return confirmBroadcastSend();" />

                <asp:Panel ID="pnlWhatsAppStatus" runat="server" Visible="false" CssClass="wa-status-banner">
                    <asp:Label ID="lblWhatsAppStatus" runat="server" />
                </asp:Panel>

                <!-- OPTIONAL COLLAPSIBLE CLOUD API SETTINGS -->
                <details class="wa-api-details" id="waApiDetails" runat="server">
                    <summary>WhatsApp Cloud API Settings</summary>
                    <span class="wa-helper-text">
                        Configure your Meta WhatsApp Cloud API credentials for direct one-click server delivery.
                    </span>

                    <div class="wa-api-grid">
                        <div>
                            <label class="wa-field-label" for="<%= txtPhoneNumberId.ClientID %>">Phone Number ID</label>
                            <asp:TextBox ID="txtPhoneNumberId" runat="server" CssClass="wa-input"
                                placeholder="e.g. 123456789012345" />
                        </div>
                        <div>
                            <label class="wa-field-label" for="<%= txtAccessToken.ClientID %>">Access Token</label>
                            <asp:TextBox ID="txtAccessToken" runat="server" CssClass="wa-input"
                                TextMode="Password" placeholder="Meta Bearer Token" />
                        </div>
                        <div>
                            <label class="wa-field-label" for="<%= txtDefaultCountryCode.ClientID %>">Country Code</label>
                            <asp:TextBox ID="txtDefaultCountryCode" runat="server" CssClass="wa-input" placeholder="91" />
                        </div>
                        <div>
                            <label class="wa-field-label" for="<%= txtApiVersion.ClientID %>">API Version</label>
                            <asp:TextBox ID="txtApiVersion" runat="server" CssClass="wa-input" placeholder="v21.0" />
                        </div>
                        <div>
                            <label class="wa-field-label" for="<%= txtTemplateName.ClientID %>">Template Name (Optional)</label>
                            <asp:TextBox ID="txtTemplateName" runat="server" CssClass="wa-input" placeholder="Optional template" />
                        </div>
                        <div>
                            <label class="wa-field-label" for="<%= txtTemplateLanguage.ClientID %>">Template Language</label>
                            <asp:TextBox ID="txtTemplateLanguage" runat="server" CssClass="wa-input" Text="en_US" />
                        </div>
                    </div>

                    <div class="wa-api-actions">
                        <asp:Button ID="btnSaveApiSettings" runat="server" Text="Save API Settings"
                            CssClass="wa-secondary-btn" OnClick="btnSaveApiSettings_Click" CausesValidation="false" />
                        <asp:Button ID="btnTestConnection" runat="server" Text="Test Connection"
                            CssClass="wa-secondary-btn" OnClick="btnTestConnection_Click" CausesValidation="false" />
                    </div>

                    <asp:Panel ID="pnlApiStatus" runat="server" Visible="false" CssClass="wa-status-banner">
                        <asp:Label ID="lblApiStatus" runat="server" />
                    </asp:Panel>
                </details>
            </section>

            <!-- REGISTERED USERS FOR EVENT -->
            <section class="reg-panel">
                <div class="reg-panel-header">
                    <div>
                        <h4>Event Registered Users</h4>
                        <p>Users registered under the selected event will receive the broadcast.</p>
                    </div>
                    <div class="wa-search-wrap">
                        <i class="bi bi-search"></i>
                        <input type="search" id="waUserSearchInput" class="wa-search-input"
                            placeholder="Search registered users..." autocomplete="off" />
                    </div>
                </div>

                <div class="table-responsive events-table-wrap">
                    <asp:GridView ID="gvEventUsers" runat="server" AutoGenerateColumns="False"
                        CssClass="events-table" ClientIDMode="Static" GridLines="None"
                        DataKeyNames="MobileNumber" OnRowDataBound="gvEventUsers_RowDataBound"
                        ShowHeaderWhenEmpty="true">
                        <EmptyDataTemplate>
                            <div class="events-empty-state">
                                <i class="bi bi-people"></i>
                                <h5>No Registered Users Yet</h5>
                                <p>No users are registered for this event yet.</p>
                            </div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAllRecipients" runat="server"
                                        onclick="toggleAllEventRecipients(this);" Checked="true" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectRecipient" runat="server" Checked="true" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Full Name">
                                <ItemTemplate>
                                    <span class="wa-user-name"><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="Post" HeaderText="Post" />
                            <asp:BoundField DataField="DisplayMobile" HeaderText="Mobile Number" />
                            <asp:BoundField DataField="District" HeaderText="District" />

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToString(Eval("StatusCssClass")) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("DeliveryStatus"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Direct Send">
                                <ItemTemplate>
                                    <a href='<%# Eval("WhatsAppUrl") %>' target="_blank" rel="noopener" class="wa-open-link"
                                        data-mobile='<%# Eval("MobileNumber") %>' onclick="return openSingleWhatsApp(this);">
                                        <i class="bi bi-whatsapp"></i> <span>WhatsApp</span>
                                    </a>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="reg-table-footer">
                    <asp:Label ID="lblRecipientCount" runat="server" Text="Selected: 0 of 0 users" />
                </div>
            </section>
        </div>

        <asp:HiddenField ID="hdnAttachmentUrl" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdnAttachmentName" runat="server" ClientIDMode="Static" />
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script type="text/javascript">
        function toggleAllEventRecipients(source) {
            var table = document.getElementById("gvEventUsers");
            if (!table) return;
            var boxes = table.querySelectorAll("tbody input[type='checkbox']");
            for (var i = 0; i < boxes.length; i++) {
                var row = boxes[i].closest ? boxes[i].closest("tr") : null;
                if (!row || row.style.display !== "none") {
                    boxes[i].checked = source.checked;
                }
            }
        }

        function confirmBroadcastSend() {
            var msgEl = document.getElementById('<%= txtMessage.ClientID %>');
            var fileEl = document.getElementById('<%= fuAttachment.ClientID %>');
            var hdnUrl = document.getElementById("hdnAttachmentUrl");
            var msg = msgEl ? msgEl.value.trim() : "";
            var hasFile = !!(fileEl && fileEl.files && fileEl.files.length > 0);
            var hasSavedAttach = !!(hdnUrl && hdnUrl.value.trim().length > 0);
            var isHindi = document.documentElement.lang === "hi";

            if (!msg && !hasFile && !hasSavedAttach) {
                alert(isHindi
                    ? "कृपया संदेश लिखें या कोई दस्तावेज़ संलग्न करें।"
                    : "Please enter a custom message or attach a document.");
                return false;
            }

            var checkedCount = 0;
            var table = document.getElementById("gvEventUsers");
            if (table) {
                var boxes = table.querySelectorAll("tbody input[type='checkbox']");
                for (var i = 0; i < boxes.length; i++) {
                    if (boxes[i].checked) checkedCount++;
                }
            }

            if (checkedCount === 0) {
                alert(isHindi
                    ? "चयनित कार्यक्रम के लिए कम से कम एक पंजीकृत उपयोगकर्ता चुनें।"
                    : "Please select at least one registered user for this event.");
                return false;
            }

            return true;
        }

        function openSingleWhatsApp(anchor) {
            var mobile = anchor ? (anchor.getAttribute("data-mobile") || "") : "";
            if (!mobile) return false;

            var msgEl = document.getElementById('<%= txtMessage.ClientID %>');
            var hdnUrl = document.getElementById("hdnAttachmentUrl");
            var hdnName = document.getElementById("hdnAttachmentName");
            var msg = msgEl ? msgEl.value.trim() : "";
            var urlVal = hdnUrl ? hdnUrl.value.trim() : "";
            var nameVal = hdnName ? hdnName.value.trim() : "";

            var composed = msg;
            if (urlVal) {
                var label = nameVal ? ("Attachment (" + nameVal + "): ") : "Attachment: ";
                composed = composed ? (composed + "\n\n" + label + urlVal) : (label + urlVal);
            }

            var target = "https://wa.me/" + encodeURIComponent(mobile);
            if (composed) {
                target += "?text=" + encodeURIComponent(composed);
            }
            anchor.href = target;
            return true;
        }

        function filterWaUsers() {
            var input = document.getElementById("waUserSearchInput");
            var table = document.getElementById("gvEventUsers");
            if (!table || !input) return;

            var query = input.value.trim().toLowerCase();
            var rows = table.querySelectorAll("tbody tr");
            for (var i = 0; i < rows.length; i++) {
                var row = rows[i];
                if (!row.querySelector("input[type='checkbox']")) continue;
                var text = (row.textContent || "").toLowerCase();
                row.style.display = (query === "" || text.indexOf(query) !== -1) ? "" : "none";
            }
        }

        document.addEventListener("DOMContentLoaded", function () {
            var search = document.getElementById("waUserSearchInput");
            if (search) {
                search.addEventListener("input", filterWaUsers);
                search.addEventListener("search", filterWaUsers);
                search.addEventListener("keydown", function (e) {
                    if (e.key === "Enter") {
                        e.preventDefault();
                        filterWaUsers();
                    }
                });
            }
        });
    </script>
</asp:Content>
