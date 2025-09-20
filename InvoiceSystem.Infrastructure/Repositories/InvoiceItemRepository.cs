using InvoiceSystem.Core.Entities;
using InvoiceSystem.Core.Interfaces;
using InvoiceSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InvoiceSystem.Infrastructure.Repositories
{
    public class InvoiceItemRepository : GenericRepository<InvoiceItem>, IInvoiceItemRepository
    {
        public InvoiceItemRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<InvoiceItem>> GetItemsByInvoiceIdAsync(int invoiceId)
        {
            return await _context.InvoiceItems
                .Where(item => item.InvoiceId == invoiceId)
                .ToListAsync();
        }
    }
}
