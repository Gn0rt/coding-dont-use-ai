namespace ExCode.Models
{
    public class NotificationModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string content { get; set; }
        public TypeNoti type { get; set; }
        public bool isRead { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
    public class NotificationResponse
    {
        public string message { get; set; }
        public bool success { get; set; }
    }
    public enum TypeNoti
    {
        All = 0, 
        Unread = 1,
        System = 2
    }



}
