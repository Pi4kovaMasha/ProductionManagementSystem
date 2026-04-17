using System.Collections.Generic;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class SupplierRepository : GenericRepository<Supplier>
    {
        public List<Supplier> GetSuppliers()
        {
            using (var context = CreateContext())
            {
                return context.Supplier
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }
    }
}
