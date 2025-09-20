using InvoiceSystem.Web.Models;

namespace InvoiceSystem.Web.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<InvoiceViewModel>> GetAllInvoicesAsync();
        Task<InvoiceViewModel> GetInvoiceByIdAsync(int id);
        Task<InvoiceViewModel> CreateInvoiceAsync(InvoiceViewModel invoice);
        Task<InvoiceViewModel> UpdateInvoiceAsync(int id, InvoiceViewModel invoice);
        Task<bool> DeleteInvoiceAsync(int id);
    }
}