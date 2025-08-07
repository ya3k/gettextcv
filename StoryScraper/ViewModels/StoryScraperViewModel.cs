using StoryScraper.Models;
using StoryScraper.Services;
using System;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Win32;
using StoryScraper.Services.Interface;

namespace StoryScraper.ViewModels
{
    public class StoryScraperViewModel : INotifyPropertyChanged
    {
        private readonly IStoryScraperService _scraperService;
        private string? _urlBase = "https://readslove.com/hoang-tinh-sinh-ton-cai-nay-tmd-khong-phai-thuong-thuc-sao/chuong-1";
        private string? _startChapter = "1";
        private string? _endChapter = "10";
        private string? _saveFolderPath;
        private string? _scrapedContent;
        private string _statusText = string.Empty;
        private string _logText = string.Empty;
        private bool _isSaveButtonEnabled;

        public StoryScraperViewModel(IStoryScraperService scraperService)
        {
            _scraperService = scraperService ?? throw new ArgumentNullException(nameof(scraperService));
            ScrapeCommand = new RelayCommand(async () => await ScrapeAsync(), CanScrape);
            BrowseCommand = new RelayCommand(Browse);
            SaveCommand = new RelayCommand(Save, CanSave);
        }

        public string? UrlBase
        {
            get => _urlBase;
            set
            {
                _urlBase = value;
                OnPropertyChanged(nameof(UrlBase));
                UpdateCommands();
            }
        }

        public string? StartChapter
        {
            get => _startChapter;
            set
            {
                _startChapter = value;
                OnPropertyChanged(nameof(StartChapter));
                UpdateCommands();
            }
        }

        public string? EndChapter
        {
            get => _endChapter;
            set
            {
                _endChapter = value;
                OnPropertyChanged(nameof(EndChapter));
                UpdateCommands();
            }
        }

        public string? SaveFolderPath
        {
            get => _saveFolderPath;
            set
            {
                _saveFolderPath = value;
                OnPropertyChanged(nameof(SaveFolderPath));
                UpdateCommands();
            }
        }

        public string? ScrapedContent
        {
            get => _scrapedContent;
            set
            {
                _scrapedContent = value;
                OnPropertyChanged(nameof(ScrapedContent));
                UpdateCommands();
            }
        }

        public string StatusText
        {
            get => _statusText;
            set
            {
                _statusText = value;
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public string LogText
        {
            get => _logText;
            set
            {
                _logText = value;
                OnPropertyChanged(nameof(LogText));
            }
        }

        public bool IsSaveButtonEnabled
        {
            get => _isSaveButtonEnabled;
            set
            {
                _isSaveButtonEnabled = value;
                OnPropertyChanged(nameof(IsSaveButtonEnabled));
            }
        }

        public ICommand ScrapeCommand { get; }
        public ICommand BrowseCommand { get; }
        public ICommand SaveCommand { get; }

        private async Task ScrapeAsync()
        {
            if (string.IsNullOrEmpty(UrlBase))
            {
                StatusText = "Vui lòng nhập URL mẫu!";
                return;
            }

            if (!int.TryParse(StartChapter, out int startChapter) || startChapter <= 0)
            {
                StatusText = "Chương bắt đầu phải là số nguyên dương!";
                return;
            }

            if (!int.TryParse(EndChapter, out int endChapter) || endChapter < startChapter)
            {
                StatusText = "Chương kết thúc phải lớn hơn hoặc bằng chương bắt đầu!";
                return;
            }

            if (string.IsNullOrEmpty(SaveFolderPath))
            {
                StatusText = "Vui lòng chọn thư mục lưu!";
                return;
            }

            LogText = $"Bắt đầu tải từ chương {startChapter} đến {endChapter} tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";

            try
            {
                StatusText = "Đang tải các chương...";
                var result = await _scraperService.ScrapeChaptersRangeAsync(UrlBase, startChapter, endChapter, UpdateLog);
                ScrapedContent = result.Content;
                IsSaveButtonEnabled = !string.IsNullOrEmpty(ScrapedContent) && !string.IsNullOrEmpty(SaveFolderPath);
                StatusText = result.IsSuccess ? "Tải các chương thành công!" : "Không tìm thấy nội dung!";
                LogText += $"Hoàn tất tải tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
            catch (Exception ex)
            {
                StatusText = $"Lỗi: {ex.Message}";
                IsSaveButtonEnabled = false;
                LogText += $"Lỗi tổng quát: {ex.Message} tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
        }

        private void Browse()
        {
            OpenFolderDialog folderDialog = new()
            {
                Title = "Chọn thư mục để lưu file",
                Multiselect = false
            };

            if (folderDialog.ShowDialog() == true)
            {
                SaveFolderPath = folderDialog.FolderName;
                IsSaveButtonEnabled = !string.IsNullOrEmpty(ScrapedContent) && !string.IsNullOrEmpty(SaveFolderPath);
            }
        }

        private void Save()
        {
            if (string.IsNullOrEmpty(SaveFolderPath))
            {
                StatusText = "Vui lòng nhập URL mẫu!";
                return;
            }

            try
            {
                string[] chapters = ScrapedContent!.Split(new[] { "--- Chương " }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var chapter in chapters)
                {
                    if (string.IsNullOrWhiteSpace(chapter)) continue;
                    var match = Regex.Match(chapter, @"(\d+)[^\d]*");
                    if (match.Success)
                    {
                        int chapterNumber = int.Parse(match.Groups[1].Value);
                        string fileName = $"chapter_{chapterNumber}.txt";
                        string fullPath = Path.Combine(SaveFolderPath, fileName);
                        string chapterContent = "--- Chương " + chapter.Trim();
                        File.WriteAllText(fullPath, chapterContent, Encoding.UTF8);
                    }
                }
                StatusText = $"Lưu các file thành công tại: {SaveFolderPath}";
                LogText += $"Lưu các file thành công tại {SaveFolderPath} vào {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
            catch (Exception ex)
            {
                StatusText = $"Lỗi khi lưu file: {ex.Message}";
                LogText += $"Lỗi khi lưu file: {ex.Message} tại {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
            }
        }

        private bool CanScrape()
        {
            return !string.IsNullOrEmpty(UrlBase) &&
                   int.TryParse(StartChapter, out int start) && start > 0 &&
                   int.TryParse(EndChapter, out int end) && end >= start &&
                   !string.IsNullOrEmpty(SaveFolderPath);
        }

        private bool CanSave()
        {
            return !string.IsNullOrEmpty(ScrapedContent) && !string.IsNullOrEmpty(SaveFolderPath);
        }

        private void UpdateLog(string message)
        {
            LogText += $"{message}\n";
        }

        private void UpdateCommands()
        {
            ((RelayCommand)ScrapeCommand).RaiseCanExecuteChanged();
            ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}