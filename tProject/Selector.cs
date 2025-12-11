using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tProject
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector Parse(string query)
        {
            var selector = new Selector();
            Selector root=null;
            Selector current=null;
            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                selector= ParseSingle(part);
                if (root==null)
                {
                   root=selector;
                   current = root;
                }
                else
                {
                    current.Child = selector;
                    selector.Parent = current;
                    current = selector;
                }
            }
            return root;
        }
        private static Selector ParseSingle(string part)
        {
            Selector selector = new Selector();
            int i = 0;
            string buffer = "";
            while (i < part.Length && part[i] != '#' && part[i] != '.')
            {
                buffer += part[i];
                i++;
            }
            if (buffer.Length > 0&&(HtmlHelper.Instance.HtmlTags.Contains(buffer)|| HtmlHelper.Instance.HtmlVoidTags.Contains(buffer)))
                selector.TagName = buffer;
            buffer = "";
            while (i < part.Length)
            {
                if (part[i] == '#')
                {
                    i++;
                    buffer = "";
                    while (i < part.Length && part[i] != '#' && part[i] != '.')
                    {
                        buffer += part[i];
                        i++;
                    }
                    selector.Id = buffer;

                }
                else if (part[i] == '.')
                {
                    i++;
                    buffer = "";
                    while (i < part.Length && part[i] != '#' && part[i] != '.')
                    {
                        buffer += part[i];
                        i++;
                    }
                    selector.Classes.Add(buffer);
                }
            }
            return selector;
        }
    }
}
