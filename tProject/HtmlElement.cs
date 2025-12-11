using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace tProject
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> Attributes { get; set; } = new List<string>();
        public List<string> Classes { get; set; } = new List<string>();
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; } = new List<HtmlElement>();

        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            queue.Enqueue(this);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return current;
                foreach (var child in current.Children)
                    queue.Enqueue(child);
            }
        }
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }
        public static HashSet<HtmlElement> FindBySelector(HtmlElement element,Selector selector,HashSet<HtmlElement> matches)
        {
            var matchedElements = new List<HtmlElement>();
            if (MatchesSelector(element, selector))
                matchedElements.Add(element);
             matchedElements.AddRange(element.Descendants()
                .Where(e =>MatchesSelector(e, selector)));
            if (selector.Child == null) 
            { 
                matches.UnionWith(matchedElements);
                return matches;
            }

            else
            foreach (var child in matchedElements)
                FindBySelector(child, selector.Child, matches);
            return matches;
        }
        public static bool MatchesSelector(HtmlElement element, Selector selector)
        {
            if (!string.IsNullOrEmpty(selector.TagName) && element.Name != selector.TagName)
                return false;

            if (!string.IsNullOrEmpty(selector.Id) && element.Id != selector.Id)
                return false;

            if (selector.Classes != null && selector.Classes.Any() &&
                !selector.Classes.All(c => element.Classes.Contains(c)))
                return false;

            return true;
        
        }
    }
}
