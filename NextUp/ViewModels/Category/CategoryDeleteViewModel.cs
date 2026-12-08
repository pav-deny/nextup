namespace NextUp.ViewModels.Category
{
    public class CategoryDeleteViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int TaskCount { get; set; }

        public int ToDoCount { get; set; }

        public int TagCount { get; set; }
    }
}
