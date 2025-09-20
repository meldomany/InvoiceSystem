using System.ComponentModel.DataAnnotations;

namespace InvoiceSystem.Application.DTOs
{
    public class InvoiceDto
    {
        public int Id { get; set; }

        [Required]
        public string InvoiceNumber { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public string CustomerEmail { get; set; }

        public decimal TotalAmount { get; set; }

        public List<InvoiceItemDto> Items { get; set; } = new List<InvoiceItemDto>();
    }

}
