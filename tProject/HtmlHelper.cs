using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace tProject
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper __instance = new HtmlHelper();
        public static HtmlHelper Instance = __instance;
        public string[] HtmlTags { get; set; }
        public string[] HtmlVoidTags{ get; set; }

        private HtmlHelper()
        {
            HtmlTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("JsonFiles\\HtmlTags.json"));
            HtmlVoidTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("JsonFiles\\HtmlVoidTags.json"));
        }
    }
}
