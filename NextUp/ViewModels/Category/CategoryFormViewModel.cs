using System.ComponentModel.DataAnnotations;
using static NextUp.Common.ValidationConstants.CategoryConstants;

namespace NextUp.ViewModels.Category
{
    public class CategoryFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(MaxNameLength)]
        public string Name { get; set; } = null!;

        [Required]
        [RegularExpression(HexCodeRegEx, ErrorMessage = HexCodeErrMsg)]
        public string Color { get; set; } = "#fa7825";
    }
}
