using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson2
{
    public static class HtmlQuery
    {
        public static List<HtmlElement> Find(this HtmlElement root, Selector selector)
        {
            var result = new HashSet<HtmlElement>();
            FindRecursive(root, selector, result);
            return result.ToList();
        }

        private static void FindRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> result)
        {
            var descendants = element.Descendants();

            var matches = descendants.Where(e =>
                (selector.TagName == null || e.Name == selector.TagName) &&
                (selector.Id == null || e.Id == selector.Id) &&
                (selector.Classes.Count == 0 || selector.Classes.All(c => e.Classes.Contains(c)))
            ).ToList();

            if (selector.Child == null)
            {
                foreach (var m in matches)
                    result.Add(m);
            }
            else
            {
                foreach (var m in matches)
                    FindRecursive(m, selector.Child, result);
            }
        }
    }

}
