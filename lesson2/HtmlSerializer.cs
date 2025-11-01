using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace lesson2
{


    public class HtmlSerializer
    {
        private readonly HtmlHelper _helper = HtmlHelper.Instance;
        public async Task<string> Load(string url)
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync(url);
            var html = await response.Content.ReadAsStringAsync();
            return html;
        }

        public HtmlElement BuildTree(string html)
        {
            var root = new HtmlElement { Name = "root" };
            var current = root;

            // ניקוי ופריסה
            var cleanHtml = Regex.Replace(html, "\\s+", " ");
            var parts = Regex.Split(cleanHtml, "(?=<)|(?<=>)")
                             .Where(s => !string.IsNullOrWhiteSpace(s))
                             .ToList();

            foreach (var part in parts)
            {
                var trimmed = part.Trim();

                // תגית סגירה - תואמת לשם התגית וניעור עד שתמצאו את ההורה התואם
                if (trimmed.StartsWith("</"))
                {
                    var closingName = Regex.Match(trimmed, @"<\/\s*([a-zA-Z0-9\-:]+)").Groups[1].Value.ToLowerInvariant();
                    // טיפוס למעלה עד שנמצא הורה עם אותו שם (או root)
                    while (current != null && current != root && current.Name != closingName)
                        current = current.Parent;
                    if (current != null && current.Name == closingName)
                        current = current.Parent ?? root;
                    continue;
                }

                // תגית פתיחה
                if (trimmed.StartsWith("<"))
                {
                    var tagName = Regex.Match(trimmed, @"<\s*([a-zA-Z0-9\-:]+)").Groups[1].Value.ToLowerInvariant();
                    if (!_helper.HtmlTags.Contains(tagName))
                        continue;

                    var element = new HtmlElement { Name = tagName, Parent = current };
                    current.Children.Add(element);

                    // חילוץ attributes - תומך ב־double quotes, single quotes או ערכים ללא גרשיים
                    var attrMatches = Regex.Matches(trimmed, @"([^\s=/>]+)(?:\s*=\s*(?:""(.*?)""|'(.*?)'|([^>\s]+)))?");
                    foreach (Match attr in attrMatches)
                    {
                        var name = attr.Groups[1].Value.ToLowerInvariant();
                        string value = null;
                        if (attr.Groups[2].Success) value = attr.Groups[2].Value;
                        else if (attr.Groups[3].Success) value = attr.Groups[3].Value;
                        else if (attr.Groups[4].Success) value = attr.Groups[4].Value;
                        else value = string.Empty; // attribute without value

                        element.Attributes.Add(new HtmlAttribute { Name = name, Value = value });

                        if (name == "id")
                            element.Id = value;
                        else if (name == "class")
                            element.Classes = value.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
                    }

                    // תגית סגורה עצמית
                    if (trimmed.EndsWith("/>") || _helper.HtmlVoidTags.Contains(tagName))
                        continue;

                    current = element;
                }
                else
                {
                    // טקסט פנימי
                    current.InnerHtml = trimmed;
                }
            }

            return root;
        }
    }
}
