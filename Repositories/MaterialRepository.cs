using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class MaterialRepository : GenericRepository<Material>
    {
        public List<Material> GetActiveMaterials()
        {
            using (var context = CreateContext())
            {
                return context.Material
                    .Include(item => item.MeasurementUnit)
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public void SoftDelete(int materialId)
        {
            using (var context = CreateContext())
            {
                var material = context.Material.Find(materialId);
                if (material == null)
                {
                    return;
                }

                material.IsActive = false;
                context.SaveChanges();
            }
        }
    }
}
