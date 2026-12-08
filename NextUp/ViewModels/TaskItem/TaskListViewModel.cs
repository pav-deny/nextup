namespace NextUp.ViewModels.TaskItem
{
    public class TaskListViewModel
    {
        public IEnumerable<TaskItemViewModel> Items { get; set; } = new List<TaskItemViewModel>();
        
        public string? Search {  get; set; }
        public int? CategoryId { get; set; }
        public int? TagId { get; set; }
        public TaskDueFilter DueFilter { get; set; } = TaskDueFilter.Upcoming;

        public IEnumerable<CategoryOptionViewModel> Categories { get; set; } = new List<CategoryOptionViewModel>();
        public IEnumerable<TagOptionViewModel> Tags { get; set; } = new List<TagOptionViewModel>();

        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;
    }

    public enum TaskDueFilter
    { 
        All,
        Upcoming,
        Passed
    }
}
