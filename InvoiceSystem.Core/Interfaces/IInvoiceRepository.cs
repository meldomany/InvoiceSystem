using InvoiceSystem.Core.Entities;

namespace InvoiceSystem.Core.Interfaces
{
    public interface IInvoiceRepository : IGenericRepository<Invoice>
    {
        Task<Invoice> GetInvoiceWithItemsAsync(int id);
        Task<IEnumerable<Invoice>> GetInvoicesWithItemsAsync();
    }
}
