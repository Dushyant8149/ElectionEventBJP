using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace ElectionCampaign.Services
{
    public class HomeMediaItem
    {
        public string ImagePath { get; set; }
        public string FileName { get; set; }
        public string SourceLabel { get; set; }
        public bool IsHeroSelected { get; set; }
        public bool IsSideSelected { get; set; }
        public int DisplayOrder { get; set; }
        public bool CanDelete { get; set; }
    }

    public class HomeMediaConfig
    {
        public List<HomeMediaItem> Items { get; set; } = new List<HomeMediaItem>();
        public List<string> ExcludedPaths { get; set; } = new List<string>();
    }

    /// <summary>
    /// Stores and resolves admin-selected banner and poster images for the public home page carousels.
    /// </summary>
    public static class HomeMediaService
    {
        private static readonly object SyncRoot = new object();
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private static readonly HashSet<string> ExcludedSystemImages = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "lotus-emblem-tricolor.png",
            "lotus-symbol-black-white.png",
            "uttarakhand-temple-skyline.png",
            "qr-scan-phone-illustration.png"
        };

        private const string ConfigVirtualPath = "~/App_Data/home-gallery.json";
        private const string BannerUploadFolder = "~/Uploads/HomeBanners/";
        private const string DefaultHeroBanner = "~/Images/bjp-nikay-banner.jpeg";
        private const string DefaultSidePoster = "~/Images/campaign-hero-banner.png";

        public static List<HomeMediaItem> LoadAllMedia(HttpServerUtility server)
        {
            if (server == null)
            {
                return new List<HomeMediaItem>();
            }

            lock (SyncRoot)
            {
                HomeMediaConfig config = ReadConfig(server);
                bool isFirstInit = config == null;
                if (config == null)
                {
                    config = new HomeMediaConfig();
                }

                if (config.Items == null)
                {
                    config.Items = new List<HomeMediaItem>();
                }

                if (config.ExcludedPaths == null)
                {
                    config.ExcludedPaths = new List<string>();
                }

                HashSet<string> excludedSet = new HashSet<string>(
                    config.ExcludedPaths.Select(NormalizeVirtualPath),
                    StringComparer.OrdinalIgnoreCase);

                Dictionary<string, HomeMediaItem> byPath = new Dictionary<string, HomeMediaItem>(StringComparer.OrdinalIgnoreCase);
                foreach (HomeMediaItem existing in config.Items)
                {
                    if (existing == null || string.IsNullOrWhiteSpace(existing.ImagePath))
                    {
                        continue;
                    }

                    string normalized = NormalizeVirtualPath(existing.ImagePath);
                    if (!excludedSet.Contains(normalized) && FileExists(server, normalized))
                    {
                        existing.ImagePath = normalized;
                        existing.FileName = Path.GetFileName(normalized);
                        existing.CanDelete = true;
                        byPath[normalized] = existing;
                    }
                }

                List<HomeMediaItem> discovered = DiscoverDiskImages(server);
                int nextOrder = byPath.Values.Any() ? byPath.Values.Max(x => x.DisplayOrder) + 1 : 1;
                bool changed = false;

                foreach (HomeMediaItem diskItem in discovered)
                {
                    if (excludedSet.Contains(diskItem.ImagePath))
                    {
                        continue;
                    }

                    if (!byPath.ContainsKey(diskItem.ImagePath))
                    {
                        diskItem.DisplayOrder = nextOrder++;
                        diskItem.CanDelete = true;
                        if (isFirstInit)
                        {
                            diskItem.IsHeroSelected = string.Equals(diskItem.ImagePath, DefaultHeroBanner, StringComparison.OrdinalIgnoreCase);
                            diskItem.IsSideSelected = string.Equals(diskItem.ImagePath, DefaultSidePoster, StringComparison.OrdinalIgnoreCase);
                        }
                        byPath[diskItem.ImagePath] = diskItem;
                        changed = true;
                    }
                    else
                    {
                        byPath[diskItem.ImagePath].SourceLabel = diskItem.SourceLabel;
                        byPath[diskItem.ImagePath].CanDelete = true;
                    }
                }

                List<HomeMediaItem> result = byPath.Values
                    .OrderByDescending(x => x.IsHeroSelected || x.IsSideSelected)
                    .ThenBy(x => x.DisplayOrder)
                    .ThenBy(x => x.FileName, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (isFirstInit || changed || result.Count != config.Items.Count)
                {
                    SaveConfig(server, new HomeMediaConfig
                    {
                        Items = result,
                        ExcludedPaths = excludedSet.ToList()
                    });
                }

                return result;
            }
        }

        public static List<HomeMediaItem> GetHeroSlides(HttpServerUtility server)
        {
            List<HomeMediaItem> all = LoadAllMedia(server);
            List<HomeMediaItem> selected = all
                .Where(x => x.IsHeroSelected && FileExists(server, x.ImagePath))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.FileName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (selected.Count > 0)
            {
                return selected;
            }

            if (FileExists(server, DefaultHeroBanner))
            {
                return new List<HomeMediaItem>
                {
                    new HomeMediaItem
                    {
                        ImagePath = DefaultHeroBanner,
                        FileName = Path.GetFileName(DefaultHeroBanner),
                        IsHeroSelected = true
                    }
                };
            }

            return new List<HomeMediaItem>();
        }

        public static List<HomeMediaItem> GetSidePosters(HttpServerUtility server)
        {
            List<HomeMediaItem> all = LoadAllMedia(server);
            List<HomeMediaItem> selected = all
                .Where(x => x.IsSideSelected && FileExists(server, x.ImagePath))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.FileName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (selected.Count > 0)
            {
                return selected;
            }

            if (FileExists(server, DefaultSidePoster))
            {
                return new List<HomeMediaItem>
                {
                    new HomeMediaItem
                    {
                        ImagePath = DefaultSidePoster,
                        FileName = Path.GetFileName(DefaultSidePoster),
                        IsSideSelected = true
                    }
                };
            }

            return new List<HomeMediaItem>();
        }

        public static void SaveSelections(
            HttpServerUtility server,
            ISet<string> selectedHeroPaths,
            ISet<string> selectedSidePaths,
            IDictionary<string, int> displayOrders)
        {
            if (server == null)
            {
                return;
            }

            lock (SyncRoot)
            {
                List<HomeMediaItem> items = LoadAllMedia(server);
                HomeMediaConfig config = ReadConfig(server) ?? new HomeMediaConfig();
                foreach (HomeMediaItem item in items)
                {
                    item.IsHeroSelected = selectedHeroPaths != null && selectedHeroPaths.Contains(item.ImagePath);
                    item.IsSideSelected = selectedSidePaths != null && selectedSidePaths.Contains(item.ImagePath);

                    int order;
                    if (displayOrders != null && displayOrders.TryGetValue(item.ImagePath, out order))
                    {
                        item.DisplayOrder = order;
                    }
                }

                SaveConfig(server, new HomeMediaConfig
                {
                    Items = items,
                    ExcludedPaths = config.ExcludedPaths ?? new List<string>()
                });
            }
        }

        public static string SaveUploadedBanner(HttpServerUtility server, HttpPostedFile file, bool selectForHero, bool selectForSide)
        {
            if (server == null || file == null || file.ContentLength <= 0)
            {
                throw new InvalidOperationException("Please select an image file to upload.");
            }

            string ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
            if (Array.IndexOf(AllowedExtensions, ext) < 0)
            {
                throw new InvalidOperationException("Please select a JPG, JPEG, PNG or WEBP image.");
            }

            if (file.ContentLength > 20 * 1024 * 1024)
            {
                throw new InvalidOperationException("Image size cannot exceed 20 MB.");
            }

            string physicalFolder = server.MapPath(BannerUploadFolder);
            Directory.CreateDirectory(physicalFolder);

            string fileName = "banner_" + Guid.NewGuid().ToString("N") + ext;
            string virtualPath = BannerUploadFolder + fileName;
            file.SaveAs(Path.Combine(physicalFolder, fileName));

            lock (SyncRoot)
            {
                List<HomeMediaItem> items = LoadAllMedia(server);
                HomeMediaConfig config = ReadConfig(server) ?? new HomeMediaConfig();
                HomeMediaItem added = items.FirstOrDefault(x => string.Equals(x.ImagePath, virtualPath, StringComparison.OrdinalIgnoreCase));
                if (added != null)
                {
                    added.IsHeroSelected = selectForHero;
                    added.IsSideSelected = selectForSide;
                    added.DisplayOrder = 1;
                    SaveConfig(server, new HomeMediaConfig
                    {
                        Items = items,
                        ExcludedPaths = config.ExcludedPaths ?? new List<string>()
                    });
                }
            }

            return virtualPath;
        }

        public static bool DeleteUploadedBanner(HttpServerUtility server, string virtualPath)
        {
            if (server == null || string.IsNullOrWhiteSpace(virtualPath))
            {
                return false;
            }

            string normalized = NormalizeVirtualPath(virtualPath);

            lock (SyncRoot)
            {
                List<HomeMediaItem> items = LoadAllMedia(server);
                HomeMediaConfig config = ReadConfig(server) ?? new HomeMediaConfig();
                List<string> excluded = config.ExcludedPaths ?? new List<string>();

                bool isUploadedBanner = normalized.StartsWith(BannerUploadFolder, StringComparison.OrdinalIgnoreCase);
                bool existedInGallery = items.Any(x => string.Equals(x.ImagePath, normalized, StringComparison.OrdinalIgnoreCase));

                if (isUploadedBanner)
                {
                    string physical = server.MapPath(normalized);
                    if (File.Exists(physical))
                    {
                        File.Delete(physical);
                    }
                }
                else
                {
                    if (!existedInGallery && !FileExists(server, normalized))
                    {
                        return false;
                    }

                    if (!excluded.Any(p => string.Equals(NormalizeVirtualPath(p), normalized, StringComparison.OrdinalIgnoreCase)))
                    {
                        excluded.Add(normalized);
                    }
                }

                items.RemoveAll(x => string.Equals(x.ImagePath, normalized, StringComparison.OrdinalIgnoreCase));
                SaveConfig(server, new HomeMediaConfig
                {
                    Items = items,
                    ExcludedPaths = excluded
                });
                return true;
            }
        }

        public static bool HasExcludedImages(HttpServerUtility server)
        {
            if (server == null)
            {
                return false;
            }

            lock (SyncRoot)
            {
                HomeMediaConfig config = ReadConfig(server);
                return config != null && config.ExcludedPaths != null && config.ExcludedPaths.Count > 0;
            }
        }

        public static void RestoreExcludedImages(HttpServerUtility server)
        {
            if (server == null)
            {
                return;
            }

            lock (SyncRoot)
            {
                HomeMediaConfig config = ReadConfig(server) ?? new HomeMediaConfig();
                config.ExcludedPaths = new List<string>();
                SaveConfig(server, config);
                LoadAllMedia(server);
            }
        }

        private static List<HomeMediaItem> DiscoverDiskImages(HttpServerUtility server)
        {
            List<HomeMediaItem> list = new List<HomeMediaItem>();
            AddFolderImages(server, BannerUploadFolder, "Uploaded Banner", true, list);
            AddFolderImages(server, "~/Images/", "Site Image", false, list);
            AddFolderImages(server, "~/Uploads/", "Event Poster", false, list);
            AddFolderImages(server, "~/Uploads/Events/", "Event Poster", false, list);
            return list;
        }

        private static void AddFolderImages(
            HttpServerUtility server,
            string virtualFolder,
            string sourceLabel,
            bool canDelete,
            List<HomeMediaItem> target)
        {
            try
            {
                string physicalFolder = server.MapPath(virtualFolder);
                if (!Directory.Exists(physicalFolder))
                {
                    return;
                }

                foreach (string file in Directory.GetFiles(physicalFolder))
                {
                    string ext = Path.GetExtension(file).ToLowerInvariant();
                    if (Array.IndexOf(AllowedExtensions, ext) < 0)
                    {
                        continue;
                    }

                    string fileName = Path.GetFileName(file);
                    if (virtualFolder.Equals("~/Images/", StringComparison.OrdinalIgnoreCase) &&
                        ExcludedSystemImages.Contains(fileName))
                    {
                        continue;
                    }

                    target.Add(new HomeMediaItem
                    {
                        ImagePath = NormalizeVirtualPath(virtualFolder + fileName),
                        FileName = fileName,
                        SourceLabel = sourceLabel,
                        CanDelete = canDelete
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("HomeMediaService scan error: " + ex);
            }
        }

        private static HomeMediaConfig ReadConfig(HttpServerUtility server)
        {
            try
            {
                string configPath = server.MapPath(ConfigVirtualPath);
                if (!File.Exists(configPath))
                {
                    return null;
                }

                string json = File.ReadAllText(configPath);
                return JsonConvert.DeserializeObject<HomeMediaConfig>(json);
            }
            catch
            {
                return null;
            }
        }

        private static void SaveConfig(HttpServerUtility server, HomeMediaConfig config)
        {
            string configPath = server.MapPath(ConfigVirtualPath);
            string dir = Path.GetDirectoryName(configPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonConvert.SerializeObject(config, Formatting.Indented);
            File.WriteAllText(configPath, json);
        }

        private static string NormalizeVirtualPath(string path)
        {
            string normalized = (path ?? string.Empty).Trim().Replace('\\', '/');
            if (!normalized.StartsWith("~/"))
            {
                normalized = "~/" + normalized.TrimStart('/');
            }
            return normalized;
        }

        private static bool FileExists(HttpServerUtility server, string virtualPath)
        {
            try
            {
                return File.Exists(server.MapPath(virtualPath));
            }
            catch
            {
                return false;
            }
        }
    }
}
