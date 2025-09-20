using InvoiceSystem.Core.Entities;

namespace InvoiceSystem.Core.Interfaces
{
    public interface IInvoiceItemRepository : IGenericRepository<InvoiceItem>
    {
        Task<IEnumerable<InvoiceItem>> GetItemsByInvoiceIdAsync(int invoiceId);
    }

}
