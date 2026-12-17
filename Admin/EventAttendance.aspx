<%@ Page Title="Event Attended Users" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="EventAttendance.aspx.cs" Inherits="ElectionCampaign.Admin.EventAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet"
        href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/events.css?v=20261210") %>" rel="stylesheet" />
    <style>
        .event-attendance-page {
            width: 100%;
            max-width: 1700px;
            margin: 0 auto;
            padding: 20px 26px 36px;
            color: #0f172a;
        }

        .event-reg-topbar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: space-between;
            gap: 14px;
            margin-bottom: 16px;
        }

        .reg-back-link {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            min-height: 38px;
            padding: 7px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            background: #ffffff;
            color: #1e293b !important;
            font-size: 13px;
            font-weight: 700;
            text-decoration: none !important;
            transition: background-color .16s ease, border-color .16s ease, color .16s ease;
        }

        .reg-back-link:hover {
            background: #fff7ed;
            border-color: #f45100;
            color: #c2410c !important;
        }

        .event-reg-actions {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 10px;
        }

        .reg-event-switch {
            min-width: 240px;
            max-width: 380px;
            height: 40px;
            padding: 0 12px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            background: #ffffff;
            color: #0f172a;
            font-size: 13px;
            font-weight: 700;
            outline: none;
        }

        .reg-export-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            min-height: 40px;
            padding: 9px 16px;
            border: 0;
            border-radius: 9px;
            background: linear-gradient(100deg, #f45100, #ff6900);
            color: #ffffff;
            font-size: 13px;
            font-weight: 700;
            cursor: pointer;
            box-shadow: 0 4px 12px rgba(244, 81, 0, .22);
            transition: filter .18s ease, transform .18s ease;
        }

        .reg-export-btn:hover {
            filter: brightness(.95);
            transform: translateY(-1px);
        }

        .reg-selected-banner {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 16px;
            padding: 18px 20px;
            margin-bottom: 18px;
            border: 1px solid #fed7aa;
            border-left: 5px solid #f45100;
            border-radius: 12px;
            background: linear-gradient(90deg, #fff7ed 0%, #ffffff 100%);
            box-shadow: 0 2px 10px rgba(15, 23, 42, .05);
        }

        .reg-selected-left {
            display: flex;
            align-items: center;
            gap: 14px;
            min-width: 0;
        }

        .reg-selected-icon {
            display: flex;
            flex: 0 0 46px;
            align-items: center;
            justify-content: center;
            width: 46px;
            height: 46px;
            border-radius: 11px;
            background: #ffedd5;
            color: #c2410c;
            font-size: 20px;
        }

        .reg-selected-title {
            margin: 0 0 6px;
            font-size: 20px;
            font-weight: 800;
            color: #0f172a;
        }

        .reg-selected-meta {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            font-size: 12.5px;
            font-weight: 600;
            color: #475569;
        }

        .reg-meta-pill {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 4px 11px;
            border-radius: 999px;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            color: #1e293b;
            white-space: nowrap;
        }

        .reg-selected-right {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: flex-end;
            gap: 8px;
            flex-shrink: 0;
        }

        .reg-selected-count {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 8px 15px;
            border-radius: 999px;
            background: #f45100;
            color: #ffffff;
            font-size: 13px;
            font-weight: 800;
            white-space: nowrap;
        }

        .reg-panel {
            background: #ffffff;
            border: 1px solid #cbd5e1;
            border-radius: 12px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(15, 23, 42, .05);
        }

        .reg-panel-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 14px;
        }

        .reg-panel-header h4 {
            margin: 0 0 3px;
            font-size: 17px;
            font-weight: 800;
            color: #0f172a;
        }

        .reg-panel-header p {
            margin: 0;
            font-size: 12.5px;
            color: #475569;
        }

        .reg-filters {
            display: grid;
            grid-template-columns: minmax(220px, 2fr) repeat(3, minmax(150px, 1fr)) auto;
            align-items: center;
            gap: 10px;
            margin-bottom: 16px;
        }

        .reg-search-wrap {
            position: relative;
            min-width: 0;
        }

        .reg-search-wrap i {
            position: absolute;
            left: 14px;
            top: 50%;
            transform: translateY(-50%);
            color: #9a5a31;
            font-size: 14px;
        }

        .reg-search-input,
        .reg-filter-select {
            width: 100%;
            height: 41px;
            padding: 0 12px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            background: #ffffff;
            color: #0f172a;
            font-size: 13px;
            font-weight: 600;
            outline: none;
        }

        .reg-search-input {
            padding-left: 38px;
        }

        .reg-search-input:focus,
        .reg-filter-select:focus,
        .reg-event-switch:focus {
            border-color: #f45100;
            box-shadow: 0 0 0 3px rgba(244, 81, 0, .14);
        }

        .reg-clear-btn {
            height: 41px;
            padding: 0 14px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            background: #f8fafc;
            color: #334155;
            font-size: 12.5px;
            font-weight: 700;
            white-space: nowrap;
            cursor: pointer;
        }

        .reg-clear-btn:hover {
            background: #fff7ed;
            border-color: #f0a36d;
            color: #c2410c;
        }

        .reg-user-name { font-weight: 700; color: #0f172a; }

        .reg-post-badge {
            display: inline-flex;
            align-items: center;
            padding: 4px 10px;
            border-radius: 999px;
            background: #f1f5f9;
            border: 1px solid #e2e8f0;
            color: #334155;
            font-size: 11.5px;
            font-weight: 700;
            white-space: nowrap;
        }

        .reg-date-badge {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 5px 11px;
            border-radius: 8px;
            background: #dcfce7;
            border: 1px solid #bbf7d0;
            color: #15803d;
            font-size: 12px;
            font-weight: 700;
            white-space: nowrap;
        }

        .reg-time-sub {
            display: block;
            margin-top: 3px;
            font-size: 11px;
            font-weight: 600;
            color: #64748b;
            white-space: nowrap;
        }

        .reg-nowrap { white-space: nowrap; }

        .reg-address-cell {
            min-width: 170px;
            max-width: 260px;
            white-space: normal;
            line-height: 1.45;
        }

        #eventAttendanceTable tbody tr:nth-child(even) td {
            background: #f8fafc;
        }

        #eventAttendanceTable tbody tr:hover td {
            background: #fff7ed;
        }

        .reg-error-banner {
            padding: 12px 15px;
            margin-bottom: 16px;
            border-radius: 9px;
            background: #fef2f2;
            border: 1px solid #fecaca;
            color: #b91c1c;
            font-size: 13px;
            font-weight: 600;
        }

        .reg-table-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            padding-top: 12px;
            font-size: 12.5px;
            font-weight: 700;
            color: #334155;
        }

        @media (max-width: 1100px) {
            .reg-filters {
                grid-template-columns: 1fr 1fr;
            }
            .reg-search-wrap {
                grid-column: 1 / -1;
            }
        }

        @media (max-width: 700px) {
            .event-attendance-page {
                padding: 16px 12px 26px;
            }

            .reg-selected-banner,
            .reg-panel-header {
                flex-direction: column;
                align-items: stretch;
            }

            .reg-selected-right {
                justify-content: flex-start;
            }

            .reg-filters {
                grid-template-columns: 1fr;
            }

            .reg-event-switch {
                width: 100%;
                max-width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="event-attendance-page">

        <div class="event-reg-topbar">
            <a href="<%= ResolveUrl("~/Admin/Attendance.aspx") %>" class="reg-back-link">
                <i class="bi bi-arrow-left"></i>
                <span>Back to Event Attendance</span>
            </a>

            <div class="event-reg-actions">
                <asp:HyperLink ID="lnkOpenAttendanceQR" runat="server" CssClass="reg-back-link">
                    <i class="bi bi-qr-code"></i>
                    <span>Attendance QR</span>
                </asp:HyperLink>

                <asp:DropDownList ID="ddlSwitchEvent" runat="server" ClientIDMode="Static"
                    CssClass="reg-event-switch" onchange="switchAttendanceEventPage(this.value);" />

                <button type="button" class="reg-export-btn" onclick="exportAttendedUsersCsv();">
                    <i class="bi bi-download"></i>
                    <span>Download CSV</span>
                </button>
            </div>
        </div>

        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="reg-error-banner">
            <asp:Label ID="lblError" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlEventBanner" runat="server" CssClass="reg-selected-banner">
            <div class="reg-selected-left">
                <div class="reg-selected-icon"><i class="bi bi-person-check-fill"></i></div>
                <div>
                    <h2 class="reg-selected-title" id="lblSelectedEventTitle">
                        <asp:Literal ID="litEventName" runat="server" />
                    </h2>
                    <div class="reg-selected-meta">
                        <span class="reg-meta-pill">
                            <i class="bi bi-calendar3"></i>
                            <asp:Literal ID="litEventDate" runat="server" />
                        </span>
                        <span class="reg-meta-pill">
                            <i class="bi bi-geo-alt"></i>
                            <asp:Literal ID="litEventLocation" runat="server" />
                        </span>
                        <span class="reg-meta-pill">
                            <i class="bi bi-map"></i>
                            <asp:Literal ID="litEventState" runat="server" />
                        </span>
                    </div>
                </div>
            </div>
            <div class="reg-selected-right">
                <span class="reg-selected-count">
                    <asp:Literal ID="litAttendedTodayCount" runat="server" Text="0" />
                    <span>Today</span>
                </span>
                <span class="reg-selected-count">
                    <asp:Literal ID="litAttendedWeekCount" runat="server" Text="0" />
                    <span>This Week</span>
                </span>
                <span class="reg-selected-count">
                    <asp:Literal ID="litAttendedMonthCount" runat="server" Text="0" />
                    <span>This Month</span>
                </span>
                <span class="reg-selected-count">
                    <asp:Literal ID="litEventAttendedCount" runat="server" Text="0" />
                    <span>Attended</span>
                </span>
                <span class="reg-selected-count">
                    <asp:Literal ID="litEventRegisteredCount" runat="server" Text="0" />
                    <span>Registered</span>
                </span>
            </div>
        </asp:Panel>

        <section class="reg-panel">
            <div class="reg-panel-header">
                <div>
                    <h4>Attended Users List</h4>
                    <p>Filter attended participants by search text, post, district, or state and download the list.</p>
                </div>
            </div>

            <div class="reg-filters">
                <div class="reg-search-wrap">
                    <i class="bi bi-search"></i>
                    <input type="search" id="userSearchInput" class="reg-search-input"
                        placeholder="Search by name, mobile, email, address or district..." autocomplete="off" />
                </div>

                <select id="ddlPostFilter" class="reg-filter-select" aria-label="Filter by Post">
                    <option value="">All Posts</option>
                </select>

                <select id="ddlDistrictFilter" class="reg-filter-select" aria-label="Filter by District">
                    <option value="">All Districts</option>
                </select>

                <select id="ddlStateFilter" class="reg-filter-select" aria-label="Filter by State">
                    <option value="">All States</option>
                </select>

                <button type="button" class="reg-clear-btn" onclick="clearAttendanceFilters();">
                    <span>Clear Filters</span>
                </button>
            </div>

            <div class="table-responsive events-table-wrap">
                <table class="events-table" id="eventAttendanceTable">
                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Full Name</th>
                            <th>Post</th>
                            <th>Mobile Number</th>
                            <th>Email</th>
                            <th>Address</th>
                            <th>District</th>
                            <th>State</th>
                            <th>Attended Date</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Literal ID="litEventAttendedRows" runat="server" />
                    </tbody>
                </table>
            </div>

            <div class="reg-table-footer">
                <span id="eventAttendanceSummaryText">Showing 0 attended users.</span>
            </div>
        </section>

        <asp:HiddenField ID="hfEventNameForCsv" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfEventDateForCsv" runat="server" ClientIDMode="Static" />
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script>
        (function () {
            function getElements() {
                return {
                    table: document.getElementById("eventAttendanceTable"),
                    searchInput: document.getElementById("userSearchInput"),
                    postSelect: document.getElementById("ddlPostFilter"),
                    districtSelect: document.getElementById("ddlDistrictFilter"),
                    stateSelect: document.getElementById("ddlStateFilter"),
                    summaryText: document.getElementById("eventAttendanceSummaryText")
                };
            }

            function populateFilterSelect(selectEl, values, defaultLabelEn, defaultLabelHi) {
                if (!selectEl) return;
                var currentVal = selectEl.value || "";
                var isHindi = document.documentElement.lang === "hi";
                selectEl.innerHTML = "";

                var defaultOpt = document.createElement("option");
                defaultOpt.value = "";
                defaultOpt.text = isHindi ? defaultLabelHi : defaultLabelEn;
                selectEl.appendChild(defaultOpt);

                values.sort(function (a, b) {
                    return a.localeCompare(b);
                });

                values.forEach(function (val) {
                    var opt = document.createElement("option");
                    opt.value = val;
                    opt.text = val;
                    if (val === currentVal) {
                        opt.selected = true;
                    }
                    selectEl.appendChild(opt);
                });
            }

            function initializeFilterDropdowns() {
                var els = getElements();
                if (!els.table) return;

                var rows = Array.prototype.slice.call(els.table.querySelectorAll("tbody tr[data-user-row='true']"));
                var posts = [];
                var districts = [];
                var states = [];

                rows.forEach(function (row) {
                    var p = (row.getAttribute("data-post") || "").trim();
                    var d = (row.getAttribute("data-district") || "").trim();
                    var s = (row.getAttribute("data-state") || "").trim();
                    if (p && posts.indexOf(p) === -1) posts.push(p);
                    if (d && districts.indexOf(d) === -1) districts.push(d);
                    if (s && states.indexOf(s) === -1) states.push(s);
                });

                populateFilterSelect(els.postSelect, posts, "All Posts", "सभी पद");
                populateFilterSelect(els.districtSelect, districts, "All Districts", "सभी जिले");
                populateFilterSelect(els.stateSelect, states, "All States", "सभी राज्य");
            }

            function getOrCreateEmptyRow(tbody) {
                var row = document.getElementById("eventAttendanceEmptyRow");
                if (!row && tbody) {
                    row = document.createElement("tr");
                    row.id = "eventAttendanceEmptyRow";
                    row.className = "events-empty-row";
                    row.style.display = "none";
                    tbody.appendChild(row);
                }
                return row;
            }

            function renderEmptyState(emptyRow, hasFilters, isHindi) {
                if (!emptyRow) return;
                var title = hasFilters
                    ? (isHindi ? "कोई मेल खाता उपस्थित उपयोगकर्ता नहीं मिला" : "No matching attended users found")
                    : (isHindi ? "इस कार्यक्रम के लिए अभी कोई उपस्थिति दर्ज नहीं है" : "No attendance marked for this event yet");
                var desc = hasFilters
                    ? (isHindi ? "अन्य फ़िल्टर चुनें या खोज शब्द साफ़ करें।" : "Try choosing another filter or clearing your search text.")
                    : (isHindi ? "उपस्थिति क्यूआर स्कैन करने पर विवरण यहाँ दिखाई देगा।" : "Users who mark attendance via the Attendance QR will appear here.");

                emptyRow.innerHTML = "<td colspan='9'><div class='events-empty-state'>" +
                    "<i class='bi bi-person-check'></i><h5>" + title + "</h5>" +
                    "<p>" + desc + "</p></div></td>";
            }

            function applyAttendanceFilters() {
                var els = getElements();
                if (!els.table) return;
                var tbody = els.table.querySelector("tbody");
                if (!tbody) return;

                var rows = Array.prototype.slice.call(tbody.querySelectorAll("tr[data-user-row='true']"));
                var query = els.searchInput ? els.searchInput.value.trim().toLowerCase() : "";
                var selectedPost = els.postSelect ? els.postSelect.value.trim().toLowerCase() : "";
                var selectedDistrict = els.districtSelect ? els.districtSelect.value.trim().toLowerCase() : "";
                var selectedState = els.stateSelect ? els.stateSelect.value.trim().toLowerCase() : "";
                var isHindi = document.documentElement.lang === "hi";
                var hasFilters = !!(query || selectedPost || selectedDistrict || selectedState);

                var visibleCount = 0;
                rows.forEach(function (row) {
                    var rowPost = (row.getAttribute("data-post") || "").trim().toLowerCase();
                    var rowDistrict = (row.getAttribute("data-district") || "").trim().toLowerCase();
                    var rowState = (row.getAttribute("data-state") || "").trim().toLowerCase();
                    var rowSearch = (row.getAttribute("data-search") || row.textContent || "").toLowerCase();

                    var matches =
                        (query === "" || rowSearch.indexOf(query) !== -1) &&
                        (selectedPost === "" || rowPost === selectedPost) &&
                        (selectedDistrict === "" || rowDistrict === selectedDistrict) &&
                        (selectedState === "" || rowState === selectedState);

                    if (matches) {
                        visibleCount++;
                        row.style.display = "";
                        var indexCell = row.querySelector(".reg-row-index");
                        if (indexCell) {
                            indexCell.textContent = String(visibleCount);
                        }
                    } else {
                        row.style.display = "none";
                    }
                });

                var serverEmpty = tbody.querySelector("tr.events-empty-row:not(#eventAttendanceEmptyRow)");
                if (serverEmpty) {
                    serverEmpty.style.display = "none";
                }

                var emptyRow = getOrCreateEmptyRow(tbody);
                if (emptyRow) {
                    if (visibleCount === 0) {
                        renderEmptyState(emptyRow, hasFilters, isHindi);
                        emptyRow.style.display = "";
                    } else {
                        emptyRow.style.display = "none";
                    }
                }

                if (els.summaryText) {
                    if (isHindi) {
                        els.summaryText.textContent = "इस कार्यक्रम के कुल " + rows.length + " उपस्थित उपयोगकर्ताओं में से " + visibleCount + " दिखाए जा रहे हैं।";
                    } else {
                        els.summaryText.textContent = "Showing " + visibleCount + " of " + rows.length + " attended users for this event.";
                    }
                }
            }

            window.switchAttendanceEventPage = function (eventId) {
                if (!eventId) return;
                window.location.href = "<%= ResolveUrl("~/Admin/EventAttendance.aspx") %>?eventId=" + encodeURIComponent(eventId);
            };

            window.clearAttendanceFilters = function () {
                var els = getElements();
                if (els.searchInput) els.searchInput.value = "";
                if (els.postSelect) els.postSelect.value = "";
                if (els.districtSelect) els.districtSelect.value = "";
                if (els.stateSelect) els.stateSelect.value = "";
                applyAttendanceFilters();
            };

            window.exportAttendedUsersCsv = function () {
                var table = document.getElementById("eventAttendanceTable");
                if (!table) return;

                var rows = Array.prototype.slice.call(table.querySelectorAll("tbody tr[data-user-row='true']"))
                    .filter(function (row) { return row.style.display !== "none"; });

                if (!rows.length) {
                    alert(document.documentElement.lang === "hi"
                        ? "डाउनलोड करने के लिए कोई उपस्थिति डेटा नहीं है।"
                        : "No attended users available to download.");
                    return;
                }

                var eventNameField = document.getElementById("hfEventNameForCsv");
                var eventDateField = document.getElementById("hfEventDateForCsv");
                var eventName = eventNameField ? eventNameField.value : "";
                var eventDate = eventDateField ? eventDateField.value : "";

                var csvLines = [];
                csvLines.push(["S.No.", "Full Name", "Post", "Mobile Number", "Email", "Address", "District", "State", "Attended Date", "Event Name", "Event Date"].join(","));

                rows.forEach(function (row) {
                    var cells = Array.prototype.slice.call(row.querySelectorAll("td"));
                    var values = cells.map(function (cell) {
                        var text = (cell.textContent || "").replace(/\s+/g, " ").trim();
                        return '"' + text.replace(/"/g, '""') + '"';
                    });
                    values.push('"' + eventName.replace(/"/g, '""') + '"');
                    values.push('"' + eventDate.replace(/"/g, '""') + '"');
                    csvLines.push(values.join(","));
                });

                var slug = (eventName || "event").toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "");
                var csvContent = "\uFEFF" + csvLines.join("\r\n");
                var blob = new Blob([csvContent], { type: "text/csv;charset=utf-8;" });
                var url = URL.createObjectURL(blob);
                var link = document.createElement("a");
                link.href = url;
                link.download = (slug || "event") + "-attendance.csv";
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
                URL.revokeObjectURL(url);
            };

            function initPage() {
                initializeFilterDropdowns();

                var els = getElements();
                if (els.searchInput) {
                    els.searchInput.addEventListener("input", applyAttendanceFilters);
                    els.searchInput.addEventListener("search", applyAttendanceFilters);
                    els.searchInput.addEventListener("keydown", function (e) {
                        if (e.key === "Enter") {
                            e.preventDefault();
                            applyAttendanceFilters();
                        }
                    });
                }

                [els.postSelect, els.districtSelect, els.stateSelect].forEach(function (sel) {
                    if (sel) {
                        sel.addEventListener("change", applyAttendanceFilters);
                    }
                });

                document.addEventListener("campaignlanguagechange", function () {
                    initializeFilterDropdowns();
                    applyAttendanceFilters();
                });

                applyAttendanceFilters();
            }

            if (document.readyState === "loading") {
                document.addEventListener("DOMContentLoaded", initPage);
            } else {
                initPage();
            }
        })();
    </script>
</asp:Content>
