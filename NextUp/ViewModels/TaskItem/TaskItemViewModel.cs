namespace NextUp.ViewModels.TaskItem
{
    public class TaskItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public DateTime DueDateTime { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategoryColor { get; set; } = null!;
        public IEnumerable<string> TagNames { get; set; } = new List<string>();
    }
}
