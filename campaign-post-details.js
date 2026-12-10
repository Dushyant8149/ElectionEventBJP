var activePlatform = "Facebook";
var currentPage = 1;
var pageSize = 9;
var campaignPreviewMode = "form";
var lockedViewData = null;

function getEl(configKey, fallbackId) {
    var cfg = window.CampaignPostConfig || (typeof CampaignPostConfig !== "undefined" ? CampaignPostConfig : {});
    var resolvedId = cfg[configKey] || fallbackId || configKey;
    return document.getElementById(resolvedId) || document.getElementById(fallbackId);
}

function triggerFileSelect(e) {
    var fileInput = getEl("fuBannerId", "fuBanner");
    if (fileInput && e && e.target !== fileInput) {
        fileInput.click();
    }
}

function applyPreviewTexts(titleText, captionText, charCountValue) {
    var prevTitle = getEl("prevTitleId", "prevTitle");
    var prevCaption = getEl("prevCaptionId", "prevCaption");
    var charCountLabel = document.getElementById("charCountLabel");

    if (prevTitle) {
        prevTitle.innerText = titleText || "Your post title";
    }
    if (prevCaption) {
        prevCaption.innerText = captionText || "Your campaign message will appear here.";
    }
    if (charCountLabel && typeof charCountValue === "number") {
        charCountLabel.innerText = charCountValue + " / 1000";
    }
}

function syncPreview(forceFormMode) {
    var txtTitle = getEl("txtTitleId", "txtTitle");
    var txtContent = getEl("txtContentId", "txtContent");
    var txtScheduleDate = getEl("txtScheduleDateId", "txtScheduleDate");
    var txtScheduleTime = getEl("txtScheduleTimeId", "txtScheduleTime");
    var prevMetaInfo = document.getElementById("prevMetaInfo");

    if (forceFormMode) {
        campaignPreviewMode = "form";
        lockedViewData = null;
        window._lastEditMediaData = null;
    }

    var title = txtTitle ? txtTitle.value : "";
    var caption = txtContent ? txtContent.value : "";
    var sDate = txtScheduleDate ? txtScheduleDate.value : "";
    var sTime = txtScheduleTime ? txtScheduleTime.value : "";

    if (campaignPreviewMode === "view" && lockedViewData) {
        applyPreviewTexts(lockedViewData.title, lockedViewData.caption, 0);
    } else {
        applyPreviewTexts(title, caption, caption.length);
    }

    var timeText = sDate
        ? ("Scheduled: " + sDate + (sTime ? " " + sTime : ""))
        : (activePlatform === "Instagram" ? "Feed Post" : "Preview");

    if (prevMetaInfo) {
        prevMetaInfo.innerText = activePlatform + " \u2022 " + timeText;
    }
}

function removeCampaignDynamicMedia(container) {
    if (!container) return;

    var dynamicMedia = container.querySelectorAll(".campaign-preview-dynamic");
    dynamicMedia.forEach(function (element) {
        if (element.tagName === "VIDEO") {
            element.pause();
        }
        element.remove();
    });
}

function renderMediaPreviewElement(container, dataUrl, isVideo, isFullFrame) {
    if (!container) return;

    removeCampaignDynamicMedia(container);

    var emptyState = getEl("prevMediaEmptyId", "prevMediaEmpty");
    var serverImage = getEl("prevBannerImgId", "prevBannerImg");
    var formImage = getEl("imgFormThumbId", "imgFormThumb");
    var defaultIcon = getEl("iconDefaultThumbId", "iconDefaultThumb");

    if (isFullFrame) {
        if (emptyState) emptyState.style.display = "none";
        if (serverImage) {
            serverImage.style.display = "none";
            serverImage.removeAttribute("src");
        }
    } else {
        if (formImage) {
            formImage.style.display = "none";
            formImage.removeAttribute("src");
        }
        if (defaultIcon) defaultIcon.style.display = "none";
    }

    if (!dataUrl) {
        if (isFullFrame) {
            if (emptyState) emptyState.style.display = "";
        } else {
            if (defaultIcon) {
                defaultIcon.style.display = "";
            } else {
                var fallbackIcon = document.createElement("i");
                fallbackIcon.className = "bi bi-image fs-4 campaign-preview-dynamic";
                fallbackIcon.style.color = "#ea580c";
                container.appendChild(fallbackIcon);
            }
        }
        return;
    }

    if (!isVideo && !isFullFrame && formImage) {
        formImage.src = dataUrl;
        formImage.style.display = "";
        return;
    }

    if (!isVideo && isFullFrame && serverImage) {
        serverImage.src = dataUrl;
        serverImage.style.display = "";
        return;
    }

    var mediaElement;

    if (isVideo) {
        mediaElement = document.createElement("video");
        mediaElement.preload = "auto";
        mediaElement.playsInline = true;
        mediaElement.muted = true;

        if (isFullFrame) {
            mediaElement.controls = true;
            mediaElement.className = "social-media-frame campaign-preview-dynamic";
            mediaElement.style.width = "100%";
            mediaElement.style.height = "100%";
            mediaElement.style.minHeight = "150px";
            mediaElement.style.display = "block";
        } else {
            mediaElement.className = "campaign-preview-dynamic";
            mediaElement.style.width = "100%";
            mediaElement.style.height = "100%";
            mediaElement.style.objectFit = "cover";
            mediaElement.style.display = "block";
        }

        mediaElement.addEventListener("loadedmetadata", function () {
            try {
                if (mediaElement.duration && mediaElement.duration > 0.2) {
                    mediaElement.currentTime = 0.1;
                }
            } catch (err) { }
        });

        mediaElement.src = dataUrl;

        if (typeof mediaElement.load === "function") {
            mediaElement.load();
        }
    } else {
        mediaElement = document.createElement("img");
        mediaElement.src = dataUrl;
        mediaElement.alt = isFullFrame ? "Post Preview" : "Upload Preview";
        mediaElement.className = "campaign-preview-dynamic" + (isFullFrame ? " social-media-frame" : "");
    }

    container.appendChild(mediaElement);
}

function paintEditMedia(data) {
    if (!data) return;

    var hasVideo = !!data.isVideo ||
        (typeof data.mediaUrl === "string" && data.mediaUrl.toLowerCase().indexOf(".mp4") !== -1) ||
        (typeof data.existingImagePath === "string" && data.existingImagePath.toLowerCase().endsWith(".mp4"));

    renderMediaPreviewElement(
        document.getElementById("prevMediaContainer"),
        data.mediaUrl || "",
        hasVideo,
        true
    );

    renderMediaPreviewElement(
        document.getElementById("smallThumbPreview"),
        data.mediaUrl || "",
        hasVideo,
        false
    );
}

function setCampaignPostView(data) {
    campaignPreviewMode = "view";
    window._lastEditMediaData = null;
    lockedViewData = {
        title: (data && data.title) ? data.title : "Your post title",
        caption: (data && data.caption) ? data.caption : "Your campaign message will appear here.",
        status: (data && data.status) ? data.status : "Draft"
    };

    var txtTitle = getEl("txtTitleId", "txtTitle");
    var txtContent = getEl("txtContentId", "txtContent");
    var txtScheduleDate = getEl("txtScheduleDateId", "txtScheduleDate");
    var txtScheduleTime = getEl("txtScheduleTimeId", "txtScheduleTime");
    var postId = getEl("hdnPostIdId", "hdnPostId");
    var existingImage = getEl("hdnExistingImageId", "hdnExistingImage");
    var mediaTypeInputs = getEl("rblMediaTypeId", "rblMediaType");
    var platformInputs = getEl("cblPlatformsId", "cblPlatforms");
    var formTitle = getEl("lblFormHeadingId", "lblFormHeading");
    var modeBadge = getEl("badgeModeId", "badgeMode");
    var publishLabel = getEl("lblPublishBtnTextId", "lblPublishBtnText");
    var statusTag = getEl("previewStatusTagId", "previewStatusTag");
    var fileNameLabel = document.getElementById("lblSelectedFileName");
    var fileInput = getEl("fuBannerId", "fuBanner");

    if (fileInput) fileInput.value = "";
    if (txtTitle) txtTitle.value = "";
    if (txtContent) txtContent.value = "";
    if (txtScheduleDate) txtScheduleDate.value = "";
    if (txtScheduleTime) txtScheduleTime.value = "";
    if (postId) postId.value = "";
    if (existingImage) existingImage.value = "";

    if (mediaTypeInputs) {
        mediaTypeInputs.querySelectorAll('input[type="radio"]').forEach(function (input) {
            input.checked = input.value === "Image";
        });
    }

    if (platformInputs) {
        platformInputs.querySelectorAll('input[type="checkbox"]').forEach(function (input) {
            input.checked = false;
        });
    }

    if (formTitle) formTitle.innerText = "Create Campaign Post";
    if (modeBadge) modeBadge.innerText = "New Post";
    if (publishLabel) publishLabel.innerText = "Publish Now";
    if (fileNameLabel) fileNameLabel.innerText = "Drag & drop an image here, or click to browse";

    applyPreviewTexts(lockedViewData.title, lockedViewData.caption, 0);
    if (statusTag) statusTag.innerText = lockedViewData.status;

    renderMediaPreviewElement(
        document.getElementById("prevMediaContainer"),
        data ? (data.mediaUrl || "") : "",
        data ? !!data.isVideo : false,
        true
    );

    renderMediaPreviewElement(
        document.getElementById("smallThumbPreview"),
        "",
        false,
        false
    );

    syncPreview(false);
}

function applyCampaignPostEdit(data) {
    campaignPreviewMode = "edit";
    lockedViewData = null;
    window._lastEditMediaData = data;

    var txtTitle = getEl("txtTitleId", "txtTitle");
    var txtContent = getEl("txtContentId", "txtContent");
    var txtScheduleDate = getEl("txtScheduleDateId", "txtScheduleDate");
    var txtScheduleTime = getEl("txtScheduleTimeId", "txtScheduleTime");
    var postId = getEl("hdnPostIdId", "hdnPostId");
    var existingImage = getEl("hdnExistingImageId", "hdnExistingImage");
    var mediaTypeInputs = getEl("rblMediaTypeId", "rblMediaType");
    var platformInputs = getEl("cblPlatformsId", "cblPlatforms");
    var formTitle = getEl("lblFormHeadingId", "lblFormHeading");
    var modeBadge = getEl("badgeModeId", "badgeMode");
    var publishLabel = getEl("lblPublishBtnTextId", "lblPublishBtnText");
    var statusTag = getEl("previewStatusTagId", "previewStatusTag");
    var fileNameLabel = document.getElementById("lblSelectedFileName");
    var fileInput = getEl("fuBannerId", "fuBanner");

    if (fileInput) fileInput.value = "";
    if (txtTitle) txtTitle.value = data.title || "";
    if (txtContent) txtContent.value = data.caption || "";
    if (txtScheduleDate) txtScheduleDate.value = data.scheduleDate || "";
    if (txtScheduleTime) txtScheduleTime.value = data.scheduleTime || "";
    if (postId) postId.value = data.postId || "";
    if (existingImage) existingImage.value = data.existingImagePath || "";

    if (mediaTypeInputs) {
        mediaTypeInputs.querySelectorAll('input[type="radio"]').forEach(function (input) {
            input.checked = input.value === data.mediaType;
        });
    }

    if (platformInputs) {
        platformInputs.querySelectorAll('input[type="checkbox"]').forEach(function (input) {
            input.checked = Array.isArray(data.platforms) && data.platforms.indexOf(input.value) !== -1;
        });
    }

    if (formTitle) formTitle.innerText = "Edit Campaign Post #" + data.postId;
    if (modeBadge) modeBadge.innerText = "Edit Mode";
    if (publishLabel) publishLabel.innerText = "Update & Publish";
    if (statusTag) statusTag.innerText = data.status || ("Editing #" + data.postId);
    if (fileNameLabel) fileNameLabel.innerText = data.mediaUrl ? "Existing media selected" : "Drag & drop an image here, or click to browse";

    applyPreviewTexts(data.title, data.caption, (data.caption || "").length);
    paintEditMedia(data);

    setTimeout(function () {
        if (campaignPreviewMode === "edit" && window._lastEditMediaData) {
            paintEditMedia(window._lastEditMediaData);
        }
    }, 150);

    syncPreview(false);
}

function scrollCampaignPostTo(elementId) {
    setTimeout(function () {
        window.scrollTo({
            top: 0,
            left: 0,
            behavior: "smooth"
        });
    }, 120);
}

window.setCampaignPostView = setCampaignPostView;
window.applyCampaignPostEdit = applyCampaignPostEdit;
window.scrollCampaignPostTo = scrollCampaignPostTo;

function previewUpload(input) {
    campaignPreviewMode = "form";
    lockedViewData = null;
    window._lastEditMediaData = null;

    var fileNameLbl = document.getElementById("lblSelectedFileName");

    if (!input || !input.files || !input.files[0]) {
        if (fileNameLbl) {
            fileNameLbl.innerText = "Drag & drop an image here, or click to browse";
        }
        return;
    }

    var file = input.files[0];
    var fileName = file.name || "Selected file";
    var lowerName = fileName.toLowerCase();

    var isVideo = (file.type && file.type.indexOf("video/") === 0) || lowerName.endsWith(".mp4");

    var isImage = (file.type && file.type.indexOf("image/") === 0) ||
        lowerName.endsWith(".jpg") ||
        lowerName.endsWith(".jpeg") ||
        lowerName.endsWith(".png") ||
        lowerName.endsWith(".webp");

    if (!isVideo && !isImage) {
        if (fileNameLbl) fileNameLbl.innerText = "Unsupported file selected";
        return;
    }

    if (fileNameLbl) {
        fileNameLbl.innerText = fileName;
    }

    var reader = new FileReader();

    reader.onload = function (e) {
        if (!e || !e.target || typeof e.target.result !== "string") return;

        var emptyState = getEl("prevMediaEmptyId", "prevMediaEmpty");
        if (emptyState) emptyState.style.display = "none";

        var smallThumb = document.getElementById("smallThumbPreview");
        var prevMedia = document.getElementById("prevMediaContainer");

        renderMediaPreviewElement(smallThumb, e.target.result, isVideo, false);
        renderMediaPreviewElement(prevMedia, e.target.result, isVideo, true);
    };

    reader.readAsDataURL(file);
}

function switchPlatform(platform, btn) {
    activePlatform = platform;

    document.querySelectorAll(".preview-tab-btn").forEach(function (b) {
        b.classList.remove("active");
    });

    if (btn) {
        btn.classList.add("active");
    }

    var bodyLayout = document.getElementById("prevBodyLayout");
    var actionBar = document.getElementById("prevActionBar");
    var noteBox = document.getElementById("prevPlatformNote");

    if (platform === "Instagram") {
        if (bodyLayout) {
            bodyLayout.classList.remove("flex-column");
            bodyLayout.classList.add("flex-column-reverse");
        }

        if (actionBar) {
            actionBar.innerHTML =
                '<span><i class="bi bi-heart"></i> Like</span>' +
                '<span><i class="bi bi-chat"></i> Comment</span>' +
                '<span><i class="bi bi-send"></i> Share</span>' +
                '<span><i class="bi bi-bookmark"></i> Save</span>';
        }

        if (noteBox) {
            noteBox.innerHTML =
                '<i class="bi bi-info-circle-fill flex-shrink-0" style="color: #dd2a7b;"></i>' +
                "<span>This is a preview of how your post will look on Instagram.</span>";
        }
    } else {
        if (bodyLayout) {
            bodyLayout.classList.remove("flex-column-reverse");
            bodyLayout.classList.add("flex-column");
        }

        if (actionBar) {
            actionBar.innerHTML =
                '<span><i class="bi bi-hand-thumbs-up"></i> Like</span>' +
                '<span><i class="bi bi-chat"></i> Comment</span>' +
                '<span><i class="bi bi-share"></i> Share</span>';
        }

        if (noteBox) {
            noteBox.innerHTML =
                '<i class="bi bi-info-circle-fill flex-shrink-0" style="color: #1877f2;"></i>' +
                "<span>This is a preview of how your post will look on Facebook.</span>";
        }
    }

    syncPreview(false);

    if (campaignPreviewMode === "edit" && window._lastEditMediaData) {
        paintEditMedia(window._lastEditMediaData);
    }
}

function applyGridView(resetPage) {
    if (resetPage) {
        currentPage = 1;
    }

    var searchEl = document.getElementById("txtTableSearch");
    var statusEl = document.getElementById("ddlStatusFilter");

    var search = searchEl ? searchEl.value.toLowerCase().trim() : "";
    var status = statusEl ? statusEl.value.toLowerCase() : "all";

    var cards = Array.from(document.querySelectorAll("#postsGridContainer .post-mini-card"));
    var infoLabel = document.getElementById("lblPaginationInfo");
    var pager = document.getElementById("paginationControls");

    var matchedCards = [];

    cards.forEach(function (card) {
        var cardTitle = (card.getAttribute("data-title") || "").toLowerCase();
        var cardStatus = (card.getAttribute("data-status") || "").toLowerCase();

        var matchesSearch = !search || cardTitle.indexOf(search) > -1;
        var matchesStatus = (status === "all") || (cardStatus === status);

        if (matchesSearch && matchesStatus) {
            matchedCards.push(card);
        } else {
            card.style.display = "none";
        }
    });

    var totalFiltered = matchedCards.length;
    var totalPages = Math.max(1, Math.ceil(totalFiltered / pageSize));

    if (currentPage > totalPages) currentPage = totalPages;

    var startIdx = (currentPage - 1) * pageSize;
    var endIdx = Math.min(startIdx + pageSize, totalFiltered);

    matchedCards.forEach(function (card, idx) {
        card.style.display = (idx >= startIdx && idx < endIdx) ? "flex" : "none";
    });

    if (infoLabel) {
        if (totalFiltered === 0) {
            infoLabel.innerText = "Showing 0 of 0 posts";
        } else {
            infoLabel.innerText = "Showing " + (startIdx + 1) + " \u2013 " + endIdx + " of " + totalFiltered + " posts";
        }
    }

    renderPaginationButtons(pager, totalPages);
}

function renderPaginationButtons(pager, totalPages) {
    if (!pager) return;

    pager.innerHTML = "";

    var prevBtn = document.createElement("button");
    prevBtn.type = "button";
    prevBtn.className = "page-pill-btn";
    prevBtn.innerHTML = '<i class="bi bi-chevron-left"></i>';
    prevBtn.disabled = (currentPage === 1);
    prevBtn.onclick = function () {
        currentPage--;
        applyGridView(false);
    };

    pager.appendChild(prevBtn);

    for (var p = 1; p <= totalPages; p++) {
        (function (pageNum) {
            var btn = document.createElement("button");
            btn.type = "button";
            btn.className = "page-pill-btn" + (pageNum === currentPage ? " active" : "");
            btn.innerText = pageNum;

            btn.onclick = function () {
                currentPage = pageNum;
                applyGridView(false);
            };

            pager.appendChild(btn);
        })(p);
    }

    var nextBtn = document.createElement("button");
    nextBtn.type = "button";
    nextBtn.className = "page-pill-btn";
    nextBtn.innerHTML = '<i class="bi bi-chevron-right"></i>';
    nextBtn.disabled = (currentPage === totalPages);
    nextBtn.onclick = function () {
        currentPage++;
        applyGridView(false);
    };

    pager.appendChild(nextBtn);
}

function initCampaignPostPage() {
    var txtContent = getEl("txtContentId", "txtContent");
    var charCountLabel = document.getElementById("charCountLabel");

    if (campaignPreviewMode === "view" && lockedViewData) {
        applyPreviewTexts(lockedViewData.title, lockedViewData.caption, 0);
    } else if (txtContent && charCountLabel) {
        charCountLabel.innerText = txtContent.value.length + " / 1000";
    }

    syncPreview(false);

    if (campaignPreviewMode === "edit" && window._lastEditMediaData) {
        paintEditMedia(window._lastEditMediaData);
    }

    applyGridView(false);
}

window.addEventListener("load", function () {
    initCampaignPostPage();

    if (typeof Sys !== "undefined" && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        var prm = Sys.WebForms.PageRequestManager.getInstance();

        if (!prm._campaignEndRequestBound) {
            prm._campaignEndRequestBound = true;

            prm.add_endRequest(function () {
                initCampaignPostPage();
            });
        }
    }
});