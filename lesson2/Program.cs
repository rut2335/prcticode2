using lesson2;
using System.Text.RegularExpressions;

/*async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}


void AnalyzeHtml(string html)
{
    // מנקה רווחים
    var cleanHtml = new Regex("\\s").Replace(html, "");

    // מפצלת את ה־HTML לפי תגיות
    var htmlLines = new Regex("<.*?>")
        .Split(cleanHtml)
        .Where(s => s.Length > 0);

    foreach (var line in htmlLines)
        Console.WriteLine(line);

    // דוגמה לחילוץ מאפיינים (attributes) מתוך תגית
    var htmlElement = "<div id=\"my-id\" class=\"my-class-1 my-class-2\" width=\"100%\">text</div>";
    var attributes = new Regex("([\\s]?)\"(.*?)\"").Matches(htmlElement);

}
*/


// שלב 1 – טען HTML
var html = await new HtmlSerializer().Load("https://malkabruk.co.il/");

// שלב 2 – בנה עץ
var tree = new HtmlSerializer().BuildTree(html);

// שלב 3 – צור סלקטור
var selector = Selector.Parse(".site-button");

// שלב 4 – מצא אלמנטים
var results = tree.Find(selector);
results.ToList().ForEach(e => Console.WriteLine(e.ToString()));


Console.WriteLine($"נמצאו {results.Count} אלמנטים.");
