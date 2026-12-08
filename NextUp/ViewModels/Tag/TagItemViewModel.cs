namespace NextUp.ViewModels.Tag
{
    public class TagItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string CategoryColor { get; set; } = null!;
        public int TaskCount { get; set; }
        public bool IsGlobal { get; set; }
    }
}
