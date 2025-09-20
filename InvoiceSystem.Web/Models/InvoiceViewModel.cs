using System.ComponentModel.DataAnnotations;

namespace InvoiceSystem.Web.Models
{
    public class InvoiceViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Invoice number is required")]
        [Display(Name = "Invoice Number")]
        [StringLength(50, ErrorMessage = "Invoice number cannot exceed 50 characters")]
        public string InvoiceNumber { get; set; }

        [Required(ErrorMessage = "Invoice date is required")]
        [Display(Name = "Invoice Date")]
        public DateTime InvoiceDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Customer name is required")]
        [Display(Name = "Customer Name")]
        [StringLength(200, ErrorMessage = "Customer name cannot exceed 200 characters")]
        public string CustomerName { get; set; }

        [Display(Name = "Customer Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(500, ErrorMessage = "Email cannot exceed 500 characters")]
        public string CustomerEmail { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        public List<InvoiceItemViewModel> Items { get; set; } = new List<InvoiceItemViewModel>();
    }
}
