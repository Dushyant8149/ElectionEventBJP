<%@ Page Title="Home Page Images" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="HomeMedia.aspx.cs" Inherits="ElectionCampaign.Admin.HomeMedia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <style>
        .home-media-page {
            width: 100%;
            max-width: 1500px;
            margin: 0 auto;
            padding: 20px 24px 36px;
            color: #0f172a;
        }

        .home-media-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 16px;
            margin-bottom: 20px;
        }

        .home-media-header h2 {
            margin: 0 0 4px;
            font-size: 25px;
            font-weight: 800;
            color: #0f172a;
        }

        .home-media-header p {
            margin: 0;
            color: #475569;
            font-size: 13px;
        }

        .home-media-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            min-height: 40px;
            padding: 9px 18px;
            border: 0;
            border-radius: 9px;
            background: linear-gradient(100deg, #f45100, #ff6900);
            color: #ffffff !important;
            font-size: 13px;
            font-weight: 700;
            text-decoration: none !important;
            cursor: pointer;
            box-shadow: 0 4px 12px rgba(244, 81, 0, .22);
        }

        .home-media-btn:hover {
            filter: brightness(.95);
        }

        .home-media-btn-secondary {
            background: #ffffff;
            color: #172536 !important;
            border: 1px solid #cbd5e1;
            box-shadow: none;
        }

        .home-media-card {
            background: #ffffff;
            border: 1px solid #cbd5e1;
            border-radius: 12px;
            padding: 20px 22px;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(15, 23, 42, .05);
        }

        .home-media-card h4 {
            margin: 0 0 6px;
            font-size: 17px;
            font-weight: 800;
            color: #0f172a;
        }

        .home-media-card > p {
            margin: 0 0 16px;
            font-size: 12.5px;
            color: #475569;
        }

        .upload-row {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 14px;
        }

        .upload-file-box {
            flex: 1 1 280px;
            min-width: 0;
        }

        .upload-check-group {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 14px;
            font-size: 13px;
            font-weight: 600;
        }

        .upload-check-group label {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            margin: 0;
            cursor: pointer;
        }

        .media-status-banner {
            padding: 11px 14px;
            border-radius: 9px;
            margin-bottom: 16px;
            font-size: 13px;
            font-weight: 600;
        }

        .media-status-success {
            background: #dcfce7;
            border: 1px solid #86efac;
            color: #166534;
        }

        .media-status-error {
            background: #fee2e2;
            border: 1px solid #fca5a5;
            color: #991b1b;
        }

        .media-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
            gap: 16px;
        }

        .media-item-card {
            display: flex;
            flex-direction: column;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            overflow: hidden;
            background: #ffffff;
            transition: border-color .18s ease, box-shadow .18s ease;
        }

        .media-item-card.is-selected {
            border-color: #f45100;
            box-shadow: 0 4px 16px rgba(244, 81, 0, .14);
        }

        .media-thumb-wrap {
            position: relative;
            height: 150px;
            background: #f8fafc;
            border-bottom: 1px solid #e2e8f0;
            overflow: hidden;
        }

        .media-thumb-wrap img {
            width: 100%;
            height: 100%;
            object-fit: cover;
            display: block;
        }

        .media-source-badge {
            position: absolute;
            top: 8px;
            left: 8px;
            padding: 3px 9px;
            border-radius: 999px;
            background: rgba(15, 23, 42, .78);
            color: #ffffff;
            font-size: 10.5px;
            font-weight: 700;
        }

        .media-item-body {
            padding: 12px 14px 14px;
            display: flex;
            flex-direction: column;
            gap: 10px;
            flex: 1;
        }

        .media-filename {
            font-size: 12.5px;
            font-weight: 700;
            color: #1e293b;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }

        .media-controls {
            display: flex;
            flex-direction: column;
            gap: 7px;
            font-size: 12.5px;
            font-weight: 600;
            color: #334155;
        }

        .media-controls label {
            display: inline-flex;
            align-items: center;
            gap: 7px;
            margin: 0;
            cursor: pointer;
        }

        .media-order-row {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 8px;
            padding-top: 8px;
            border-top: 1px solid #f1f5f9;
            margin-top: auto;
        }

        .media-order-row span {
            font-size: 11.5px;
            font-weight: 700;
            color: #64748b;
        }

        .media-order-input {
            width: 64px;
            height: 30px;
            padding: 2px 8px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            font-size: 12px;
            font-weight: 700;
            text-align: center;
        }

        .media-delete-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 5px;
            height: 30px;
            padding: 0 10px;
            border: 1px solid #fecaca;
            border-radius: 6px;
            background: #fef2f2;
            color: #dc2626;
            font-size: 12px;
            font-weight: 700;
            cursor: pointer;
            transition: background .16s ease, border-color .16s ease;
        }

        .media-delete-btn:hover {
            background: #fee2e2;
            border-color: #f87171;
        }

        .media-save-actions {
            display: flex;
            align-items: center;
            gap: 10px;
            flex-wrap: wrap;
        }

        .media-save-bar {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-top: 18px;
            padding-top: 14px;
            border-top: 1px solid #e2e8f0;
        }

        @media (max-width: 720px) {
            .home-media-page {
                padding: 14px 12px 26px;
            }

            .home-media-header,
            .media-save-bar {
                flex-direction: column;
                align-items: stretch;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="home-media-page">
        <div class="home-media-header">
            <div>
                <h2>Home Page Banner &amp; Carousel Images</h2>
                <p>Select or upload images to display dynamically in the public Home Page carousels.</p>
            </div>
            <a class="home-media-btn home-media-btn-secondary" href="<%= ResolveUrl("~/Home.aspx") %>" target="_blank" rel="noopener noreferrer">
                <i class="bi bi-box-arrow-up-right"></i> View Home Page
            </a>
        </div>

        <asp:Panel ID="pnlFeedback" runat="server" Visible="false" CssClass="media-status-banner">
            <asp:Label ID="lblFeedback" runat="server" />
        </asp:Panel>

        <section class="home-media-card">
            <h4><i class="bi bi-cloud-arrow-up"></i> Upload New Home Image</h4>
            <p>Upload a JPG, JPEG, PNG or WEBP banner/poster image and choose where to show it on the Home Page.</p>

            <div class="upload-row">
                <div class="upload-file-box">
                    <asp:FileUpload ID="fuBannerImage" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png,.webp" />
                </div>
                <div class="upload-check-group">
                    <label>
                        <asp:CheckBox ID="chkUploadToHero" runat="server" Checked="true" />
                        <span>Add to Top Hero Carousel</span>
                    </label>
                    <label>
                        <asp:CheckBox ID="chkUploadToSide" runat="server" />
                        <span>Add to Join &amp; Support Poster</span>
                    </label>
                </div>
                <asp:Button ID="btnUploadBanner" runat="server" Text="Upload Image" CssClass="home-media-btn" OnClick="btnUploadBanner_Click" />
            </div>
        </section>

        <section class="home-media-card">
            <h4><i class="bi bi-images"></i> Select Images for Public Home Page</h4>
            <p>Check the images you want to display in the Home Page Hero Carousel and Join &amp; Support Poster, then click Save Selection.</p>

            <div class="media-grid">
                <asp:Repeater ID="rptMediaItems" runat="server">
                    <ItemTemplate>
                        <div class='<%# ((bool)Eval("IsHeroSelected") || (bool)Eval("IsSideSelected")) ? "media-item-card is-selected" : "media-item-card" %>'>
                            <div class="media-thumb-wrap">
                                <img src='<%# ResolveUrl(Convert.ToString(Eval("ImagePath"))) %>' alt='<%# Server.HtmlEncode(Convert.ToString(Eval("FileName"))) %>' loading="lazy" />
                                <span class="media-source-badge"><%#: Eval("SourceLabel") %></span>
                            </div>
                            <div class="media-item-body">
                                <div class="media-filename" title='<%#: Eval("FileName") %>'><%#: Eval("FileName") %></div>
                                <div class="media-controls">
                                    <label>
                                        <input type="checkbox"
                                               name="heroSelected"
                                               value='<%# Server.HtmlEncode(Convert.ToString(Eval("ImagePath"))) %>'
                                               <%# (bool)Eval("IsHeroSelected") ? "checked=\"checked\"" : "" %> />
                                        <span>Top Hero Carousel</span>
                                    </label>
                                    <label>
                                        <input type="checkbox"
                                               name="sideSelected"
                                               value='<%# Server.HtmlEncode(Convert.ToString(Eval("ImagePath"))) %>'
                                               <%# (bool)Eval("IsSideSelected") ? "checked=\"checked\"" : "" %> />
                                        <span>Join &amp; Support Poster</span>
                                    </label>
                                </div>
                                <div class="media-order-row">
                                    <span>Order:</span>
                                    <input type="number"
                                           min="1"
                                           max="999"
                                           class="media-order-input"
                                           name='<%# "order_" + Server.HtmlEncode(Convert.ToString(Eval("ImagePath"))) %>'
                                           value='<%# Eval("DisplayOrder") %>'
                                           onkeydown="if(event.key==='Enter'){event.preventDefault();}" />
                                    <button type="submit"
                                            name="deleteBanner"
                                            value='<%# Server.HtmlEncode(Convert.ToString(Eval("ImagePath"))) %>'
                                            class="media-delete-btn"
                                            title="Delete image"
                                            onclick="return confirm('Are you sure you want to delete this image from Home Banners?');">
                                        <i class="bi bi-trash"></i>
                                        <span>Delete</span>
                                    </button>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="media-save-bar">
                <span style="font-size:12.5px; color:#64748b;">Selected images appear automatically in the Home Page carousels in the order specified.</span>
                <div class="media-save-actions">
                    <asp:Button ID="btnRestoreRemoved" runat="server" Text="Restore Removed Images" CssClass="home-media-btn home-media-btn-secondary" Visible="false" OnClick="btnRestoreRemoved_Click" />
                    <asp:Button ID="btnSaveSelection" runat="server" Text="Save Selection" CssClass="home-media-btn" OnClick="btnSaveSelection_Click" />
                </div>
            </div>
        </section>
    </div>
</asp:Content>
