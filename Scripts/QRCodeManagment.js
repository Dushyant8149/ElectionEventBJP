function parseQrEventData() {
    var field = document.getElementById("hfEventDataJson");
    if (!field || !field.value) {
        return {};
    }
    try {
        return JSON.parse(field.value) || {};
    } catch (e) {
        return {};
    }
}

function selectEventStateOption(stateSelect, stateValue) {
    if (!stateSelect) {
        return;
    }
    var target = (stateValue || "").trim().toLowerCase();
    if (!target) {
        stateSelect.value = "";
        return;
    }
    for (var i = 0; i < stateSelect.options.length; i++) {
        var opt = stateSelect.options[i];
        if ((opt.value || "").trim().toLowerCase() === target ||
            (opt.text || "").trim().toLowerCase() === target) {
            stateSelect.selectedIndex = i;
            return;
        }
    }
    stateSelect.value = "";
}

function onQrEventSelected() {
    var ddlEvent = document.getElementById("ddlEvent");
    var txtEventDate = document.getElementById("txtEventDate");
    var txtEventLocation = document.getElementById("txtEventLocation");
    var ddlEventState = document.getElementById("ddlEventState");

    if (!ddlEvent) {
        return;
    }

    var selectedId = (ddlEvent.value || "").trim();
    if (!selectedId) {
        if (txtEventDate) txtEventDate.value = "";
        if (txtEventLocation) txtEventLocation.value = "";
        if (ddlEventState) ddlEventState.value = "";
        return;
    }

    var eventMap = parseQrEventData();
    var info = eventMap[selectedId];
    if (!info) {
        return;
    }

    if (txtEventDate) {
        txtEventDate.value = info.date || "";
    }
    if (txtEventLocation) {
        txtEventLocation.value = info.location || "";
    }
    if (ddlEventState) {
        selectEventStateOption(ddlEventState, info.state || "");
    }
}

document.addEventListener("DOMContentLoaded", function () {
    var ddlEvent = document.getElementById("ddlEvent");
    var txtEventDate = document.getElementById("txtEventDate");
    if (ddlEvent && ddlEvent.value && txtEventDate && !txtEventDate.value) {
        onQrEventSelected();
    }
});

function generateQR() {
    var hiddenId = typeof qrHiddenFieldId !== "undefined" ? qrHiddenFieldId : "hfQRUrl";
    var urlField = document.getElementById(hiddenId);
    var qrContainer = document.getElementById("qrcode");

    if (!urlField || !qrContainer) {
        return;
    }

    var qrValue = (urlField.value || "").trim();
    if (!qrValue || typeof QRCode === "undefined") {
        return;
    }

    qrContainer.innerHTML = "";
    new QRCode(qrContainer, {
        text: qrValue,
        width: 220,
        height: 220,
        colorDark: "#000000",
        colorLight: "#ffffff",
        correctLevel: QRCode.CorrectLevel.H
    });
}
