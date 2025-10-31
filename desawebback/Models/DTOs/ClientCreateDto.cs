using System.ComponentModel.DataAnnotations;

namespace HelloApi.Models.DTOs
{
    public class ClientCreateDto
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "NIT is required")]
        [StringLength(20, ErrorMessage = "NIT cannot exceed 20 characters")]
        public string Nit { get; set; } = string.Empty;
    }
}