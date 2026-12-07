namespace NextUp.ViewModels.Dashboard
{
    public class DashboardTaskViewModel
    {
        public string Title { get; set; } = null!;
        public DateTime DueDateTime { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategoryColor { get; set; } = null!;
    }
}
