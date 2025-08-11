using System.Collections.ObjectModel;
using System.ComponentModel;
using StoryScraper.Models;

namespace StoryScraper.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private object? _currentViewModel;
        private NavigationItem? _selectedNavigationItem;

        public ObservableCollection<NavigationItem> NavigationItems { get; }
        public object? CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                if (_currentViewModel != value)
                {
                    _currentViewModel = value;
                    OnPropertyChanged(nameof(CurrentViewModel));
                }
            }
        }

        public NavigationItem? SelectedNavigationItem
        {
            get => _selectedNavigationItem;
            set
            {
                if (_selectedNavigationItem != value)
                {
                    _selectedNavigationItem = value;
                    OnPropertyChanged(nameof(SelectedNavigationItem));
                    if (_selectedNavigationItem != null)
                    {
                        CurrentViewModel = _selectedNavigationItem.ViewModel;
                    }
                }
            }
        }

        public MainWindowViewModel(StoryScraperViewModel storyScraperViewModel, View1ViewModel view1ViewModel, View2ViewModel view2ViewModel, AudioRenamerViewModel audioRenamerViewModel, ChapterConcatenatorViewModel chapterConcatenatorViewModel)
        {
            NavigationItems = new ObservableCollection<NavigationItem>
            {
                new NavigationItem("Story Scraper", storyScraperViewModel),
                new NavigationItem("Audio Renamer", audioRenamerViewModel),
                new NavigationItem("Chapter Concatenator", chapterConcatenatorViewModel),
                new NavigationItem("View 1", view1ViewModel),
                new NavigationItem("View 2", view2ViewModel)
            };

            SelectedNavigationItem = NavigationItems.First();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
