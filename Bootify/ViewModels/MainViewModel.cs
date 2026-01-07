using Bootify.Models;
using Bootify.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Bootify.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly SettingsService _settingsService = new();
        private AppSettings _settings;

        public MainViewModel()
        {
            _settings = _settingsService.Load();
            SaveCommand = new RelayCommand(Save);
        }

        public bool RunOnStartup
        {
            get => _settings.RunOnStartup;
            set
            {
                _settings.RunOnStartup = value;
                OnPropertyChanged();
            }
        }

        public string Emails
        {
            get => string.Join(", ", _settings.EmailRecipients);
            set
            {
                _settings.EmailRecipients = value
                    .Split(',', ';')
                    .Select(e => e.Trim())
                    .Where(e => !string.IsNullOrEmpty(e))
                    .ToList();

                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }

        private void Save()
        {
            _settingsService.Save(_settings);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}