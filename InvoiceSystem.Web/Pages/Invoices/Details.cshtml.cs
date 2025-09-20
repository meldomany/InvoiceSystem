using InvoiceSystem.Web.Models;
using InvoiceSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InvoiceSystem.Web.Pages.Invoices
{
    public class DetailsModel : PageModel
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<DetailsModel> _logger;

        public DetailsModel(IInvoiceService invoiceService, ILogger<DetailsModel> logger)
        {
            _invoiceService = invoiceService;
            _logger = logger;
        }

        public InvoiceViewModel Invoice { get; set; }
        public string ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                Invoice = await _invoiceService.GetInvoiceByIdAsync(id);

                if (Invoice == null)
                {
                    return NotFound();
                }

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading invoice {Id}", id);
                ErrorMessage = "Error loading invoice details. Please try again later.";
                return Page();
            }
        }

    }
}
