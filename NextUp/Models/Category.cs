using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using NextUp.Common.Interfaces;
using static NextUp.Common.ValidationConstants.CategoryConstants;

namespace NextUp.Models
{
    [Index(nameof(UserId), nameof(Name), IsUnique = true)]
    public class Category : IUserOwned, IEntity
    {
        public string? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxNameLength)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(MaxColorHexLength)]
        [RegularExpression(HexCodeRegEx, ErrorMessage = HexCodeErrMsg)]
        public string ColorHex { get; set; } = null!;
    }
}
