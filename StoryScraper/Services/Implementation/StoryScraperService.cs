using HtmlAgilityPack;
using StoryScraper.Models;
using StoryScraper.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.Services.Implementation
{
    public class StoryScraperService : IStoryScraperService
    {
        public async Task<ScrapeResult> ScrapeChaptersRangeAsync(string urlBase, int startChapter, int endChapter, Action<string> logCallback)
        {
            var result = new ScrapeResult();
            StringBuilder allContent = new();

            using HttpClient client = new();

            for (int chapter = startChapter; chapter <= endChapter; chapter++)
            {
                string url = urlBase.Replace("chuong-1", $"chuong-{chapter}");
                try
                {
                    string response = await client.GetStringAsync(url);
                    HtmlDocument htmlDoc = new();
                    htmlDoc.LoadHtml(response);

                    var mainNode = htmlDoc.DocumentNode.SelectSingleNode("//main[contains(@class, 'card-text') and contains(@class, 'text-dark') and contains(@class, 'text-justify')]");
                    if (mainNode != null)
                    {
                        var textNodes = mainNode.SelectNodes(".//text()[normalize-space()]");
                        if (textNodes != null)
                        {
                            StringBuilder chapterContent = new();
                            foreach (var node in textNodes)
                            {
                                string text = node.InnerText.Trim();
                                if (!string.IsNullOrEmpty(text))
                                {
                                    chapterContent.AppendLine(text);
                                }
                            }
                            allContent.AppendLine($"--- Chương {chapter} ---");
                            allContent.Append(chapterContent.ToString());
                            allContent.AppendLine();
                            logCallback?.Invoke($"Tải thành công chương {chapter} tại {DateTime.Now:HH:mm:ss}");
                        }
                    }
                    else
                    {
                        logCallback?.Invoke($"Tải thất bại chương {chapter}: Không tìm thấy nội dung tại {DateTime.Now:HH:mm:ss}");
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    logCallback?.Invoke($"Tải thất bại chương {chapter}: {ex.Message} tại {DateTime.Now:HH:mm:ss}");
                    continue;
                }
            }

            result.Content = allContent.Length > 0 ? allContent.ToString() : "Không tìm thấy nội dung!";
            result.IsSuccess = allContent.Length > 0;
            return result;
        }
    }
}
