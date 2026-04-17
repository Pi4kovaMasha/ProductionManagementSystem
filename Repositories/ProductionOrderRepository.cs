using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class ProductionOrderRepository : GenericRepository<ProductionOrder>
    {
        public List<ProductionOrder> GetOrders()
        {
            using (var context = CreateContext())
            {
                return context.ProductionOrder
                    .Include(item => item.Customer)
                    .Include(item => item.Product)
                    .Include(item => item.ProductionOrderStatus)
                    .OrderByDescending(item => item.StartDate)
                    .ThenByDescending(item => item.ProductionOrderId)
                    .ToList();
            }
        }
    }
}
