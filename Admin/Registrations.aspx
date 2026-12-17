<%@ Page Title="Event Registrations" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="Registrations.aspx.cs" Inherits="ElectionCampaign.Admin.Registrations" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link rel="stylesheet"
            href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
        <link href="<%= ResolveUrl("~/Content/events.css?v=20261210") %>" rel="stylesheet" />
        <style>
            .registrations-page {
                width: 100%;
                max-width: 1700px;
                margin: 0 auto;
                padding: 22px 26px 36px;
                color: #0f172a;
            }

            .reg-header {
                display: flex;
                align-items: center;
                justify-content: space-between;
                gap: 16px;
                margin-bottom: 22px;
            }

            .reg-header h2 {
                margin: 0 0 5px;
                font-size: 25px;
                font-weight: 800;
                color: #0f172a;
                letter-spacing: -0.35px;
            }

            .reg-header p {
                margin: 0;
                color: #475569;
                font-size: 13px;
                font-weight: 500;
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

            .reg-stats {
                display: grid;
                grid-template-columns: repeat(4, minmax(0, 1fr));
                gap: 16px;
                margin-bottom: 20px;
            }

            .reg-stat-card {
                display: flex;
                align-items: center;
                gap: 14px;
                padding: 17px;
                border: 1px solid #cbd5e1;
                border-radius: 12px;
                background: #ffffff;
                box-shadow: 0 2px 8px rgba(15, 23, 42, .05);
            }

            .reg-stat-icon {
                display: flex;
                flex: 0 0 44px;
                align-items: center;
                justify-content: center;
                width: 44px;
                height: 44px;
                border-radius: 10px;
                font-size: 20px;
            }

            .reg-stat-icon.orange {
                color: #c2410c;
                background: #ffedd5;
            }

            .reg-stat-icon.green {
                color: #15803d;
                background: #dcfce7;
            }

            .reg-stat-icon.blue {
                color: #1d4ed8;
                background: #dbeafe;
            }

            .reg-stat-icon.purple {
                color: #6d28d9;
                background: #ede9fe;
            }

            .reg-stat-card span {
                display: block;
                font-size: 12.5px;
                font-weight: 700;
                color: #334155;
                margin-bottom: 4px;
            }

            .reg-stat-card h3 {
                margin: 0;
                font-size: 24px;
                font-weight: 800;
                color: #0f172a;
                line-height: 1.15;
            }

            .reg-stat-card small {
                display: block;
                margin-top: 4px;
                font-size: 11px;
                font-weight: 600;
                color: #64748b;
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
                flex-wrap: wrap;
                align-items: center;
                justify-content: space-between;
                gap: 12px;
                margin-bottom: 16px;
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

            .reg-search-wrap {
                position: relative;
                flex: 0 1 360px;
                min-width: 240px;
            }

            .reg-search-wrap i {
                position: absolute;
                left: 14px;
                top: 50%;
                transform: translateY(-50%);
                color: #9a5a31;
                font-size: 14px;
            }

            .reg-search-input {
                width: 100%;
                height: 41px;
                padding: 0 14px 0 38px;
                border: 1px solid #cbd5e1;
                border-radius: 9px;
                background: #ffffff;
                color: #0f172a;
                font-size: 13px;
                font-weight: 600;
                outline: none;
            }

            .reg-search-input:focus {
                border-color: #f45100;
                box-shadow: 0 0 0 3px rgba(244, 81, 0, .14);
            }

            .reg-event-row {
                cursor: pointer;
            }

            .reg-event-title {
                font-weight: 800;
                color: #0f172a;
            }

            .reg-date-badge {
                display: inline-flex;
                align-items: center;
                gap: 6px;
                padding: 5px 11px;
                border-radius: 8px;
                background: #fff7ed;
                border: 1px solid #fed7aa;
                color: #9a3412;
                font-size: 12px;
                font-weight: 700;
                white-space: nowrap;
            }

            .reg-count-pill {
                display: inline-flex;
                align-items: center;
                justify-content: center;
                gap: 5px;
                min-width: 78px;
                padding: 5px 12px;
                border-radius: 999px;
                background: #ffedd5;
                color: #c2410c;
                font-size: 12px;
                font-weight: 800;
                white-space: nowrap;
            }

            .reg-count-pill.zero {
                background: #f1f5f9;
                color: #64748b;
            }

            .reg-view-btn {
                display: inline-flex;
                align-items: center;
                gap: 6px;
                padding: 7px 14px;
                border: 1px solid #f0a36d;
                border-radius: 8px;
                background: #fff7ed;
                color: #c2410c !important;
                font-size: 12.5px;
                font-weight: 700;
                text-decoration: none !important;
                white-space: nowrap;
                transition: background .16s ease, color .16s ease, border-color .16s ease;
            }

            .reg-view-btn:hover {
                background: #f45100;
                border-color: #f45100;
                color: #ffffff !important;
            }

            .reg-nowrap {
                white-space: nowrap;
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
                .reg-stats {
                    grid-template-columns: repeat(2, minmax(0, 1fr));
                }
            }

            @media (max-width: 700px) {
                .registrations-page {
                    padding: 16px 12px 26px;
                }

                .reg-header,
                .reg-panel-header {
                    flex-direction: column;
                    align-items: stretch;
                }

                .reg-search-wrap {
                    flex: 1 1 auto;
                    min-width: 0;
                }

                .reg-stats {
                    grid-template-columns: 1fr;
                }
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="registrations-page">

            <div class="reg-header">
                <div>
                    <h2>Event Registrations</h2>
                    <p>Select any event below to view, filter, and download its registered users.</p>
                </div>
                <button type="button" class="reg-export-btn" onclick="exportEventSummaryCsv();">
                    <i class="bi bi-download"></i>
                    <span>Export Summary CSV</span>
                </button>
            </div>

            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="reg-error-banner">
                <asp:Label ID="lblError" runat="server" />
            </asp:Panel>

            <div class="reg-stats">
                <div class="reg-stat-card">
                    <div class="reg-stat-icon orange"><i class="bi bi-people-fill"></i></div>
                    <div>
                        <span>Total Registrations</span>
                        <h3>
                            <asp:Label ID="lblTotalRegistrations" runat="server" Text="0" />
                        </h3>
                        <small>All event-wise registered users</small>
                    </div>
                </div>

                <div class="reg-stat-card">
                    <div class="reg-stat-icon blue"><i class="bi bi-calendar2-check"></i></div>
                    <div>
                        <span>Total Events</span>
                        <h3>
                            <asp:Label ID="lblTotalEvents" runat="server" Text="0" />
                        </h3>
                        <small>Events with QR links</small>
                    </div>
                </div>

                <div class="reg-stat-card">
                    <div class="reg-stat-icon green"><i class="bi bi-check2-circle"></i></div>
                    <div>
                        <span>Events with Users</span>
                        <h3>
                            <asp:Label ID="lblActiveEventsCount" runat="server" Text="0" />
                        </h3>
                        <small>Events having registrations</small>
                    </div>
                </div>

                <div class="reg-stat-card">
                    <div class="reg-stat-icon purple"><i class="bi bi-geo-alt-fill"></i></div>
                    <div>
                        <span>Districts Covered</span>
                        <h3>
                            <asp:Label ID="lblDistrictsCount" runat="server" Text="0" />
                        </h3>
                        <small>Unique registered districts</small>
                    </div>
                </div>
            </div>

            <!-- EVENT-WISE SUMMARY LIST -->
            <section class="reg-panel">
                <div class="reg-panel-header">
                    <div>
                        <h4>Event-wise Registration Summary</h4>
                        <p>Click on any event row or View Users to open its registered participants page.</p>
                    </div>
                    <div class="reg-search-wrap">
                        <i class="bi bi-search"></i>
                        <input type="search" id="eventSearchInput" class="reg-search-input"
                            placeholder="Search by event name, date, location or state..." autocomplete="off" />
                    </div>
                </div>

                <div class="table-responsive events-table-wrap">
                    <table class="events-table" id="eventSummaryTable">
                        <thead>
                            <tr>
                                <th>#</th>
                                <th>Event Name</th>
                                <th>Event Date</th>
                                <th>Location</th>
                                <th>State</th>
                                <th>Registrations</th>
                                <th>Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Literal ID="litEventSummaryRows" runat="server" />
                        </tbody>
                    </table>
                </div>

                <div class="reg-table-footer">
                    <span id="eventListSummaryText">Showing 0 events.</span>
                </div>
            </section>

        </div>
    </asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
        <script>
            (function () {
                function getOrCreateEmptyRow(tbody) {
                    var row = document.getElementById("eventSummaryEmptyRow");
                    if (!row && tbody) {
                        row = document.createElement("tr");
                        row.id = "eventSummaryEmptyRow";
                        row.className = "events-empty-row";
                        row.style.display = "none";
                        tbody.appendChild(row);
                    }
                    return row;
                }

                function filterEventSummary() {
                    var input = document.getElementById("eventSearchInput");
                    var table = document.getElementById("eventSummaryTable");
                    var summaryText = document.getElementById("eventListSummaryText");
                    if (!table) return;

                    var tbody = table.querySelector("tbody");
                    if (!tbody) return;

                    var query = input ? input.value.trim().toLowerCase() : "";
                    var rows = Array.prototype.slice.call(tbody.querySelectorAll("tr[data-event-row='true']"));
                    var isHindi = document.documentElement.lang === "hi";
                    var visibleCount = 0;

                    rows.forEach(function (row) {
                        var searchText = (row.getAttribute("data-search") || row.textContent || "").toLowerCase();
                        var matches = query === "" || searchText.indexOf(query) !== -1;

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

                    var emptyRow = getOrCreateEmptyRow(tbody);
                    if (emptyRow && rows.length > 0) {
                        if (visibleCount === 0) {
                            var title = isHindi ? "कोई मेल खाता कार्यक्रम नहीं मिला" : "No matching events found";
                            var desc = isHindi ? "अपना खोज शब्द बदलकर देखें।" : "Try changing your search text.";
                            emptyRow.innerHTML = "<td colspan='7'><div class='events-empty-state'>" +
                                "<i class='bi bi-calendar2-x'></i><h5>" + title + "</h5><p>" + desc + "</p></div></td>";
                            emptyRow.style.display = "";
                        } else {
                            emptyRow.style.display = "none";
                        }
                    }

                    if (summaryText) {
                        summaryText.textContent = isHindi
                            ? ("कुल " + rows.length + " कार्यक्रमों में से " + visibleCount + " दिखाए जा रहे हैं।")
                            : ("Showing " + visibleCount + " of " + rows.length + " events.");
                    }
                }

                window.exportEventSummaryCsv = function () {
                    var table = document.getElementById("eventSummaryTable");
                    if (!table) return;

                    var rows = Array.prototype.slice.call(table.querySelectorAll("tbody tr[data-event-row='true']"))
                        .filter(function (row) { return row.style.display !== "none"; });

                    if (!rows.length) {
                        alert(document.documentElement.lang === "hi"
                            ? "निर्यात करने के लिए कोई कार्यक्रम डेटा नहीं है।"
                            : "No event summary data available to export.");
                        return;
                    }

                    var csvLines = [];
                    csvLines.push(["S.No.", "Event Name", "Event Date", "Location", "State", "Total Registered"].join(","));

                    rows.forEach(function (row, idx) {
                        var values = [
                            '"' + String(idx + 1) + '"',
                            '"' + (row.getAttribute("data-event-name") || "").replace(/"/g, '""') + '"',
                            '"' + (row.getAttribute("data-event-date") || "").replace(/"/g, '""') + '"',
                            '"' + (row.getAttribute("data-event-location") || "").replace(/"/g, '""') + '"',
                            '"' + (row.getAttribute("data-event-state") || "").replace(/"/g, '""') + '"',
                            '"' + (row.getAttribute("data-event-count") || "0").replace(/"/g, '""') + '"'
                        ];
                        csvLines.push(values.join(","));
                    });

                    var csvContent = "\uFEFF" + csvLines.join("\r\n");
                    var blob = new Blob([csvContent], { type: "text/csv;charset=utf-8;" });
                    var url = URL.createObjectURL(blob);
                    var link = document.createElement("a");
                    link.href = url;
                    link.download = "event-registration-summary.csv";
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                    URL.revokeObjectURL(url);
                };

                function initPage() {
                    var input = document.getElementById("eventSearchInput");
                    if (input) {
                        input.addEventListener("input", filterEventSummary);
                        input.addEventListener("search", filterEventSummary);
                        input.addEventListener("keydown", function (e) {
                            if (e.key === "Enter") {
                                e.preventDefault();
                                filterEventSummary();
                            }
                        });
                    }

                    var rows = Array.prototype.slice.call(document.querySelectorAll("#eventSummaryTable tbody tr[data-event-row='true']"));
                    rows.forEach(function (row) {
                        row.addEventListener("click", function (e) {
                            if (e.target && e.target.closest && e.target.closest("a, button")) {
                                return;
                            }
                            var targetUrl = row.getAttribute("data-target-url");
                            if (targetUrl) {
                                window.location.href = targetUrl;
                            }
                        });
                    });

                    document.addEventListener("campaignlanguagechange", filterEventSummary);
                    filterEventSummary();
                }

                if (document.readyState === "loading") {
                    document.addEventListener("DOMContentLoaded", initPage);
                } else {
                    initPage();
                }
            })();
        </script>
    </asp:Content>