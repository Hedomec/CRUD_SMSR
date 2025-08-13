using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_SMSR.Domain.Entities
{
    public class Order
    {
        public int Id;
        public int CustomerId;
        public int OrderNumber;
        public decimal TotalPrice;
        public DateTime OrderDate;
        public int StatusId;
    }
}
