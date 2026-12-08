namespace NextUp.Areas.Admin.ViewModels
{
    public class AdminUserStatsViewModel
    {
        public string UserName { get; set; } = null!;

        public int TaskCount { get; set; }

        public int ToDoCount { get; set; }
    }
}
