namespace NextUp.ViewModels.ToDo
{
    public class ToDoItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public bool IsCompleted { get; set; } = false;
        public string CategoryName { get; set; } = null!;
        public string CategoryColor { get; set; } = null!;
    }
}
