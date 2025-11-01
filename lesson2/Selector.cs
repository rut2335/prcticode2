using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
namespace lesson2
{


    public class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new();

        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector Parse(string query)
        {
            var parts = query.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            Selector root = null;
            Selector current = null;

            foreach (var part in parts)
            {
                var newSel = new Selector();

                foreach (var piece in Regex.Split(part, "(?=[#\\.])"))
                {
                    if (string.IsNullOrWhiteSpace(piece)) continue;

                    if (piece.StartsWith("#"))
                        newSel.Id = piece.Substring(1);
                    else if (piece.StartsWith("."))
                        newSel.Classes.Add(piece.Substring(1));
                    else
                        newSel.TagName = piece;
                }

                if (root == null)
                    root = newSel;
                else
                {
                    current.Child = newSel;
                    newSel.Parent = current;
                }

                current = newSel;
            }

            return root;
        }
    }

}
