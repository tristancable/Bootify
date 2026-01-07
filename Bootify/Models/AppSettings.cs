namespace Bootify.Models
{
    public class AppSettings
    {
        public bool RunOnStartup { get; set; } = false;
        public List<string> EmailRecipients { get; set; } = new();
        public bool SendEmailOnBoot { get; set; } = true;
        public bool SendEmailOnManualLaunch { get; set; } = false;
    }
}