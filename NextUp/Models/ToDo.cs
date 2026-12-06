using System.ComponentModel.DataAnnotations;
using static NextUp.Common.ValidationConstants.ToDoConstants;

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
    }
}
