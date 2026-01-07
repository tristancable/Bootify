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
        private readonly StartupService _startupService = new();
        private AppSettings _settings;

        public MainViewModel()
        {
            _settings = _settingsService.Load();
            _settings.RunOnStartup = _startupService.IsEnabled();
            SaveCommand = new RelayCommand(Save);
        }

        public bool RunOnStartup
        {
            get => _settings.RunOnStartup;
            set
            {
                _settings.RunOnStartup = value;

                if (value)
                    _startupService.Enable();
                else
                    _startupService.Disable();

                OnPropertyChanged();
            }
        }

        public bool SendEmailOnBoot
        {
            get => _settings.SendEmailOnBoot;
            set
            {
                _settings.SendEmailOnBoot = value;
                OnPropertyChanged();
            }
        }

        public bool SendEmailOnManualLaunch
        {
            get => _settings.SendEmailOnManualLaunch;
            set
            {
                _settings.SendEmailOnManualLaunch = value;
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