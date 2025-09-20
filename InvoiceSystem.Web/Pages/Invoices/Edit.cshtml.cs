using InvoiceSystem.Web.Models;
using InvoiceSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InvoiceSystem.Web.Pages.Invoices
{
    public class EditModel : PageModel
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<EditModel> _logger;

        public EditModel(IInvoiceService invoiceService, ILogger<EditModel> logger)
        {
            _invoiceService = invoiceService;
            _logger = logger;
        }

        [BindProperty]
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
                _logger.LogError(ex, "Error loading invoice {Id} for edit", id);
                ErrorMessage = "Error loading invoice. Please try again later.";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            // Remove empty items before validation
            Invoice.Items = Invoice.Items?.Where(i =>
                !string.IsNullOrWhiteSpace(i.ProductName) &&
                i.Quantity > 0 &&
                i.UnitPrice > 0).ToList() ?? new List<InvoiceItemViewModel>();

            if (Invoice.Items.Count == 0)
            {
                ModelState.AddModelError("Invoice.Items", "At least one item is required.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var updatedInvoice = await _invoiceService.UpdateInvoiceAsync(id, Invoice);
                TempData["SuccessMessage"] = "Invoice updated successfully!";
                return RedirectToPage("./Details", new { id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating invoice {Id}", id);
                ModelState.AddModelError(string.Empty, $"Error updating invoice: {ex.Message}");
                return Page();
            }
        }

    }
}
