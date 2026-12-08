using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Parser
{
    public class Program
    {
        static string latestJson = "[]";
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

            Task.Run(() =>
            {
                TcpListener server = new TcpListener(5000);
                server.Start();
                while (true)
                {
                    using TcpClient client = server.AcceptTcpClient();
                    using NetworkStream stream = client.GetStream();

                    Byte[] data = Encoding.UTF8.GetBytes(latestJson);
                    stream.Write(data, 0, data.Length);
                }
            });

            while (true)
            {
                HttpResponseMessage response = client.GetAsync("https://pgsha.ru/today/news").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status" + response.StatusCode);
                Trace.WriteLine("html" + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);
                var cards = doc.DocumentNode.SelectNodes("//div[contains(@class, 'list-entry') and contains(@class, 'card mb-3')]");
                List<NewItem> NewList = new List<NewItem>();
                foreach (var card in cards)
                {
                    var TitleNode = card.SelectSingleNode(".//a");
                    var DescNode = card.SelectSingleNode(".//div[contains(@class, 'col') and contains(@class, 'd-flex') and contains(@class, 'flex-column')]/div");
                    var DateNode = card.SelectSingleNode(".//small[contains(@class, 'text-muted') and contains(@class, 'mb-2')]");

                    if (TitleNode == null || DescNode == null || DateNode == null)
                        continue;

                    string title = WebUtility.HtmlDecode(TitleNode.InnerText.Trim());
                    string desc = WebUtility.HtmlDecode(DescNode.InnerText.Trim());
                    string dateText = DateNode.InnerText.Replace("года", "").Trim();
                    if (!DateTime.TryParse(dateText, ru, DateTimeStyles.None, out DateTime date))
                        continue;
                    string link = "https://pgsha.ru" + TitleNode.GetAttributeValue("href", "");

                    if (Date.Day != date.Day || Date.Month != date.Month || Date.Year != date.Year)
                        continue;

                    Console.WriteLine($"{title} | {desc} | {date:dd.MM.yyyy} | {link}");
                    NewList.Add(new NewItem(title, desc, date, link));
                }
                latestJson = JsonSerializer.Serialize(NewList);
                Thread.Sleep(second * 1000);
            }
        }
    }
}