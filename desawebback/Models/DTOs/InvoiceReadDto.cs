namespace HelloApi.Models.DTOs
{
    public class InvoiceReadDto
    {
        public int Id { get; set; }
        public string Serial { get; set; } = string.Empty;
        public int Number { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int ClientId { get; set; }
        public ClientReadDto? Client { get; set; }
        public List<DetailReadDto> Details { get; set; } = [];
        public decimal TotalAmount => Details.Sum(d => d.Total);
        public string InvoiceNumber => $"{Serial}-{Number:D6}";
    }
}