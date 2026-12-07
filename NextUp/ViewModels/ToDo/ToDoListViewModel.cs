namespace NextUp.ViewModels.ToDo
{
    public class ToDoListViewModel
    {
        public IEnumerable<ToDoItemViewModel> Items { get; set; } = new List<ToDoItemViewModel>();
        public ToDoCompletionFilter CompletionFilter { get; set; } = ToDoCompletionFilter.Open;

        public int DoneCount { get; set; }
        public int TotalCount { get; set; }
        public int DonePercent => TotalCount == 0 
            ? 0 
            :(int)Math.Round(DoneCount * 100M / TotalCount); //M makes the 100 a decimal

        public IEnumerable<CategoryCountViewModel> OpenByCategory { get; set; } = new List<CategoryCountViewModel>();
        public ToDoFormViewModel Form { get; set; } = new();
    }

    public enum ToDoCompletionFilter
    {
        All,
        Open,
        Done
    }
}
