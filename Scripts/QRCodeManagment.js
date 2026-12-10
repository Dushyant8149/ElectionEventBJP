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
