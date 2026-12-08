using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;

namespace Parser
{
    public class Program
    {
        static void Main()
        {
            CultureInfo ru = new CultureInfo("ru-RU");
            Trace.Listeners.Add(new TextWriterTraceListener("Log.txt"));
            Trace.AutoFlush = true;

            Console.WriteLine("Введите период обьновления");
            int second = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Введите дату новости");
            DateTime Date = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

            HttpClient client = new HttpClient();



            while (true)
            {
                HttpResponseMessage response = client.GetAsync("https://pgsha.ru/today/news").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status" + response.StatusCode);
                Trace.WriteLine("html" + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);
                var cards = doc.DocumentNode.SelectNodes("//div[contains(@class, 'list-entry') and contains(card mb-3)]");
                List<NewItem> NewList = new List<NewItem>();
                foreach (var card in cards)
                {
                    var TitleNode = card.SelectSingleNode(".//a[contains]");
                }
            }
        }
    }
}