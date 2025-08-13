using CRUD_SMSR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_SMSR.Infrastructure.Repositories
{
    public class OrderRepository(AppDbContext context) : Repository<Domain.Entities.Order>(context), Domain.Repositories.IOrderRepository
    {
        
    }
}
