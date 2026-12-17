<%@ Page Title="Admin Login" Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ElectionCampaign.Login" %>

<!DOCTYPE html>
<html lang="hi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Admin Login | BJP Nikay Prakoshth, Uttarakhand</title>

    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@400;500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/login.css?v=2") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Scripts/theme-toggle.js?v=1") %>"></script>
    <link href="<%= ResolveUrl("~/Content/theme.css?v=1") %>" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="login-page">
            <!-- LEFT BRANDING PANEL -->
            <section class="login-brand-panel" aria-label="Portal overview">
                <div class="login-brand-inner">
                    <div class="brand-emblem">
                        <img src="<%= ResolveUrl("~/Images/lotus-emblem-tricolor.png") %>" alt="BJP lotus emblem" />
                    </div>

                    <p class="party-name">BJP &ndash; Bharatiya Janata Party</p>
                    <p class="party-unit">Nikay Prakoshth, Uttarakhand</p>

                    <div class="brand-divider" aria-hidden="true"></div>

                    <h1 class="portal-title">Election Campaign<br />Portal</h1>

                    <p class="portal-subtitle">
                        Welcome Admin! Manage your election campaign events, posts, and volunteers.
                    </p>

                    <div class="portal-highlights" aria-label="Portal capabilities">
                        <div class="highlight-item">
                            <i class="bi bi-calendar4-event" aria-hidden="true"></i>
                            <span>Events</span>
                        </div>
                        <div class="highlight-item">
                            <i class="bi bi-megaphone" aria-hidden="true"></i>
                            <span>Broadcast</span>
                        </div>
                        <div class="highlight-item">
                            <i class="bi bi-bar-chart-line" aria-hidden="true"></i>
                            <span>Reports</span>
                        </div>
                    </div>
                </div>
            </section>

            <!-- RIGHT LOGIN CARD PANEL -->
            <section class="login-form-panel" aria-label="Admin login">
                <div class="login-language-bar">
                    <label class="sr-only" for="loginLanguage">Language</label>
                    <select id="loginLanguage" class="language-select" aria-label="Language">
                        <option value="hi">&#2361;&#2367;&#2344;&#2381;&#2342;&#2368;</option>
                        <option value="en">English</option>
                    </select>
                </div>

                <img src="<%= ResolveUrl("~/Images/uttarakhand-temple-skyline.png") %>"
                     alt=""
                     class="login-skyline-bg"
                     aria-hidden="true" />

                <div class="login-card">
                    <div class="login-card-header">
                        <h2>Admin Login</h2>
                        <div class="card-accent-bar" aria-hidden="true"></div>
                        <p>Sign in to access the dashboard.</p>
                    </div>

                    <div class="input-group">
                        <asp:Label ID="lblUsername" runat="server" Text="Username or Email" AssociatedControlID="txtUsername" CssClass="sr-only" />
                        <i class="bi bi-person input-icon" aria-hidden="true"></i>
                        <asp:TextBox ID="txtUsername"
                            runat="server"
                            CssClass="login-input"
                            placeholder="Username or Email address"
                            autocomplete="username" />
                    </div>

                    <div class="input-group">
                        <asp:Label ID="lblPassword" runat="server" Text="Password" AssociatedControlID="txtPassword" CssClass="sr-only" />
                        <i class="bi bi-lock input-icon" aria-hidden="true"></i>
                        <asp:TextBox ID="txtPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="login-input"
                            placeholder="Password"
                            autocomplete="current-password" />
                        <button type="button"
                            class="toggle-password-btn"
                            aria-label="Show password"
                            aria-pressed="false"
                            onclick="togglePasswordVisibility(this)">
                            <i class="bi bi-eye" aria-hidden="true"></i>
                        </button>
                    </div>

                    <div class="remember-row">
                        <label class="remember-check" for="<%= chkRememberMe.ClientID %>">
                            <asp:CheckBox ID="chkRememberMe" runat="server" />
                            <span>Remember Me</span>
                        </label>
                    </div>

                    <asp:Button ID="btnLogin"
                        runat="server"
                        Text="Login &#8594;"
                        CssClass="login-button"
                        OnClick="btnLogin_Click" />

                    <asp:Label ID="lblMessage" runat="server" CssClass="login-feedback" />

                    <div id="forgotPasswordInfo" class="login-info-note" role="status">
                        Please contact your portal administrator to reset your admin credentials.
                    </div>

                    <div class="login-links">
                        <button type="button" class="forgot-link" onclick="showForgotPasswordHint()">
                            Forgot Password?
                        </button>
                        <a href="<%= ResolveUrl("~/Home.aspx") %>" class="back-link">
                            <span aria-hidden="true">&larr;</span> Back to Public View
                        </a>
                    </div>
                </div>
            </section>
        </main>
    </form>

    <script type="text/javascript">
        function togglePasswordVisibility(button) {
            var passwordInput = document.getElementById('<%= txtPassword.ClientID %>');
            if (!passwordInput) {
                return;
            }

            var isHidden = passwordInput.type === "password";
            passwordInput.type = isHidden ? "text" : "password";
            button.setAttribute("aria-pressed", isHidden ? "true" : "false");
            button.setAttribute("aria-label", isHidden ? "Hide password" : "Show password");

            var icon = button.querySelector("i");
            if (icon) {
                icon.className = isHidden ? "bi bi-eye-slash" : "bi bi-eye";
            }
        }

        function showForgotPasswordHint() {
            var note = document.getElementById("forgotPasswordInfo");
            if (note) {
                note.classList.toggle("visible");
            }
        }
    </script>
    <script src="<%= ResolveUrl("~/Scripts/language-toggle.js?v=11") %>"></script>
</body>
</html>
