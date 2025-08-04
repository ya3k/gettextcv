using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using HtmlAgilityPack;
using Microsoft.Win32;

namespace StoryScraper
{
    public partial class MainWindow : Window
    {
        private string? scrapedContent = null;
        private string? saveFolderPath = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void ScrapeButton_Click(object sender, RoutedEventArgs e)
        {
            string? urlBase = UrlTextBox.Text;
            if (string.IsNullOrEmpty(urlBase))
            {
                StatusTextBlock.Text = "Vui lòng nhập URL mẫu!";
                return;
            }

            if (!int.TryParse(StartChapterTextBox.Text, out int startChapter) || startChapter <= 0)
            {
                StatusTextBlock.Text = "Chương bắt đầu phải là số nguyên dương!";
                return;
            }

            if (!int.TryParse(EndChapterTextBox.Text, out int endChapter) || endChapter < startChapter)
            {
                StatusTextBlock.Text = "Chương kết thúc phải lớn hơn hoặc bằng chương bắt đầu!";
                return;
            }

            if (string.IsNullOrEmpty(saveFolderPath))
            {
                StatusTextBlock.Text = "Vui lòng chọn thư mục lưu!";
                return;
            }

            LogTextBox.Clear();
            LogTextBox.Text = $"Bắt đầu tải từ chương {startChapter} đến {endChapter} tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";

            try
            {
                StatusTextBlock.Text = "Đang tải các chương...";
                scrapedContent = await ScrapeChaptersRangeAsync(urlBase, startChapter, endChapter);
                ContentTextBox.Text = scrapedContent;
                SaveButton.IsEnabled = !string.IsNullOrEmpty(scrapedContent) && !string.IsNullOrEmpty(saveFolderPath);
                StatusTextBlock.Text = "Tải các chương thành công!";
                LogTextBox.Text += $"Hoàn tất tải tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Lỗi: {ex.Message}";
                SaveButton.IsEnabled = false;
                LogTextBox.Text += $"Lỗi tổng quát: {ex.Message} tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
        }

        private async Task<string> ScrapeChaptersRangeAsync(string urlBase, int startChapter, int endChapter)
        {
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

                    // Lấy nội dung từ main có class="card-text text-dark text-justify"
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
                            LogTextBox.Text += $"Tải thành công chương {chapter} tại {DateTime.Now:HH:mm:ss}\n";
                        }
                    }
                    else
                    {
                        LogTextBox.Text += $"Tải thất bại chương {chapter}: Không tìm thấy nội dung tại {DateTime.Now:HH:mm:ss}\n";
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    LogTextBox.Text += $"Tải thất bại chương {chapter}: {ex.Message} tại {DateTime.Now:HH:mm:ss}\n";
                    continue;
                }
            }

            return allContent.Length > 0 ? allContent.ToString() : "Không tìm thấy nội dung!";
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog folderDialog = new()
            {
                Title = "Chọn thư mục để lưu file",
                Multiselect = false
            };

            if (folderDialog.ShowDialog() == true)
            {
                saveFolderPath = folderDialog.FolderName;
                SavePathTextBox.Text = saveFolderPath;
                SaveButton.IsEnabled = !string.IsNullOrEmpty(scrapedContent) && !string.IsNullOrEmpty(saveFolderPath);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(saveFolderPath))
            {
                StatusTextBlock.Text = "Vui lòng chọn thư mục lưu!";
                return;
            }

            try
            {
                // Lưu từng chương thành file riêng biệt
                string[] chapters = scrapedContent!.Split(new[] { "--- Chương " }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var chapter in chapters)
                {
                    if (string.IsNullOrWhiteSpace(chapter)) continue;
                    var match = System.Text.RegularExpressions.Regex.Match(chapter, @"(\d+)[^\d]*");
                    if (match.Success)
                    {
                        int chapterNumber = int.Parse(match.Groups[1].Value);
                        string fileName = $"chapter_{chapterNumber}.txt";
                        string fullPath = Path.Combine(saveFolderPath, fileName);
                        string chapterContent = "--- Chương " + chapter.Trim();
                        File.WriteAllText(fullPath, chapterContent, Encoding.UTF8);
                    }
                }
                StatusTextBlock.Text = $"Lưu các file thành công tại: {saveFolderPath}";
                LogTextBox.Text += $"Lưu các file thành công tại {saveFolderPath} vào {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Lỗi khi lưu file: {ex.Message}";
                LogTextBox.Text += $"Lỗi khi lưu file: {ex.Message} tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
        }
    }
}