<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EventDetails.aspx.cs" Inherits="ElectionCampaign.EventDetails" %>

<!DOCTYPE html>
<html lang="hi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Event Details | BJP Nikay Prakoshth, Uttarakhand</title>

    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/home-landing.css?v=14") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Scripts/theme-toggle.js?v=1") %>"></script>

    <style>
        .public-event-details-page {
            width: min(1320px, calc(100% - 48px));
            margin: 0 auto;
            padding: 28px 0 48px;
            color: #172536;
        }

        .event-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin: 0 0 18px;
            color: #8993a2;
            font-size: 12.5px;
        }

        .event-breadcrumb a {
            color: #d94f00;
            text-decoration: none;
            font-weight: 700;
        }

        .event-breadcrumb a:hover {
            color: #a93c00;
            text-decoration: underline;
        }

        .event-heading {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 20px;
            margin-bottom: 22px;
        }

        .event-heading h1 {
            margin: 0;
            color: #172536;
            font-size: clamp(23px, 2.2vw, 31px);
            line-height: 1.25;
            font-weight: 800;
            overflow-wrap: anywhere;
            letter-spacing: -.35px;
        }

        .event-heading p {
            margin: 7px 0 0;
            color: #64748b;
            font-size: 13.5px;
            line-height: 1.6;
        }

        .event-back-button {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 9px;
            flex-shrink: 0;
            min-height: 42px;
            padding: 10px 16px;
            border: 1px solid #dce3eb;
            border-radius: 9px;
            background: #fff;
            color: #263449;
            text-decoration: none;
            font-size: 12.5px;
            font-weight: 700;
            box-shadow: 0 2px 7px rgba(15, 23, 42, .04);
            transition: color .2s ease, border-color .2s ease, background .2s ease, transform .2s ease;
        }

        .event-back-button:hover {
            color: #d94f00;
            border-color: #f47721;
            background: #fff7f0;
            transform: translateY(-2px);
        }

        .event-details-layout {
            display: grid;
            grid-template-columns: minmax(0, 1.65fr) minmax(320px, .9fr);
            gap: 22px;
            align-items: start;
        }

        .event-main-column,
        .event-side-column {
            min-width: 0;
        }

        .event-card {
            overflow: hidden;
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 15px;
            box-shadow: 0 3px 12px rgba(20, 35, 55, .045);
        }

        .event-poster-card {
            padding: 10px;
        }

        .event-poster-wrap {
            width: 100%;
            min-height: 300px;
            max-height: 560px;
            display: flex;
            align-items: center;
            justify-content: center;
            overflow: hidden;
            border-radius: 10px;
            background: linear-gradient(135deg, #fff8f1 0%, #f3f5f8 100%);
        }

        .event-poster {
            display: block;
            width: 100%;
            max-height: 540px;
            object-fit: contain;
            border-radius: 8px;
        }

        .event-no-poster {
            width: 100%;
            min-height: 300px;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            gap: 12px;
            color: #78869a;
            background: linear-gradient(135deg, #fff8f1 0%, #f3f5f8 100%);
            font-size: 13px;
            font-weight: 600;
        }

        .event-no-poster i {
            width: 58px;
            height: 58px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            border: 1px solid #ffdec8;
            border-radius: 16px;
            background: #fff;
            color: #ef650d;
            font-size: 25px;
        }

        .event-about-card {
            margin-top: 18px;
            padding: 22px 24px;
        }

        .event-section-heading {
            display: flex;
            align-items: center;
            gap: 11px;
            margin: 0 0 15px;
            color: #172536;
            font-size: 18px;
            font-weight: 800;
        }

        .event-section-icon {
            width: 38px;
            height: 38px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
            border-radius: 11px;
            background: #fff1e6;
            color: #ed6108;
            font-size: 17px;
        }

        .event-description {
            margin: 0;
            color: #344256;
            font-size: 14px;
            line-height: 1.85;
            white-space: pre-wrap;
            overflow-wrap: anywhere;
        }

        .event-info-card {
            padding: 22px 23px;
        }

        .event-info-card .event-section-heading {
            padding-bottom: 15px;
            margin-bottom: 4px;
            border-bottom: 1px solid #edf0f4;
        }

        .event-info-row {
            display: grid;
            grid-template-columns: 40px minmax(92px, .8fr) minmax(0, 1fr);
            align-items: center;
            gap: 10px;
            min-height: 58px;
            border-bottom: 1px solid #edf0f4;
        }

        .event-info-row:last-child {
            border-bottom: none;
        }

        .event-info-icon {
            width: 36px;
            height: 36px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 10px;
            background: #fff3e9;
            color: #ed6108;
            font-size: 16px;
        }

        .event-info-label {
            color: #64748b;
            font-size: 12px;
            font-weight: 600;
        }

        .event-info-value {
            color: #1f2d40;
            font-size: 13px;
            font-weight: 700;
            overflow-wrap: anywhere;
        }

        .event-status {
            display: inline-flex;
            align-items: center;
            width: fit-content;
            padding: 6px 12px;
            border-radius: 20px;
            background: #e6f7ed;
            color: #16834e;
            font-size: 11.5px;
            font-weight: 700;
        }

        .event-status.completed {
            background: #dbeafe;
            color: #1e3a8a;
        }

        .event-register-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            width: 100%;
            min-height: 44px;
            margin-top: 16px;
            padding: 11px 18px;
            border-radius: 10px;
            background: linear-gradient(90deg, #f45100, #ff6b00);
            color: #ffffff;
            font-size: 13.5px;
            font-weight: 800;
            text-decoration: none;
            box-shadow: 0 8px 18px rgba(244, 81, 0, .24);
            transition: transform .18s ease, box-shadow .18s ease;
        }

        .event-register-btn:hover {
            transform: translateY(-1px);
            box-shadow: 0 12px 24px rgba(244, 81, 0, .3);
            color: #ffffff;
        }

        .event-share-card {
            margin-top: 18px;
            padding: 22px 23px;
        }

        .event-share-links {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            padding-top: 3px;
        }

        .event-share-link {
            width: 43px;
            height: 43px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            border: 0;
            border-radius: 50%;
            color: #fff;
            text-decoration: none;
            font-size: 18px;
            cursor: pointer;
            box-shadow: 0 3px 8px rgba(15, 23, 42, .12);
            transition: transform .2s ease, box-shadow .2s ease;
        }

        .event-share-link:hover {
            color: #fff;
            transform: translateY(-2px);
        }

        .event-share-facebook { background: #1877f2; }
        .event-share-twitter { background: #1da1f2; }
        .event-share-whatsapp { background: #20b968; }
        .event-share-copy { background: #ed6108; }
        .event-share-email { background: #778397; }

        .event-details-empty {
            max-width: 640px;
            margin: 48px auto;
            padding: 50px 24px;
            text-align: center;
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 15px;
            box-shadow: 0 4px 16px rgba(15, 23, 42, .045);
            color: #64748b;
        }

        .event-details-empty > i { color: #ed6108; font-size: 42px; }
        .event-details-empty h4 { margin: 14px 0 8px; color: #172536; font-weight: 800; }
        .event-details-empty p { margin: 0; font-size: 13.5px; }
        .event-details-empty a {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            margin-top: 18px;
            padding: 10px 18px;
            border-radius: 8px;
            background: #f2630b;
            color: #fff;
            font-size: 13px;
            font-weight: 700;
            text-decoration: none;
        }

        @media (max-width: 1020px) {
            .event-details-layout {
                grid-template-columns: minmax(0, 1fr);
            }
        }

        @media (max-width: 680px) {
            .public-event-details-page {
                width: calc(100% - 24px);
                padding: 20px 0 34px;
            }

            .event-heading {
                flex-direction: column;
                align-items: stretch;
            }

            .event-back-button {
                align-self: flex-start;
            }

            .event-poster-wrap,
            .event-no-poster {
                min-height: 210px;
            }

            .event-about-card,
            .event-info-card,
            .event-share-card {
                padding: 18px;
            }
        }
    </style>
    <link href="<%= ResolveUrl("~/Content/theme.css?v=1") %>" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

    <header class="site-header">
        <div class="header-inner">
            <a href="<%= ResolveUrl("~/Home.aspx") %>" class="brand" aria-label="BJP Uttarakhand home">
                <span class="brand-logo">
                    <img src="<%= ResolveUrl("~/Images/lotus-emblem-tricolor.png") %>" alt="BJP lotus emblem" />
                </span>
                <span class="brand-copy">
                    <strong>&#2349;&#2366;&#2332;&#2346;&#2366; &ndash; &#2349;&#2366;&#2352;&#2340;&#2368;&#2351; &#2332;&#2344;&#2340;&#2366; &#2346;&#2366;&#2352;&#2381;&#2335;&#2368;</strong>
                    <small>&#2344;&#2367;&#2325;&#2366;&#2351; &#2346;&#2381;&#2352;&#2325;&#2379;&#2359;&#2381;&#2336;, &#2313;&#2340;&#2381;&#2340;&#2352;&#2366;&#2326;&#2306;&#2337;</small>
                </span>
                <span class="brand-divider"></span>
            </a>

            <button type="button"
                    class="mobile-menu-button"
                    aria-label="Open navigation"
                    aria-expanded="false"
                    onclick="togglePublicMenu(this)">
                <i class="bi bi-list"></i>
            </button>

            <nav class="main-nav" id="publicNavigation" aria-label="Main navigation">
                <a href="<%= ResolveUrl("~/Home.aspx") %>" class="nav-link">
                    <i class="bi bi-house-door-fill"></i> Home
                </a>
                <a href="<%= ResolveUrl("~/Login.aspx") %>" class="nav-link">
                    <i class="bi bi-box-arrow-in-right"></i> Login
                </a>
                <a href="<%= ResolveUrl("~/Events.aspx") %>" class="nav-link">
                    <i class="bi bi-calendar3"></i> Events
                </a>
                <a href="<%= ResolveUrl("~/Contact.aspx") %>" class="nav-link">
                    <i class="bi bi-envelope"></i> Contact Us
                </a>

                <label class="language-label" for="homeLanguage">Language</label>
                <select id="homeLanguage" class="language-select" aria-label="Language">
                    <option value="hi">&#2361;&#2367;&#2344;&#2381;&#2342;&#2368;</option>
                    <option value="en">English</option>
                </select>
            </nav>
        </div>
    </header>

    <main class="public-event-details-page">
        <nav class="event-breadcrumb" aria-label="Breadcrumb">
            <a href="<%= ResolveUrl("~/Home.aspx") %>">
                <i class="bi bi-house-door"></i> Home
            </a>
            <i class="bi bi-chevron-right"></i>
            <a href="<%= ResolveUrl("~/Events.aspx") %>">Events</a>
            <i class="bi bi-chevron-right"></i>
            <span>Event Details</span>
        </nav>

        <asp:Literal ID="litEventDetails" runat="server" />
    </main>

    <footer class="site-footer" id="site-footer">
        <div class="footer-main">
            <div class="footer-inner">
                <div class="footer-brand">
                    <span class="footer-logo">
                        <img src="<%= ResolveUrl("~/Images/lotus-symbol-black-white.png") %>" alt="Lotus emblem" />
                    </span>
                    <span>
                        <strong>&#2349;&#2366;&#2332;&#2346;&#2366; &ndash; &#2349;&#2366;&#2352;&#2340;&#2368;&#2351; &#2332;&#2344;&#2340;&#2366; &#2346;&#2366;&#2352;&#2381;&#2335;&#2368;</strong>
                        <small>&#2344;&#2367;&#2325;&#2366;&#2351; &#2346;&#2381;&#2352;&#2325;&#2379;&#2359;&#2381;&#2336;, &#2313;&#2340;&#2381;&#2340;&#2352;&#2366;&#2326;&#2306;&#2337;</small>
                    </span>
                </div>

                <span class="footer-separator"></span>

                <div class="footer-value">
                    <i class="bi bi-buildings"></i>
                    <strong>&#2360;&#2358;&#2325;&#2381;&#2340; &#2344;&#2367;&#2325;&#2366;&#2351;</strong>
                </div>

                <div class="footer-value">
                    <i class="bi bi-people-fill"></i>
                    <strong>&#2357;&#2367;&#2325;&#2360;&#2367;&#2340; &#2313;&#2340;&#2381;&#2340;&#2352;&#2366;&#2326;&#2306;&#2337;</strong>
                </div>

                <div class="footer-skyline">
                    <img src="<%= ResolveUrl("~/Images/uttarakhand-temple-skyline.png") %>" alt="Uttarakhand skyline" />
                </div>

                <span class="footer-separator"></span>

                <div class="footer-social">
                    <strong>Follow Us</strong>
                    <a href="#" aria-label="Facebook"><i class="bi bi-facebook"></i></a>
                    <a href="#" aria-label="X"><i class="bi bi-twitter-x"></i></a>
                    <a href="#" aria-label="YouTube"><i class="bi bi-youtube"></i></a>
                    <a href="#" aria-label="Instagram"><i class="bi bi-instagram"></i></a>
                </div>
            </div>
        </div>

        <div class="footer-bottom">
            &copy; <%= DateTime.Now.Year %> BJP Nikay Prakoshth, Uttarakhand. All Rights Reserved.
        </div>
    </footer>

</form>

<script>
function togglePublicMenu(button) {
    var navigation = document.getElementById("publicNavigation");
    if (!navigation) return;
    var isOpen = navigation.classList.toggle("open");
    button.setAttribute("aria-expanded", isOpen ? "true" : "false");
    button.innerHTML = isOpen ? '<i class="bi bi-x-lg"></i>' : '<i class="bi bi-list"></i>';
}

function copyEventLink(url) {
    if (navigator.clipboard && window.isSecureContext) {
        navigator.clipboard.writeText(url).then(function () {
            alert("Event link copied!");
        }).catch(function () {
            window.prompt("Copy this event link:", url);
        });
    } else {
        window.prompt("Copy this event link:", url);
    }
}
</script>
<script src="<%= ResolveUrl("~/Scripts/language-toggle.js?v=11") %>"></script>
</body>
</html>
