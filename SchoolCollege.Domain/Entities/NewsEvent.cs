
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("NewsEvents")]
    public class NewsEvent : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(500)]
        public string? ImagePath { get; set; }

        public DateTime EventDate { get; set; }

        public DateTime? EndDate { get; set; }

        [MaxLength(200)]
        public string? Venue { get; set; }

        [MaxLength(100)]
        public string? OrganizedBy { get; set; }

        public bool IsPublished { get; set; } = false;

        public bool IsFeatured { get; set; } = false;
    }
}
