<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserRegistration.aspx.cs" Inherits="ElectionCampaign.UserRegistration" %>

<!DOCTYPE html>

<html lang="hi" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    




    <title>&#2309;&#2349;&#2367;&#2351;&#2366;&#2344; &#2346;&#2306;&#2332;&#2368;&#2325;&#2352;&#2339;</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/UserRegistration.css") %>?v=17" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Scripts/theme-toggle.js?v=1") %>"></script>
    <link href="<%= ResolveUrl("~/Content/theme.css?v=4") %>" rel="stylesheet" />

    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>
    <script src="<%= ResolveUrl("~/Scripts/state-district.js?v=1") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/UserRegistration.js?v=24") %>"></script>
</head>
<body>
<form id="form2" runat="server">

    <asp:HiddenField ID="hfEventID" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hfFormMode" runat="server" ClientIDMode="Static" Value="join" />
    <asp:HiddenField ID="hfAttendanceOutcome" runat="server" ClientIDMode="Static" Value="registered" />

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

    <!-- QR CODE DISPLAY -->
    <asp:PlaceHolder ID="phQR" runat="server">
        <table class="barcode-container" cellpadding="8" cellspacing="0">
            <tr>
                <td align="right">
                    <select id="ddlLanguageQR" class="language-select"
                        onchange="translateQRSection(this.value)">
                        <option value="hi">&#2361;&#2367;&#2344;&#2381;&#2342;&#2368;</option>
                        <option value="en">English</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <h2 id="qrTitle">अभियान पंजीकरण क्यूआर कोड</h2>
                    <asp:Label ID="llbScan" runat="server" ClientIDMode="Static"
                        Text="हमारे अभियान से जुड़ने के लिए क्यूआर कोड स्कैन करें" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <div id="qrcode"></div>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <h3 id="qrLinkHeading">पंजीकरण लिंक</h3>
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
                    <button type="button" id="btnDownloadQr" onclick="downloadQR()">क्यूआर डाउनलोड करें</button>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:HyperLink ID="lnkBack" runat="server" ClientIDMode="Static"
                        NavigateUrl="~/Home.aspx" Text="मुख्य पृष्ठ पर वापस जाएँ"></asp:HyperLink>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="lblQRMessage" runat="server" CssClass="message-label" />
                </td>
            </tr>
        </table>
    </asp:PlaceHolder>

    <!-- REGISTRATION FORM -->
    <asp:PlaceHolder ID="phJoin" runat="server" Visible="false">
        <table class="barcode-container form-table" cellpadding="4" cellspacing="0">
            <colgroup>
                <col style="width:40%;" />
                <col style="width:60%;" />
            </colgroup>

            <tr class="form-topbar-row">
                <td colspan="2">
                    <div class="form-topbar">
                        <h2 id="formTitle">हमारे अभियान से जुड़ें</h2>
                        <select id="ddlLanguage" class="language-select"
                            onchange="changeLanguage(this.value)">
                            <option value="hi" selected="selected">&#2361;&#2367;&#2344;&#2381;&#2342;&#2368;</option>
                            <option value="en">English</option>
                        </select>
                        <asp:HiddenField ID="hfLanguage" runat="server"
                            ClientIDMode="Static" Value="hi" />
                    </div>
                </td>
            </tr>

            <tr>
                <td colspan="2" class="registration-hero">
                    <span class="hero-badge" id="eventDetailsTitle">कार्यक्रम विवरण</span>
                    <h2 id="hdrEventName"><asp:Literal ID="litHeaderEventName" runat="server" /></h2>
                    <div class="hero-event-meta">
                        <span class="hero-meta-chip">
                            <span class="hero-meta-label" id="lblHeaderEventDate">तारीख:</span>
                            <strong id="valHeaderEventDate"><asp:Literal ID="litHeaderEventDate" runat="server" /></strong>
                        </span>
                        <span class="hero-meta-chip" id="chipHeaderEventTime" runat="server" ClientIDMode="Static">
                            <span class="hero-meta-label" id="lblHeaderEventTime">समय:</span>
                            <strong id="valHeaderEventTime"><asp:Literal ID="litHeaderEventTime" runat="server" /></strong>
                        </span>
                        <span class="hero-meta-chip">
                            <span class="hero-meta-label" id="lblHeaderEventLocation">स्थान:</span>
                            <strong id="valHeaderEventLocation"><asp:Literal ID="litHeaderEventLocation" runat="server" /></strong>
                        </span>
                        <span class="hero-meta-chip">
                            <span class="hero-meta-label" id="lblHeaderEventState">राज्य:</span>
                            <strong id="valHeaderEventState"><asp:Literal ID="litHeaderEventState" runat="server" /></strong>
                        </span>
                    </div>
                    <asp:HiddenField ID="hfEventName" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="hfEventDate" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="hfEventLocation" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="hfEventState" runat="server" ClientIDMode="Static" />
                </td>
            </tr>

            <!-- USER DETAILS -->
            <tr>
                <td colspan="2" align="left">
                    <h2 id="formSubtitle" class="section-heading">उपयोगकर्ता विवरण</h2>
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblName" runat="server" ClientIDMode="Static" Text="पूरा नाम" /><span class="required-star">*</span></td>
                <td>
                    <asp:TextBox ID="TxtFullName" runat="server" ClientIDMode="Static"
                        CssClass="form-control" placeholder="अपना पूरा नाम दर्ज करें" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblPost" runat="server" ClientIDMode="Static" Text="पद" /></td>
                <td>
                    <asp:DropDownList ID="ddlPost" runat="server" ClientIDMode="Static" CssClass="form-control">
                        <asp:ListItem Text="पद चुनें" Value="" />
                        <asp:ListItem Text="महापौर" Value="Mayor" />
                        <asp:ListItem Text="अध्यक्ष" Value="Chairman" />
                        <asp:ListItem Text="पार्षद" Value="Councillor" />
                        <asp:ListItem Text="सदस्य" Value="Member" />
                        <asp:ListItem Text="अन्य" Value="Other" />
                        <asp:ListItem Text="कोई नहीं" Value="None" />
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblMobile" runat="server" ClientIDMode="Static" Text="मोबाइल नंबर" /><span class="required-star">*</span></td>
                <td>
                    <asp:TextBox ID="TxtMobile" runat="server" ClientIDMode="Static"
                        CssClass="form-control" MaxLength="10" TextMode="Phone"
                        inputmode="numeric" pattern="[0-9]{10}"
                        placeholder="10 अंकों का मोबाइल नंबर दर्ज करें" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblEmail" runat="server" ClientIDMode="Static" Text="ईमेल" /></td>
                <td>
                    <asp:TextBox ID="TxtEmail" runat="server" ClientIDMode="Static"
                        CssClass="form-control" TextMode="Email" placeholder="ईमेल दर्ज करें" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblAddress" runat="server" ClientIDMode="Static" Text="पता" /></td>
                <td>
                    <asp:TextBox ID="TxtAddress" runat="server" ClientIDMode="Static"
                        CssClass="form-control" TextMode="MultiLine" Rows="3"
                        placeholder="अपना पता दर्ज करें" />
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblState" runat="server" ClientIDMode="Static" Text="राज्य" /></td>
                <td>
                    <asp:DropDownList ID="ddlState" runat="server" ClientIDMode="Static"
                        CssClass="form-control" onchange="onStateChange()">
                        <asp:ListItem Text="राज्य चुनें" Value="" />
                        <asp:ListItem Text="उत्तराखंड" Value="Uttarakhand" />
                        <asp:ListItem Text="उत्तर प्रदेश" Value="Uttar Pradesh" />
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td><asp:Label ID="lblDistrict" runat="server" ClientIDMode="Static" Text="जिला" /></td>
                <td>
                    <select id="ddlDistrict" name="ddlDistrict" class="form-control" onchange="syncSelectedDistrict()">
                        <option value="">पहले राज्य चुनें</option>
                    </select>
                    <asp:HiddenField ID="hfDistrict" runat="server" ClientIDMode="Static" />
                </td>
            </tr>

            <tr>
                <td colspan="2" class="consent-row">
                    <asp:CheckBox ID="chkConsent" runat="server" Checked="true" />
                    <asp:Label ID="lblConsent" runat="server" ClientIDMode="Static"
                        Text="मैं अभियान के लिए पंजीकरण करने के लिए सहमत हूं।" />
                </td>
            </tr>

            <tr>
                <td colspan="2" align="center">
                    <div class="form-actions">
                        <asp:Button ID="btnSubmit" runat="server" ClientIDMode="Static"
                            Text="पंजीकरण जमा करें" CssClass="submit-button"
                            OnClick="btnSubmit_Click"
                            OnClientClick="return validateForm();" />
                        <button type="button" id="btnCancel" class="cancel-button"
                            onclick="cancelRegistration('<%= ResolveUrl("~/Home.aspx") %>')">रद्द करें</button>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Label ID="lblMessage" runat="server" />
                </td>
            </tr>
        </table>

        <asp:Panel ID="pnlSuccessModal" runat="server" ClientIDMode="Static" Visible="false" CssClass="success-modal-overlay" role="dialog" aria-modal="true" aria-labelledby="successModalTitle">
            <div class="success-modal-card">
                <div class="success-modal-icon" aria-hidden="true">&#10003;</div>
                <h3 id="successModalTitle">&#128591; धन्यवाद!</h3>
                <p id="successModalBody">आपका पंजीकरण सफलतापूर्वक पूरा हो गया है।</p>
                <div class="success-modal-actions">
                    <button type="button" id="btnSuccessOk" class="submit-button" onclick="closeSuccessModal()">ठीक है</button>
                    <button type="button" id="btnSuccessHome" class="cancel-button" onclick="window.location.href='<%= ResolveUrl("~/Home.aspx") %>'">मुख्य पृष्ठ पर जाएँ</button>
                </div>
            </div>
        </asp:Panel>
    </asp:PlaceHolder>
        </div>
    </main>
</form>
</body>
</html>
