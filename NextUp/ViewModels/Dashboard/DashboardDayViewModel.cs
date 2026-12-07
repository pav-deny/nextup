namespace NextUp.ViewModels.Dashboard
{
    public class DashboardDayViewModel
    {
        public DateTime Date { get; set; }
        public bool IsToday { get; set; }
        public bool IsSelected { get; set; }
        public List<string> CategoryColors { get; set; } = new();
    }
}
