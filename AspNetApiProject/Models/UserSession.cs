using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetApiProject.Models
{
    public class UserSession
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        public Guid UserId { get; set; }
        
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;
        
        [Required]
        public DateTime LoginTime { get; set; } = DateTime.UtcNow;
        
        public DateTime? LogoutTime { get; set; }
        
        [Required]
        public DateTime LastActivity { get; set; } = DateTime.UtcNow;
        
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Active"; // Active, Idle, Offline
        
        [MaxLength(200)]
        public string? DeviceInfo { get; set; }
        
        [MaxLength(45)]
        public string? IpAddress { get; set; }
        
        public bool IsActive => LogoutTime == null && 
                               DateTime.UtcNow.Subtract(LastActivity).TotalMinutes < 30;
    }
}