using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class EquipmentRepository : GenericRepository<Equipment>
    {
        public List<Equipment> GetEquipment()
        {
            using (var context = CreateContext())
            {
                return context.Equipment
                    .Include(item => item.EquipmentStatus)
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }
    }
}
