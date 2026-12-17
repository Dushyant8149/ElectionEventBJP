<%@ Page Title="Events Management" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Events.aspx.cs" Inherits="ElectionCampaign.Admin.Events" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/events.css?v=20261210") %>" rel="stylesheet" />

    <style>
        .event-poster-thumb {
            width: 64px;
            height: 64px;
            object-fit: cover;
            border-radius: 8px;
            border: 1px solid #e5e7eb;
            background: #f8fafc;
        }

        .event-poster-preview {
            display: block;
            max-width: 220px;
            max-height: 160px;
            object-fit: contain;
            margin-top: 10px;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            padding: 4px;
            background: #fff;
        }

        .event-no-poster {
            color: #8a8a8a;
            font-size: 12px;
        }

        .latest-events-section { margin: 28px 0; }
        .latest-events-heading { display:flex; align-items:center; justify-content:space-between; gap:12px; margin-bottom:16px; }
        .latest-events-heading h4 { margin:0; color:#1f2937; font-size:20px; font-weight:700; }
        .latest-events-heading p { margin:4px 0 0; color:#8a94a6; font-size:13px; }
        .event-carousel-shell { position:relative; overflow:hidden; }
        .event-carousel-track { display:flex; transition:transform .45s ease; will-change:transform; }
        .event-carousel-slide { flex:0 0 100%; display:grid; grid-template-columns:repeat(3,minmax(0,1fr)); gap:20px; }
        .latest-event-card { min-width:0; overflow:hidden; background:#fff; border:1px solid #e8edf3; border-radius:12px; box-shadow:0 2px 8px rgba(15,23,42,.05); }
        .latest-event-card .event-poster-thumb { display:block; width:100%; height:190px; object-fit:cover; border:0; border-radius:0; }
        .latest-event-card .event-no-poster { display:flex; align-items:center; justify-content:center; height:190px; background:#f3f6fa; }
        .latest-event-card-body { padding:15px; }
        .latest-event-card-body h5 { margin:0 0 9px; color:#253247; font-size:16px; font-weight:650; overflow-wrap:anywhere; }
        .latest-event-title-link { color:inherit; text-decoration:none; }
        .latest-event-title-link:hover { color:#2563eb; }
        .latest-event-meta { display:flex; align-items:center; gap:7px; margin:7px 0; color:#697586; font-size:13px; }
        .latest-event-footer { display:flex; align-items:center; justify-content:space-between; gap:10px; margin-top:14px; }
        .latest-event-view { color:#2563eb; font-size:13px; font-weight:600; text-decoration:none; }
        .latest-event-view:hover { text-decoration:underline; }
        .event-carousel-controls { display:flex; align-items:center; justify-content:center; gap:12px; margin-top:18px; }
        .event-carousel-arrow { width:38px; height:38px; border:1px solid #d5deea; border-radius:50%; background:#fff; color:#526174; display:inline-flex; align-items:center; justify-content:center; cursor:pointer; }
        .event-carousel-arrow:hover:not(:disabled) { background:#eef6ff; color:#2563eb; border-color:#93c5fd; }
        .event-carousel-arrow:disabled { opacity:.35; cursor:not-allowed; }
        .event-carousel-dots { display:flex; align-items:center; justify-content:center; gap:7px; }
        .event-carousel-dot { width:9px; height:9px; padding:0; border:0; border-radius:50%; background:#cbd5e1; cursor:pointer; }
        .event-carousel-dot.active { background:#2563eb; transform:scale(1.2); }
        .event-view-all-wrap { display:flex; justify-content:center; margin-top:20px; }
        .event-view-all-btn { border:0; border-radius:24px; padding:10px 25px; background:#0ea5e9; color:#fff; font-weight:600; box-shadow:0 3px 8px rgba(14,165,233,.22); }
        .event-view-all-btn:hover { background:#0284c7; }
        .all-events-grid-section { display:none; margin:24px 0; }
        .all-events-grid-section.show { display:block; }
        .all-events-grid { display:grid; grid-template-columns:repeat(3,minmax(0,1fr)); gap:20px; }
        .latest-events-empty { grid-column:1 / -1; padding:28px; color:#8a94a6; text-align:center; background:#fff; border:1px dashed #d8e0e9; border-radius:12px; }
        @media (max-width:900px) { .event-carousel-slide,.all-events-grid { grid-template-columns:repeat(2,minmax(0,1fr)); } }
        @media (max-width:600px) { .event-carousel-slide,.all-events-grid { grid-template-columns:1fr; } .latest-event-card .event-poster-thumb,.latest-event-card .event-no-poster { height:180px; } }


        .event-platform-options { display:flex; gap:22px; align-items:center; flex-wrap:wrap; }
        .event-platform-options label { display:inline-flex; align-items:center; gap:7px; margin:0; }
        .event-platform-options input { margin:0; }

        /* Event editor visibility and layout fallback */
        .event-editor-page { display:none; width:100%; }
        .event-editor-grid {
            display:grid;
            grid-template-columns:minmax(0, 1.2fr) minmax(320px, .85fr);
            align-items:start;
            gap:20px;
        }
        .event-editor-card, .event-preview-card {
            min-width:0;
            background:#fff;
            border:1px solid #e9edf2;
            border-radius:11px;
            padding:22px;
            box-shadow:0 2px 8px rgba(23,37,54,.04);
        }
        .event-form-grid.two-col {
            display:grid;
            grid-template-columns:repeat(3,minmax(0,1fr));
            gap:0 17px;
        }
        .event-form-group.full-width { grid-column:1 / -1; }
        .event-editor-page .event-input {
            display:block;
            width:100%;
            min-height:42px;
            padding:10px 12px;
            border:1px solid #dce3eb;
            border-radius:7px;
            background:#fff;
            color:#344256;
            font-size:13px;
        }
        .event-editor-page .event-input:focus {
            outline:none;
            border-color:#f47721;
            box-shadow:0 0 0 3px rgba(244,119,33,.09);
        }
        .event-editor-page .event-textarea { min-height:105px; resize:vertical; }
        .event-preview-card { position:sticky; top:20px; }
        .event-preview-media {
            display:flex;
            min-height:210px;
            max-height:300px;
            align-items:center;
            justify-content:center;
            overflow:hidden;
            background:#f3f6fa;
            border-radius:9px;
        }
        .event-preview-media img, .event-preview-media video {
            display:block;
            width:100%;
            max-height:300px;
            object-fit:cover;
        }
        .event-preview-status.inactive {
            color:#667085;
            background:#f0f2f5;
        }
        .event-upload-area.dragging {
            background:#fff0e5;
            border-color:#f47721;
        }
        .event-form-actions {
            display:flex;
            flex-wrap:wrap;
            gap:9px;
        }
        .event-form-actions input {
            min-height:40px;
            padding:9px 15px;
            border-radius:7px;
            font-size:12px;
            font-weight:600;
            cursor:pointer;
        }
        @media (max-width:1100px) {
            .event-editor-grid { grid-template-columns:minmax(0,1fr); }
            .event-preview-card { position:static; }
        }
        @media (max-width:700px) {
            .event-form-grid.two-col { grid-template-columns:1fr; }
            .event-form-group.full-width { grid-column:auto; }
            .event-editor-card, .event-preview-card { padding:15px; }
            .event-form-actions { flex-direction:column; }
            .event-form-actions input { width:100%; }
        }

        /* Refined In Focus carousel and editor layout */
        .events-page .latest-events-section {
            margin: 26px 0 24px;
        }

        .events-page .latest-events-heading {
            margin-bottom: 14px;
        }

        .events-page .latest-events-heading h4 {
            color: #172536;
            font-size: 18px;
            font-weight: 750;
        }

        .events-page .latest-events-heading p {
            color: #778397;
            font-size: 12px;
        }

        .events-page .event-carousel-slide {
            gap: 16px;
        }

        .events-page .latest-event-card {
            display: flex;
            flex-direction: column;
            height: 100%;
            border: 1px solid #e7ebf0;
            border-radius: 11px;
            box-shadow: 0 2px 8px rgba(23,37,54,.04);
            transition: transform .2s ease, box-shadow .2s ease;
        }

        .events-page .latest-event-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 18px rgba(23,37,54,.08);
        }

        .events-page .latest-event-poster-link {
            display: block;
            height: 168px;
            overflow: hidden;
            background: #f3f6fa;
        }

        .events-page .latest-event-card .event-poster-thumb {
            width: 100%;
            height: 100%;
            object-fit: cover;
            border: 0;
            border-radius: 0;
        }

        .events-page .latest-event-card .event-no-poster {
            display: flex;
            width: 100%;
            height: 168px;
            align-items: center;
            justify-content: center;
            background: #f3f6fa;
            color: #8a96a7;
            font-size: 12px;
        }

        .events-page .latest-event-card-body {
            display: flex;
            flex: 1;
            flex-direction: column;
            padding: 14px 15px;
        }

        .events-page .latest-event-card-body h5 {
            color: #253247;
            font-size: 14px;
            line-height: 1.4;
        }

        .events-page .latest-event-meta {
            color: #718096;
            font-size: 11px;
        }

        .events-page .latest-event-footer {
            margin-top: auto;
            padding-top: 12px;
        }

        .events-page .latest-event-view,
        .events-page .latest-event-title-link:hover {
            color: #e76512;
        }

        .events-page .event-carousel-controls {
            margin-top: 15px;
        }

        .events-page .event-carousel-arrow {
            width: 34px;
            height: 34px;
            border-color: #dfe5ec;
            color: #526174;
        }

        .events-page .event-carousel-arrow:hover:not(:disabled) {
            background: #fff1e6;
            color: #e76512;
            border-color: #f7b27e;
        }

        .events-page .event-carousel-dot.active {
            background: #f47721;
        }

        .events-page .event-view-all-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 38px;
            padding: 9px 22px;
            border-radius: 7px;
            background: #f47721;
            color: #ffffff;
            text-decoration: none;
            font-size: 12px;
            font-weight: 650;
            box-shadow: none;
        }

        .events-page .event-view-all-btn:hover {
            background: #e76512;
            color: #ffffff;
        }

        .events-page .event-editor-heading {
            margin-bottom: 20px;
        }

        .events-page .event-editor-card,
        .events-page .event-preview-card {
            border-color: #e7ebf0;
            border-radius: 11px;
            box-shadow: 0 2px 9px rgba(23,37,54,.04);
        }

        .events-page .event-preview-card {
            top: 18px;
        }

        @media (max-width: 900px) {
            .events-page .event-carousel-slide {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 600px) {
            .events-page .event-carousel-slide {
                grid-template-columns: 1fr;
            }

            .events-page .latest-event-poster-link,
            .events-page .latest-event-card .event-no-poster {
                height: 180px;
            }
        }

    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="events-page">











        <div class="events-header">
            <div>
                <h2>Events Management</h2>
                <p>Create, manage and monitor your campaign events.</p>
            </div>

            <a class="btn-add-event" href="<%= ResolveUrl("~/Admin/CreateEvent.aspx?mode=add") %>">
                <i class="bi bi-plus-lg"></i> Add Event
            </a>
        </div>

        <div class="events-stats">

            <div class="event-stat-card">
                <div class="event-stat-icon orange"><i class="bi bi-calendar-event"></i></div>
                <div>
                    <span>Total Events</span>
                    <h3><asp:Label ID="lblTotalEvents" runat="server" Text="0" /></h3>
                    <small>All campaign events</small>
                </div>
            </div>

            <div class="event-stat-card">
                <div class="event-stat-icon green"><i class="bi bi-check-circle"></i></div>
                <div>
                    <span>Active Events</span>
                    <h3><asp:Label ID="lblActiveEvents" runat="server" Text="0" /></h3>
                    <small>Currently active</small>
                </div>
            </div>

            <div class="event-stat-card">
                <div class="event-stat-icon blue"><i class="bi bi-calendar-plus"></i></div>
                <div>
                    <span>Upcoming Events</span>
                    <h3><asp:Label ID="lblUpcomingEvents" runat="server" Text="0" /></h3>
                    <small>Scheduled events</small>
                </div>
            </div>

            <div class="event-stat-card">
                <div class="event-stat-icon purple"><i class="bi bi-flag"></i></div>
                <div>
                    <span>Completed Events</span>
                    <h3><asp:Label ID="lblCompletedEvents" runat="server" Text="0" /></h3>
                    <small>Past events</small>
                </div>
            </div>

        </div>


        <div class="events-panel" id="allEventsSection">

            <div class="events-panel-header">
                <div>
                    <h4>All Events</h4>
                    <p>Search, filter and manage your campaign events.</p>
                </div>
            </div>

            <div class="events-filters">
                <div class="event-search-wrap">
                    <i class="bi bi-search"></i>
                    <asp:TextBox ID="txtSearchEvent" runat="server"
                        CssClass="event-search"
                        placeholder="Search by event name, location or state..."
                        autocomplete="off" />
                </div>

                <asp:DropDownList ID="ddlEventStatus" runat="server"
                    CssClass="event-filter">
                    <asp:ListItem Text="All Status" Value="" />
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                    <asp:ListItem Text="Completed" Value="Completed" />
                </asp:DropDownList>
            </div>

            <div class="table-responsive events-table-wrap" id="eventsTableWrap">
                <table class="events-table" id="eventsTable">
                    <thead>
                        <tr>
                            <th>Poster</th>
                            <th>Event Name</th>
                            <th>State</th>
                            <th>Location</th>
                            <th>Event Date</th>
                            <th>Time</th>
                            <th>Status</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Literal ID="litEventsRows" runat="server" />
                    </tbody>
                </table>
            </div>

            <div class="events-table-footer" id="eventsTableFooter">
                <span id="eventsRowsSummary">Showing the first 5 events.</span>
                <button type="button" class="events-view-all-btn" id="eventsViewAllBtn"
                    onclick="toggleEventRows();">
                    View all events <i class="bi bi-arrow-down"></i>
                </button>
            </div>

        </div>

        <div class="latest-events-section" id="latestEventsSection">
            <div class="latest-events-heading">
                <div>
                    <h4>In Focus</h4>
                    <p>Explore the latest campaign events.</p>
                </div>
            </div>

            <div class="event-carousel-shell">
                <div class="event-carousel-track" id="eventCarouselTrack">
                    <asp:Literal ID="litLatestEvents" runat="server" />
                </div>
            </div>

            <div class="event-carousel-controls" id="eventCarouselControls">
                <button type="button" class="event-carousel-arrow" id="eventCarouselPrev"
                    aria-label="Previous events" onclick="changeEventSlide(-1)">
                    <i class="bi bi-arrow-left"></i>
                </button>
                <div class="event-carousel-dots" id="eventCarouselDots"></div>
                <button type="button" class="event-carousel-arrow" id="eventCarouselNext"
                    aria-label="Next events" onclick="changeEventSlide(1)">
                    <i class="bi bi-arrow-right"></i>
                </button>
            </div>

           <div class="event-view-all-wrap">
    <a class="event-view-all-btn"
       href="<%= ResolveUrl("~/Admin/AllEvents.aspx") %>">
        View All Events <i class="bi bi-arrow-right"></i>
    </a>
</div>

        </div>

    </div>


</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script>
var currentEventSlide = 0;

function initializeEventCarousel() {
    var track = document.getElementById("eventCarouselTrack");
    var dotsContainer = document.getElementById("eventCarouselDots");
    var prev = document.getElementById("eventCarouselPrev");
    var next = document.getElementById("eventCarouselNext");

    if (!track || !dotsContainer) return;

    var slides = track.querySelectorAll(".event-carousel-slide");
    dotsContainer.innerHTML = "";

    slides.forEach(function (slide, index) {
        var dot = document.createElement("button");
        dot.type = "button";
        dot.className = "event-carousel-dot" + (index === 0 ? " active" : "");
        dot.setAttribute("aria-label", "Go to event group " + (index + 1));
        dot.addEventListener("click", function () { goToEventSlide(index); });
        dotsContainer.appendChild(dot);
    });

    currentEventSlide = 0;
    updateEventCarousel();
    if (slides.length <= 1) {
        document.getElementById("eventCarouselControls").style.display = "none";
    }
}

function updateEventCarousel() {
    var track = document.getElementById("eventCarouselTrack");
    if (!track) return;

    var slides = track.querySelectorAll(".event-carousel-slide");
    var dots = document.querySelectorAll(".event-carousel-dot");
    if (!slides.length) return;

    if (currentEventSlide < 0) currentEventSlide = slides.length - 1;
    if (currentEventSlide >= slides.length) currentEventSlide = 0;

    track.style.transform = "translateX(-" + (currentEventSlide * 100) + "%)";
    dots.forEach(function (dot, index) {
        dot.classList.toggle("active", index === currentEventSlide);
    });

    var prev = document.getElementById("eventCarouselPrev");
    var next = document.getElementById("eventCarouselNext");
    if (prev) prev.disabled = slides.length <= 1;
    if (next) next.disabled = slides.length <= 1;
}

function changeEventSlide(direction) {
    currentEventSlide += direction;
    updateEventCarousel();
}

function goToEventSlide(index) {
    currentEventSlide = index;
    updateEventCarousel();
}

function updateEventsTableFooter(matchingCount) {
    var wrapper = document.getElementById("eventsTableWrap");
    var button = document.getElementById("eventsViewAllBtn");
    var summary = document.getElementById("eventsRowsSummary");

    if (!wrapper || !button) return;

    if (matchingCount <= 5) {
        wrapper.classList.remove("show-all-rows");
    }

    var isHindi = document.documentElement.lang === "hi";
    var expanded = wrapper.classList.contains("show-all-rows");
    button.style.display = matchingCount > 5 ? "inline-flex" : "none";
    if (isHindi) {
        button.innerHTML = expanded
            ? 'कम दिखाएँ <i class="bi bi-arrow-up"></i>'
            : 'सभी कार्यक्रम देखें <i class="bi bi-arrow-down"></i>';
    } else {
        button.innerHTML = expanded
            ? 'Show fewer <i class="bi bi-arrow-up"></i>'
            : 'View all events <i class="bi bi-arrow-down"></i>';
    }

    if (summary) {
        if (matchingCount === 0) {
            summary.textContent = isHindi
                ? "दिखाने के लिए कोई कार्यक्रम नहीं है।"
                : "No events to show.";
        } else if (matchingCount > 5) {
            if (isHindi) {
                summary.textContent = expanded
                    ? "खोज से मेल खाने वाले सभी कार्यक्रम दिखाए जा रहे हैं।"
                    : "कुल " + matchingCount + " मेल खाते कार्यक्रमों में से पहले 5 दिखाए जा रहे हैं।";
            } else {
                summary.textContent = expanded
                    ? "Showing all matching events."
                    : "Showing the first 5 of " + matchingCount + " matching events.";
            }
        } else {
            summary.textContent = isHindi
                ? "कुल " + matchingCount + " कार्यक्रम दिखाए जा रहे हैं।"
                : "Showing all " + matchingCount + " events.";
        }
    }
}

function getOrCreateFilterEmptyRow(tbody) {
    var emptyRow = document.getElementById("eventsFilterEmptyRow");
    if (!emptyRow && tbody) {
        emptyRow = document.createElement("tr");
        emptyRow.id = "eventsFilterEmptyRow";
        emptyRow.className = "events-empty-row";
        emptyRow.style.display = "none";
        emptyRow.innerHTML = "<td colspan='8'><div class='events-empty-state'>" +
            "<i class='bi bi-search'></i><h5>No matching events found</h5>" +
            "<p>Try changing your search text or status filter.</p></div></td>";
        tbody.appendChild(emptyRow);
    }
    return emptyRow;
}

function applyEventFilters() {
    var wrapper = document.getElementById("eventsTableWrap");
    var table = document.getElementById("eventsTable");
    var searchInput = document.getElementById("<%= txtSearchEvent.ClientID %>");
    var statusSelect = document.getElementById("<%= ddlEventStatus.ClientID %>");

    if (!wrapper || !table) return;

    var tbody = table.querySelector("tbody");
    if (!tbody) return;

    var rows = Array.prototype.slice.call(tbody.querySelectorAll("tr[data-event-row='true']"));
    if (!rows.length) {
        updateEventsTableFooter(0);
        return;
    }

    var searchText = searchInput ? searchInput.value.trim().toLowerCase() : "";
    var selectedStatus = statusSelect ? statusSelect.value.trim().toLowerCase() : "";
    var matchingCount = 0;

    rows.forEach(function (row) {
        var searchable = (row.getAttribute("data-event-search") || row.textContent || "").toLowerCase();
        var rowStatus = (row.getAttribute("data-event-status") || "").toLowerCase();
        var matchesSearch = searchText === "" || searchable.indexOf(searchText) !== -1;
        var matchesStatus = selectedStatus === "" || rowStatus === selectedStatus;
        var isVisible = matchesSearch && matchesStatus;

        if (isVisible) {
            row.style.display = "";
            row.classList.toggle("event-extra-row", matchingCount >= 5);
            matchingCount++;
        } else {
            row.style.display = "none";
            row.classList.remove("event-extra-row");
        }
    });

    var filterEmptyRow = getOrCreateFilterEmptyRow(tbody);
    if (filterEmptyRow) {
        filterEmptyRow.style.display = matchingCount === 0 ? "" : "none";
    }

    updateEventsTableFooter(matchingCount);
}

function toggleEventRows() {
    var wrapper = document.getElementById("eventsTableWrap");
    if (!wrapper) return;

    wrapper.classList.toggle("show-all-rows");
    applyEventFilters();
}

function initializeEventsTable() {
    var searchInput = document.getElementById("<%= txtSearchEvent.ClientID %>");
    var statusSelect = document.getElementById("<%= ddlEventStatus.ClientID %>");

    if (searchInput) {
        searchInput.addEventListener("input", applyEventFilters);
        searchInput.addEventListener("search", applyEventFilters);
        searchInput.addEventListener("keydown", function (event) {
            if (event.key === "Enter") {
                event.preventDefault();
                applyEventFilters();
            }
        });
    }

    if (statusSelect) {
        statusSelect.addEventListener("change", applyEventFilters);
    }

    document.addEventListener("campaignlanguagechange", applyEventFilters);
    applyEventFilters();
}

document.addEventListener("DOMContentLoaded", function () {
    initializeEventCarousel();
    initializeEventsTable();
});
</script>
</asp:Content>
