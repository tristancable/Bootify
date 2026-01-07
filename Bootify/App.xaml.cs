using Bootify.Services;
using System.Windows;

namespace Bootify
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var settingsService = new SettingsService();
            var emailService = new EmailService();
            var launchModeService = new LaunchModeService();

            var settings = settingsService.Load();
            bool isBootLaunch = launchModeService.LaunchedFromStartup();

            bool shouldSend = (isBootLaunch && settings.SendEmailOnBoot) ||
                              (!isBootLaunch && settings.SendEmailOnManualLaunch);

            if (shouldSend && settings.EmailRecipients.Count > 0)
            {
                emailService.Send(
                    settings.EmailRecipients,
                    "Bootify: Computer Online",
                    isBootLaunch
                        ? "Your computer has started and is now online."
                        : "Bootify was launched manually."
                );
            }
        }
    }
}