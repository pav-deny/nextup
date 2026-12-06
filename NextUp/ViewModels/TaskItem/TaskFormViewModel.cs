using System.ComponentModel.DataAnnotations;
using static NextUp.Common.ValidationConstants.TaskConstants;

namespace NextUp.ViewModels.TaskItem
{
    public class TaskFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxTitleLength)]
        public string Title { get; set; } = null!;

        [MaxLength(MaxNotesLength)]
        public string? Notes { get; set; }

        [Required]
        public DateTime? DueDateTime { get; set; }

        public int CategoryId { get; set; }
        public IEnumerable<int> SelectedTagIds { get; set; } = new List<int>();
        public IEnumerable<CategoryOptionViewModel> Categories { get; set; } = new List<CategoryOptionViewModel>();
        public IEnumerable<TagOptionViewModel> Tags { get; set; } = new List<TagOptionViewModel>();
    }
}
