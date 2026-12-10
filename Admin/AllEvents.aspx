<%@ Page Title="All Events" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="AllEvents.aspx.cs" Inherits="ElectionCampaign.Admin.AllEvents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>
        .all-events-page {
            width: 100%;
            max-width: 1500px;
            margin: 0 auto;
            padding: 28px 28px 42px;
            color: #111827;
        }

        .all-events-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 9px;
            margin-bottom: 20px;
            color: #7b8798;
            font-size: 12px;
            font-weight: 500;
        }

        .all-events-breadcrumb a {
            color: #667085;
            text-decoration: none;
            transition: color .2s ease;
        }

        .all-events-breadcrumb a:hover { color: #ea580c; }

        .all-events-heading {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 18px;
            margin-bottom: 22px;
        }

        .all-events-heading-left {
            display: flex;
            align-items: center;
            gap: 14px;
            min-width: 0;
        }

        .all-events-heading-icon {
            display: flex;
            flex: 0 0 54px;
            width: 54px;
            height: 54px;
            align-items: center;
            justify-content: center;
            border: 1px solid #fed7aa;
            border-radius: 14px;
            background: linear-gradient(145deg, #fff7ed, #ffedd5);
            color: #ea580c;
            font-size: 24px;
            box-shadow: 0 3px 10px rgba(234, 88, 12, .08);
        }

        .all-events-heading h1 {
            margin: 0;
            color: #101828;
            font-size: 26px;
            font-weight: 800;
            letter-spacing: -.45px;
        }

        .all-events-heading p {
            margin: 5px 0 0;
            color: #667085;
            font-size: 13px;
            line-height: 1.5;
        }

        .all-events-actions {
            display: flex;
            align-items: center;
            gap: 9px;
        }

        .all-events-back,
        .all-events-create {
            display: inline-flex;
            min-height: 42px;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 0 16px;
            border-radius: 9px;
            font-size: 12px;
            font-weight: 700;
            text-decoration: none;
            white-space: nowrap;
            transition: transform .2s ease, background .2s ease, box-shadow .2s ease;
        }

        .all-events-back {
            border: 1px solid #d0d5dd;
            background: #fff;
            color: #344054;
        }

        .all-events-back:hover {
            border-color: #fdba74;
            background: #fff7ed;
            color: #c2410c;
            transform: translateY(-1px);
        }

        .all-events-create {
            border: 1px solid #ea580c;
            background: linear-gradient(135deg, #f97316, #ea580c);
            color: #fff;
            box-shadow: 0 4px 10px rgba(234, 88, 12, .18);
        }

        .all-events-create:hover {
            background: linear-gradient(135deg, #ea580c, #c2410c);
            color: #fff;
            box-shadow: 0 6px 14px rgba(234, 88, 12, .24);
            transform: translateY(-1px);
        }

        .all-events-stats {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 14px;
            margin-bottom: 21px;
        }

        .all-events-stat {
            display: flex;
            min-width: 0;
            align-items: center;
            gap: 12px;
            padding: 15px 16px;
            border: 1px solid #e4e7ec;
            border-radius: 12px;
            background: #fff;
            box-shadow: 0 2px 7px rgba(16, 24, 40, .035);
        }

        .all-events-stat-icon {
            display: flex;
            flex: 0 0 39px;
            width: 39px;
            height: 39px;
            align-items: center;
            justify-content: center;
            border-radius: 11px;
            font-size: 17px;
        }

        .all-events-stat.total .all-events-stat-icon { background: #fff1e6; color: #ea580c; }
        .all-events-stat.active .all-events-stat-icon { background: #e8f8ef; color: #16834e; }
        .all-events-stat.upcoming .all-events-stat-icon { background: #eaf2ff; color: #2563b5; }
        .all-events-stat.completed .all-events-stat-icon { background: #f0edff; color: #6d55c7; }

        .all-events-stat-label {
            display: block;
            margin-bottom: 3px;
            color: #667085;
            font-size: 11px;
            font-weight: 600;
        }

        .all-events-stat-value {
            display: block;
            color: #101828;
            font-size: 21px;
            font-weight: 800;
            line-height: 1.1;
        }

        .all-events-panel {
            padding: 19px;
            border: 1px solid #e4e7ec;
            border-radius: 14px;
            background: #fff;
            box-shadow: 0 3px 12px rgba(16, 24, 40, .045);
        }

        .all-events-panel-heading {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 15px;
        }

        .all-events-panel-heading h2 {
            margin: 0;
            color: #182230;
            font-size: 16px;
            font-weight: 800;
        }

        .all-events-panel-heading p {
            margin: 4px 0 0;
            color: #667085;
            font-size: 12px;
        }

        .all-events-toolbar {
            display: flex;
            align-items: center;
            gap: 11px;
            margin-bottom: 13px;
        }

        .all-events-search {
            position: relative;
            flex: 1 1 auto;
            min-width: 200px;
        }

        .all-events-search > i {
            position: absolute;
            z-index: 1;
            top: 50%;
            left: 14px;
            transform: translateY(-50%);
            color: #98a2b3;
            font-size: 15px;
            pointer-events: none;
        }

        .all-events-search input {
            display: block;
            width: 100%;
            height: 43px;
            padding: 0 14px 0 41px;
            border: 1px solid #d0d5dd;
            border-radius: 9px;
            outline: none;
            background: #fff;
            color: #101828;
            font-family: inherit;
            font-size: 12px;
            font-weight: 500;
            transition: border-color .2s ease, box-shadow .2s ease;
        }

        .all-events-search input::placeholder { color: #98a2b3; opacity: 1; }

        .all-events-search input:focus,
        .all-events-filter:focus {
            border-color: #f97316;
            box-shadow: 0 0 0 3px rgba(249, 115, 22, .13);
        }

        .all-events-filter {
            width: 158px;
            height: 43px;
            padding: 0 34px 0 12px;
            border: 1px solid #d0d5dd;
            border-radius: 9px;
            outline: none;
            background-color: #fff;
            color: #344054;
            font-family: inherit;
            font-size: 12px;
            font-weight: 600;
            cursor: pointer;
        }

        .all-events-results-line {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
            margin: 0 0 14px;
            color: #667085;
            font-size: 11px;
        }

        .all-events-count { margin: 0; }

        .all-events-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            align-items: stretch;
            gap: 18px;
        }

        .all-event-card {
            display: flex;
            min-width: 0;
            flex-direction: column;
            overflow: hidden;
            border: 1px solid #e4e7ec;
            border-radius: 13px;
            background: #fff;
            box-shadow: 0 2px 8px rgba(16, 24, 40, .045);
            transition: transform .22s ease, border-color .22s ease, box-shadow .22s ease;
        }

        .all-event-card:hover {
            transform: translateY(-4px);
            border-color: #fdba74;
            box-shadow: 0 11px 24px rgba(16, 24, 40, .10);
        }

        .all-event-poster-link {
            position: relative;
            display: block;
            height: 190px;
            overflow: hidden;
            background: #f2f4f7;
            text-decoration: none;
        }

        .all-event-poster {
            display: block;
            width: 100%;
            height: 100%;
            object-fit: cover;
            transition: transform .35s ease;
        }

        .all-event-card:hover .all-event-poster { transform: scale(1.045); }

        .all-event-no-poster {
            display: flex;
            width: 100%;
            height: 100%;
            align-items: center;
            justify-content: center;
            flex-direction: column;
            gap: 9px;
            background: linear-gradient(145deg, #fffaf5, #f3f5f8);
            color: #98a2b3;
            font-size: 12px;
            font-weight: 600;
        }

        .all-event-no-poster i {
            display: flex;
            width: 46px;
            height: 46px;
            align-items: center;
            justify-content: center;
            border: 1px solid #fed7aa;
            border-radius: 13px;
            background: #fff;
            color: #f97316;
            font-size: 22px;
        }

        .all-event-body {
            display: flex;
            flex: 1;
            flex-direction: column;
            padding: 16px 17px 15px;
        }

        .all-event-date {
            display: flex;
            align-items: center;
            gap: 7px;
            margin-bottom: 8px;
            color: #667085;
            font-size: 11px;
            font-weight: 600;
        }

        .all-event-date i,
        .all-event-location i { color: #ea580c; font-size: 13px; }

        .all-event-title {
            display: -webkit-box;
            min-height: 23px;
            margin: 0 0 7px;
            overflow: hidden;
            color: #182230;
            font-size: 15px;
            font-weight: 800;
            line-height: 1.45;
            overflow-wrap: anywhere;
            -webkit-box-orient: vertical;
            -webkit-line-clamp: 2;
        }

        .all-event-title a { color: inherit; text-decoration: none; }
        .all-event-title a:hover { color: #ea580c; }

        .all-event-description {
            display: -webkit-box;
            min-height: 48px;
            margin: 0 0 12px;
            overflow: hidden;
            color: #667085;
            font-size: 11px;
            line-height: 1.55;
            -webkit-box-orient: vertical;
            -webkit-line-clamp: 3;
        }

        .all-event-location {
            display: flex;
            min-height: 18px;
            align-items: center;
            gap: 7px;
            margin: 0 0 12px;
            color: #667085;
            font-size: 11px;
            font-weight: 500;
            overflow-wrap: anywhere;
        }

        .all-event-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
            margin-top: auto;
            padding-top: 11px;
            border-top: 1px solid #f0f2f5;
        }

        .all-event-status {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 5px 10px;
            border-radius: 30px;
            background: #e8f7ef;
            color: #16834e;
            font-size: 10px;
            font-weight: 800;
            white-space: nowrap;
        }

        .all-event-status.completed { background: #eef1f5; color: #596579; }
        .all-event-status.inactive,
        .all-event-status.cancelled { background: #fff0ed; color: #c43220; }
        .all-event-status.scheduled,
        .all-event-status.upcoming { background: #eaf2ff; color: #245eb4; }
        .all-event-status.draft { background: #fff4df; color: #9a5b00; }
        .all-event-status.published { background: #eaf2ff; color: #245eb4; }

        .all-event-read {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 6px 8px;
            border-radius: 7px;
            color: #c2410c;
            font-size: 11px;
            font-weight: 800;
            text-decoration: none;
            white-space: nowrap;
            transition: background .2s ease, color .2s ease;
        }

        .all-event-read:hover {
            background: #fff1e6;
            color: #9a3412;
        }

        .all-events-empty,
        .all-events-no-results {
            grid-column: 1 / -1;
            padding: 58px 20px;
            border: 1px dashed #d0d5dd;
            border-radius: 13px;
            background: #fff;
            color: #667085;
            text-align: center;
        }

        .all-events-empty i,
        .all-events-no-results i {
            display: block;
            margin-bottom: 12px;
            color: #f97316;
            font-size: 36px;
        }

        .all-events-empty h3,
        .all-events-no-results h3 {
            margin: 0 0 7px;
            color: #182230;
            font-size: 16px;
            font-weight: 800;
        }

        .all-events-empty p,
        .all-events-no-results p {
            margin: 0;
            color: #667085;
            font-size: 12px;
        }

        .all-events-no-results { display: none; }

        /* Pagination */
        .all-events-pagination {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            margin-top: 20px;
            padding-top: 15px;
            border-top: 1px solid #eef1f5;
        }
        .all-events-page-info { margin: 0; color: #475467; font-size: 12px; font-weight: 600; }
        .all-events-page-controls { display: flex; align-items: center; gap: 6px; }
        .all-events-page-btn {
            display: inline-flex; min-width: 36px; height: 36px; align-items: center; justify-content: center;
            padding: 0 10px; border: 1px solid #d0d5dd; border-radius: 8px; background: #fff;
            color: #344054; font: inherit; font-size: 12px; font-weight: 700; cursor: pointer;
            transition: background .2s ease, color .2s ease, border-color .2s ease, transform .2s ease;
        }
        .all-events-page-btn:hover:not(:disabled) { border-color: #f97316; background: #fff1e6; color: #c2410c; transform: translateY(-1px); }
        .all-events-page-btn.active { border-color: #ea580c; background: #f97316; color: #fff; box-shadow: 0 3px 8px rgba(234,88,12,.18); }
        .all-events-page-btn:disabled { opacity: .42; cursor: not-allowed; }
        .all-events-page-ellipsis { padding: 0 3px; color: #98a2b3; font-size: 12px; }

        /* Refined All Events interactions */
        .all-events-page { max-width: 1600px; color: #172033; }
        .all-events-stat { position: relative; overflow: hidden; cursor: default; transition: transform .22s ease, border-color .22s ease, box-shadow .22s ease; }
        .all-events-stat:before { content: ""; position: absolute; left: 0; top: 0; bottom: 0; width: 3px; background: #f97316; transform: scaleY(0); transform-origin: bottom; transition: transform .22s ease; }
        .all-events-stat:hover { transform: translateY(-4px); border-color: #fdba74; box-shadow: 0 10px 22px rgba(234,88,12,.10); }
        .all-events-stat:hover:before { transform: scaleY(1); }
        .all-events-panel { border-color: #dfe5ed; }
        .all-events-toolbar { flex-wrap: wrap; }
        .all-events-filter, .all-events-sort { width: 150px; height: 43px; padding: 0 32px 0 12px; border: 1px solid #d0d5dd; border-radius: 9px; background: #fff; color: #253247; font: 600 12px inherit; cursor: pointer; }
        .all-events-filter:focus, .all-events-sort:focus { outline: none; border-color: #f97316; box-shadow: 0 0 0 3px rgba(249,115,22,.13); }
        .all-events-view-toggle { display: inline-flex; gap: 4px; padding: 4px; border: 1px solid #e4e7ec; border-radius: 9px; background: #f8fafc; }
        .all-events-view-toggle button { width: 34px; height: 33px; border: 0; border-radius: 6px; background: transparent; color: #667085; cursor: pointer; transition: .2s ease; }
        .all-events-view-toggle button:hover, .all-events-view-toggle button.active { background: #fff1e6; color: #c2410c; box-shadow: 0 1px 4px rgba(16,24,40,.10); }
        .all-events-results-line { color: #475467; }
        .all-event-card { border-color: #e0e6ee; }
        .all-event-title, .all-events-panel-heading h2, .all-events-heading h1 { color: #172033; }
        .all-event-description { color: #475467; }
        .all-event-date, .all-event-location { color: #475467; }
        .all-event-read { color: #c2410c; }
        .all-event-read:hover { background: #f97316; color: #fff; }
        .all-events-grid.list-view { grid-template-columns: 1fr; gap: 10px; }
        .all-events-grid.list-view .all-event-card { display: grid; grid-template-columns: 190px minmax(0,1fr); min-height: 165px; }
        .all-events-grid.list-view .all-event-poster-link { height: 100%; min-height: 165px; }
        .all-events-grid.list-view .all-event-body { padding: 14px 18px; }
        .all-events-grid.list-view .all-event-description { min-height: 0; max-width: 850px; }
        .all-events-grid.list-view .all-event-location { margin-bottom: 6px; }
        .all-events-empty { grid-column: 1 / -1; }
        @media (max-width: 850px) {
            .all-events-toolbar { align-items: stretch; }
            .all-events-filter, .all-events-sort { flex: 1 1 130px; width: auto; }
            .all-events-grid.list-view .all-event-card { grid-template-columns: 130px minmax(0,1fr); }
            .all-events-grid.list-view .all-event-poster-link { min-height: 150px; }
        }
        @media (max-width: 650px) {
            .all-events-view-toggle { align-self: flex-start; }
            .all-events-grid.list-view .all-event-card { grid-template-columns: 1fr; }
            .all-events-grid.list-view .all-event-poster-link { height: 180px; }
        }

        @media (max-width: 1100px) {
            .all-events-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); }
            .all-events-stats { grid-template-columns: repeat(2, minmax(0, 1fr)); }
        }

        @media (max-width: 650px) {
            .all-events-page { padding: 19px 14px 28px; }
            .all-events-heading { align-items: flex-start; flex-direction: column; }
            .all-events-heading h1 { font-size: 22px; }
            .all-events-heading-icon { flex-basis: 46px; width: 46px; height: 46px; font-size: 21px; }
            .all-events-actions { width: 100%; }
            .all-events-actions a { flex: 1; }
            .all-events-toolbar { align-items: stretch; flex-direction: column; }
            .all-events-search, .all-events-filter { width: 100%; min-width: 0; }
            .all-events-grid { grid-template-columns: 1fr; gap: 14px; }
            .all-event-poster-link { height: 205px; }
            .all-events-panel { padding: 14px; }
            .all-events-pagination { align-items: flex-start; flex-direction: column; }
            .all-events-page-controls { width: 100%; flex-wrap: wrap; }
        }

        @media (prefers-reduced-motion: reduce) {
            .all-event-card, .all-event-poster, .all-events-back, .all-events-create { transition: none; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main class="all-events-page">

        <nav class="all-events-breadcrumb" aria-label="Breadcrumb">
            <a href="<%= ResolveUrl("~/Admin/Dashboard.aspx") %>"><i class="bi bi-house-door"></i> Home</a>
            <i class="bi bi-chevron-right"></i>
            <a href="<%= ResolveUrl("~/Admin/Events.aspx") %>">Events</a>
            <i class="bi bi-chevron-right"></i>
            <span>All Events</span>
        </nav>

        <header class="all-events-heading">
            <div class="all-events-heading-left">
                <div class="all-events-heading-icon"><i class="bi bi-calendar-event"></i></div>
                <div>
                    <h1>All Events</h1>
                    <p>Browse and explore all campaign events, programs, and community activities.</p>
                </div>
            </div>

            <div class="all-events-actions">
                <a class="all-events-back" href="<%= ResolveUrl("~/Admin/Events.aspx") %>">
                    <i class="bi bi-arrow-left"></i> Back to Events
                </a>
                <a class="all-events-create" href="<%= ResolveUrl("~/Admin/CreateEvent.aspx") %>">
                    <i class="bi bi-plus-lg"></i> New Event
                </a>
            </div>
        </header>

        <section class="all-events-stats" aria-label="Event summary">
            <div class="all-events-stat total">
                <span class="all-events-stat-icon"><i class="bi bi-calendar2-week"></i></span>
                <span><span class="all-events-stat-label">Total Events</span><strong class="all-events-stat-value" id="allEventsTotal">0</strong></span>
            </div>
            <div class="all-events-stat active">
                <span class="all-events-stat-icon"><i class="bi bi-check-circle"></i></span>
                <span><span class="all-events-stat-label">Active Events</span><strong class="all-events-stat-value" id="allEventsActive">0</strong></span>
            </div>
            <div class="all-events-stat upcoming">
                <span class="all-events-stat-icon"><i class="bi bi-calendar-plus"></i></span>
                <span><span class="all-events-stat-label">Upcoming Events</span><strong class="all-events-stat-value" id="allEventsUpcoming">0</strong></span>
            </div>
            <div class="all-events-stat completed">
                <span class="all-events-stat-icon"><i class="bi bi-flag"></i></span>
                <span><span class="all-events-stat-label">Completed Events</span><strong class="all-events-stat-value" id="allEventsCompleted">0</strong></span>
            </div>
        </section>

        <section class="all-events-panel">
            <div class="all-events-panel-heading">
                <div>
                    <h2>All Campaign Events</h2>
                    <p>Search, filter, and view event details.</p>
                </div>
            </div>

            <div class="all-events-toolbar">
                <div class="all-events-search">
                    <i class="bi bi-search" aria-hidden="true"></i>
                    <input type="search" id="eventSearchInput" placeholder="Search by event name, location, state..." autocomplete="off" aria-label="Search events" />
                </div>

                <select id="eventStatusFilter" class="all-events-filter" aria-label="Filter events by status">
                    <option value="">All Status</option>
                    <option value="active">Active</option>
                    <option value="upcoming">Upcoming</option>
                    <option value="scheduled">Scheduled</option>
                    <option value="completed">Completed</option>
                    <option value="inactive">Inactive</option>
                    <option value="published">Published</option>
                    <option value="draft">Draft</option>
                    <option value="cancelled">Cancelled</option>
                </select>

                <select id="eventStateFilter" class="all-events-filter" aria-label="Filter events by state">
                    <option value="">All States</option>
                </select>

                <select id="eventSortOrder" class="all-events-sort" aria-label="Sort events">
                    <option value="newest">Newest First</option>
                    <option value="oldest">Oldest First</option>
                    <option value="name">Name A-Z</option>
                </select>

                <div class="all-events-view-toggle" role="group" aria-label="Choose event layout">
                    <button type="button" id="eventGridView" class="active" aria-label="Grid view" title="Grid view"><i class="bi bi-grid-3x3-gap-fill"></i></button>
                    <button type="button" id="eventListView" aria-label="List view" title="List view"><i class="bi bi-list-ul"></i></button>
                </div>
            </div>

            <div class="all-events-results-line">
                <p class="all-events-count" id="allEventsCount"><asp:Literal ID="litEventCount" runat="server" /></p>
                <span>Latest events first</span>
            </div>

            <div class="all-events-grid" id="allEventsGrid">
                <asp:Literal ID="litAllEvents" runat="server" />

                <div class="all-events-no-results" id="allEventsNoResults">
                    <i class="bi bi-search"></i>
                    <h3>No matching events found</h3>
                    <p>Try changing your search text or status filter.</p>
                </div>
            </div>

            <div class="all-events-pagination" id="allEventsPagination" aria-label="Event pages">
                <p class="all-events-page-info" id="allEventsPageInfo">Showing 0–0 of 0 events</p>
                <div class="all-events-page-controls" id="allEventsPageControls"></div>
            </div>
        </section>
    </main>

    <script>
(function () {
    "use strict";

    var searchInput = document.getElementById("eventSearchInput");
    var statusFilter = document.getElementById("eventStatusFilter");
    var stateFilter = document.getElementById("eventStateFilter");
    var sortOrder = document.getElementById("eventSortOrder");
    var grid = document.getElementById("allEventsGrid");
    var countLabel = document.getElementById("allEventsCount");
    var noResults = document.getElementById("allEventsNoResults");
    var gridButton = document.getElementById("eventGridView");
    var listButton = document.getElementById("eventListView");
    var pageInfo = document.getElementById("allEventsPageInfo");
    var pageControls = document.getElementById("allEventsPageControls");
    var pageSize = 9;
    var currentPage = 1;
    var filteredCards = [];

    if (!searchInput || !statusFilter || !stateFilter || !sortOrder || !grid || !countLabel || !noResults || !pageInfo || !pageControls) return;

    var cards = Array.prototype.slice.call(grid.querySelectorAll(".all-event-card"));
    var totalCount = cards.length;

    function setText(id, value) {
        var element = document.getElementById(id);
        if (element) element.textContent = value;
    }

    function populateStates() {
        var states = {};
        cards.forEach(function (card) {
            var state = (card.getAttribute("data-state") || "").trim();
            if (state) states[state.toLowerCase()] = state;
        });
        Object.keys(states).sort().forEach(function (key) {
            var option = document.createElement("option");
            option.value = key;
            option.textContent = states[key];
            stateFilter.appendChild(option);
        });
    }

    function updateSummary() {
        var active = 0, upcoming = 0, completed = 0;
        var today = new Date();
        today.setHours(0, 0, 0, 0);
        cards.forEach(function (card) {
            var status = (card.getAttribute("data-status") || "").toLowerCase();
            var dateValue = card.getAttribute("data-event-date") || "";
            var eventDate = dateValue ? new Date(dateValue + "T00:00:00") : null;
            if (status === "active") active++;
            if (status === "completed") completed++;
            if ((status === "active" || status === "upcoming" || status === "scheduled") && eventDate && !isNaN(eventDate.getTime()) && eventDate >= today) upcoming++;
        });
        setText("allEventsTotal", totalCount);
        setText("allEventsActive", active);
        setText("allEventsUpcoming", upcoming);
        setText("allEventsCompleted", completed);
    }

    function applySort() {
        var mode = sortOrder.value;
        cards.sort(function (a, b) {
            if (mode === "name") return (a.getAttribute("data-name") || "").localeCompare(b.getAttribute("data-name") || "");
            var dateA = a.getAttribute("data-event-date") || "";
            var dateB = b.getAttribute("data-event-date") || "";
            return mode === "oldest" ? dateA.localeCompare(dateB) : dateB.localeCompare(dateA);
        });
        cards.forEach(function (card) { grid.insertBefore(card, noResults); });
    }

    function renderPagination(totalPages) {
        pageControls.innerHTML = "";

        function addButton(label, page, disabled, active, ariaLabel) {
            var button = document.createElement("button");
            button.type = "button";
            button.className = "all-events-page-btn" + (active ? " active" : "");
            button.textContent = label;
            button.disabled = !!disabled;
            if (ariaLabel) button.setAttribute("aria-label", ariaLabel);
            if (active) button.setAttribute("aria-current", "page");
            button.addEventListener("click", function () {
                currentPage = page;
                renderPage();
                var panel = document.querySelector(".all-events-panel");
                if (panel) panel.scrollIntoView({ behavior: "smooth", block: "start" });
            });
            pageControls.appendChild(button);
        }

        addButton("‹", Math.max(1, currentPage - 1), currentPage === 1, false, "Previous page");

        var pages = [];
        if (totalPages <= 7) {
            for (var i = 1; i <= totalPages; i++) pages.push(i);
        } else {
            pages.push(1);
            if (currentPage > 3) pages.push("…");
            var first = Math.max(2, currentPage - 1);
            var last = Math.min(totalPages - 1, currentPage + 1);
            for (var p = first; p <= last; p++) pages.push(p);
            if (currentPage < totalPages - 2) pages.push("…");
            pages.push(totalPages);
        }

        pages.forEach(function (page) {
            if (page === "…") {
                var span = document.createElement("span");
                span.className = "all-events-page-ellipsis";
                span.textContent = "…";
                pageControls.appendChild(span);
            } else {
                addButton(String(page), page, false, page === currentPage, "Page " + page);
            }
        });

        addButton("›", Math.min(totalPages, currentPage + 1), currentPage === totalPages, false, "Next page");
    }

    function renderPage() {
        var totalFiltered = filteredCards.length;
        var totalPages = Math.max(1, Math.ceil(totalFiltered / pageSize));
        if (currentPage > totalPages) currentPage = totalPages;
        var startIndex = (currentPage - 1) * pageSize;
        var endIndex = Math.min(startIndex + pageSize, totalFiltered);
        var visibleSet = new Set(filteredCards.slice(startIndex, endIndex));

        cards.forEach(function (card) {
            card.style.display = visibleSet.has(card) ? "" : "none";
        });

        noResults.style.display = totalFiltered === 0 ? "block" : "none";
        countLabel.textContent = "Showing " + totalFiltered + " of " + totalCount + (totalCount === 1 ? " event" : " events");
        pageInfo.textContent = totalFiltered === 0
            ? "Showing 0 of 0 events"
            : "Showing " + (startIndex + 1) + "–" + endIndex + " of " + totalFiltered + " events";
        renderPagination(totalPages);
        pageControls.style.display = totalFiltered > pageSize ? "flex" : "none";
    }

    function filterEvents(resetPage) {
        var query = searchInput.value.toLowerCase().trim();
        var selectedStatus = statusFilter.value.toLowerCase();
        var selectedState = stateFilter.value.toLowerCase();
        filteredCards = cards.filter(function (card) {
            var searchData = (card.getAttribute("data-search") || "").toLowerCase();
            var cardStatus = (card.getAttribute("data-status") || "").toLowerCase();
            var cardState = (card.getAttribute("data-state") || "").toLowerCase();
            return searchData.indexOf(query) !== -1 && (!selectedStatus || cardStatus === selectedStatus) && (!selectedState || cardState === selectedState);
        });
        if (resetPage !== false) currentPage = 1;
        renderPage();
    }

    function setView(mode) {
        var isList = mode === "list";
        grid.classList.toggle("list-view", isList);
        if (gridButton) gridButton.classList.toggle("active", !isList);
        if (listButton) listButton.classList.toggle("active", isList);
    }

    populateStates();
    updateSummary();
    applySort();
    filterEvents(true);
    searchInput.addEventListener("input", function () { filterEvents(true); });
    statusFilter.addEventListener("change", function () { filterEvents(true); });
    stateFilter.addEventListener("change", function () { filterEvents(true); });
    sortOrder.addEventListener("change", function () { applySort(); filterEvents(true); });
    if (gridButton) gridButton.addEventListener("click", function () { setView("grid"); });
    if (listButton) listButton.addEventListener("click", function () { setView("list"); });
})();
</script>
</asp:Content>
