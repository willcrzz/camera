using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CameraMonitor.Web.Models
{
    public class Recording
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public double DurationSeconds { get; set; }

        [MaxLength(50)]
        public string Mode { get; set; } = "Manual";

        public long FileSize { get; set; }

        public int CameraId { get; set; }
        [ForeignKey("CameraId")]
        public Camera? Camera { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
