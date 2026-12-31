namespace JetWay.Business.Settings
{
    public class EmailSettings
    {
        public bool Enabled { get; set; }
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = "JetWay";
        public string Password { get; set; } = string.Empty;
    }
}
