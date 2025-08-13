using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_SMSR.Domain.Repositories
{
    public interface IUnitOfWork: IAsyncDisposable
    {
        IOrderRepository OrderRepository { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
