using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class ProductRepository : GenericRepository<Product>
    {
        public List<Product> GetActiveProducts()
        {
            using (var context = CreateContext())
            {
                return context.Product
                    .Include(item => item.MeasurementUnit)
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<BillOfMaterials> GetBillOfMaterials(int productId)
        {
            using (var context = CreateContext())
            {
                return context.BillOfMaterials
                    .Include(item => item.Material.MeasurementUnit)
                    .Where(item => item.ProductId == productId)
                    .OrderBy(item => item.Material.Name)
                    .ToList();
            }
        }

        public BillOfMaterials AddBillOfMaterial(BillOfMaterials item)
        {
            using (var context = CreateContext())
            {
                context.BillOfMaterials.Add(item);
                context.SaveChanges();
                return item;
            }
        }

        public void UpdateBillOfMaterial(BillOfMaterials item)
        {
            using (var context = CreateContext())
            {
                context.Entry(item).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteBillOfMaterial(int billOfMaterialsId)
        {
            using (var context = CreateContext())
            {
                var item = context.BillOfMaterials.Find(billOfMaterialsId);
                if (item == null)
                {
                    return;
                }

                context.BillOfMaterials.Remove(item);
                context.SaveChanges();
            }
        }

        public void SoftDelete(int productId)
        {
            using (var context = CreateContext())
            {
                var product = context.Product.Find(productId);
                if (product == null)
                {
                    return;
                }

                product.IsActive = false;
                context.SaveChanges();
            }
        }

        public List<vw_ProductEstimatedMaterialCost> GetEstimatedMaterialCosts()
        {
            using (var context = CreateContext())
            {
                return context.vw_ProductEstimatedMaterialCost
                    .OrderBy(item => item.ProductName)
                    .ToList();
            }
        }
    }
}
