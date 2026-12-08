namespace NextUp.Areas.Admin.ViewModels
{
    public class AdminStatsViewModel
    {
        public int UserCount { get; set; }

        public int TaskCount { get; set; }

        public int ToDoCount { get; set; }

        public int CategoryCount { get; set; }

        public int TagCount { get; set; }

        public List<AdminUserStatsViewModel> TopUsers { get; set; } = new List<AdminUserStatsViewModel>();
    }
}
