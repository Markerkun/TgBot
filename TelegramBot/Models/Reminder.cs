namespace TelegramBot.Models
{
    public class Reminder
    {
        public long ChatId { get; set; }
        public string Text { get; set; }
        public DateTime Time { get; set; }
    }
}