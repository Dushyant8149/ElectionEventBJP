using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;

namespace ElectionCampaign.Services
{
   


    public class StoredAttachmentInfo
    {
        public string Id { get; set; }
        public string OriginalFileName { get; set; }
        public string StoredFileName { get; set; }
        public string ContentType { get; set; }
        public long FileSizeBytes { get; set; }
    }

    /// <summary>
    /// Stores uploaded WhatsApp attachments safely in App_Data and resolves them by random token ID.
    /// </summary>
    public static class AttachmentStorageHelper
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer();
        private static readonly Regex ValidIdRegex = new Regex("^[a-fA-F0-9]{32}$", RegexOptions.Compiled);

        private static readonly Dictionary<string, string> AllowedMimeTypes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ".pdf", "application/pdf" },
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".png", "image/png" },
                { ".gif", "image/gif" },
                { ".mp4", "video/mp4" },
                { ".3gp", "video/3gpp" },
                { ".mp3", "audio/mpeg" },
                { ".aac", "audio/aac" },
                { ".ogg", "audio/ogg" },
                { ".amr", "audio/amr" },
                { ".txt", "text/plain" },
                { ".doc", "application/msword" },
                { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                { ".xls", "application/vnd.ms-excel" },
                { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
                { ".ppt", "application/vnd.ms-powerpoint" },
                { ".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" }
            };

        public static string GetStorageDirectory()
        {
            string appData = HttpContext.Current != null
                ? HttpContext.Current.Server.MapPath("~/App_Data")
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");

            string dir = Path.Combine(appData, "WhatsAppAttachments");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            return dir;
        }

        public static bool IsAllowedExtension(string fileName, out string mimeType)
        {
            string ext = Path.GetExtension(fileName ?? string.Empty);
            return AllowedMimeTypes.TryGetValue(ext ?? string.Empty, out mimeType);
        }

        public static StoredAttachmentInfo SaveAttachment(byte[] fileBytes, string originalFileName)
        {
            if (fileBytes == null || fileBytes.Length == 0)
                throw new InvalidOperationException("Attachment file is empty.");

            string safeName = Path.GetFileName(originalFileName ?? "attachment");
            string mimeType;
            if (!IsAllowedExtension(safeName, out mimeType))
            {
                throw new InvalidOperationException("Unsupported file type: " + Path.GetExtension(safeName));
            }

            string id = Guid.NewGuid().ToString("N");
            string ext = Path.GetExtension(safeName).ToLowerInvariant();
            string storedFileName = id + ext;
            string dir = GetStorageDirectory();

            File.WriteAllBytes(Path.Combine(dir, storedFileName), fileBytes);

            var info = new StoredAttachmentInfo
            {
                Id = id,
                OriginalFileName = safeName,
                StoredFileName = storedFileName,
                ContentType = mimeType,
                FileSizeBytes = fileBytes.LongLength
            };

            string metaPath = Path.Combine(dir, id + ".json");
            File.WriteAllText(metaPath, Json.Serialize(info), Encoding.UTF8);

            return info;
        }

        public static StoredAttachmentInfo GetAttachment(string id, out string physicalFilePath)
        {
            physicalFilePath = null;

            if (string.IsNullOrWhiteSpace(id) || !ValidIdRegex.IsMatch(id))
                return null;

            string dir = GetStorageDirectory();
            string metaPath = Path.Combine(dir, id + ".json");
            if (!File.Exists(metaPath))
                return null;

            string json = File.ReadAllText(metaPath, Encoding.UTF8);
            var info = Json.Deserialize<StoredAttachmentInfo>(json);
            if (info == null || string.IsNullOrWhiteSpace(info.StoredFileName))
                return null;

            string candidatePath = Path.Combine(dir, Path.GetFileName(info.StoredFileName));
            if (!File.Exists(candidatePath))
                return null;

            physicalFilePath = candidatePath;
            return info;
        }

        public static string BuildDownloadUrl(HttpRequest request, string id)
        {
            if (request == null || string.IsNullOrWhiteSpace(id))
                return string.Empty;

            string authority = request.Url.GetLeftPart(UriPartial.Authority);
            string appPath = request.ApplicationPath ?? "/";
            if (!appPath.EndsWith("/", StringComparison.Ordinal))
                appPath += "/";

            return authority + appPath + "DownloadAttachment.ashx?id=" + HttpUtility.UrlEncode(id);
        }
    }
}
