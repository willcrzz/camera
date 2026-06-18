using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CameraMonitor.Web.Models
{
    public class Capture
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [MaxLength(255)]
        public string ThumbnailPath { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public int CameraId { get; set; }
        [ForeignKey("CameraId")]
        public Camera? Camera { get; set; }

        public long FileSize { get; set; }
    }
}
