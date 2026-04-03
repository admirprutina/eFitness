using System.ComponentModel.DataAnnotations;

namespace EFitness.API.Contracts.Notifications
{
    public class SendToTokenRequest
    {
        [Required]
        public string Token { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string Body { get; set; } = null!;
    }
}
