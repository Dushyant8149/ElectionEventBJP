 <%@ Page Title="Event Details" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="EventDetails.aspx.cs" Inherits="ElectionCampaign.Admin.EventDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>
        /* Event Details - Election Campaign orange/white theme */
        .event-details-page {
            width: 100%;
            max-width: 1480px;
            margin: 0 auto;
            padding: 26px 30px 42px;
            color: #172536;
        }

        .event-breadcrumb {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin: 0 0 18px;
            color: #8993a2;
            font-size: 12px;
        }

        .event-breadcrumb a {
            color: #d94f00;
            text-decoration: none;
            font-weight: 650;
            transition: color .2s ease;
        }

        .event-breadcrumb a:hover { color: #a93c00; text-decoration: underline; }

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
            font-size: clamp(23px, 2vw, 30px);
            line-height: 1.25;
            font-weight: 800;
            overflow-wrap: anywhere;
            letter-spacing: -.35px;
        }

        .event-heading p {
            margin: 7px 0 0;
            color: #68778b;
            font-size: 13px;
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
            font-size: 12px;
            font-weight: 700;
            box-shadow: 0 2px 7px rgba(15, 23, 42, .04);
            transition: color .2s ease, border-color .2s ease, background .2s ease, transform .2s ease, box-shadow .2s ease;
        }

        .event-back-button:hover {
            color: #d94f00;
            border-color: #f47721;
            background: #fff7f0;
            transform: translateY(-2px);
            box-shadow: 0 5px 13px rgba(232, 93, 0, .10);
        }

        .event-details-layout {
            display: grid;
            grid-template-columns: minmax(0, 1.65fr) minmax(320px, .9fr);
            gap: 22px;
            align-items: start;
        }

        .event-main-column, .event-side-column { min-width: 0; }

        .event-card {
            overflow: hidden;
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 15px;
            box-shadow: 0 3px 12px rgba(20, 35, 55, .045);
            transition: border-color .22s ease, box-shadow .22s ease, transform .22s ease;
        }

        .event-card:hover {
            border-color: #f3c7a8;
            box-shadow: 0 8px 22px rgba(20, 35, 55, .075);
        }

        .event-poster-card { padding: 10px; }

        .event-poster-wrap {
            width: 100%;
            min-height: 300px;
            max-height: 570px;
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
            max-height: 550px;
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

        .event-about-card { margin-top: 17px; padding: 22px 24px; }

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

        .event-info-card { padding: 22px 23px; }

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
            min-height: 59px;
            border-bottom: 1px solid #edf0f4;
        }

        .event-info-row:last-child { border-bottom: none; }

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
            font-weight: 650;
        }

        .event-info-value {
            color: #1f2d40;
            font-size: 13px;
            font-weight: 750;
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
            font-size: 11px;
            font-weight: 750;
        }

        .event-status.inactive { background: #fff3df; color: #a15c00; }
        .event-status.completed { background: #edf0f4; color: #586579; }
        .event-status.cancelled { background: #fff0f0; color: #c0392b; }
        .event-status.scheduled, .event-status.upcoming { background: #eaf2ff; color: #245bb5; }
        .event-status.draft { background: #f1edff; color: #6950b5; }

        .event-share-card { margin-top: 17px; padding: 22px 23px; }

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
            transition: transform .2s ease, box-shadow .2s ease, filter .2s ease;
        }

        .event-share-link:hover {
            color: #fff;
            filter: brightness(.95);
            transform: translateY(-3px);
            box-shadow: 0 7px 13px rgba(15, 23, 42, .16);
        }

        .event-share-facebook { background: #1877f2; }
        .event-share-twitter { background: #1da1f2; }
        .event-share-whatsapp { background: #20b968; }
        .event-share-copy { background: #ed6108; }
        .event-share-email { background: #778397; }

        .event-details-empty {
            max-width: 650px;
            margin: 55px auto;
            padding: 52px 25px;
            text-align: center;
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 15px;
            box-shadow: 0 4px 16px rgba(15, 23, 42, .045);
            color: #64748b;
        }

        .event-details-empty > i { color: #ed6108; font-size: 42px; }
        .event-details-empty h4 { margin: 14px 0 8px; color: #172536; font-weight: 800; }
        .event-details-empty p { margin: 0; font-size: 13px; }
        .event-details-empty a {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            margin-top: 18px;
            padding: 10px 16px;
            border-radius: 8px;
            background: #f2630b;
            color: #fff;
            font-size: 12px;
            font-weight: 700;
            text-decoration: none;
            transition: background .2s ease, transform .2s ease;
        }
        .event-details-empty a:hover { background: #d94f00; transform: translateY(-2px); }

        @media (max-width: 1050px) {
            .event-details-layout { grid-template-columns: minmax(0, 1fr); }
            .event-side-column {
                display: grid;
                grid-template-columns: repeat(2, minmax(0, 1fr));
                align-items: start;
                gap: 16px;
            }
            .event-share-card { margin-top: 0; }
        }

        @media (max-width: 680px) {
            .event-details-page { padding: 19px 14px 30px; }
            .event-heading { flex-direction: column; align-items: stretch; }
            .event-heading h1 { font-size: 23px; }
            .event-back-button { align-self: flex-start; }
            .event-side-column { grid-template-columns: minmax(0, 1fr); }
            .event-poster-wrap, .event-no-poster { min-height: 210px; }
            .event-poster { max-height: 380px; }
            .event-about-card, .event-info-card, .event-share-card { padding: 18px; }
            .event-info-row { grid-template-columns: 38px minmax(78px, .8fr) minmax(0, 1fr); gap: 8px; }
        }

        @media (prefers-reduced-motion: reduce) {
            .event-card, .event-back-button, .event-share-link { transition: none; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main class="event-details-page">
        <nav class="event-breadcrumb" aria-label="Breadcrumb">
            <a href="<%= ResolveUrl("~/Admin/Dashboard.aspx") %>">
                <i class="bi bi-house-door"></i> Home
            </a>
            <i class="bi bi-chevron-right"></i>
            <a href="<%= ResolveUrl("~/Admin/Events.aspx") %>">Events</a>
            <i class="bi bi-chevron-right"></i>
            <span>Event Details</span>
        </nav>

        <asp:Literal ID="litEventDetails" runat="server" />
    </main>

    <script>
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
</asp:Content>
