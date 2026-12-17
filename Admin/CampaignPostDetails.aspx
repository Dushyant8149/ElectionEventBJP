<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CampaignPostDetails.aspx.cs" Inherits="ElectionCampaign.Admin.CampaignPostDetails" MaintainScrollPositionOnPostBack="false" %>
<!DOCTYPE html>
<html lang="hi" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Campaign Posts Management</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Devanagari:wght@400;500;600;700;800&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="campaign-post-details.css" rel="stylesheet" />
    <script src="<%= ResolveUrl("~/Scripts/theme-toggle.js?v=1") %>"></script>
    <link href="<%= ResolveUrl("~/Content/theme.css?v=1") %>" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" />
        <asp:Timer ID="tmrScheduler" runat="server" Interval="15000" OnTick="tmrScheduler_Tick" />

        <header class="campaign-brandbar">
            <div class="brandbar-inner">
                <div class="brand-left-group">
                    <div class="brand-mark"><i class="bi bi-megaphone-fill"></i></div>
                    <div class="brand-divider" aria-hidden="true"></div>
                    <div>
                        <div class="brand-name">Election Campaign</div>
                        <div class="brand-subtitle">Campaign Management Portal</div>
                    </div>
                </div>

                <div class="language-switcher">
                    <label class="language-label" for="postLanguage">Language</label>
                    <select id="postLanguage" class="language-select" aria-label="Language">
                        <option value="hi">हिन्दी</option>
                        <option value="en">English</option>
                    </select>
                </div>

                <div class="brand-right-artwork" aria-hidden="true">
                    <svg viewBox="0 0 720 62" preserveAspectRatio="xMaxYMid slice" xmlns="http://www.w3.org/2000/svg">
                        <defs>
                            <linearGradient id="fbSaffronArc" x1="0%" y1="0%" x2="100%" y2="0%">
                                <stop offset="0%" stop-color="#ff9933" stop-opacity="0" />
                                <stop offset="35%" stop-color="#ff9933" stop-opacity="0.22" />
                                <stop offset="75%" stop-color="#f59e0b" stop-opacity="0.34" />
                                <stop offset="100%" stop-color="#ff9933" stop-opacity="0.26" />
                            </linearGradient>
                            <linearGradient id="fbGreenBaseWave" x1="0%" y1="0%" x2="100%" y2="0%">
                                <stop offset="0%" stop-color="#138808" stop-opacity="0" />
                                <stop offset="42%" stop-color="#16a34a" stop-opacity="0.14" />
                                <stop offset="78%" stop-color="#15803d" stop-opacity="0.24" />
                                <stop offset="100%" stop-color="#138808" stop-opacity="0.20" />
                            </linearGradient>
                        </defs>

                        <path d="M125,36 C285,32 455,20 720,25 L720,33 C455,27 285,38 125,40 Z" fill="url(#fbSaffronArc)" />
                        <path d="M220,62 C395,51 535,44 720,53 L720,62 Z" fill="url(#fbGreenBaseWave)" />

                        <g fill="#15803d" fill-opacity="0.86">
                            <circle cx="348" cy="43" r="3.4" />
                            <path d="M344.2,47.5 C344.2,46.6 351.8,46.6 351.8,47.5 L353.2,59 L342.8,59 Z" />

                            <circle cx="364" cy="42.5" r="3.5" />
                            <path d="M360.2,47 C360.2,46.1 367.8,46.1 367.8,47 L369.2,59 L358.8,59 Z" />

                            <rect x="373.5" y="21" width="1.8" height="38" rx="0.8" />
                            <path d="M375.3,22.2 L391.5,25.5 L375.3,29.8 Z" />

                            <circle cx="386" cy="41.5" r="3.6" />
                            <path d="M382.2,46 C382.2,45.1 389.8,45.1 389.8,46 L391.2,59 L380.8,59 Z" />

                            <circle cx="404" cy="43.5" r="3.2" />
                            <path d="M400.6,47.6 C400.6,46.8 407.4,46.8 407.4,47.6 L408.6,59 L399.4,59 Z" />

                            <circle cx="420" cy="41" r="3.8" />
                            <path d="M416,45.6 C416,44.7 424,44.7 424,45.6 L425.6,59 L414.4,59 Z" />

                            <rect x="434" y="55" width="66" height="4" rx="1" />
                            <rect x="441" y="34" width="52" height="21" rx="1.5" />
                            <rect x="436" y="31" width="62" height="3.5" rx="1" />
                            <path d="M454,31 C454,17 480,17 480,31 Z" />
                            <rect x="466" y="4" width="2" height="14" rx="0.8" />
                            <path d="M468,5.2 L481,8 L468,11.2 Z" />
                            <path d="M460,55 L460,43 A7,7 0 0 1 474,43 L474,55 Z" fill="#ffffff" fill-opacity="0.85" />

                            <circle cx="514" cy="42.5" r="3.5" />
                            <path d="M510.2,47 C510.2,46.1 517.8,46.1 517.8,47 L519.2,59 L508.8,59 Z" />

                            <circle cx="531" cy="43.5" r="3.3" />
                            <path d="M527.5,47.8 C527.5,46.9 534.5,46.9 534.5,47.8 L535.8,59 L526.2,59 Z" />

                            <rect x="540.5" y="21" width="1.8" height="38" rx="0.8" />
                            <path d="M542.3,22.2 L558.5,25.5 L542.3,29.8 Z" />

                            <circle cx="552" cy="41.5" r="3.6" />
                            <path d="M548.2,46 C548.2,45.1 555.8,45.1 555.8,46 L557.2,59 L546.8,59 Z" />

                            <circle cx="569" cy="43" r="3.4" />
                            <path d="M565.2,47.5 C565.2,46.6 572.8,46.6 572.8,47.5 L574.2,59 L563.8,59 Z" />

                            <circle cx="585" cy="42.5" r="3.5" />
                            <path d="M581.2,47 C581.2,46.1 588.8,46.1 588.8,47 L590.2,59 L579.8,59 Z" />
                        </g>

                        <rect x="260" y="59.5" width="460" height="2.5" fill="#15803d" fill-opacity="0.55" />
                    </svg>
                </div>
            </div>

            <div class="brandbar-tricolor" aria-hidden="true">
                <span></span>
                <span></span>
                <span class="tricolor-chakra-dot">
                    <svg viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg">
                        <circle cx="50" cy="50" r="44" fill="none" stroke="#000080" stroke-width="6.5" />
                        <circle cx="50" cy="50" r="9.5" fill="#000080" />
                        <g stroke="#000080" stroke-width="2.6">
                            <line x1="50" y1="6" x2="50" y2="94" />
                            <line x1="6" y1="50" x2="94" y2="50" />
                            <line x1="18.9" y1="18.9" x2="81.1" y2="81.1" />
                            <line x1="81.1" y1="18.9" x2="18.9" y2="81.1" />
                            <line x1="28" y1="11.9" x2="72" y2="88.1" />
                            <line x1="72" y1="11.9" x2="28" y2="88.1" />
                            <line x1="11.9" y1="28" x2="88.1" y2="72" />
                            <line x1="88.1" y1="28" x2="11.9" y2="72" />
                            <line x1="38.6" y1="7.5" x2="61.4" y2="92.5" />
                            <line x1="61.4" y1="7.5" x2="38.6" y2="92.5" />
                            <line x1="7.5" y1="38.6" x2="92.5" y2="61.4" />
                            <line x1="92.5" y1="38.6" x2="7.5" y2="61.4" />
                        </g>
                    </svg>
                </span>
            </div>
        </header>

        <div class="main-workspace">
            <asp:UpdatePanel ID="upSchedulerAlert" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Panel ID="pnlAlert" runat="server" Visible="false"
                        CssClass="alert alert-dismissible fade show rounded-2 shadow-sm mb-2 py-2 px-3 flex-shrink-0"
                        role="alert">
                        <i class="bi bi-check-circle-fill me-2"></i>
                        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
                        <button type="button" class="btn-close py-2" data-bs-dismiss="alert" aria-label="Close"></button>
                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="tmrScheduler" EventName="Tick" />
                </Triggers>
            </asp:UpdatePanel>

            <asp:HiddenField ID="hdnPostId" runat="server" />
            <asp:HiddenField ID="hdnExistingImage" runat="server" />

            <div class="dashboard-row">
                <div class="dashboard-col">
                    <div class="card-shell" id="postFormCard" style="scroll-margin-top: 15px;">
                        <div class="left-card-header">
                            <span class="fw-bold d-flex align-items-center gap-2" style="font-size: 0.92rem; color: #090d16;">
                                <i class="bi bi-plus-circle fs-6"></i>
                                <asp:Label ID="lblFormHeading" runat="server" Text="Create Campaign Post"></asp:Label>
                            </span>
                            <span class="mode-pill" id="badgeMode" runat="server">New Post</span>
                        </div>

                        <div class="p-3 scroll-area">
                            <div class="mb-2">
                                <label class="form-label">
                                    Post Title / Headline <span class="text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtTitle" runat="server"
                                    CssClass="form-control"
                                    placeholder="Enter a catchy title"
                                    onkeyup="syncPreview(true)">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTitle" runat="server"
                                    ControlToValidate="txtTitle"
                                    ErrorMessage="Post title is required"
                                    ForeColor="#b91c1c"
                                    Font-Size="Smaller"
                                    Display="Dynamic">
                                </asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-2">
                                <label class="form-label">
                                    Post Caption / Message <span class="text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtContent" runat="server"
                                    TextMode="MultiLine"
                                    Rows="3"
                                    MaxLength="1000"
                                    CssClass="form-control"
                                    placeholder="Write your campaign message..."
                                    onkeyup="syncPreview(true)">
                                </asp:TextBox>
                                <div class="d-flex justify-content-between mt-1">
                                    <asp:RequiredFieldValidator ID="rfvContent" runat="server"
                                        ControlToValidate="txtContent"
                                        ErrorMessage="Caption is required"
                                        ForeColor="#b91c1c"
                                        Font-Size="Smaller"
                                        Display="Dynamic">
                                    </asp:RequiredFieldValidator>
                                    <small class="text-muted ms-auto fw-bold" id="charCountLabel" style="font-size: 0.72rem;">
                                        0 / 1000
                                    </small>
                                </div>
                            </div>

                            <div class="mb-2">
                                <label class="form-label">Media Type</label>
                                <asp:RadioButtonList ID="rblMediaType" runat="server"
                                    RepeatDirection="Horizontal"
                                    CssClass="media-radio-list"
                                    onchange="syncPreview(true)">
                                    <asp:ListItem Value="Image" Selected="True">Image</asp:ListItem>
                                    <asp:ListItem Value="Video">Video</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>

                            <div class="mb-2">
                                <label class="form-label">Upload Poster / Media</label>
                                <div class="d-flex align-items-stretch gap-2">
                                    <div class="upload-dropzone flex-grow-1" onclick="triggerFileSelect(event)">
                                        <i class="bi bi-cloud-arrow-up fs-5 d-block" style="color: var(--portal-saffron-hover);"></i>
                                        <div class="fw-bold" style="font-size: 0.76rem; color: #090d16;" id="lblSelectedFileName">
                                            Drag &amp; drop an image here, or click to browse
                                        </div>
                                        <div class="text-muted" style="font-size: 0.67rem;">
                                            JPG, JPEG, PNG, WEBP, MP4 (Max 20 MB)
                                        </div>
                                        <button type="button" class="btn-choose-file">
                                            <i class="bi bi-upload"></i> Choose File
                                        </button>
                                        <asp:FileUpload ID="fuBanner" runat="server"
                                            CssClass="d-none"
                                            accept="image/*,video/mp4"
                                            onchange="previewUpload(this)" />
                                    </div>

                                    <div class="upload-thumb-box align-self-center" id="smallThumbPreview">
                                        <asp:Image ID="imgFormThumb" runat="server" Visible="false" />
                                        <i class="bi bi-image fs-4" style="color: var(--portal-saffron-hover);" id="iconDefaultThumb" runat="server"></i>
                                    </div>
                                </div>
                            </div>

                            <div class="mb-2">
                                <label class="form-label">
                                    Post On (Select Platforms) <span class="text-danger">*</span>
                                </label>
                                <asp:CheckBoxList ID="cblPlatforms" runat="server"
                                    RepeatDirection="Horizontal"
                                    CssClass="platform-check-list">
                                    <asp:ListItem Value="Facebook" Selected="True">Facebook</asp:ListItem>
                                    <asp:ListItem Value="Instagram" Selected="True">Instagram</asp:ListItem>
                                </asp:CheckBoxList>
                            </div>

                            <div class="mb-1">
                                <label class="form-label">Schedule Date &amp; Time (Optional)</label>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:TextBox ID="txtScheduleDate" runat="server"
                                            TextMode="Date"
                                            CssClass="form-control form-control-sm"
                                            onchange="syncPreview(true)">
                                        </asp:TextBox>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtScheduleTime" runat="server"
                                            TextMode="Time"
                                            CssClass="form-control form-control-sm"
                                            onchange="syncPreview(true)">
                                        </asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="card-bottom-bar d-flex align-items-center">
                            <asp:LinkButton ID="btnClear" runat="server"
                                CssClass="btn btn-action-clear"
                                OnClick="btnClear_Click"
                                CausesValidation="false">
                                <i class="bi bi-arrow-counterclockwise"></i> Clear
                            </asp:LinkButton>

                            <asp:LinkButton ID="btnDraft" runat="server"
                                CssClass="btn btn-action-draft"
                                OnClick="btnDraft_Click"
                                CausesValidation="true">
                                <i class="bi bi-file-earmark-text"></i> Save Draft
                            </asp:LinkButton>

                            <asp:LinkButton ID="btnSchedule" runat="server"
                                CssClass="btn btn-action-schedule"
                                OnClick="btnSchedule_Click"
                                CausesValidation="true">
                                <i class="bi bi-calendar-event"></i> Schedule Post
                            </asp:LinkButton>

                            <asp:LinkButton ID="btnPublish" runat="server"
                                CssClass="btn btn-action-publish flex-grow-1"
                                OnClick="btnPublish_Click"
                                CausesValidation="true">
                                <i class="bi bi-send-fill"></i>
                                <asp:Label ID="lblPublishBtnText" runat="server" Text="Publish Now"></asp:Label>
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>

                <div class="dashboard-col">
                    <div class="card-shell p-3" id="postPreviewCard" style="scroll-margin-top: 12px;">
                        <div class="d-flex align-items-center justify-content-between mb-2 flex-shrink-0">
                            <div class="d-flex align-items-center gap-2">
                                <i class="bi bi-eye fs-6" style="color: var(--portal-saffron-hover);"></i>
                                <h6 class="m-0 fw-bold" style="font-size: 0.92rem; color: #090d16;">Post Preview</h6>
                            </div>
                            <span class="badge bg-light border px-2 py-1"
                                id="previewStatusTag"
                                runat="server"
                                style="font-size: 0.7rem; font-weight: 700; color: #090d16; border-color: #94a3b8 !important;">
                                Draft
                            </span>
                        </div>

                        <div class="d-flex gap-2 mb-2 flex-shrink-0">
                            <button type="button" id="btnTabFacebook" class="preview-tab-btn tab-facebook active"
                                onclick="switchPlatform('Facebook', this)">
                                <i class="bi bi-facebook me-1"></i> Facebook
                            </button>
                            <button type="button" id="btnTabInstagram" class="preview-tab-btn tab-instagram"
                                onclick="switchPlatform('Instagram', this)">
                                <i class="bi bi-instagram me-1"></i> Instagram
                            </button>
                        </div>

                        <div class="social-mockup-card mb-2">
                            <div class="p-2 px-3 d-flex align-items-center justify-content-between border-bottom flex-shrink-0">
                                <div class="d-flex align-items-center gap-2">
                                    <div class="rounded-circle d-flex align-items-center justify-content-center fw-bold border"
                                        style="width: 34px; height: 34px; font-size: 0.78rem; background: #f1f5f9; color: #090d16; border-color: #94a3b8 !important;">
                                        EC
                                    </div>
                                    <div class="lh-sm">
                                        <div class="fw-bold" style="font-size: 0.8rem; color: #090d16;">Election Campaign</div>
                                        <small class="text-muted" style="font-size: 0.68rem;" id="prevMetaInfo">
                                            Facebook · Preview
                                        </small>
                                    </div>
                                </div>
                                <i class="bi bi-three-dots" style="color: #65676b;"></i>
                            </div>

                            <div id="prevBodyLayout" class="prev-body-layout">
                                <div id="prevTextBlock" class="px-3 pt-2 pb-2 flex-shrink-0">
                                    <div class="fw-bold mb-1" style="font-size: 0.85rem; color: #090d16;" id="prevTitle" runat="server">
                                        Your post title
                                    </div>
                                    <p class="mb-0" style="font-size: 0.76rem; white-space: pre-line; color: #111827;" id="prevCaption" runat="server">
                                        Your campaign message will appear here.
                                    </p>
                                </div>

                                <div id="prevMediaContainer" class="prev-media-wrapper">
                                    <asp:Panel ID="prevMediaEmpty" runat="server" CssClass="media-empty-state">
                                        <i class="bi bi-image"></i>
                                        <span>No media selected</span>
                                    </asp:Panel>
                                    <asp:Image ID="prevBannerImg" runat="server" CssClass="social-media-frame" Visible="false" />
                                </div>
                            </div>

                            <div class="py-2 d-flex justify-content-around border-top social-action-bar-light flex-shrink-0"
                                style="font-size: 0.76rem;"
                                id="prevActionBar">
                                <span><i class="bi bi-hand-thumbs-up"></i> Like</span>
                                <span><i class="bi bi-chat"></i> Comment</span>
                                <span><i class="bi bi-share"></i> Share</span>
                            </div>
                        </div>

                        <div class="preview-bottom-notice d-flex align-items-center gap-2" id="prevPlatformNote">
                            <i class="bi bi-info-circle-fill flex-shrink-0" style="color: #1877f2;"></i>
                            <span>This is a preview of how your post will look on Facebook.</span>
                        </div>
                    </div>
                </div>

                <div class="dashboard-col">
                    <asp:UpdatePanel ID="upPostsGrid" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="card-shell">
                                <div class="px-3 py-2 border-bottom d-flex flex-wrap justify-content-between align-items-center gap-2 flex-shrink-0 bg-white">
                                    <div class="d-flex align-items-center gap-2">
                                        <i class="bi bi-layers-fill fs-6" style="color: var(--portal-saffron-hover);"></i>
                                        <h6 class="m-0 fw-bold" style="font-size: 0.92rem; color: #090d16;">
                                            Campaign Posts (<asp:Label ID="lblPostCount" runat="server" Text="0"></asp:Label>)
                                        </h6>
                                    </div>

                                    <div class="d-flex align-items-center gap-2">
                                        <select id="ddlStatusFilter" class="form-select form-select-sm" style="width: 112px;" onchange="applyGridView(true)">
                                            <option value="all">All Status</option>
                                            <option value="published">Published</option>
                                            <option value="scheduled">Scheduled</option>
                                            <option value="draft">Draft</option>
                                        </select>

                                        <input type="text" id="txtTableSearch" class="form-control form-control-sm" style="width: 142px;"
                                            placeholder="Search by title..."
                                            onkeyup="applyGridView(true)" />

                                        <asp:LinkButton ID="btnRefresh" runat="server"
                                            CssClass="btn btn-sm btn-refresh-saffron"
                                            OnClick="btnRefresh_Click"
                                            CausesValidation="false"
                                            ToolTip="Refresh List">
                                            <i class="bi bi-arrow-clockwise"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="scroll-area">
                                    <div class="posts-grid-container" id="postsGridContainer">
                                        <asp:Repeater ID="rptPosts" runat="server" OnItemCommand="rptPosts_ItemCommand">
                                            <ItemTemplate>
                                                <div class="post-mini-card"
                                                    data-title='<%# Convert.ToString(Eval("Title")).ToLowerInvariant() %>'
                                                    data-status='<%# Convert.ToString(Eval("Status")).ToLowerInvariant() %>'>

                                                    <div>
                                                        <div class="mini-thumb-wrap">
                                                            <%# RenderGridMediaThumb(Convert.ToString(Eval("ImagePath"))) %>
                                                        </div>

                                                        <div class="mini-meta-row">
                                                            <div>
                                                                <%# RenderPlatformIcons(Convert.ToString(Eval("Platforms"))) %>
                                                            </div>
                                                            <span class='mini-status-pill <%# GetStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                                                <%# Eval("Status") %>
                                                            </span>
                                                        </div>

                                                        <div class="mini-post-title" title='<%# Eval("Title") %>'>
                                                            <%# Eval("Title") %>
                                                        </div>

                                                        <div class="mini-post-date">
                                                            <i class="bi bi-calendar3 me-1"></i><%# Eval("CreatedDate", "{0:dd MMM, hh:mm tt}") %>
                                                        </div>
                                                    </div>

                                                    <div class="mini-actions-row">
                                                        <asp:LinkButton ID="lnkView" runat="server"
                                                            CommandName="ViewPost"
                                                            CausesValidation="false"
                                                            CommandArgument='<%# Eval("PostID") %>'
                                                            CssClass="mini-act-btn"
                                                            ToolTip="Preview Post">
                                                            <i class="bi bi-eye"></i> <span>View</span>
                                                        </asp:LinkButton>

                                                        <asp:LinkButton ID="lnkEdit" runat="server"
                                                            CommandName="EditPost"
                                                            CausesValidation="false"
                                                            CommandArgument='<%# Eval("PostID") %>'
                                                            CssClass="mini-act-btn"
                                                            ToolTip="Edit Post">
                                                            <i class="bi bi-pencil-square"></i> <span>Edit</span>
                                                        </asp:LinkButton>

                                                        <asp:LinkButton ID="lnkDelete" runat="server"
                                                            CommandName="DeletePost"
                                                            CausesValidation="false"
                                                            CommandArgument='<%# Eval("PostID") %>'
                                                            CssClass="mini-act-btn mini-act-delete"
                                                            ToolTip="Delete Post"
                                                            OnClientClick="return confirm('Are you sure you want to delete this campaign post?');">
                                                            <i class="bi bi-trash"></i> <span>Delete</span>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>

                                    <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" CssClass="text-center py-5 px-3" style="color: #1f2937;">
                                        <i class="bi bi-inbox fs-2 d-block mb-2" style="color: var(--portal-saffron-hover);"></i>
                                        <div class="fw-bold" style="font-size: 0.85rem; color: #090d16;">No campaign posts found</div>
                                        <small>Create your first post from the left panel!</small>
                                    </asp:Panel>
                                </div>

                                <div class="card-bottom-bar d-flex justify-content-between align-items-center">
                                    <span class="fw-bold" id="lblPaginationInfo" style="font-size: 0.74rem; color: #090d16;">
                                        Showing 0 of 0 posts
                                    </span>
                                    <div class="d-flex align-items-center gap-1" id="paginationControls"></div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="tmrScheduler" EventName="Tick" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
    <script>
var CampaignPostConfig = {
    fuBannerId: '<%= fuBanner.ClientID %>',
    txtTitleId: '<%= txtTitle.ClientID %>',
    txtContentId: '<%= txtContent.ClientID %>',
            txtScheduleDateId: '<%= txtScheduleDate.ClientID %>',
            txtScheduleTimeId: '<%= txtScheduleTime.ClientID %>',
            rblMediaTypeId: '<%= rblMediaType.ClientID %>',
            cblPlatformsId: '<%= cblPlatforms.ClientID %>',
            hdnPostIdId: '<%= hdnPostId.ClientID %>',
            hdnExistingImageId: '<%= hdnExistingImage.ClientID %>',
            lblFormHeadingId: '<%= lblFormHeading.ClientID %>',
            badgeModeId: '<%= badgeMode.ClientID %>',
            lblPublishBtnTextId: '<%= lblPublishBtnText.ClientID %>',
            previewStatusTagId: '<%= previewStatusTag.ClientID %>',
            prevTitleId: '<%= prevTitle.ClientID %>',
            prevCaptionId: '<%= prevCaption.ClientID %>',
            prevMediaEmptyId: '<%= prevMediaEmpty.ClientID %>',
            prevBannerImgId: '<%= prevBannerImg.ClientID %>',
            imgFormThumbId: '<%= imgFormThumb.ClientID %>',
            iconDefaultThumbId: '<%= iconDefaultThumb.ClientID %>'
        };
    </script>
    <script src="campaign-post-details.js"></script>
    <script src="<%= ResolveUrl("~/Scripts/language-toggle.js?v=11") %>"></script>
</body>
</html>