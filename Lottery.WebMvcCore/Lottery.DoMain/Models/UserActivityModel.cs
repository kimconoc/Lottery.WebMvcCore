namespace Lottery.DoMain.Models
{
    public class UserActivityDayItem
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
    }

    public class UserActivityModel
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public int Days { get; set; }
        public int Total { get; set; }
        public List<UserActivityDayItem> Items { get; set; } = new();
    }
}
