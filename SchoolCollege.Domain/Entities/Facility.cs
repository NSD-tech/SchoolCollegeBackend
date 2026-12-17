
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("Facilities")]
    public class Facility : BaseEntity
    {
        [Required]
        [MaxLength(150)]
        public string FacilityName { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? FacilityType { get; set; }

        [MaxLength(500)]
        public string? ImagePath { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(100)]
        public string? AvailabilityTime { get; set; }

        public int DisplayOrder { get; set; }
    }
}
