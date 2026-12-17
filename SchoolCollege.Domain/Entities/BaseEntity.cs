
using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolCollege.Domain.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        [MaxLength(32)]
        public string Id { get; set; } =
            Guid.NewGuid().ToString("N");

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
