namespace NextUp.ViewModels.Category
{
    public class CategoryListViewModel
    {
        public IEnumerable<CategoryItemViewModel> Items = new List<CategoryItemViewModel>();
        public int TotalCount => Items.Count();
    }
}
