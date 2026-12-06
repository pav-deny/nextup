using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static NextUp.Common.ValidationConstants.ToDoConstants;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;

namespace NextUp.Models
{
    public class ToDo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxTitleLength)]
        public string Title { get; set; } = null!;

        public bool IsCompleted { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public ApplicationUser? User { get; set; }

        [ForeignKey(nameof(Category))]
        [Range(MinCategoryId, MaxCategoryId, ErrorMessage = CategoryIdErrMsg)]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

    }
}
