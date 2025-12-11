// See https://aka.ms/new-console-template for more information
using System;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using tProject;

var html = await Load("https://chat.yishreylev.net/");

var clearHtml = string.Join("",
    html.Split('\n')
        .Select(l => l.Trim())
        .Where(l => l.Length > 0)
); 
var html_lines=new Regex("<(.*?)>").Split(clearHtml).Where(l=>l.Length>0);

var e = TreeConstruction(html_lines);
//PrintHtmlTree(TreeConstruction(html_lines));

Selector selector = Selector.Parse("body header#message-header");
var results = HtmlElement.FindBySelector(e, selector, new HashSet<HtmlElement>());
results.ToList().ForEach(r => Console.WriteLine($"<{r.Name} id=\"{r.Id}\" class=\"{string.Join(" ", r.Classes)}\">"));
Console.WriteLine($"Found {results.Count} elements matching the selector.");
Console.ReadLine();

async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}
HtmlElement TreeConstruction(IEnumerable<string> html_lines)
{
    var root = new HtmlElement();
    var currentElement = root;
    foreach (var line in html_lines)
    {
        string[] parts = line.Split(' ', 2);
        if (parts[0].Equals("/html"))
            return root;
        else if (parts[0].StartsWith("/"))
        {
            if (currentElement.Parent != null)
                currentElement = currentElement.Parent;
            
        }
        else if (HtmlHelper.Instance.HtmlTags.Contains(parts[0]))
        {
            var element = new HtmlElement { Name = parts[0], Parent = currentElement };
            currentElement.Children.Add(element);
            if (parts.Length > 1)
            {
                var attributes = new Regex("([^\\s]*?)=\"(.*?)\"").Matches(parts[1]);
                foreach (Match match in attributes)
                {
                    element.Attributes.Add(match.Value);

                    if (match.Groups[1].Value.Equals("class"))
                        element.Classes.AddRange(match.Groups[2].Value.Split(' '));
                    if (match.Groups[1].Value.Equals("id"))
                        element.Id = match.Groups[2].Value;
                }
            }
            if (!(line.EndsWith('/') || HtmlHelper.Instance.HtmlVoidTags.Contains(parts[0])))
                 currentElement = element;
        }
        else
            currentElement.InnerHtml += line;
       


    }

    return root;
}

//void PrintHtmlTree(HtmlElement element, int indent = 0)
//{
//    string indentation = new string(' ', indent * 2);

//    // הדפסת תגית פתיחה
//    Console.Write($"{indentation}<{element.Name}");

//    if (!string.IsNullOrEmpty(element.Id))
//        Console.Write($" id=\"{element.Id}\"");

//    if (element.Classes.Count > 0)
//        Console.Write($" class=\"{string.Join(" ", element.Classes)}\"");

//    // אטריביוטים נוספים
//    foreach (var attr in element.Attributes)
//        if (!attr.StartsWith("id=") && !attr.StartsWith("class="))
//            Console.Write($" {attr}");

//    Console.WriteLine(">");

//    // הדפסת תוכן פנימי אם קיים
//    if (!string.IsNullOrWhiteSpace(element.InnerHtml))
//    {
//        Console.WriteLine($"{indentation}  {element.InnerHtml}");
//    }

//    // הדפסת ילדים
//    foreach (var child in element.Children)
//    {
//        PrintHtmlTree(child, indent + 1);
//    }

//    // תגית סגירה
//    Console.WriteLine($"{indentation}</{element.Name}>");
//}
