using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Magazine
    {
        [Key]
        public int MagazineId { get; set; }

        [Required(ErrorMessage = "Magazine name is required.")]
        [StringLength(150)]
        [Display(Name = "Magazine Name")]
        public string? MagazineName { get; set; }

        [Required(ErrorMessage = "Publisher is required.")]
        [StringLength(100)]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "ISSN is required.")]
        [StringLength(20)]
        [Display(Name = "ISSN")]
        public string? ISSN { get; set; }

        [Required(ErrorMessage = "Published date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Published Date")]
        public DateTime PublishedDate { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;
    }
}