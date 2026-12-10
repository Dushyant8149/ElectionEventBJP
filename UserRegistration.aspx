<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserRegistration.aspx.cs" Inherits="ElectionCampaign.UserRegistration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    




    <title>Campaign Registration</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="<%= ResolveUrl("~/Content/UserRegistration.css") %>?v=10" rel="stylesheet" />

    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>
    <script src="<%= ResolveUrl("~/Scripts/UserRegistration.js?v=11") %>"></script>
</head>
<body>
<form id="form2" runat="server">

    <asp:HiddenField ID="hfEventID" runat="server" ClientIDMode="Static" />

    <!-- QR CODE DISPLAY -->
    <asp:PlaceHolder ID="phQR" runat="server">
        <table class="barcode-container" cellpadding="8" cellspacing="0">
            <tr>
                <td align="center">
                    <h2>Campaign Registration QR Code</h2>
                    <asp:Label ID="llbScan" runat="server"
                        Text="Scan QR Code to Join Our Campaign" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <div id="qrcode"></div>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <h3>Registration Link</h3>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:HiddenField ID="hfJoinUrl" runat="server"
                        ClientIDMode="Static" />
                    <asp:HyperLink ID="lnkJoin" runat="server"
                        Target="_blank" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <button type="button" onclick="downloadQR()">Download QR</button>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:HyperLink ID="lnkBack" runat="server"
                        NavigateUrl="~/Home.aspx" Text="Back to Home Page"></asp:HyperLink>
                </td>
            </tr>
         <!--   <tr>
                <td align="center">
                    <asp:Label ID="lblQRMessage" runat="server" CssClass="message-label" />
                </td>
            </tr> -->
        </table>
    </asp:PlaceHolder>

    <!-- REGISTRATION FORM -->
    <asp:PlaceHolder ID="phJoin" runat="server" Visible="false">
        <table class="barcode-container form-table" cellpadding="4" cellspacing="0">
            <colgroup>
                <col style="width:40%;" />
                <col style="width:60%;" />
            </colgroup>

            <tr>
                <td colspan="2" align="right">
                    <select id="ddlLanguage" class="language-select"
                        onchange="changeLanguage(this.value)">
                        <option value="en">English</option>
                        <option value="hi">हिन्दी</option>
                    </select>
                    <asp:HiddenField ID="hfLanguage" runat="server"
                        ClientIDMode="Static" Value="en" />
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
                <td><asp:Label ID="lblName" runat="server" ClientIDMode="Static" Text="Full Name" /></td>
                <td>
                    <asp:TextBox ID="TxtFullName" runat="server" ClientIDMode="Static"
                        CssClass="form-control" placeholder="Enter Full Name" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblPost" runat="server" ClientIDMode="Static" Text="Post" /></td>
                <td>
                    <asp:DropDownList ID="ddlPost" runat="server" ClientIDMode="Static" CssClass="form-control">
                        <asp:ListItem Text="Select Post" Value="" />
                        <asp:ListItem Text="Mayor" Value="Mayor" />
                        <asp:ListItem Text="Chairman" Value="Chairman" />
                        <asp:ListItem Text="Councillor" Value="Councillor" />
                        <asp:ListItem Text="Member" Value="Member" />
                        <asp:ListItem Text="Other" Value="Other" />
                        <asp:ListItem Text="None" Value="None" />
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblMobile" runat="server" ClientIDMode="Static" Text="Mobile Number" /></td>
                <td>
                    <asp:TextBox ID="TxtMobile" runat="server" ClientIDMode="Static"
                        CssClass="form-control" MaxLength="15" TextMode="Phone"
                        placeholder="Enter Mobile Number" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblEmail" runat="server" ClientIDMode="Static" Text="Email" /></td>
                <td>
                    <asp:TextBox ID="TxtEmail" runat="server" ClientIDMode="Static"
                        CssClass="form-control" TextMode="Email" placeholder="Enter Email" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblAddress" runat="server" ClientIDMode="Static" Text="Address" /></td>
                <td>
                    <asp:TextBox ID="TxtAddress" runat="server" ClientIDMode="Static"
                        CssClass="form-control" TextMode="MultiLine" Rows="3"
                        placeholder="Enter Address" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblPoliticalParty" runat="server" ClientIDMode="Static" Text="Political Party" /></td>
                <td>
                    <asp:TextBox ID="TxtPoliticalParty" runat="server" ClientIDMode="Static"
                        CssClass="form-control" placeholder="Enter Political Party" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblMunicipality" runat="server" ClientIDMode="Static"
                    Text="Municipal Corporation / Municipal Council" /></td>
                <td>
                    <asp:TextBox ID="TxtMunicipalityName" runat="server" ClientIDMode="Static"
                        CssClass="form-control" placeholder="Enter Municipal Corporation / Municipal Council" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblDistrict" runat="server" ClientIDMode="Static" Text="District" /></td>
                <td>
                    <asp:TextBox ID="TxtDistrict" runat="server" ClientIDMode="Static"
                        CssClass="form-control" placeholder="Enter District" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblState" runat="server" ClientIDMode="Static" Text="State" /></td>
                <td>
                    <asp:TextBox ID="TxtState" runat="server" ClientIDMode="Static"
                        CssClass="form-control" placeholder="Enter State" />
                </td>
            </tr>

            <!-- EVENT DETAILS: AUTO FILLED FROM DATABASE -->
            <tr>
                <td><asp:Label ID="lblEventName" runat="server" ClientIDMode="Static" Text="Event Name" /></td>
                <td>
                    <asp:TextBox ID="TxtEventName" runat="server" ClientIDMode="Static"
                        CssClass="form-control" ReadOnly="true" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblEventDate" runat="server" ClientIDMode="Static" Text="Event Date" /></td>
                <td>
                    <asp:TextBox ID="TxtEventDate" runat="server" ClientIDMode="Static"
                        CssClass="form-control" ReadOnly="true" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblEventLocation" runat="server" ClientIDMode="Static" Text="Event Location" /></td>
                <td>
                    <asp:TextBox ID="TxtEventLocation" runat="server" ClientIDMode="Static"
                        CssClass="form-control" ReadOnly="true" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblEventState" runat="server" ClientIDMode="Static" Text="Event State" /></td>
                <td>
                    <asp:TextBox ID="TxtEventState" runat="server" ClientIDMode="Static"
                        CssClass="form-control" ReadOnly="true" />
                </td>
            </tr> 

            <tr>
                <td colspan="2" class="consent-row">
                    <asp:CheckBox ID="chkConsent" runat="server" />
                    <asp:Label ID="lblConsent" runat="server" ClientIDMode="Static"
                        Text="I agree to register for the campaign." />
                </td>
            </tr>

            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btnSubmit" runat="server" ClientIDMode="Static"
                        Text="Submit Registration" CssClass="submit-button"
                        OnClick="btnSubmit_Click"
                        OnClientClick="return validateForm();" />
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
