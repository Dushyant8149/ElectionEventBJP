using ElectionCampaign.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;

namespace ElectionCampaign.Services

{
    public class WhatsAppSettings
    {
        public string ApiVersion { get; set; } = "v21.0";
        public string PhoneNumberId { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string DefaultCountryCode { get; set; } = "91";

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(PhoneNumberId) &&
            !string.IsNullOrWhiteSpace(AccessToken);
    }

    public class MediaUploadResult
    {
        public bool Success { get; set; }
        public string MediaId { get; set; }
        public string MediaType { get; set; } // image, video, audio, document
        public string MimeType { get; set; }
        public string FileName { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class WhatsAppSendResult
    {
        public string Name { get; set; }
        public string MobileNumber { get; set; }
        public bool Success { get; set; }
        public string MessageId { get; set; }
        public string StatusText { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Client for Meta WhatsApp Cloud API (media upload, text/attachment sending, and template sending).
    /// </summary>
    public class WhatsAppCloudService
    {
        private static readonly HttpClient SharedHttpClient = CreateHttpClient();
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        private static readonly Dictionary<string, Tuple<string, string, long>> SupportedMedia =
            new Dictionary<string, Tuple<string, string, long>>(StringComparer.OrdinalIgnoreCase)
            {
                // Images (5 MB limit)
                { ".jpg",  Tuple.Create("image", "image/jpeg", 5L * 1024 * 1024) },
                { ".jpeg", Tuple.Create("image", "image/jpeg", 5L * 1024 * 1024) },
                { ".png",  Tuple.Create("image", "image/png",  5L * 1024 * 1024) },
                // Videos (16 MB limit)
                { ".mp4",  Tuple.Create("video", "video/mp4",  16L * 1024 * 1024) },
                { ".3gp",  Tuple.Create("video", "video/3gpp", 16L * 1024 * 1024) },
                // Audio (16 MB limit)
                { ".mp3",  Tuple.Create("audio", "audio/mpeg", 16L * 1024 * 1024) },
                { ".aac",  Tuple.Create("audio", "audio/aac",  16L * 1024 * 1024) },
                { ".ogg",  Tuple.Create("audio", "audio/ogg",  16L * 1024 * 1024) },
                { ".amr",  Tuple.Create("audio", "audio/amr",  16L * 1024 * 1024) },
                // Documents (100 MB limit; Web.config caps request at 25 MB)
                { ".pdf",  Tuple.Create("document", "application/pdf", 100L * 1024 * 1024) },
                { ".txt",  Tuple.Create("document", "text/plain", 100L * 1024 * 1024) },
                { ".doc",  Tuple.Create("document", "application/msword", 100L * 1024 * 1024) },
                { ".docx", Tuple.Create("document", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", 100L * 1024 * 1024) },
                { ".xls",  Tuple.Create("document", "application/vnd.ms-excel", 100L * 1024 * 1024) },
                { ".xlsx", Tuple.Create("document", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 100L * 1024 * 1024) },
                { ".ppt",  Tuple.Create("document", "application/vnd.ms-powerpoint", 100L * 1024 * 1024) },
                { ".pptx", Tuple.Create("document", "application/vnd.openxmlformats-officedocument.presentationml.presentation", 100L * 1024 * 1024) }
            };

        private static HttpClient CreateHttpClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            return new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
        }

        private static string GetSettingsFilePath()
        {
            string appData = HttpContext.Current != null
                ? HttpContext.Current.Server.MapPath("~/App_Data")
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");

            return Path.Combine(appData, "whatsapp-settings.json");
        }

        public static WhatsAppSettings LoadSettings()
        {
            var settings = new WhatsAppSettings
            {
                ApiVersion = ConfigurationManager.AppSettings["WhatsApp:ApiVersion"] ?? "v21.0",
                PhoneNumberId = ConfigurationManager.AppSettings["WhatsApp:PhoneNumberId"] ?? string.Empty,
                AccessToken = ConfigurationManager.AppSettings["WhatsApp:AccessToken"] ?? string.Empty,
                DefaultCountryCode = ConfigurationManager.AppSettings["WhatsApp:DefaultCountryCode"] ?? "91"
            };

            if (string.IsNullOrWhiteSpace(settings.ApiVersion))
                settings.ApiVersion = "v21.0";

            if (string.IsNullOrWhiteSpace(settings.DefaultCountryCode))
                settings.DefaultCountryCode = "91";

            try
            {
                string path = GetSettingsFilePath();
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path, Encoding.UTF8);
                    var saved = Json.Deserialize<WhatsAppSettings>(json);
                    if (saved != null)
                    {
                        if (!string.IsNullOrWhiteSpace(saved.ApiVersion))
                            settings.ApiVersion = saved.ApiVersion.Trim();

                        if (!string.IsNullOrWhiteSpace(saved.PhoneNumberId))
                            settings.PhoneNumberId = saved.PhoneNumberId.Trim();

                        if (!string.IsNullOrWhiteSpace(saved.AccessToken))
                            settings.AccessToken = saved.AccessToken.Trim();

                        if (!string.IsNullOrWhiteSpace(saved.DefaultCountryCode))
                            settings.DefaultCountryCode = ExcelContactHelper.GetDigitsOnly(saved.DefaultCountryCode);
                    }
                }
            }
            catch
            {
                // Fall back to Web.config values if settings file cannot be read.
            }

            return settings;
        }

        public static void SaveSettings(WhatsAppSettings settings)
        {
            string path = GetSettingsFilePath();
            string directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = Json.Serialize(settings);
            File.WriteAllText(path, json, Encoding.UTF8);
        }

        public async Task<Tuple<bool, string>> TestConnectionAsync(WhatsAppSettings settings)
        {
            if (settings == null || !settings.IsConfigured)
            {
                return Tuple.Create(false, "Please enter Phone Number ID and Access Token first.");
            }

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            string url = string.Format(
                "https://graph.facebook.com/{0}/{1}?fields=display_phone_number,verified_name,quality_rating",
                settings.ApiVersion,
                Uri.EscapeDataString(settings.PhoneNumberId));

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.AccessToken);

                HttpResponseMessage response = await SharedHttpClient.SendAsync(request).ConfigureAwait(false);
                string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    var data = Json.Deserialize<Dictionary<string, object>>(body);
                    string phone = data != null && data.ContainsKey("display_phone_number")
                        ? Convert.ToString(data["display_phone_number"])
                        : settings.PhoneNumberId;
                    string verified = data != null && data.ContainsKey("verified_name")
                        ? Convert.ToString(data["verified_name"])
                        : string.Empty;

                    string info = string.IsNullOrEmpty(verified) ? phone : verified + " (" + phone + ")";
                    return Tuple.Create(true, "Connected to WhatsApp Business: " + info);
                }

                return Tuple.Create(false, ExtractMetaError(body, response.StatusCode));
            }
        }

        public async Task<MediaUploadResult> UploadMediaAsync(
            WhatsAppSettings settings,
            byte[] fileBytes,
            string fileName,
            string postedContentType)
        {
            var result = new MediaUploadResult
            {
                FileName = Path.GetFileName(fileName ?? "attachment")
            };

            if (settings == null || !settings.IsConfigured)
            {
                result.ErrorMessage = "WhatsApp Cloud API Phone Number ID and Access Token are not configured.";
                return result;
            }

            if (fileBytes == null || fileBytes.Length == 0)
            {
                result.ErrorMessage = "Selected attachment file is empty.";
                return result;
            }

            string ext = Path.GetExtension(result.FileName);
            Tuple<string, string, long> spec;
            if (!SupportedMedia.TryGetValue(ext ?? string.Empty, out spec))
            {
                result.ErrorMessage = "Unsupported file format '" + ext + "'. Supported: PDF, JPG, JPEG, PNG, MP4, 3GP, MP3, AAC, OGG, DOC, DOCX, XLS, XLSX, PPT, PPTX, TXT.";
                return result;
            }

            string mediaType = spec.Item1;
            string mimeType = spec.Item2;
            long maxBytes = spec.Item3;

            if (fileBytes.Length > maxBytes)
            {
                result.ErrorMessage = string.Format(
                    "File exceeds WhatsApp {0} size limit ({1} MB).",
                    mediaType,
                    maxBytes / (1024 * 1024));
                return result;
            }

            result.MediaType = mediaType;
            result.MimeType = mimeType;

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            string url = string.Format(
                "https://graph.facebook.com/{0}/{1}/media",
                settings.ApiVersion,
                Uri.EscapeDataString(settings.PhoneNumberId));

            using (var form = new MultipartFormDataContent())
            {
                form.Add(new StringContent("whatsapp"), "messaging_product");
                form.Add(new StringContent(mimeType), "type");

                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
                form.Add(fileContent, "file", result.FileName);

                using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.AccessToken);
                    request.Content = form;

                    HttpResponseMessage response = await SharedHttpClient.SendAsync(request).ConfigureAwait(false);
                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                    if (response.IsSuccessStatusCode)
                    {
                        var data = Json.Deserialize<Dictionary<string, object>>(body);
                        if (data != null && data.ContainsKey("id"))
                        {
                            result.MediaId = Convert.ToString(data["id"]);
                            result.Success = !string.IsNullOrWhiteSpace(result.MediaId);
                        }

                        if (!result.Success)
                        {
                            result.ErrorMessage = "Meta API did not return a media ID.";
                        }
                        return result;
                    }

                    result.ErrorMessage = ExtractMetaError(body, response.StatusCode);
                    return result;
                }
            }
        }

        public async Task<WhatsAppSendResult> SendMessageAsync(
            WhatsAppSettings settings,
            string recipientName,
            string recipientNumber,
            string messageText,
            MediaUploadResult uploadedMedia,
            string templateName = null,
            string templateLanguage = "en_US")
        {
            var result = new WhatsAppSendResult
            {
                Name = recipientName,
                MobileNumber = recipientNumber
            };

            if (settings == null || !settings.IsConfigured)
            {
                result.ErrorMessage = "WhatsApp Cloud API is not configured.";
                result.StatusText = "Failed: API not configured";
                return result;
            }

            string normalized = ExcelContactHelper.NormalizePhoneNumber(recipientNumber, settings.DefaultCountryCode);
            if (string.IsNullOrEmpty(normalized))
            {
                result.ErrorMessage = "Invalid phone number.";
                result.StatusText = "Failed: Invalid number";
                return result;
            }

            result.MobileNumber = normalized;

            // Template mode (for Meta business-initiated conversations outside 24h window)
            if (!string.IsNullOrWhiteSpace(templateName))
            {
                var templatePayload = BuildTemplatePayload(normalized, templateName.Trim(), templateLanguage, uploadedMedia, messageText);
                return await PostMessagePayloadAsync(settings, result, templatePayload).ConfigureAwait(false);
            }

            // Attachment + optional caption
            if (uploadedMedia != null && uploadedMedia.Success)
            {
                bool supportsCaption = uploadedMedia.MediaType != "audio";
                bool captionFits = !string.IsNullOrWhiteSpace(messageText) && messageText.Length <= 1024;
                string inlineCaption = (supportsCaption && captionFits) ? messageText : null;

                var mediaPayload = BuildMediaPayload(normalized, uploadedMedia, inlineCaption);
                WhatsAppSendResult mediaResult = await PostMessagePayloadAsync(settings, result, mediaPayload).ConfigureAwait(false);

                if (!mediaResult.Success)
                    return mediaResult;

                // Send separate text message if audio (no caption support) or message exceeds 1024-char caption limit
                if (!string.IsNullOrWhiteSpace(messageText) && (!supportsCaption || !captionFits))
                {
                    var textPayload = BuildTextPayload(normalized, messageText);
                    WhatsAppSendResult textResult = await PostMessagePayloadAsync(
                        settings,
                        new WhatsAppSendResult { Name = recipientName, MobileNumber = normalized },
                        textPayload).ConfigureAwait(false);

                    if (!textResult.Success)
                    {
                        mediaResult.StatusText = "Attachment sent (" + mediaResult.MessageId + "), but text failed: " + textResult.ErrorMessage;
                    }
                    else
                    {
                        mediaResult.StatusText = "Sent attachment + message (" + mediaResult.MessageId + ")";
                    }
                }
                else
                {
                    mediaResult.StatusText = string.IsNullOrWhiteSpace(inlineCaption)
                        ? "Sent attachment (" + mediaResult.MessageId + ")"
                        : "Sent message + attachment (" + mediaResult.MessageId + ")";
                }

                return mediaResult;
            }

            // Text-only message
            if (string.IsNullOrWhiteSpace(messageText))
            {
                result.ErrorMessage = "Message text or attachment is required.";
                result.StatusText = "Failed: Empty message";
                return result;
            }

            var payload = BuildTextPayload(normalized, messageText);
            WhatsAppSendResult sendRes = await PostMessagePayloadAsync(settings, result, payload).ConfigureAwait(false);
            if (sendRes.Success)
            {
                sendRes.StatusText = "Sent (" + sendRes.MessageId + ")";
            }
            return sendRes;
        }

        private async Task<WhatsAppSendResult> PostMessagePayloadAsync(
            WhatsAppSettings settings,
            WhatsAppSendResult result,
            Dictionary<string, object> payload)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            string url = string.Format(
                "https://graph.facebook.com/{0}/{1}/messages",
                settings.ApiVersion,
                Uri.EscapeDataString(settings.PhoneNumberId));

            string jsonPayload = Json.Serialize(payload);

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.AccessToken);
                request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await SharedHttpClient.SendAsync(request).ConfigureAwait(false);
                string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    result.Success = true;
                    result.MessageId = ExtractMessageId(body);
                    result.StatusText = "Sent (" + result.MessageId + ")";
                    return result;
                }

                result.Success = false;
                result.ErrorMessage = ExtractMetaError(body, response.StatusCode);
                result.StatusText = "Failed: " + result.ErrorMessage;
                return result;
            }
        }

        private static Dictionary<string, object> BuildTextPayload(string to, string text)
        {
            return new Dictionary<string, object>
            {
                { "messaging_product", "whatsapp" },
                { "recipient_type", "individual" },
                { "to", to },
                { "type", "text" },
                {
                    "text", new Dictionary<string, object>
                    {
                        { "preview_url", false },
                        { "body", text }
                    }
                }
            };
        }

        private static Dictionary<string, object> BuildMediaPayload(string to, MediaUploadResult media, string caption)
        {
            var mediaObj = new Dictionary<string, object>
            {
                { "id", media.MediaId }
            };

            if (!string.IsNullOrWhiteSpace(caption))
            {
                mediaObj["caption"] = caption;
            }

            if (media.MediaType == "document" && !string.IsNullOrWhiteSpace(media.FileName))
            {
                mediaObj["filename"] = media.FileName;
            }

            return new Dictionary<string, object>
            {
                { "messaging_product", "whatsapp" },
                { "recipient_type", "individual" },
                { "to", to },
                { "type", media.MediaType },
                { media.MediaType, mediaObj }
            };
        }

        private static Dictionary<string, object> BuildTemplatePayload(
            string to,
            string templateName,
            string templateLanguage,
            MediaUploadResult media,
            string messageText)
        {
            var components = new List<object>();

            if (media != null && media.Success && media.MediaType != "audio")
            {
                var headerMedia = new Dictionary<string, object> { { "id", media.MediaId } };
                if (media.MediaType == "document" && !string.IsNullOrWhiteSpace(media.FileName))
                {
                    headerMedia["filename"] = media.FileName;
                }

                components.Add(new Dictionary<string, object>
                {
                    { "type", "header" },
                    {
                        "parameters", new object[]
                        {
                            new Dictionary<string, object>
                            {
                                { "type", media.MediaType },
                                { media.MediaType, headerMedia }
                            }
                        }
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(messageText))
            {
                components.Add(new Dictionary<string, object>
                {
                    { "type", "body" },
                    {
                        "parameters", new object[]
                        {
                            new Dictionary<string, object>
                            {
                                { "type", "text" },
                                { "text", messageText }
                            }
                        }
                    }
                });
            }

            var template = new Dictionary<string, object>
            {
                { "name", templateName },
                {
                    "language", new Dictionary<string, object>
                    {
                        { "code", string.IsNullOrWhiteSpace(templateLanguage) ? "en_US" : templateLanguage.Trim() }
                    }
                }
            };

            if (components.Count > 0)
            {
                template["components"] = components;
            }

            return new Dictionary<string, object>
            {
                { "messaging_product", "whatsapp" },
                { "to", to },
                { "type", "template" },
                { "template", template }
            };
        }

        private static string ExtractMessageId(string responseBody)
        {
            try
            {
                var root = Json.Deserialize<Dictionary<string, object>>(responseBody);
                if (root != null && root.ContainsKey("messages"))
                {
                    var messages = root["messages"] as object[];
                    if (messages == null && root["messages"] is System.Collections.ArrayList list && list.Count > 0)
                    {
                        var first = list[0] as Dictionary<string, object>;
                        if (first != null && first.ContainsKey("id"))
                            return Convert.ToString(first["id"]);
                    }
                    else if (messages != null && messages.Length > 0)
                    {
                        var first = messages[0] as Dictionary<string, object>;
                        if (first != null && first.ContainsKey("id"))
                            return Convert.ToString(first["id"]);
                    }
                }
            }
            catch
            {
                // Ignore parse failure
            }
            return "OK";
        }

        private static string ExtractMetaError(string responseBody, HttpStatusCode statusCode)
        {
            try
            {
                var root = Json.Deserialize<Dictionary<string, object>>(responseBody);
                if (root != null && root.ContainsKey("error"))
                {
                    var err = root["error"] as Dictionary<string, object>;
                    if (err != null)
                    {
                        string msg = err.ContainsKey("message") ? Convert.ToString(err["message"]) : string.Empty;
                        string details = string.Empty;

                        if (err.ContainsKey("error_data") && err["error_data"] is Dictionary<string, object> errData && errData.ContainsKey("details"))
                        {
                            details = Convert.ToString(errData["details"]);
                        }

                        if (!string.IsNullOrWhiteSpace(details))
                            return msg + " (" + details + ")";

                        if (!string.IsNullOrWhiteSpace(msg))
                            return msg;
                    }
                }
            }
            catch
            {
                // Fall back to HTTP status code
            }

            return "HTTP " + (int)statusCode + " " + statusCode;
        }
    }
}
