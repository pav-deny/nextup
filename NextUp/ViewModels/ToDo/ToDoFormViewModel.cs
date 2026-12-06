using System.ComponentModel.DataAnnotations;
using static NextUp.Common.ValidationConstants.ToDoConstants;

namespace NextUp.ViewModels.ToDo
{
    public class ToDoFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxTitleLength)]
        public string Title { get; set; } = null!;

        public int CategoryId { get; set; }
        public IEnumerable<CategoryOptionViewModel> Categories { get; set; } = new List<CategoryOptionViewModel>();
    }
}
