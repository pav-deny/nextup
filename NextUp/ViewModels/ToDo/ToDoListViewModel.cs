namespace NextUp.ViewModels.ToDo
{
    public class ToDoListViewModel
    {
        public IEnumerable<ToDoItemViewModel> Items { get; set; } = new List<ToDoItemViewModel>();
        public ToDoCompletionFilter CompletionFilter { get; set; } = ToDoCompletionFilter.Open;

        public int DoneCount => Items.Where(i => i.IsCompleted).Count();
        public int TotalCount => Items.Count();
        public int DonePercent => (int)Math.Round((DoneCount / TotalCount) * 100M); //M makes the 100 a decimal

        public IEnumerable<CategoryCountViewModel> OpenByCategory { get; set; } = new List<CategoryCountViewModel>();
    }

    public enum ToDoCompletionFilter
    { 
        All,
        Open,
        Done
    }
}
