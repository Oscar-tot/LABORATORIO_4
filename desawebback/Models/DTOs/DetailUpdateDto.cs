using System.ComponentModel.DataAnnotations;

namespace HelloApi.Models.DTOs
{
    public class DetailUpdateDto
    {
        [Required(ErrorMessage = "Status ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Status ID must be greater than 0")]
        public int StatusId { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Invoice ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invoice ID must be greater than 0")]
        public int InvoiceId { get; set; }

        [Required(ErrorMessage = "Product ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Product ID must be greater than 0")]
        public int ProductId { get; set; }
    }
}