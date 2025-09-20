using InvoiceSystem.Web.Models;
using InvoiceSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InvoiceSystem.Web.Pages.Invoices
{
    public class CreateModel : PageModel
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(IInvoiceService invoiceService, ILogger<CreateModel> logger)
        {
            _invoiceService = invoiceService;
            _logger = logger;
        }

        [BindProperty]
        public InvoiceViewModel Invoice { get; set; } = new InvoiceViewModel
        {
            InvoiceDate = DateTime.Today
        };

        public void OnGet()
        {
            // Initialize with empty items list - JavaScript will handle adding items
            Invoice.Items = new List<InvoiceItemViewModel>();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var createdInvoice = await _invoiceService.CreateInvoiceAsync(Invoice);
                TempData["SuccessMessage"] = "Invoice created successfully!";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                ModelState.AddModelError(string.Empty, $"Error creating invoice: {ex.Message}");
                return Page();
            }
        }


    }
}
