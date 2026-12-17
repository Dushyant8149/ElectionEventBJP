
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="ElectionCampaign.Home" %>

<!DOCTYPE html>
<html lang="hi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>BJP Nikay Prakoshth, Uttarakhand | Nikay Shankhnaad</title>

    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />

    <link href="<%= ResolveUrl("~/Content/home-landing.css?v=14") %>" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Scripts/theme-toggle.js?v=1") %>"></script>
    <link href="<%= ResolveUrl("~/Content/theme.css?v=1") %>" rel="stylesheet" />
</head>

<body>
<form id="form1" runat="server">

    <!-- PUBLIC HEADER -->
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

                <a href="#latest-updates" class="nav-link">
                    <i class="bi bi-calendar3"></i> Events
                </a>

                

                <label class="language-label" for="homeLanguage">Language</label>
                <select id="homeLanguage" class="language-select" aria-label="Language">
                    <option value="hi">&#2361;&#2367;&#2344;&#2381;&#2342;&#2368;</option>
                    <option value="en">English</option>
                </select>

            </nav>
        </div>
    </header>

    <!-- HERO BANNER CAROUSEL -->
    <section class="hero-section" id="about-campaign" aria-label="Nikay Shankhnaad campaign">
        <div class="hero-carousel" id="heroCarousel">
            <div class="hero-carousel-track" id="heroCarouselTrack">
                <asp:Repeater ID="rptHeroBanners" runat="server">
                    <ItemTemplate>
                        <div class="hero-slide">
                            <img src='<%# ResolveUrl(Convert.ToString(Eval("ImagePath"))) %>'
                                 alt='<%# Server.HtmlEncode(Convert.ToString(Eval("FileName"))) %>'
                                 class="hero-banner" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <button type="button" class="hero-carousel-btn hero-carousel-prev" id="heroCarouselPrev" aria-label="Previous banner">
                <i class="bi bi-chevron-left"></i>
            </button>
            <button type="button" class="hero-carousel-btn hero-carousel-next" id="heroCarouselNext" aria-label="Next banner">
                <i class="bi bi-chevron-right"></i>
            </button>
            <div class="hero-carousel-dots" id="heroCarouselDots"></div>
        </div>
    </section>

    <!-- QUICK ACTIONS -->
    <section class="quick-actions" aria-label="Quick links">

        <div class="quick-actions-inner">

            <!-- REGISTER -->
            <a href="<%= ResolveUrl("~/UserRegistration.aspx?mode=qr&eventId=1") %>" class="quick-action action-register">

                <span class="action-icon">
                    <i class="bi bi-qr-code-scan"></i>
                </span>

                <span class="action-copy">
                    <strong>Scan &amp; Register</strong>
                    <small>QR को स्कैन कर अभियान से जुड़ें</small>

                    <span class="action-button">
                        Register Now <i class="bi bi-arrow-right"></i>
                    </span>
                </span>

            </a>

            <!-- WHATSAPP -->
            <a href="https://chat.whatsapp.com/REPLACE_WITH_GROUP_INVITE"
               class="quick-action action-whatsapp"
               target="_blank"
               rel="noopener noreferrer">

                <span class="action-icon">
                    <i class="bi bi-whatsapp"></i>
                </span>

                <span class="action-copy">
                    <strong>Join WhatsApp Group</strong>
                    <small>अभियान की ताज़ा जानकारी सीधे अपने मोबाइल पर पाएं</small>

                    <span class="action-button">
                        Join Now <i class="bi bi-arrow-right"></i>
                    </span>
                </span>

            </a>

            <!-- EVENTS -->
            <a href="<%= ResolveUrl("~/Events.aspx") %>" class="quick-action action-events">

                <span class="action-icon">
                    <i class="bi bi-calendar-event"></i>
                </span>

                <span class="action-copy">
                    <strong>Upcoming Events</strong>
                    <small>आगामी कार्यक्रमों और जनसभाओं की जानकारी</small>

                    <span class="action-button">
                        View Events <i class="bi bi-arrow-right"></i>
                    </span>
                </span>

            </a>

            <!-- CAMPAIGN UPDATES -->
            <a href="<%= ResolveUrl("~/Events.aspx") %>" class="quick-action action-updates">

                <span class="action-icon">
                    <i class="bi bi-megaphone"></i>
                </span>

                <span class="action-copy">
                    <strong>Latest Events</strong>
                    <small>आगामी कार्यक्रम और जनसभाओं की जानकारी</small>

                    <span class="action-button">
                        View Events <i class="bi bi-arrow-right"></i>
                    </span>
                </span>

            </a>

            <!-- JOIN AND SUPPORT -->
            <a href="#join-support" class="quick-action action-support">

                <span class="action-icon">
                    <i class="bi bi-people-fill"></i>
                </span>

                <span class="action-copy">
                    <strong>Join &amp; Support</strong>
                    <small>अभियान से जुड़ें और अपना सहयोग दें</small>

                    <span class="action-button">
                        Get Involved <i class="bi bi-arrow-right"></i>
                    </span>
                </span>

            </a>

        </div>
    </section>

    <!-- LATEST CAMPAIGN UPDATES -->
    <main class="updates-section" id="latest-updates">

        <section class="updates-main">

            <div class="updates-heading">

                <div>
                    <span class="section-label">EVENTS &amp; PROGRAMMES</span>
                    <h1>Upcoming Events</h1>
                    <span class="heading-accent"></span>
                </div>

                <a href="<%= ResolveUrl("~/Events.aspx") %>" class="view-all">
                    View All Events <i class="bi bi-arrow-right"></i>
                </a>

            </div>

            <!-- DATABASE BOUND LATEST EVENTS CAROUSEL -->
            <div class="events-carousel-shell" id="homeEventsCarousel">
                <div class="events-carousel-track" id="homeEventsTrack">

                    <asp:Repeater ID="rptLatestEvents" runat="server">
                        <ItemTemplate>
                            <article class="post-card">

                                <a class="post-image"
                                   href='<%# ResolveUrl("~/EventDetails.aspx?id=" + Convert.ToString(Eval("EventID"))) %>'
                                   aria-label="View event details">

                                    <asp:Image ID="imgEventPoster" runat="server"
                                               ImageUrl='<%# GetEventImageUrl(Eval("PosterPath")) %>'
                                               AlternateText='<%# Server.HtmlEncode(Convert.ToString(Eval("EventName"))) %>'
                                               CssClass="event-poster-image"
                                               Visible='<%# HasEventImage(Eval("PosterPath")) %>' />

                                    <asp:Panel ID="pnlEventImagePlaceholder" runat="server"
                                               Visible='<%# !HasEventImage(Eval("PosterPath")) %>'
                                               CssClass="event-image-placeholder"
                                               style="height:100%; min-height:150px; display:flex; align-items:center; justify-content:center; flex-direction:column; gap:8px; background:linear-gradient(135deg,#fff3e8,#ffe0c2); color:#e85b00;">
                                        <i class="bi bi-calendar-event" style="font-size:42px;"></i>
                                        <span style="font-weight:700;">Event 
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            
                                            er</span>
                                    </asp:Panel>

                                    <span class="post-category">Event</span>
                                </a>

                                <div class="post-content">

                                    <div class="post-date">
                                        <i class="bi bi-calendar-event"></i>
                                        <%# Eval("EventDate", "{0:dd MMM, yyyy}") %>
                                    </div>

                                    <h2><%#: Eval("EventName") %></h2>

                                    <p><%#: Eval("EventDescription") %></p>
                                    <p>
                                        <i class="bi bi-geo-alt"></i>
                                        <%#: Eval("Location") %>, <%#: Eval("State") %>
                                    </p>

                                    <a href='<%# ResolveUrl("~/EventDetails.aspx?id=" + Convert.ToString(Eval("EventID"))) %>' class="read-more">
                                        View Event Details
                                        <i class="bi bi-arrow-right"></i>
                                    </a>

                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>

                </div>

                <div class="events-carousel-controls" id="homeEventsControls">
                    <button type="button" class="events-carousel-btn" id="homeEventsPrev" aria-label="Previous events">
                        <i class="bi bi-arrow-left"></i>
                    </button>
                    <div class="events-carousel-dots" id="homeEventsDots"></div>
                    <button type="button" class="events-carousel-btn" id="homeEventsNext" aria-label="Next events">
                        <i class="bi bi-arrow-right"></i>
                    </button>
                </div>

                <!-- EMPTY STATE -->
                <asp:Panel ID="pnlNoEvents" runat="server" Visible="false" CssClass="empty-posts">
                    <i class="bi bi-calendar-event"></i>
                    <h2>No Upcoming Events</h2>
                    <p>Upcoming campaign events will appear here.</p>
                </asp:Panel>

            </div>

        </section>

        <!-- REGISTRATION POSTER CAROUSEL -->
        <aside class="join-panel" id="join-support">
            <div class="join-carousel" id="joinCarousel">
                <div class="join-carousel-track" id="joinCarouselTrack">
                    <asp:Repeater ID="rptSidePosters" runat="server">
                        <ItemTemplate>
                            <div class="join-slide">
                                <img src='<%# ResolveUrl(Convert.ToString(Eval("ImagePath"))) %>'
                                     alt='<%# Server.HtmlEncode(Convert.ToString(Eval("FileName"))) %>'
                                     class="join-banner-image" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div class="join-carousel-dots" id="joinCarouselDots"></div>
            </div>

            <a href="<%= ResolveUrl("~/UserRegistration.aspx?mode=qr&eventId=1") %>" class="join-button">
                Register Now <i class="bi bi-arrow-right"></i>
            </a>

        </aside>

    </main>

    <!-- FOOTER -->
    <footer class="site-footer" id="site-footer">

        <div class="footer-main">

            <div class="footer-inner">

                <div class="footer-brand">

                    <span class="footer-logo">
                        <img src="<%= ResolveUrl("~/Images/lotus-symbol-black-white.png") %>"
                             alt="Lotus emblem" />
                    </span>

                    <span>
                        <strong>भाजपा – भारतीय जनता पार्टी</strong>
                        <small>निकाय प्रकोष्ठ, उत्तराखंड</small>
                    </span>

                </div>

                <span class="footer-separator"></span>

                <div class="footer-value">
                    <i class="bi bi-buildings"></i>
                    <strong>सशक्त निकाय</strong>
                </div>

                <div class="footer-value">
                    <i class="bi bi-people-fill"></i>
                    <strong>विकसित उत्तराखंड</strong>
                </div>

                <div class="footer-skyline">
                    <img src="<%= ResolveUrl("~/Images/uttarakhand-temple-skyline.png") %>"
                         alt="Uttarakhand skyline" />
                </div>

                <span class="footer-separator"></span>

                <div class="footer-social">

                    <strong>Follow Us</strong>

                    <a href="#" aria-label="Facebook">
                        <i class="bi bi-facebook"></i>
                    </a>

                    <a href="#" aria-label="X">
                        <i class="bi bi-twitter-x"></i>
                    </a>

                    <a href="#" aria-label="YouTube">
                        <i class="bi bi-youtube"></i>
                    </a>

                    <a href="#" aria-label="Instagram">
                        <i class="bi bi-instagram"></i>
                    </a>

                </div>

            </div>

        </div>

        <div class="footer-bottom">
            &copy; <%= DateTime.Now.Year %> BJP Nikay Prakoshth, Uttarakhand. All Rights Reserved.
        </div>

    </footer>

</form>

<!-- MOBILE NAVIGATION SCRIPT -->
<script>
function togglePublicMenu(button) {
    var navigation = document.getElementById("publicNavigation");

    if (!navigation) {
        return;
    }

    var isOpen = navigation.classList.toggle("open");

    button.setAttribute("aria-expanded", isOpen ? "true" : "false");

    button.innerHTML = isOpen
        ? '<i class="bi bi-x-lg"></i>'
        : '<i class="bi bi-list"></i>';
}

document.addEventListener("click", function (event) {
    var navigation = document.getElementById("publicNavigation");
    var button = document.querySelector(".mobile-menu-button");

    if (navigation && button &&
        !navigation.contains(event.target) &&
        !button.contains(event.target)) {

        navigation.classList.remove("open");

        button.setAttribute("aria-expanded", "false");

        button.innerHTML = '<i class="bi bi-list"></i>';
    }
});

(function () {
    function initSingleSlideCarousel(options) {
        var container = document.getElementById(options.containerId);
        var track = document.getElementById(options.trackId);
        var dotsBox = document.getElementById(options.dotsId);
        var prevBtn = options.prevId ? document.getElementById(options.prevId) : null;
        var nextBtn = options.nextId ? document.getElementById(options.nextId) : null;
        if (!container || !track) return;

        var slides = track.children;
        var total = slides.length;
        if (total <= 1) {
            if (prevBtn) prevBtn.style.display = "none";
            if (nextBtn) nextBtn.style.display = "none";
            if (dotsBox) dotsBox.style.display = "none";
            return;
        }

        var current = 0;
        var timer = null;
        var dots = [];

        if (dotsBox) {
            dotsBox.innerHTML = "";
            for (var i = 0; i < total; i++) {
                (function (index) {
                    var dot = document.createElement("button");
                    dot.type = "button";
                    dot.className = options.dotClass + (index === 0 ? " active" : "");
                    dot.setAttribute("aria-label", "Slide " + (index + 1));
                    dot.addEventListener("click", function () {
                        goTo(index);
                        restartAuto();
                    });
                    dotsBox.appendChild(dot);
                    dots.push(dot);
                })(i);
            }
        }

        function goTo(index) {
            current = (index + total) % total;
            track.style.transform = "translateX(-" + (current * 100) + "%)";
            dots.forEach(function (dot, idx) {
                dot.classList.toggle("active", idx === current);
            });
        }

        function startAuto() {
            stopAuto();
            timer = window.setInterval(function () {
                if (document.hidden) return;
                goTo(current + 1);
            }, options.intervalMs || 4500);
        }

        function stopAuto() {
            if (timer) {
                window.clearInterval(timer);
                timer = null;
            }
        }

        function restartAuto() {
            startAuto();
        }

        if (prevBtn) {
            prevBtn.addEventListener("click", function () {
                goTo(current - 1);
                restartAuto();
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener("click", function () {
                goTo(current + 1);
                restartAuto();
            });
        }

        var touchStartX = 0;
        container.addEventListener("touchstart", function (e) {
            touchStartX = e.changedTouches[0].clientX;
        }, { passive: true });
        container.addEventListener("touchend", function (e) {
            var delta = e.changedTouches[0].clientX - touchStartX;
            if (Math.abs(delta) > 40) {
                goTo(delta < 0 ? current + 1 : current - 1);
                restartAuto();
            }
        }, { passive: true });

        container.addEventListener("mouseenter", stopAuto);
        container.addEventListener("mouseleave", startAuto);
        startAuto();
    }

    function initHomeEventsCarousel() {
        var shell = document.getElementById("homeEventsCarousel");
        var track = document.getElementById("homeEventsTrack");
        var controls = document.getElementById("homeEventsControls");
        var dotsBox = document.getElementById("homeEventsDots");
        var prevBtn = document.getElementById("homeEventsPrev");
        var nextBtn = document.getElementById("homeEventsNext");
        if (!shell || !track || !controls) return;

        var originalCards = Array.prototype.slice.call(track.querySelectorAll(".post-card"));
        var originalCount = originalCards.length;
        if (originalCount <= 1) {
            controls.style.display = "none";
            return;
        }

        // Clone cards once so even 2-3 events scroll continuously in a seamless loop.
        originalCards.forEach(function (card) {
            var clone = card.cloneNode(true);
            clone.setAttribute("aria-hidden", "true");
            track.appendChild(clone);
        });

        var allCards = Array.prototype.slice.call(track.querySelectorAll(".post-card"));
        var currentIndex = 0;
        var timer = null;

        function getGap() {
            return window.innerWidth <= 620 ? 12 : 14;
        }

        function getStepWidth() {
            return allCards[0].getBoundingClientRect().width + getGap();
        }

        function applyTransform(animate) {
            track.style.transition = animate ? "transform .48s cubic-bezier(.22, .61, .36, 1)" : "none";
            track.style.transform = "translateX(-" + (currentIndex * getStepWidth()) + "px)";

            if (dotsBox) {
                var activeDot = ((currentIndex % originalCount) + originalCount) % originalCount;
                var dots = dotsBox.querySelectorAll(".events-carousel-dot");
                dots.forEach(function (dot, idx) {
                    dot.classList.toggle("active", idx === activeDot);
                });
            }
        }

        function renderDots() {
            if (!dotsBox) return;
            controls.style.display = "flex";
            dotsBox.innerHTML = "";
            for (var i = 0; i < originalCount; i++) {
                (function (idx) {
                    var dot = document.createElement("button");
                    dot.type = "button";
                    dot.className = "events-carousel-dot" + (idx === (currentIndex % originalCount) ? " active" : "");
                    dot.setAttribute("aria-label", "Event slide " + (idx + 1));
                    dot.addEventListener("click", function () {
                        goTo(idx);
                        restartAuto();
                    });
                    dotsBox.appendChild(dot);
                })(i);
            }
        }

        function goTo(index) {
            if (index < 0) {
                currentIndex = originalCount;
                applyTransform(false);
                void track.offsetWidth;
                currentIndex = originalCount - 1;
                applyTransform(true);
                return;
            }

            if (index > originalCount) {
                currentIndex = currentIndex % originalCount;
                applyTransform(false);
                void track.offsetWidth;
                currentIndex = currentIndex + 1;
                applyTransform(true);
                return;
            }

            currentIndex = index;
            applyTransform(true);
        }

        track.addEventListener("transitionend", function (e) {
            if (e.target !== track || e.propertyName !== "transform") return;
            if (currentIndex >= originalCount) {
                currentIndex = currentIndex % originalCount;
                applyTransform(false);
            }
        });

        function startAuto() {
            stopAuto();
            timer = window.setInterval(function () {
                if (document.hidden) return;
                goTo(currentIndex + 1);
            }, 3000);
        }

        function stopAuto() {
            if (timer) {
                window.clearInterval(timer);
                timer = null;
            }
        }

        function restartAuto() {
            startAuto();
        }

        if (prevBtn) {
            prevBtn.addEventListener("click", function () {
                goTo(currentIndex - 1);
                restartAuto();
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener("click", function () {
                goTo(currentIndex + 1);
                restartAuto();
            });
        }

        var touchStartX = 0;
        shell.addEventListener("touchstart", function (e) {
            touchStartX = e.changedTouches[0].clientX;
        }, { passive: true });
        shell.addEventListener("touchend", function (e) {
            var delta = e.changedTouches[0].clientX - touchStartX;
            if (Math.abs(delta) > 40) {
                goTo(delta < 0 ? currentIndex + 1 : currentIndex - 1);
                restartAuto();
            }
        }, { passive: true });

        window.addEventListener("resize", function () {
            applyTransform(false);
        });

        shell.addEventListener("mouseenter", stopAuto);
        shell.addEventListener("mouseleave", startAuto);

        renderDots();
        applyTransform(false);
        startAuto();
    }

    function initAllCarousels() {
        initSingleSlideCarousel({
            containerId: "heroCarousel",
            trackId: "heroCarouselTrack",
            dotsId: "heroCarouselDots",
            prevId: "heroCarouselPrev",
            nextId: "heroCarouselNext",
            dotClass: "hero-carousel-dot",
            intervalMs: 3000
        });

        initSingleSlideCarousel({
            containerId: "joinCarousel",
            trackId: "joinCarouselTrack",
            dotsId: "joinCarouselDots",
            dotClass: "join-carousel-dot",
            intervalMs: 3000
        });

        initHomeEventsCarousel();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initAllCarousels);
    } else {
        initAllCarousels();
    }
})();
</script>
<script src="<%= ResolveUrl("~/Scripts/language-toggle.js?v=11") %>"></script>

</body>
</html>
