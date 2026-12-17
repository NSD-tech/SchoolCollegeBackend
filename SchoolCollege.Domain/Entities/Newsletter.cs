using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("Newsletters")]
    public class Newsletter : BaseEntity
    {
        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? FullName { get; set; }

        public bool IsSubscribed { get; set; } = true;

        public DateTime SubscribedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UnsubscribedDate { get; set; }

        public Guid UnsubscribeToken { get; set; } = Guid.NewGuid();

        [MaxLength(100)]
        public string? Source { get; set; }
    }
}