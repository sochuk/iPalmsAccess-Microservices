using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iPalmsAccess.AuthService.Models
{
    [Table("MessageQueue")]
    public class MessageQueue
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? MessageType { get; set; }

        [Required]
        public string? Payload { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public int Priority { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ProcessedAt { get; set; }

        public int RetryCount { get; set; }

        public int MaxRetries { get; set; } = 3;

        public string? ErrorMessage { get; set; }

        [StringLength(100)]
        public string? CorrelationId { get; set; }

        [Required]
        [StringLength(100)]
        public string? Source { get; set; }

        [StringLength(100)]
        public string? Destination { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public string? Headers { get; set; }
    }
}