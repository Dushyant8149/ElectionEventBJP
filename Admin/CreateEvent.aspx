<%@ Page Title="Create Campaign Event" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="CreateEvent.aspx.cs" Inherits="ElectionCampaign.Admin.CreateEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link href="<%= ResolveUrl("~/Content/events.css?v=20261208") %>" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/Content/events-create-page.css?v=20261209") %>" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="events-page create-event-page">
        <section class="event-editor-page create-event-editor" id="eventEditorPage">
            <div class="event-editor-heading">
                <div class="event-heading-main">
                    <div class="event-heading-icon"><i class="bi bi-calendar2-plus"></i></div>
                    <div>
                        <h2><asp:Label ID="lblEventModalTitle" runat="server" Text="Create Campaign Event" /></h2>
                        <p>Add a new campaign event with details, media and publishing options.</p>
                    </div>
                </div>
                <div class="event-heading-actions">
                    <a class="event-back-btn" href="<%= ResolveUrl("~/Admin/Events.aspx") %>"><i class="bi bi-arrow-left"></i> Back to Events</a>
                    <a class="event-new-btn" href="<%= ResolveUrl("~/Admin/CreateEvent.aspx") %>"><i class="bi bi-plus-lg"></i> New Event</a>
                </div>
            </div>

            <asp:HiddenField ID="hfEventID" runat="server" />

            <section class="event-editor-card event-information-card">
                <div class="event-card-title">
                    <i class="bi bi-info-circle"></i>
                    <div><h3>Event Information</h3><p>Enter the basic details about your campaign event.</p></div>
                </div>

                <div class="event-form-grid event-details-grid">
                    <div class="event-form-group full-width">
                        <label for="<%= txtEventName.ClientID %>">Event Title <span>*</span></label>
                        <asp:TextBox ID="txtEventName" runat="server" CssClass="event-input" MaxLength="200" placeholder="Enter event title" />
                    </div>

                    <div class="event-form-group full-width">
                        <label for="<%= txtEventDescription.ClientID %>">Event Description <span>*</span></label>
                        <asp:TextBox ID="txtEventDescription" runat="server" CssClass="event-input event-textarea event-description-large"
                            TextMode="MultiLine" Rows="6" MaxLength="1000" placeholder="Write a detailed description about the event..." />
                        <div class="event-char-count"><span id="eventDescriptionCount">0</span> / 1000</div>
                    </div>

                    <div class="event-form-group">
                        <label for="<%= txtEventDate.ClientID %>">Event Date <span>*</span></label>
                        <asp:TextBox ID="txtEventDate" runat="server" CssClass="event-input" TextMode="Date" />
                    </div>
                    <div class="event-form-group">
                        <label for="<%= txtStartTime.ClientID %>">Start Time <span>*</span></label>
                        <asp:TextBox ID="txtStartTime" runat="server" CssClass="event-input" TextMode="Time" />
                    </div>
                    <div class="event-form-group">
                        <label for="<%= txtEndTime.ClientID %>">End Time</label>
                        <asp:TextBox ID="txtEndTime" runat="server" CssClass="event-input" TextMode="Time" />
                    </div>

                    <div class="event-form-group">
                        <label for="<%= ddlEventState.ClientID %>">State <span>*</span></label>
                        <asp:DropDownList ID="ddlEventState" runat="server" CssClass="event-input" onchange="onEventStateChange();">
                            <asp:ListItem Text="Select State" Value="" />
                            <asp:ListItem Text="Uttarakhand" Value="Uttarakhand" />
                            <asp:ListItem Text="Uttar Pradesh" Value="Uttar Pradesh" />
                        </asp:DropDownList>
                    </div>

                    <div class="event-form-group">
                        <label for="ddlEventDistrict">District <span>*</span></label>
                        <select id="ddlEventDistrict" name="ddlEventDistrict" class="event-input" onchange="syncEventDistrict();">
                            <option value="">Select State first</option>
                        </select>
                        <asp:HiddenField ID="hfEventDistrict" runat="server" />
                    </div>

                    <div class="event-form-group">
                        <label for="<%= txtLocation.ClientID %>">Event Location / Venue <span>*</span></label>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="event-input" MaxLength="150" placeholder="Enter event location / address" />
                    </div>

                    <div class="event-form-group">
                        <label for="<%= ddlNewEventStatus.ClientID %>">Event Status <span>*</span></label>
                        <asp:DropDownList ID="ddlNewEventStatus" runat="server" CssClass="event-input">
                            <asp:ListItem Text="Active" Value="Active" />
                            <asp:ListItem Text="Inactive" Value="Inactive" />
                            <asp:ListItem Text="Completed" Value="Completed" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="event-required-note"><span>*</span> Required fields</div>
            </section>

            <section class="event-editor-card event-media-card">
                <div class="event-card-title">
                    <i class="bi bi-images"></i>
                    <div><h3>Media &amp; Social Platforms</h3><p>Upload event media and choose where to publish it.</p></div>
                </div>

                <div class="event-media-layout">
                    <div class="event-media-upload-column">
                        <div class="event-form-group">
                            <label for="<%= ddlMediaType.ClientID %>">Media Type <span>*</span></label>
                            <asp:DropDownList ID="ddlMediaType" runat="server" CssClass="event-input media-select" onchange="updateMediaAccept();">
                                <asp:ListItem Text="Image" Value="Image" />
                                <asp:ListItem Text="Video" Value="Video" />
                            </asp:DropDownList>
                        </div>

                        <div class="event-form-group">
                            <label>Upload Event Media <span>*</span></label>
                            <div class="event-upload-area" id="eventUploadArea">
                                <i class="bi bi-cloud-arrow-up"></i>
                                <strong>Drag &amp; drop your media here, or click to browse</strong>
                                <small>JPG, JPEG, PNG, WEBP or MP4 (Maximum 20 MB)</small>
                                <asp:FileUpload ID="fuEventPoster" runat="server" CssClass="event-file-input"
                                    accept=".jpg,.jpeg,.png,.webp,.mp4" onchange="previewSelectedMedia(this);" />
                                <label class="event-choose-file" for="<%= fuEventPoster.ClientID %>"><i class="bi bi-upload"></i> Choose File</label>
                            </div>
                            <asp:Image ID="imgCurrentPoster" runat="server" CssClass="event-poster-preview" AlternateText="Current event media" Visible="false" />
                            <asp:Label ID="lblNoPoster" runat="server" CssClass="event-no-poster" Text="No media uploaded." Visible="false" />
                            <div id="eventSelectedMedia" class="event-selected-media"></div>
                            <div id="eventPreviewMedia" class="event-preview-media"></div>
                        </div>
                    </div>

                    <div class="event-social-column">
                        <div class="event-social-heading">
                            <i class="bi bi-share"></i>
                            <div><h4>Social Media Platforms</h4><p>Select the platforms where this event should be shared.</p></div>
                        </div>
                        <div class="event-social-account-grid">
                            <div class="event-social-account-card facebook-card">
                                <div class="event-social-account-header">
                                    <i class="bi bi-facebook"></i><strong>Facebook</strong>
                                </div>
                                <div class="event-social-account-body">
                                    <asp:CheckBox ID="chkFacebook" runat="server" Text="Publish on Facebook" />
                                    <small>Facebook platform selection</small>
                                </div>
                            </div>
                            <div class="event-social-account-card instagram-card">
                                <div class="event-social-account-header">
                                    <i class="bi bi-instagram"></i><strong>Instagram</strong>
                                </div>
                                <div class="event-social-account-body">
                                    <asp:CheckBox ID="chkInstagram" runat="server" Text="Publish on Instagram" />
                                    <small>Instagram platform selection</small>
                                </div>
                            </div>
                        </div>
                        <div class="event-social-help"><i class="bi bi-info-circle"></i> Connected account selection can be added when the social account integration is configured.</div>
                    </div>
                </div>
            </section>

            <section class="event-editor-card event-publishing-card">
                <div class="event-card-title">
                    <i class="bi bi-calendar2-check"></i>
                    <div><h3>Publishing</h3><p>Choose whether to save as draft, schedule, or save as published.</p></div>
                </div>
                <div class="event-publishing-grid">
                    <div class="event-form-group">
                        <label for="<%= txtScheduledDate.ClientID %>">Schedule Date &amp; Time</label>
                        <asp:TextBox ID="txtScheduledDate" runat="server" CssClass="event-input" TextMode="DateTimeLocal" />
                        <small class="event-field-help">Required only when you choose Schedule Event.</small>
                    </div>
                    <div class="event-form-group event-publishing-info">
                        <label>How publishing works</label>
                        <div class="event-publishing-hint">
                            <div><strong>Save Draft</strong><span>Save this event without scheduling.</span></div>
                            <div><strong>Schedule Event</strong><span>Choose a future date and time to schedule it.</span></div>
                            <div><strong>Save Event</strong><span>Save the event with Published status.</span></div>
                        </div>
                    </div>
                </div>
                <div class="event-form-actions">
                    <a class="event-clear-btn" href="<%= ResolveUrl("~/Admin/CreateEvent.aspx") %>"><i class="bi bi-arrow-counterclockwise"></i> Clear</a>
                    <asp:Button ID="btnSaveDraft" runat="server" Text="Save Draft" CssClass="event-draft-btn" OnClick="btnSaveDraft_Click" CausesValidation="false" />
                    <span class="event-action-spacer"></span>
                    <asp:Button ID="btnSchedule" runat="server" Text="Schedule Event" CssClass="event-schedule-btn" OnClick="btnSchedule_Click" CausesValidation="false" />
                    <asp:Button ID="btnSaveEvent" runat="server" Text="Save Event" CssClass="event-submit-btn" OnClick="btnSaveEvent_Click" CausesValidation="false" />
                </div>
            </section>
        </section>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
<script src="<%= ResolveUrl("~/Scripts/state-district.js?v=1") %>"></script>
<script>
(function () {
    /** @type {any} */
    var globalWindow = window;

var currentEventSlide = 0;

function initializeEventCarousel() {
    var track = document.getElementById("eventCarouselTrack");
    var dotsContainer = document.getElementById("eventCarouselDots");
    var prev = document.getElementById("eventCarouselPrev");
    var next = document.getElementById("eventCarouselNext");

    if (!track || !dotsContainer) return;

    var slides = track.querySelectorAll(".event-carousel-slide");
    dotsContainer.innerHTML = "";

    slides.forEach(/** @param {Element} slide @param {number} index */ function (slide, index) {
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
    dots.forEach(/** @param {Element} dot @param {number} index */ function (dot, index) {
        dot.classList.toggle("active", index === currentEventSlide);
    });

    var prev = document.getElementById("eventCarouselPrev");
    var next = document.getElementById("eventCarouselNext");
    if (prev) /** @type {HTMLButtonElement} */ (prev).disabled = slides.length <= 1;
    if (next) /** @type {HTMLButtonElement} */ (next).disabled = slides.length <= 1;
}

/** @param {number} direction */
function changeEventSlide(direction) {
    currentEventSlide += direction;
    updateEventCarousel();
}

/** @param {number} index */
function goToEventSlide(index) {
    currentEventSlide = index;
    updateEventCarousel();
}

globalWindow.toggleAllEvents = /** @param {Event} event */ function (event) {
    if (event) {
        event.preventDefault();
        event.stopPropagation();
    }

    var latestSection = document.getElementById("latestEventsSection");
    var grid = document.getElementById("allEventsGridSection");

    if (!latestSection || !grid) {
        console.error("Events View All: required section was not found.",
            { latestSection: latestSection, allEventsGridSection: grid });
        return false;
    }

    latestSection.style.setProperty("display", "none", "important");
    grid.classList.add("show");
    grid.style.setProperty("display", "block", "important");

    window.setTimeout(function () {
        grid.scrollIntoView({ behavior: "smooth", block: "start" });
    }, 50);

    return false;
};

globalWindow.showInFocus = /** @param {Event} event */ function (event) {
    if (event) {
        event.preventDefault();
        event.stopPropagation();
    }

    var latestSection = document.getElementById("latestEventsSection");
    var grid = document.getElementById("allEventsGridSection");

    if (!latestSection || !grid) {
        console.error("Events Back to In Focus: required section was not found.");
        return false;
    }

    grid.classList.remove("show");
    grid.style.setProperty("display", "none", "important");
    latestSection.style.removeProperty("display");

    window.setTimeout(function () {
        latestSection.scrollIntoView({ behavior: "smooth", block: "start" });
    }, 50);

    return false;
};

/** @param {string} id */
function byId(id) {
    return document.getElementById(id);
}

/** @param {string} id */
function field(id) {
    var element = byId(id);
    return element ? /** @type {HTMLInputElement} */ (element).value : "";
}

/** @param {string} value */
function formatPreviewDate(value) {
    if (!value) return "";
    var date = new Date(value + "T00:00:00");
    if (isNaN(date.getTime())) return value;

    return date.toLocaleDateString("en-IN", {
        day: "2-digit",
        month: "short",
        year: "numeric"
    });
}

/** @param {string} value */
function formatPreviewTime(value) {
    if (!value) return "";
    var parts = value.split(":");
    if (parts.length < 2) return value;

    var hours = parseInt(parts[0], 10);
    var minutes = parts[1];
    if (isNaN(hours)) return value;

    var suffix = hours >= 12 ? "PM" : "AM";
    var displayHours = hours % 12 || 12;
    return displayHours + ":" + minutes + " " + suffix;
}

function updateEventPreview() {
    var title = field("<%= txtEventName.ClientID %>").trim();
            var description = field("<%= txtEventDescription.ClientID %>").trim();
            var date = field("<%= txtEventDate.ClientID %>");
            var start = field("<%= txtStartTime.ClientID %>");
            var end = field("<%= txtEndTime.ClientID %>");
            var location = field("<%= txtLocation.ClientID %>").trim();
            var district = field("ddlEventDistrict").trim() || field("<%= hfEventDistrict.ClientID %>").trim();
            var state = field("<%= ddlEventState.ClientID %>").trim();
            var status = field("<%= ddlNewEventStatus.ClientID %>") || "Active";

            var previewTitle = byId("previewTitle");
            var previewDescription = byId("previewDescription");
            var previewLocation = byId("previewLocation");
            var previewFooterLocation = byId("previewFooterLocation");
            var previewDate = byId("previewDate");
            var previewFooterDate = byId("previewFooterDate");
            var previewTime = byId("previewTime");
            var previewFooterTime = byId("previewFooterTime");
            var badge = document.querySelector(".event-preview-status");

            if (previewTitle) {
                previewTitle.textContent = title || "Your Event Title";
            }

            if (previewDescription) {
                previewDescription.textContent =
                    description || "Your event description will appear here.";
            }

            var completeLocation = location;
            if (district && completeLocation.toLowerCase().indexOf(district.toLowerCase()) === -1) {
                completeLocation = completeLocation
                    ? completeLocation + ", " + district
                    : district;
            }
            if (state) {
                completeLocation = completeLocation
                    ? completeLocation + ", " + state
                    : state;
            }

            if (previewLocation) {
                previewLocation.textContent = completeLocation || "Event location";
            }

            if (previewFooterLocation) {
                previewFooterLocation.textContent = location || "Location";
            }

            if (previewDate) {
                previewDate.textContent = formatPreviewDate(date) || "Select event date";
            }

            if (previewFooterDate) {
                previewFooterDate.textContent = formatPreviewDate(date) || "Event Date";
            }

            var timeText = formatPreviewTime(start) || "Start time";
            if (end) {
                timeText += " - " + formatPreviewTime(end);
            }

            if (previewTime) {
                previewTime.textContent = timeText;
            }

            if (previewFooterTime) {
                previewFooterTime.textContent = formatPreviewTime(start) || "Event Time";
            }

            if (badge) {
                badge.textContent = status;
                badge.classList.toggle("inactive", status.toLowerCase() === "inactive");
            }
        }

        function updateDescriptionCount() {
            var value = field("<%= txtEventDescription.ClientID %>");
            var counter = byId("eventDescriptionCount");

            if (counter) {
                counter.textContent = value.length;
            }
        }

        function updateMediaAccept() {
            var input = byId("<%= fuEventPoster.ClientID %>");
            var mediaType = field("<%= ddlMediaType.ClientID %>");

            if (input) {
                /** @type {HTMLInputElement} */ (input).accept = mediaType === "Video"
                    ? ".mp4,video/mp4"
                    : ".jpg,.jpeg,.png,.webp,image/jpeg,image/png,image/webp";
            }

            var uploadText = document.querySelector("#eventUploadArea strong");
            var uploadHelp = document.querySelector("#eventUploadArea small");

            if (uploadText) {
                uploadText.textContent = mediaType === "Video"
                    ? "Drag & drop a video here, or click to browse"
                    : "Drag & drop an image here, or click to browse";
            }

            if (uploadHelp) {
                uploadHelp.textContent = mediaType === "Video"
                    ? "MP4 video (Maximum 20 MB)"
                    : "JPG, JPEG, PNG, WEBP (Maximum 20 MB)";
            }
        }

        /** @param {HTMLInputElement} input */
function previewSelectedMedia(input) {
            var holder = byId("eventPreviewMedia");
            var selected = byId("eventSelectedMedia");

            if (!input || !input.files || !input.files.length || !holder) {
                return;
            }

            var file = input.files[0];
            var mediaType = field("<%= ddlMediaType.ClientID %>");
            var isVideo = mediaType === "Video" ||
                file.type.indexOf("video/") === 0 ||
                /\.mp4$/i.test(file.name);

            if (isVideo && !/\.mp4$/i.test(file.name)) {
                alert("Please select an MP4 video file.");
                input.value = "";
                return;
            }

            if (!isVideo && !/^image\/(jpeg|png|webp)$/i.test(file.type) &&
                !/\.(jpg|jpeg|png|webp)$/i.test(file.name)) {
                alert("Please select a JPG, JPEG, PNG or WEBP image.");
                input.value = "";
                return;
            }

            if (file.size > 20 * 1024 * 1024) {
                alert("File size must not exceed 20 MB.");
                input.value = "";
                return;
            }

            if (globalWindow.eventPreviewObjectUrl) {
                URL.revokeObjectURL(globalWindow.eventPreviewObjectUrl);
            }

            globalWindow.eventPreviewObjectUrl = URL.createObjectURL(file);
            holder.innerHTML = "";

            if (isVideo) {
                var video = document.createElement("video");
                video.src = globalWindow.eventPreviewObjectUrl;
                video.controls = true;
                video.preload = "metadata";
                holder.appendChild(video);
            } else {
                var image = document.createElement("img");
                image.src = globalWindow.eventPreviewObjectUrl;
                image.alt = "Selected event media preview";
                holder.appendChild(image);
            }

            if (selected) {
                selected.textContent = file.name;
                selected.style.display = "block";
            }
        }

        function populateEventDistricts(preserveDistrict) {
            var isHindi = document.documentElement.lang === "hi";
            if (globalWindow.StateDistrictHelper) {
                globalWindow.StateDistrictHelper.translateStateOptions("<%= ddlEventState.ClientID %>", isHindi);
                globalWindow.StateDistrictHelper.populateDistricts({
                    stateSelectId: "<%= ddlEventState.ClientID %>",
                    districtSelectId: "ddlEventDistrict",
                    hiddenDistrictId: "<%= hfEventDistrict.ClientID %>",
                    preserveValue: preserveDistrict,
                    isHindi: isHindi
                });
            }

            var stateSelect = byId("<%= ddlEventState.ClientID %>");
            var districtSelect = byId("ddlEventDistrict");
            if (stateSelect && districtSelect) {
                districtSelect.disabled = !!stateSelect.disabled;
            }
        }

        function onEventStateChange() {
            var hiddenDistrict = byId("<%= hfEventDistrict.ClientID %>");
            if (hiddenDistrict) {
                hiddenDistrict.value = "";
            }
            populateEventDistricts("");
            updateEventPreview();
        }

        function syncEventDistrict() {
            var districtSelect = byId("ddlEventDistrict");
            var hiddenDistrict = byId("<%= hfEventDistrict.ClientID %>");
            if (hiddenDistrict) {
                hiddenDistrict.value = districtSelect ? districtSelect.value : "";
            }
            updateEventPreview();
        }

        function initializeEventEditor() {
            var editor = byId("eventEditorPage");
            if (editor) { editor.style.display = "block"; }

            var hiddenDistrict = byId("<%= hfEventDistrict.ClientID %>");
            populateEventDistricts(hiddenDistrict ? hiddenDistrict.value : "");
            updateEventPreview();
            updateDescriptionCount();
            updateMediaAccept();

            var description = byId("<%= txtEventDescription.ClientID %>");
            if (description) {
                description.addEventListener("input", updateDescriptionCount);
            }

            var status = byId("<%= ddlNewEventStatus.ClientID %>");
            if (status) {
                status.addEventListener("change", updateEventPreview);
            }

            var mediaType = byId("<%= ddlMediaType.ClientID %>");
            if (mediaType) {
                mediaType.addEventListener("change", updateMediaAccept);
            }

            document.addEventListener("campaignlanguagechange", function () {
                var districtSelect = byId("ddlEventDistrict");
                var currentDistrict = (districtSelect && districtSelect.value) ||
                    (hiddenDistrict ? hiddenDistrict.value : "");
                populateEventDistricts(currentDistrict);
            });

        var file = byId("<%= fuEventPoster.ClientID %>");
        var drop = byId("eventUploadArea");

        if (drop && file) {
            drop.addEventListener("dragover", /** @param {DragEvent} e */ function (e) {
                e.preventDefault();
                drop.classList.add("dragging");
            });

            drop.addEventListener("dragleave", function () {
                drop.classList.remove("dragging");
            });

            drop.addEventListener("drop", /** @param {DragEvent} e */ function (e) {
                e.preventDefault();
                drop.classList.remove("dragging");

                if (e.dataTransfer && e.dataTransfer.files.length) {
                    try {
                        file.files = e.dataTransfer.files;
                        previewSelectedMedia(file);
                    } catch (error) {
                        console.error("Unable to load dropped file.", error);
                    }
                }
            });
        }
    }

    document.addEventListener("DOMContentLoaded", initializeEventEditor);

    // These functions are called by ASP.NET markup inline event attributes.
    globalWindow.updateMediaAccept = updateMediaAccept;
    globalWindow.previewSelectedMedia = previewSelectedMedia;
    globalWindow.updateEventPreview = updateEventPreview;
    globalWindow.updateDescriptionCount = updateDescriptionCount;
    globalWindow.onEventStateChange = onEventStateChange;
    globalWindow.syncEventDistrict = syncEventDistrict;

})(); 
</script>
</asp:Content>