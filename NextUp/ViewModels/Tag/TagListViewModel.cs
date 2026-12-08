namespace NextUp.ViewModels.Tag
{
    public class TagListViewModel
    {
        public IEnumerable<TagItemViewModel> Items { get; set; } = new List<TagItemViewModel>();
        public int TotalCount => Items.Count();
    }
}
