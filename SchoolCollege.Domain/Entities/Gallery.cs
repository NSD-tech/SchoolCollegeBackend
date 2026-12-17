
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("Gallery")]
    public class Gallery : BaseEntity
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(500)]
        public string MediaPath { get; set; } = string.Empty;

        [MaxLength(30)]
        public string MediaType { get; set; } = "Image";

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(100)]
        public string? EventName { get; set; }

        public DateTime? EventDate { get; set; }

        public bool IsFeatured { get; set; } = false;

        public int DisplayOrder { get; set; }
    }
}
