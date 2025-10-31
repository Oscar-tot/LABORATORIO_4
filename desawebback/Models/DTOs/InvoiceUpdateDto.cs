using System.ComponentModel.DataAnnotations;

namespace HelloApi.Models.DTOs
{
    public class InvoiceUpdateDto
    {
        [Required(ErrorMessage = "Serial is required")]
        [StringLength(20, ErrorMessage = "Serial cannot exceed 20 characters")]
        public string Serial { get; set; } = string.Empty;

        [Required(ErrorMessage = "Number is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Number must be greater than 0")]
        public int Number { get; set; }

        [Required(ErrorMessage = "Client ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Client ID must be greater than 0")]
        public int ClientId { get; set; }
    }
}