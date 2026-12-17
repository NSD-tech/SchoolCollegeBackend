
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("Contacts")]
    public class Contact : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Mobile { get; set; }

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Status { get; set; } = "New";

        public bool IsReplied { get; set; } = false;

        public DateTime? RepliedDate { get; set; }

        [MaxLength(2000)]
        public string? AdminReply { get; set; }
    }
}
