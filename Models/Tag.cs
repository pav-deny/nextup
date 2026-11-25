using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;
using static NextUp.Common.ValidationConstants.TagConstants;

namespace NextUp.Models
{
    [Index(nameof(UserId), nameof(CategoryId), nameof(Name), IsUnique = true)]
    public class Tag
    {
        [Required]
        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxNameLength)]
        public string Name { get; set; } = null!;

        [ForeignKey(nameof(Category))]
        [Range(MinCategoryId, MaxCategoryId, ErrorMessage = CategoryIdErrMsg)]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
    }
}