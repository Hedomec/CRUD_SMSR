using CRUD_SMSR.Domain.Repositories;
using CRUD_SMSR.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_SMSR.Infrastructure.Repositories
{
    public class UnitOfWork(AppDbContext context, IOrderRepository order) : IUnitOfWork
    {

        private readonly AppDbContext _context = context;
        public IOrderRepository OrderRepository { get; } = order;
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _context.SaveChangesAsync(ct);
        }
        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }


    }
}
