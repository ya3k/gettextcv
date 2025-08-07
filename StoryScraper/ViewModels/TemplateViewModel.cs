using System;
using System.ComponentModel;
using System.Windows.Input;

namespace StoryScraper.ViewModels
{
    public class TemplateViewModel<TService> : INotifyPropertyChanged
    {
        protected readonly TService _service;
        private string _statusText = string.Empty;
        private string _logText = string.Empty;

        public TemplateViewModel(TService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            ExecuteCommand = new RelayCommand(Execute, CanExecute);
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

        public ICommand ExecuteCommand { get; }

        protected virtual void Execute()
        {
            StatusText = "Operation executed.";
            LogText += $"Operation executed at {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n";
        }

        protected virtual bool CanExecute()
        {
            return true;
        }

        protected void UpdateLog(string message)
        {
            LogText += $"{message}\n";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}