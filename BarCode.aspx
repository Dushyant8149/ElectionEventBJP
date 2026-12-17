<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BarCode.aspx.cs" Inherits="ElectionCampaign.BarCode" %>
<!DOCTYPE html>
<html lang="hi" xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>&#2309;&#2349;&#2367;&#2351;&#2366;&#2344; &#2346;&#2306;&#2332;&#2368;&#2325;&#2352;&#2339;</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/BarCode.css") %>?v=6" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Scripts/theme-toggle.js?v=1") %>"></script>
    <link href="<%= ResolveUrl("~/Content/theme.css?v=4") %>" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>
    <script src="<%= ResolveUrl("~/Scripts/BarCode.js") %>?v=11"></script>
</head>

<body>
    <form id="form1" runat="server">

        <header class="public-reg-header">
            <div class="public-reg-header-inner">
                <a href="<%= ResolveUrl("~/Home.aspx") %>" class="reg-brand">
                    <span class="reg-brand-logo">
                        <img src="<%= ResolveUrl("~/Images/lotus-emblem-tricolor.png") %>" alt="BJP" />
                    </span>
                    <span class="reg-brand-copy">
                        <strong id="lblBrandTitle">&#2349;&#2366;&#2332;&#2346;&#2366; &ndash; &#2349;&#2366;&#2352;&#2340;&#2368;&#2351; &#2332;&#2344;&#2340;&#2366; &#2346;&#2366;&#2352;&#2381;&#2335;&#2368;</strong>
                        <small id="lblBrandUnit">&#2344;&#2367;&#2325;&#2366;&#2351; &#2346;&#2381;&#2352;&#2325;&#2379;&#2359;&#2381;&#2336;, &#2313;&#2340;&#2381;&#2340;&#2352;&#2366;&#2326;&#2306;&#2337;</small>
                    </span>
                </a>
                <a href="<%= ResolveUrl("~/Home.aspx") %>" class="reg-home-pill" id="lnkTopHome">
                    <i class="bi bi-house-door-fill"></i>
                    <span id="lblTopHome">&#2361;&#2379;&#2350;</span>
                </a>
            </div>
        </header>

        <main class="reg-page-stage">
            <img src="<%= ResolveUrl("~/Images/uttarakhand-temple-skyline.png") %>"
                 alt=""
                 class="reg-skyline-bg"
                 aria-hidden="true" />
            <div class="reg-stage-content">

        <asp:PlaceHolder ID="phQR" runat="server">
            <table class="barcode-container" cellpadding="8" cellspacing="0">
                <tr>
                    <td align="right">
                        <select id="ddlLanguageQR" class="language-select" onchange="translateQRSection(this.value)">
                            <option value="hi">&#2361;&#2367;&#2344;&#2381;&#2342;&#2368;</option>
                            <option value="en">English</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <h2 id="qrTitle">Campaign Registration QR Code</h2>
                        <asp:label ID="llbScan" runat="server" ClientIDMode="Static">Scan QR Code to Join Our Campaign</asp:label>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <div id="qrcode"></div>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <h3 id="qrLinkHeading">Registration Link</h3>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:HiddenField ID="hfJoinUrl" runat="server" ClientIDMode="Static" />
                        <asp:HyperLink ID="lnkJoin" runat="server" Target="_blank"></asp:HyperLink>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <button type="button" id="btnDownloadQr" onclick="downloadQR()">Download QR</button>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:HyperLink ID="lnkBack" runat="server" ClientIDMode="Static" NavigateUrl="~/Default.aspx">Back to Dashboard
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
                            <option value="hi">&#2361;&#2367;&#2344;&#2381;&#2342;&#2368;</option>
                            <option value="en">English</option>
                        </select>
                        <asp:HiddenField ID="hfLanguage" runat="server" ClientIDMode="Static" Value="hi" />
                    </td>
                </tr>

                <tr>
                    <td colspan="2" align="center">
                        <h2 id="formTitle">Join Our Campaign</h2>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="registration-hero">
                        <span id="heroBadge" class="hero-badge">ONLINE REGISTRATION</span>
                        <h2 id="heroTitle">Registration Form</h2>
                        <p id="heroSubtitle">Please complete the form below. Your registration details will be submitted securely.</p>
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
            </div>
        </main>
    </form>
</body>

</html>