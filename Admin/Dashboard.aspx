<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ElectionCampaign.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/dashboard.css?v=4") %>" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="dashboard-page">

        <!-- Dashboard heading -->
        <div class="dashboard-header">
            <div>
                <h2>Dashboard</h2>
                <p>Welcome to your Campaign Management Portal.</p>
            </div>
            <div class="dashboard-date">
                <i class="bi bi-calendar-event"></i>
                <asp:Label ID="lblDashboardDate" runat="server"></asp:Label>
            </div>
        </div>

        <!-- Event summary cards: counts match Events Management -->
        <div class="dashboard-stats">
            <div class="dashboard-stat-card">
                <div class="dashboard-stat-icon orange"><i class="bi bi-calendar-check"></i></div>
                <div class="dashboard-stat-content">
                    <span>Total Events</span>
                    <h3><asp:Label ID="lblTotalEvents" runat="server" Text="0"></asp:Label></h3>
                    <small>All campaign events</small>
                </div>
            </div>

            <div class="dashboard-stat-card">
                <div class="dashboard-stat-icon green"><i class="bi bi-check-circle"></i></div>
                <div class="dashboard-stat-content">
                    <span>Active Events</span>
                    <h3><asp:Label ID="lblActiveEvents" runat="server" Text="0"></asp:Label></h3>
                    <small>Currently active</small>
                </div>
            </div>

            <div class="dashboard-stat-card">
                <div class="dashboard-stat-icon blue"><i class="bi bi-calendar2-week"></i></div>
                <div class="dashboard-stat-content">
                    <span>Upcoming Events</span>
                    <h3><asp:Label ID="lblUpcomingEvents" runat="server" Text="0"></asp:Label></h3>
                    <small>Scheduled events</small>
                </div>
            </div>

            <div class="dashboard-stat-card">
                <div class="dashboard-stat-icon purple"><i class="bi bi-flag-fill"></i></div>
                <div class="dashboard-stat-content">
                    <span>Completed Events</span>
                    <h3><asp:Label ID="lblCompletedEvents" runat="server" Text="0"></asp:Label></h3>
                    <small>Past events</small>
                </div>
            </div>
        </div>

        <!-- Activity and quick actions -->
        <div class="dashboard-main-grid">
            <section class="dashboard-panel registration-panel">
                <div class="dashboard-section-heading">
                    <div class="dashboard-section-title">
                        <span class="dashboard-heading-icon orange"><i class="bi bi-people"></i></span>
                        <div>
                            <h4>Registration Activity</h4>
                            <p>Registration overview</p>
                        </div>
                    </div>
                    <span class="dashboard-overview-tag">Overview</span>
                </div>

                <div class="dashboard-chart-placeholder">
                    <span class="dashboard-chart-icon"><i class="bi bi-bar-chart-line-fill"></i></span>
                    <h5>Registration analytics</h5>
                    <p>Registration chart will appear here once registration data is connected.</p>
                </div>
            </section>

            <section class="dashboard-panel quick-actions-panel">
                <div class="dashboard-section-heading">
                    <div class="dashboard-section-title">
                        <span class="dashboard-heading-icon orange"><i class="bi bi-lightning-charge-fill"></i></span>
                        <div>
                            <h4>Quick Actions</h4>
                            <p>Frequently used features</p>
                        </div>
                    </div>
                </div>

                <div class="dashboard-quick-actions">
                    <a class="dashboard-action action-orange" href="<%= ResolveUrl("~/Admin/Events.aspx") %>">
                        <span class="dashboard-action-icon"><i class="bi bi-calendar-plus"></i></span>
                        <span class="dashboard-action-copy">
                            <strong>Create Event</strong>
                            <small>Manage campaign events</small>
                        </span>
                        <i class="bi bi-chevron-right dashboard-action-arrow"></i>
                    </a>

                    <a class="dashboard-action action-purple" href="<%= ResolveUrl("~/Admin/QRCodeManagment.aspx") %>">
                        <span class="dashboard-action-icon"><i class="bi bi-qr-code"></i></span>
                        <span class="dashboard-action-copy">
                            <strong>Generate QR Code</strong>
                            <small>Create a registration QR</small>
                        </span>
                        <i class="bi bi-chevron-right dashboard-action-arrow"></i>
                    </a>

                    <a class="dashboard-action action-green" href="<%= ResolveUrl("~/Admin/whatsappbrodcast.aspx") %>">
                        <span class="dashboard-action-icon"><i class="bi bi-whatsapp"></i></span>
                        <span class="dashboard-action-copy">
                            <strong>WhatsApp Broadcast</strong>
                            <small>Manage campaign communication</small>
                        </span>
                        <i class="bi bi-chevron-right dashboard-action-arrow"></i>
                    </a>
                </div>
            </section>
        </div>

        <!-- Recent Events -->
        <section class="dashboard-panel recent-posts-panel">
            <div class="dashboard-section-heading recent-posts-heading">
                <div class="dashboard-section-title">
                    <span class="dashboard-heading-icon orange"><i class="bi bi-calendar-event"></i></span>
                    <div>
                        <h4>Recent Events</h4>
                        <p>Latest campaign events</p>
                    </div>
                </div>
                <a class="dashboard-view-all" href="<%= ResolveUrl("~/Admin/Events.aspx") %>">
                    View All <i class="bi bi-arrow-right"></i>
                </a>
            </div>

            <asp:Label ID="lblRecentEventsError" runat="server" CssClass="dashboard-error" Visible="false"></asp:Label>

            <asp:Panel ID="pnlNoRecentEvents" runat="server" CssClass="dashboard-empty-state" Visible="false">
                <i class="bi bi-calendar-x"></i>
                <p>No events found.</p>
            </asp:Panel>

            <div class="dashboard-table-tools" id="dashboardEventFilters">
                <label class="dashboard-search-wrap">
                    <i class="bi bi-search"></i>
                    <input type="search" id="dashboardEventSearch" placeholder="Search by event name, location or state..." autocomplete="off" />
                </label>
                <select id="dashboardEventStatus" class="dashboard-status-filter" aria-label="Filter events by status">
                    <option value="">All Status</option>
                    <option value="Active">Active</option>
                    <option value="Inactive">Inactive</option>
                </select>
            </div>

            <div class="dashboard-table-wrap" id="dashboardEventsTableWrap">
                <asp:Repeater ID="rptRecentEvents" runat="server">
                    <HeaderTemplate>
                        <table class="dashboard-posts-table" id="dashboardEventsTable">
                            <thead>
                                <tr>
                                    <th>Event Name</th>
                                    <th>Location</th>
                                    <th>State</th>
                                    <th>Event Date</th>
                                    <th>Start Time</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr data-event-status='<%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>'>
                            <td class="dashboard-post-title"><%#: Eval("EventName") %></td>
                            <td><%#: Eval("Location") %></td>
                            <td><%#: Eval("State") %></td>
                            <td><%# Eval("EventDate", "{0:dd MMM yyyy}") %></td>
                            <td><%# Eval("StartTime", "{0:hh\\:mm}") %></td>
                            <td>
                                <span class='<%# "dashboard-post-status " + GetEventStatusClass(Eval("Status")) %>'>
                                    <%#: Eval("Status") %>
                                </span>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
                <div class="dashboard-filter-empty" id="dashboardEventFilterEmpty" hidden>
                    <i class="bi bi-search"></i>
                    <span>No events match your search.</span>
                </div>
            </div>
            <div class="dashboard-table-footer" id="dashboardEventsCount"></div>
        </section>
    </div>

    <script type="text/javascript">
(function () {
    function initDashboardEventFilters() {
        var searchInput = document.getElementById("dashboardEventSearch");
        var statusSelect = document.getElementById("dashboardEventStatus");
        var table = document.getElementById("dashboardEventsTable");
        var emptyMessage = document.getElementById("dashboardEventFilterEmpty");
        var countLabel = document.getElementById("dashboardEventsCount");

        if (!searchInput || !statusSelect || !table || !emptyMessage || !countLabel) {
            return;
        }

        var rows = Array.prototype.slice.call(table.querySelectorAll("tbody tr"));

        function applyFilters() {
            var searchText = searchInput.value.trim().toLowerCase();
            var selectedStatus = statusSelect.value.toLowerCase();
            var visibleCount = 0;

            rows.forEach(function (row) {
                var rowText = (row.textContent || "").toLowerCase();
                var rowStatus = (row.getAttribute("data-event-status") || "").toLowerCase();
                var matchesSearch = searchText === "" || rowText.indexOf(searchText) !== -1;
                var matchesStatus = selectedStatus === "" || rowStatus === selectedStatus;
                var isVisible = matchesSearch && matchesStatus;

                row.style.display = isVisible ? "" : "none";
                if (isVisible) {
                    visibleCount++;
                }
            });

            emptyMessage.hidden = visibleCount !== 0;
            if (document.documentElement.lang === "hi") {
                countLabel.textContent = "हाल के " + rows.length + " कार्यक्रमों में से " + visibleCount + " दिखाए जा रहे हैं।";
            } else {
                countLabel.textContent = "Showing " + visibleCount + " of " + rows.length + " recent events.";
            }
        }

        searchInput.addEventListener("input", applyFilters);
        statusSelect.addEventListener("change", applyFilters);
        document.addEventListener("campaignlanguagechange", applyFilters);
        applyFilters();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initDashboardEventFilters);
    } else {
        initDashboardEventFilters();
    }
})();
</script>
</asp:Content>
