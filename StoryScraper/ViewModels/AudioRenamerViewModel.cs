using Microsoft.Win32;
using StoryScraper.Services;
using StoryScraper.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace StoryScraper.ViewModels
{
    public class AudioRenamerViewModel : TemplateViewModel<IAudioRenamerService>
    {
        private string _filePaths = string.Empty;
        private string _namePrefix = "J2TEAM-TTS-Chapter";
        private int _startIndex = 1;

        public AudioRenamerViewModel(IAudioRenamerService service) : base(service)
        {
            BrowseCommand = new RelayCommand(Browse);
        }

        public string FilePaths
        {
            get => _filePaths;
            set
            {
                _filePaths = value;
                OnPropertyChanged(nameof(FilePaths));
            }
        }

        public string NamePrefix
        {
            get => _namePrefix;
            set
            {
                _namePrefix = value;
                OnPropertyChanged(nameof(NamePrefix));
            }
        }

        public int StartIndex
        {
            get => _startIndex;
            set
            {
                _startIndex = value;
                OnPropertyChanged(nameof(StartIndex));
            }
        }

        public ICommand BrowseCommand { get; }

        protected override async void Execute()
        {
            if (string.IsNullOrWhiteSpace(FilePaths))
            {
                StatusText = "Please select at least one file!";
                UpdateLog("No files selected.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NamePrefix))
            {
                StatusText = "Please provide a name prefix!";
                UpdateLog("No name prefix provided.");
                return;
            }

            if (_startIndex < 1)
            {
                StatusText = "Start index must be a positive number!";
                UpdateLog("Invalid start index.");
                return;
            }

            var fileList = FilePaths.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).ToList();
            if (fileList.Count == 0)
            {
                StatusText = "No valid files provided!";
                UpdateLog("No valid files provided.");
                return;
            }

            try
            {
                StatusText = "Renaming files...";
                var (isSuccess, logMessage) = await _service.RenameFilesAsync(fileList, NamePrefix, _startIndex);
                StatusText = isSuccess ? "Files renamed successfully!" : "Some files failed to rename.";
                UpdateLog(logMessage);
            }
            catch (Exception ex)
            {
                StatusText = $"Error: {ex.Message}";
                UpdateLog($"Error during renaming: {ex.Message}");
            }
        }

        private void Browse()
        {
            OpenFileDialog fileDialog = new()
            {
                Title = "Select MP3 files to rename",
                Filter = "MP3 files (*.mp3)|*.mp3|All files (*.*)|*.*",
                Multiselect = true
            };

            if (fileDialog.ShowDialog() == true)
            {
                FilePaths = string.Join(Environment.NewLine, fileDialog.FileNames);
            }
        }
    }
}