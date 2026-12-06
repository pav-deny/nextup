using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static NextUp.Common.ValidationConstants.ToDoConstants;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;
using NextUp.Common.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace NextUp.Models
{
    public class ToDo : IUserOwned, IEntity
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
        [BindNever]
        [ValidateNever]
        public string UserId { get; set; } = null!;

        public ApplicationUser? User { get; set; }

        [ForeignKey(nameof(Category))]
        [Range(MinCategoryId, MaxCategoryId, ErrorMessage = CategoryIdErrMsg)]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

    }
}
