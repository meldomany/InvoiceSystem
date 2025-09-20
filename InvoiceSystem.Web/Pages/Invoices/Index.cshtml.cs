using InvoiceSystem.Web.Models;
using InvoiceSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InvoiceSystem.Web.Pages.Invoices
{
    public class IndexModel : PageModel
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(IInvoiceService invoiceService, ILogger<IndexModel> logger)
        {
            _invoiceService = invoiceService;
            _logger = logger;
        }

        public List<InvoiceViewModel> Invoices { get; set; } = new List<InvoiceViewModel>();
        public string ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                Invoices = await _invoiceService.GetAllInvoicesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading invoices");
                Invoices = new List<InvoiceViewModel>();
                ErrorMessage = "Error loading invoices. Please try again later.";
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                var result = await _invoiceService.DeleteInvoiceAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Invoice deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Invoice not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting invoice {Id}", id);
                TempData["ErrorMessage"] = "Error deleting invoice. Please try again.";
            }

            return RedirectToPage();
        }
    }
}
