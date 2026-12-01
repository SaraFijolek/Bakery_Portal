using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTO
{
    public class AdModerationDto
    {
        public int ModerationId { get; set; }
        public int AdId { get; set; }
        public string Action { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAdModerationDto
    {
        [Required]
        public int AdId { get; set; }

        [Required]
        public string AdminId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Action { get; set; }

        public string Reason { get; set; }
    }

    public class UpdateAdModerationDto
    {
        [Required]
        public int AdId { get; set; }

        [Required]
        public string AdminId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Action { get; set; }

        public string Reason { get; set; }
    }
}
