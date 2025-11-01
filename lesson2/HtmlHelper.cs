using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;


namespace lesson2
{
    using System.IO;
    using System.Text.Json;

    public sealed class HtmlHelper
    {
        private static readonly HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance => _instance;

        public string[] HtmlTags { get; private set; }
        public string[] HtmlVoidTags { get; private set; }

        private HtmlHelper()
        {
            HtmlTags = LoadJson("JSON Files/HtmlTags.json");
            HtmlVoidTags = LoadJson("JSON Files/HtmlVoidTags.json");
        }

        private string[] LoadJson(string path)
        {
            // Resolve path robustly relative to the running app directory or current directory
            var baseDir = AppContext.BaseDirectory ?? Directory.GetCurrentDirectory();
            var fullPath = Path.Combine(baseDir, path);
            if (!File.Exists(fullPath))
            {
                fullPath = Path.Combine(Directory.GetCurrentDirectory(), path);
            }

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Html tags file not found: {path}");

            var json = File.ReadAllText(fullPath);
            var arr = JsonSerializer.Deserialize<string[]>(json) ?? Array.Empty<string>();

            // normalize to lower-case for consistent comparisons
            return arr.Select(s => s.ToLowerInvariant()).ToArray();
        }
    }
}
