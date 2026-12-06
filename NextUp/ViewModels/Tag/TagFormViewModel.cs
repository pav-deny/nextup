using System.ComponentModel.DataAnnotations;
using static NextUp.Common.ValidationConstants.TagConstants;

namespace NextUp.ViewModels.Tag
{
    public class TagFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxNameLength)]
        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }

        public IEnumerable<CategoryOptionViewModel> Categories { get; set; } = new List<CategoryOptionViewModel>();
    }
}
