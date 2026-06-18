using System.ComponentModel.DataAnnotations;

namespace CameraMonitor.Web.Models
{
    public class SystemConfig
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Key { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Value { get; set; } = string.Empty;
    }
}
