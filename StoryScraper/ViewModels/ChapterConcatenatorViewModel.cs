using Microsoft.Win32;
using StoryScraper.Services;
using StoryScraper.Services.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Input;

namespace StoryScraper.ViewModels
{
    public class ChapterConcatenatorViewModel : TemplateViewModel<IChapterConcatenatorService>
    {
        private string _chapterInputs = string.Empty;
        private string _concatenatedText = string.Empty;
        private string _saveFileName = "concatenated_chapters.txt";
        private string _saveFolderPath = string.Empty;

        public ChapterConcatenatorViewModel(IChapterConcatenatorService service) : base(service)
        {
            PreviewCommand = new RelayCommand(Preview, CanPreview);
            BrowseInputCommand = new RelayCommand(BrowseInput);
            BrowseSaveFolderCommand = new RelayCommand(BrowseSaveFolder);
            SaveCommand = new RelayCommand(Save, CanSave);
        }

        public string ChapterInputs
        {
            get => _chapterInputs;
            set
            {
                _chapterInputs = value;
                OnPropertyChanged(nameof(ChapterInputs));
                ((RelayCommand)PreviewCommand).RaiseCanExecuteChanged(); // Notify PreviewCommand to re-evaluate
            }
        }

        public string ConcatenatedText
        {
            get => _concatenatedText;
            set
            {
                _concatenatedText = value;
                OnPropertyChanged(nameof(ConcatenatedText));
                ((RelayCommand)SaveCommand).RaiseCanExecuteChanged(); // Notify SaveCommand to re-evaluate
            }
        }

        public string SaveFileName
        {
            get => _saveFileName;
            set
            {
                _saveFileName = value;
                OnPropertyChanged(nameof(SaveFileName));
            }
        }

        public string SaveFolderPath
        {
            get => _saveFolderPath;
            set
            {
                _saveFolderPath = value;
                OnPropertyChanged(nameof(SaveFolderPath));
            }
        }

        public ICommand PreviewCommand { get; }
        public ICommand BrowseInputCommand { get; }
        public ICommand BrowseSaveFolderCommand { get; }
        public ICommand SaveCommand { get; }

        private async void Preview()
        {
            if (string.IsNullOrWhiteSpace(ChapterInputs))
            {
                StatusText = "Please provide chapter texts!";
                UpdateLog("No chapters provided.");
                return;
            }

            var chapterList = ChapterInputs.Split(new[] { "--- Chương " }, StringSplitOptions.RemoveEmptyEntries).ToList();

            try
            {
                StatusText = "Generating preview...";
                var concatenated = await _service.ConcatChaptersAsync(chapterList);
                ConcatenatedText = concatenated;
                StatusText = "Preview generated successfully!";
                UpdateLog("Preview generated.");
            }
            catch (Exception ex)
            {
                StatusText = $"Error: {ex.Message}";
                UpdateLog($"Error during preview: {ex.Message}");
            }
        }

        private bool CanPreview()
        {
            return !string.IsNullOrWhiteSpace(ChapterInputs);
        }

        private void BrowseInput()
        {
            OpenFileDialog fileDialog = new()
            {
                Title = "Select chapter text files",
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Multiselect = true
            };

            if (fileDialog.ShowDialog() == true)
            {
                var chapters = new List<string>();
                foreach (var file in fileDialog.FileNames)
                {
                    try
                    {
                        chapters.Add(File.ReadAllText(file));
                    }
                    catch (Exception ex)
                    {
                        UpdateLog($"Error reading file '{file}': {ex.Message}");
                    }
                }
                ChapterInputs = string.Join("\n\n", chapters);
            }
        }

        private void BrowseSaveFolder()
        {
            OpenFolderDialog folderDialog = new()
            {
                Title = "Select folder to save concatenated file",
                Multiselect = false
            };

            if (folderDialog.ShowDialog() == true)
            {
                SaveFolderPath = folderDialog.FolderName;
            }
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(ConcatenatedText))
            {
                StatusText = "Generate preview first!";
                UpdateLog("No content to save.");
                return;
            }

            if (string.IsNullOrWhiteSpace(SaveFolderPath))
            {
                StatusText = "Please select a save folder!";
                UpdateLog("No save folder selected.");
                return;
            }

            if (string.IsNullOrWhiteSpace(SaveFileName))
            {
                StatusText = "Please provide a file name!";
                UpdateLog("No file name provided.");
                return;
            }

            string fullPath = Path.Combine(SaveFolderPath, SaveFileName);
            try
            {
                File.WriteAllText(fullPath, ConcatenatedText);
                StatusText = "File saved successfully!";
                UpdateLog($"File saved to {fullPath}");
            }
            catch (Exception ex)
            {
                StatusText = $"Error saving file: {ex.Message}";
                UpdateLog($"Error saving file: {ex.Message}");
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(ConcatenatedText);
        }
    }
}