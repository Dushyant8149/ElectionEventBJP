<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Events.aspx.cs" Inherits="ElectionCampaign.Events" %>

<!DOCTYPE html>
<html lang="hi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Events | BJP Nikay Prakoshth, Uttarakhand</title>

    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/home-landing.css?v=14") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Scripts/theme-toggle.js?v=1") %>"></script>

    <style>
        .public-events-page {
            width: min(1320px, calc(100% - 48px));
            margin: 0 auto;
            padding: 28px 0 48px;
            color: #172536;
        }

        .public-events-breadcrumb {
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 0 0 18px;
            color: #8993a2;
            font-size: 12.5px;
        }

        .public-events-breadcrumb a {
            color: #d94f00;
            text-decoration: none;
            font-weight: 700;
        }

        .public-events-breadcrumb a:hover {
            text-decoration: underline;
        }

        .public-events-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 18px;
            margin-bottom: 20px;
        }

        .public-events-header h1 {
            margin: 0;
            font-size: clamp(24px, 2.3vw, 32px);
            font-weight: 800;
            color: #172536;
        }

        .public-events-header p {
            margin: 6px 0 0;
            color: #64748b;
            font-size: 14px;
        }

        .public-events-back {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 10px 16px;
            border: 1px solid #dce3eb;
            border-radius: 9px;
            background: #fff;
            color: #263449;
            font-size: 12.5px;
            font-weight: 700;
            text-decoration: none;
            white-space: nowrap;
        }

        .public-events-back:hover {
            color: #d94f00;
            border-color: #f47721;
            background: #fff7f0;
        }

        .public-events-toolbar {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 22px;
        }

        .public-events-search {
            position: relative;
            flex: 1 1 auto;
            min-width: 0;
        }

        .public-events-search i {
            position: absolute;
            left: 14px;
            top: 50%;
            transform: translateY(-50%);
            color: #9a5a31;
            font-size: 14px;
        }

        .public-events-search input {
            width: 100%;
            height: 42px;
            padding: 0 14px 0 40px;
            border: 1px solid #d7dee8;
            border-radius: 9px;
            background: #fff;
            color: #172536;
            font: 600 13px inherit;
            outline: none;
        }

        .public-events-search input:focus,
        .public-events-filter:focus {
            border-color: #f45b08;
            box-shadow: 0 0 0 3px rgba(244, 91, 8, .13);
        }

        .public-events-filter {
            width: 160px;
            height: 42px;
            padding: 0 12px;
            border: 1px solid #f0a36d;
            border-radius: 9px;
            background: #fffaf5;
            color: #172536;
            font: 600 13px inherit;
            outline: none;
            cursor: pointer;
        }

        .public-events-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px;
        }

        .public-event-card {
            display: flex;
            flex-direction: column;
            overflow: hidden;
            border: 1px solid #e2e8f0;
            border-radius: 14px;
            background: #fff;
            box-shadow: 0 3px 12px rgba(20, 35, 55, .045);
            transition: transform .18s ease, box-shadow .18s ease, border-color .18s ease;
        }

        .public-event-card:hover {
            transform: translateY(-3px);
            border-color: #f3c7a8;
            box-shadow: 0 10px 24px rgba(20, 35, 55, .08);
        }

        .public-event-poster-link {
            display: block;
            height: 200px;
            background: linear-gradient(135deg, #fff3e8, #ffe0c2);
            overflow: hidden;
        }

        .public-event-poster {
            width: 100%;
            height: 100%;
            object-fit: cover;
            display: block;
        }

        .public-event-no-poster {
            width: 100%;
            height: 100%;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            gap: 8px;
            color: #e85b00;
            font-weight: 700;
            font-size: 13px;
        }

        .public-event-no-poster i {
            font-size: 38px;
        }

        .public-event-body {
            flex: 1;
            display: flex;
            flex-direction: column;
            padding: 18px;
        }

        .public-event-date {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            color: #d94f00;
            font-size: 12px;
            font-weight: 700;
            margin-bottom: 8px;
        }

        .public-event-title {
            margin: 0 0 8px;
            font-size: 17px;
            font-weight: 800;
            color: #172536;
            line-height: 1.35;
        }

        .public-event-desc {
            margin: 0 0 12px;
            color: #475569;
            font-size: 13px;
            line-height: 1.55;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }

        .public-event-location {
            display: flex;
            align-items: center;
            gap: 6px;
            color: #64748b;
            font-size: 12.5px;
            font-weight: 600;
            margin-bottom: 14px;
        }

        .public-event-footer {
            margin-top: auto;
            padding-top: 12px;
            border-top: 1px solid #f1f5f9;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
        }

        .public-event-status {
            display: inline-flex;
            align-items: center;
            padding: 4px 11px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            background: #e6f7ed;
            color: #16834e;
        }

        .public-event-status.completed {
            background: #dbeafe;
            color: #1e3a8a;
        }

        .public-event-details-link {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            color: #d94f00;
            font-size: 12.5px;
            font-weight: 800;
            text-decoration: none;
        }

        .public-event-details-link:hover {
            text-decoration: underline;
        }

        .public-events-empty {
            padding: 48px 24px;
            text-align: center;
            border: 1px dashed #cbd5e1;
            border-radius: 14px;
            background: #f8fafc;
            color: #64748b;
        }

        .public-events-empty i {
            font-size: 38px;
            color: #f45b08;
        }

        .public-events-empty h3 {
            margin: 12px 0 6px;
            color: #172536;
            font-weight: 800;
        }

        @media (max-width: 980px) {
            .public-events-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 640px) {
            .public-events-page {
                width: calc(100% - 24px);
                padding: 20px 0 34px;
            }

            .public-events-header,
            .public-events-toolbar {
                flex-direction: column;
                align-items: stretch;
            }

            .public-events-back {
                align-self: flex-start;
            }

            .public-events-filter {
                width: 100%;
            }

            .public-events-grid {
                grid-template-columns: 1fr;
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

    <main class="public-events-page">
        <nav class="public-events-breadcrumb" aria-label="Breadcrumb">
            <a href="<%= ResolveUrl("~/Home.aspx") %>"><i class="bi bi-house-door"></i> Home</a>
            <i class="bi bi-chevron-right"></i>
            <span>Events</span>
        </nav>

        <div class="public-events-header">
            <div>
                <h1>Campaign Events</h1>
                <p>Explore upcoming and completed campaign programmes across Uttarakhand.</p>
            </div>
            <a class="public-events-back" href="<%= ResolveUrl("~/Home.aspx") %>">
                <i class="bi bi-arrow-left"></i> Back to Home
            </a>
        </div>

        <div class="public-events-toolbar">
            <div class="public-events-search">
                <i class="bi bi-search"></i>
                <input type="search" id="publicEventSearch" placeholder="Search by event name, location or state..." autocomplete="off" />
            </div>
            <select id="publicEventStatus" class="public-events-filter" aria-label="Filter events by status">
                <option value="">All Status</option>
                <option value="active">Active</option>
                <option value="completed">Completed</option>
            </select>
        </div>

        <div class="public-events-grid" id="publicEventsGrid">
            <asp:Literal ID="litPublicEvents" runat="server" />
        </div>

        <div class="public-events-empty" id="publicEventsEmptyFilter" style="display:none;">
            <i class="bi bi-search"></i>
            <h3>No matching events found</h3>
            <p>Try changing your search text or status filter.</p>
        </div>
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

(function () {
    var searchInput = document.getElementById("publicEventSearch");
    var statusSelect = document.getElementById("publicEventStatus");
    var grid = document.getElementById("publicEventsGrid");
    var emptyState = document.getElementById("publicEventsEmptyFilter");

    if (!searchInput || !statusSelect || !grid || !emptyState) return;

    var cards = Array.prototype.slice.call(grid.querySelectorAll(".public-event-card"));
    if (!cards.length) return;

    function filterPublicEvents() {
        var query = searchInput.value.trim().toLowerCase();
        var selectedStatus = statusSelect.value.trim().toLowerCase();
        var visibleCount = 0;

        cards.forEach(function (card) {
            var searchData = (card.getAttribute("data-search") || "").toLowerCase();
            var cardStatus = (card.getAttribute("data-status") || "").toLowerCase();
            var matchesSearch = query === "" || searchData.indexOf(query) !== -1;
            var matchesStatus = selectedStatus === "" || cardStatus === selectedStatus;
            var visible = matchesSearch && matchesStatus;

            card.style.display = visible ? "" : "none";
            if (visible) visibleCount++;
        });

        emptyState.style.display = visibleCount === 0 ? "block" : "none";
    }

    searchInput.addEventListener("input", filterPublicEvents);
    searchInput.addEventListener("search", filterPublicEvents);
    searchInput.addEventListener("keydown", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();
            filterPublicEvents();
        }
    });
    statusSelect.addEventListener("change", filterPublicEvents);
})();
</script>
<script src="<%= ResolveUrl("~/Scripts/language-toggle.js?v=11") %>"></script>
</body>
</html>
