using NextUp.ViewModels.ToDo;

namespace NextUp.ViewModels.Dashboard
{
    public class DashboardViewModel
    {
        public string DisplayName { get; set; } = null!;

        public List<CategoryCountViewModel> TodayByCategory { get; set; } = new();
        public List<CategoryCountViewModel> TomorrowByCategory { get; set; } = new();
        public int TodayCount => TodayByCategory.Sum(c => c.Count);

        public DashboardNrxtViewModel? Next { get; set; }

        public DateTime SelectedDate { get; set; }
        public List<DashboardDayViewModel> Days { get; set; } = new();
        public List<DashboardTaskViewModel> SelectedDayTasks { get; set; } = new();

        public int DoneCount { get; set; }
        public int TotalCount { get; set; }
        public int DonePercent => TotalCount == 0
            ? 0
            : (int)Math.Round(DoneCount * 100M / TotalCount);

        public List<ToDoItemViewModel> OpenToDos { get; set; } = new();

        public List<CategoryCountViewModel> Workload { get; set; } = new();
    }
}
