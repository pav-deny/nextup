namespace NextUp.ViewModels.Category
{
    public class CategoryItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Color { get; set; } = null!;
        public int TaskCount { get; set; }
        public bool IsGlobal { get; set; }
    }
}
