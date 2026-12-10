<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BarCode.aspx.cs" Inherits="ElectionCampaign.BarCode" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>Campaign Registration</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="<%= ResolveUrl("~/Content/BarCode.css") %>?v=3" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>
    <script src="<%= ResolveUrl("~/Scripts/BarCode.js") %>?v=6"></script>
</head>

<body>
    <form id="form1" runat="server">

        <asp:PlaceHolder ID="phQR" runat="server">
            <table class="barcode-container" cellpadding="8" cellspacing="0">
                <tr>
                    <td align="center">
                        <h2>Campaign Registration QR Code</h2>
                        <asp:label ID="llbScan" runat="server">Scan QR Code to Join Our Campaign</asp:label>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <table>
                            <tr>
                                <td id="qrcode"></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <h3>Registration Link</h3>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:HiddenField ID="hfJoinUrl" runat="server" />
                        <asp:HyperLink ID="lnkJoin" runat="server" Target="_blank"></asp:HyperLink>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <button type="button" onclick="downloadQR()">Download QR</button>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="~/Default.aspx">Back to Dashboard
                        </asp:HyperLink>
                    </td>
                </tr>
            </table>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="phJoin" runat="server" Visible="false">
            <table class="barcode-container form-table" cellpadding="4" cellspacing="0">
                <colgroup>
                    <col style="width:40%;" />
                    <col style="width:60%;" />
                </colgroup>

                <tr>
                    <td colspan="2" align="right">
                        <select id="ddlLanguage" class="language-select" onchange="changeLanguage(this.value)">
                            <option value="en">English</option>
                            <option value="hi">हिन्दी</option>
                        </select>
                        <asp:HiddenField ID="hfLanguage" runat="server" ClientIDMode="Static" Value="en" />
                    </td>
                </tr>

                <tr>
                    <td colspan="2" align="center">
                        <h2 id="formTitle">Join Our Campaign</h2>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="registration-hero">
                        <span class="hero-badge">ONLINE REGISTRATION</span>
                        <h2>Registration Form</h2>
                        <p>Please complete the form below. Your registration details will be submitted securely.</p>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="left">
                        <h2 id="formSubtitle">Fill Your Details</h2>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblName" runat="server" Text="Full Name" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtFullName" runat="server" CssClass="form-control" ClientIDMode="Static"
                            placeholder="Enter Full Name" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblMobile" runat="server" Text="Mobile Number" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtMobile" runat="server" CssClass="form-control" MaxLength="15"
                            TextMode="Phone" ClientIDMode="Static" placeholder="Enter Mobile Number" />

                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblEmail" runat="server" Text="Email" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtEmail" runat="server" CssClass="form-control" TextMode="Email"
                            ClientIDMode="Static" placeholder="Enter Email" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblAddress" runat="server" Text="Address" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtAddress" runat="server" CssClass="form-control" TextMode="MultiLine"
                            Rows="3" ClientIDMode="Static" placeholder="Enter Address" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblDistrict" runat="server" Text="District" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtDistrict" runat="server" CssClass="form-control" ClientIDMode="Static"
                            placeholder="Enter District" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblState" runat="server" Text="State" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtState" runat="server" CssClass="form-control" ClientIDMode="Static"
                            placeholder="Enter State" />
                    </td>
                </tr>

                <tr>
                    <td colspan="2" class="consent-row">
                        <asp:CheckBox ID="chkConsent" runat="server" />
                        <asp:Label ID="lblConsent" runat="server" Text="I agree to register for the campaign." />
                    </td>
                </tr>

                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit Registration" CssClass="submit-button"
                            OnClick="btnSubmit_Click" OnClientClick="return validateForm()" ValidationGroup="Join" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Label ID="lblMessage" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:PlaceHolder>
    </form>
</body>

</html>