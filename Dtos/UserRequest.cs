using System.ComponentModel.DataAnnotations;

namespace NutriFlow.Dtos
{
    public class UserRequest
    {
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? FullName { get; set; }

        [MaxLength(200)]
        [EmailAddress]
        public string? Email { get; set; }
    }
}
