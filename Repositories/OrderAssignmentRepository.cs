using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class OrderAssignmentRepository : GenericRepository<OrderAssignment>
    {
        public List<OrderAssignment> GetAssignments()
        {
            using (var context = CreateContext())
            {
                return context.OrderAssignment
                    .Include(item => item.ProductionOrder.Product)
                    .Include(item => item.Employee)
                    .Include(item => item.Equipment)
                    .OrderByDescending(item => item.AssignedFrom)
                    .ThenByDescending(item => item.OrderAssignmentId)
                    .ToList();
            }
        }
    }
}
