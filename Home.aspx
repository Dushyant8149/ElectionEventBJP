
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="ElectionCampaign.Home" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>BJP Nikay Prakoshth, Uttarakhand | Nikay Shankhnaad</title>

    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />

    <link href="<%= ResolveUrl("~/Content/home-landing.css?v=10") %>" rel="stylesheet" />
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
                    <strong>भाजपा – भारतीय जनता पार्टी</strong>
                    <small>निकाय प्रकोष्ठ, उत्तराखंड</small>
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

                <a href="<%= ResolveUrl("~/Home.aspx") %>" class="nav-link active">
                    <i class="bi bi-house-door-fill"></i> Home
                </a>

                 <a href="<%= ResolveUrl("~/Login.aspx") %>" class="nav-link active">
                     <i class="bi bi-box-arrow-in-right"></i> Login
 </a>

                <a href="#about-campaign" class="nav-link">
                    <i class="bi bi-house-heart"></i> About Us
                </a>

                <a href="<%= ResolveUrl("~/Events.aspx") %>" class="nav-link">
                    <i class="bi bi-calendar3"></i> Events
                </a>

                <a href="#join-support" class="nav-link">
                    <i class="bi bi-people"></i> Join &amp; Support
                </a>

                <a href="#site-footer" class="nav-link">
                    <i class="bi bi-envelope"></i> Contact Us
                </a>

            </nav>
        </div>
    </header>

    <!-- HERO BANNER -->
    <section class="hero-section" id="about-campaign" aria-label="Nikay Shankhnaad campaign">

        <img src="<%= ResolveUrl("~/Images/bjp-nikay-banner.jpeg") %>"
             alt="BJP Nikay Prakoshth Uttarakhand - Nikay Shankhnaad"
             class="hero-banner" />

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

                <a href="<%= ResolveUrl("~/Admin/Events.aspx") %>" class="view-all">
                    View All Events <i class="bi bi-arrow-right"></i>
                </a>

            </div>

            <!-- DATABASE BOUND LATEST EVENTS -->
            <div class="events-grid">

                <asp:Repeater ID="rptLatestEvents" runat="server">
                    <ItemTemplate>
                        <article class="post-card">

                            <a class="post-image"
                               href='<%# ResolveUrl("~/Admin/EventDetails.aspx?id=" + Convert.ToString(Eval("EventID"))) %>'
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
                                    <span style="font-weight:700;">Event Poster</span>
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

                                <a href='<%# ResolveUrl("~/Admin/EventDetails.aspx?id=" + Convert.ToString(Eval("EventID"))) %>' class="read-more">
                                    View Event Details
                                    <i class="bi bi-arrow-right"></i>
                                </a>

                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>

                <!-- EMPTY STATE -->
                <asp:Panel ID="pnlNoEvents" runat="server" Visible="false" CssClass="empty-posts">
                    <i class="bi bi-calendar-event"></i>
                    <h2>No Upcoming Events</h2>
                    <p>Upcoming campaign events will appear here.</p>
                </asp:Panel>

            </div>

        </section>

        <!-- REGISTRATION POSTER -->
        <aside class="join-panel" id="join-support">

            <img src="<%= ResolveUrl("~/Images/campaign-hero-banner.png") %>"
                 alt="Join the Nikay Shankhnaad Campaign"
                 class="join-banner-image" />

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
            © <%= DateTime.Now.Year %> BJP Nikay Prakoshth, Uttarakhand. All Rights Reserved.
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
</script>

</body>
</html>
