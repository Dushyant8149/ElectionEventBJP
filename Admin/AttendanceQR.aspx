<%@ Page Title="Attendance QR Code" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="AttendanceQR.aspx.cs" Inherits="ElectionCampaign.Admin.AttendanceQR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/QRCodeManagment.css") %>" rel="stylesheet" />

    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>
    <script type="text/javascript">
        var qrHiddenFieldId = '<%= hfQRUrl.ClientID %>';
    </script>
    <script src="<%= ResolveUrl("~/Scripts/QRCodeManagment.js?v=2") %>"></script>

    <style>
        .att-qr-note {
            margin: 0 0 18px;
            padding: 12px 14px;
            border-radius: 10px;
            border: 1px solid #fed7aa;
            background: #fff7ed;
            color: #9a3412;
            font-size: 13px;
            font-weight: 600;
            line-height: 1.5;
        }

        .att-qr-actions {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: center;
            gap: 10px;
            margin-top: 14px;
        }

        .att-qr-link-box {
            margin-top: 10px;
            word-break: break-all;
            font-size: 13px;
            font-weight: 600;
        }

        .att-qr-secondary-btn {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 10px 18px;
            border-radius: 8px;
            border: 1px solid #cbd5e1;
            background: #ffffff;
            color: #1e293b !important;
            font-size: 14px;
            font-weight: 700;
            text-decoration: none !important;
            cursor: pointer;
            transition: background-color 0.16s ease, border-color 0.16s ease;
        }

        .att-qr-secondary-btn:hover {
            background: #fff7ed;
            border-color: #f45100;
            color: #c2410c !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="qr-management-page attendance-qr-page">
        <div class="qr-page-header">
            <h2>Attendance QR Code</h2>
            <p>Generate an event attendance QR code to track participants who attend the event.</p>
        </div>

        <div class="qr-container">
            <h2 class="qr-title">Attendance QR Code</h2>
            <asp:HiddenField ID="hfEventDataJson" runat="server" ClientIDMode="Static" />

            <div class="att-qr-note">
                <i class="bi bi-info-circle-fill"></i>
                <span>Users who scan this QR with their registered mobile number are marked as Attended; new mobile numbers are automatically registered and marked Attended.</span>
            </div>

            <table class="qr-form-table" cellpadding="8" cellspacing="0">
                <colgroup>
                    <col style="width: 35%;" />
                    <col style="width: 65%;" />
                </colgroup>

                <tr>
                    <td>
                        <asp:Label ID="lblEventName" runat="server" Text="Event Name" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlEvent" runat="server"
                            CssClass="qr-input"
                            ClientIDMode="Static"
                            onchange="onQrEventSelected();" />
                        <asp:RequiredFieldValidator ID="rfvEvent" runat="server"
                            ControlToValidate="ddlEvent"
                            InitialValue=""
                            ErrorMessage="Please select an Event."
                            ValidationGroup="AttendanceQR"
                            ForeColor="Red"
                            Display="Dynamic" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblEventDate" runat="server" Text="Event Date" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtEventDate" runat="server"
                            TextMode="Date"
                            CssClass="qr-input"
                            ClientIDMode="Static" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblEventLocation" runat="server" Text="Event Location" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtEventLocation" runat="server"
                            CssClass="qr-input"
                            ClientIDMode="Static"
                            placeholder="Event Location"
                            MaxLength="250" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblEventState" runat="server" Text="Event State" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlEventState" runat="server"
                            CssClass="qr-input"
                            ClientIDMode="Static">
                            <asp:ListItem Text="-- Select State / Union Territory --" Value="" />
                            <asp:ListItem Text="Uttarakhand" Value="Uttarakhand" />
                            <asp:ListItem Text="Uttar Pradesh" Value="Uttar Pradesh" />
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnGenerateAttendanceQR" runat="server"
                            Text="Generate Attendance QR"
                            CssClass="qr-create-button"
                            OnClick="btnGenerateAttendanceQR_Click"
                            ValidationGroup="AttendanceQR" />
                    </td>
                </tr>
            </table>

            <asp:Panel ID="pnlQR" runat="server" Visible="false" CssClass="qr-result-panel">
                <hr />
                <h3>Generated Attendance QR Code</h3>
                <div id="qrcode" class="qr-image"></div>

                <asp:HiddenField ID="hfQRUrl" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfEventID" runat="server" ClientIDMode="Static" />

                <asp:Label ID="lblQRDetails" runat="server" CssClass="qr-details" />

                <div class="att-qr-link-box">
                    <asp:HyperLink ID="lnkAttendanceScan" runat="server" Target="_blank" />
                </div>

                <div class="att-qr-actions">
                    <button type="button" class="qr-share-button" onclick="downloadAttendanceQR();">
                        <i class="bi bi-download"></i> <span>Download QR</span>
                    </button>
                    <button type="button" class="att-qr-secondary-btn" onclick="copyAttendanceLink();">
                        <i class="bi bi-clipboard"></i> <span>Copy Link</span>
                    </button>
                    <asp:HyperLink ID="lnkViewAttendance" runat="server" CssClass="att-qr-secondary-btn">
                        <i class="bi bi-person-check-fill"></i> <span>View Event Attendance</span>
                    </asp:HyperLink>
                </div>
            </asp:Panel>

            <div class="qr-message">
                <asp:Label ID="lblMessage" runat="server" />
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script type="text/javascript">
        function downloadAttendanceQR() {
            var qr = document.querySelector("#qrcode canvas");
            var img = document.querySelector("#qrcode img");
            var dataUrl = qr ? qr.toDataURL("image/png") : (img ? img.src : "");
            if (!dataUrl) {
                alert(document.documentElement.lang === "hi"
                    ? "क्यूआर कोड जनरेट नहीं हुआ!"
                    : "QR Code not generated!");
                return;
            }
            var link = document.createElement("a");
            link.href = dataUrl;
            link.download = "Event-Attendance-QR.png";
            link.click();
        }

        function copyAttendanceLink() {
            var field = document.getElementById("hfQRUrl");
            if (!field || !field.value) return;
            var isHindi = document.documentElement.lang === "hi";
            if (navigator.clipboard && window.isSecureContext) {
                navigator.clipboard.writeText(field.value).then(function () {
                    alert(isHindi ? "लिंक सफलतापूर्वक कॉपी हो गया!" : "Link copied successfully!");
                });
            } else {
                var input = document.createElement("textarea");
                input.value = field.value;
                document.body.appendChild(input);
                input.select();
                document.execCommand("copy");
                document.body.removeChild(input);
                alert(isHindi ? "लिंक सफलतापूर्वक कॉपी हो गया!" : "Link copied successfully!");
            }
        }

        window.addEventListener("load", function () {
            if (typeof generateQR === "function") {
                generateQR();
            }
        });
    </script>
</asp:Content>
