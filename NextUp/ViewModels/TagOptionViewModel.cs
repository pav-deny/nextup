namespace NextUp.ViewModels
{
    public class TagOptionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? CategoryId { get; set; }
        public bool IsGlobal { get; set; }
    }
}
