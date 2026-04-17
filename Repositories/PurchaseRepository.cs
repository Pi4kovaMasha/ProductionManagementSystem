using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class PurchaseRepository
    {
        public List<Purchase> GetPurchases()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Purchase
                    .Include(item => item.Supplier)
                    .Include(item => item.PurchaseItem.Select(purchaseItem => purchaseItem.Material.MeasurementUnit))
                    .OrderByDescending(item => item.PurchaseDate)
                    .ThenByDescending(item => item.PurchaseId)
                    .ToList();
            }
        }

        public int CreatePurchase(Purchase purchase, IEnumerable<PurchaseItem> items)
        {
            using (var context = DbContextFactory.Create())
            {
                var purchaseEntity = new Purchase
                {
                    SupplierId = purchase.SupplierId,
                    PurchaseDate = purchase.PurchaseDate,
                    DocumentNumber = purchase.DocumentNumber,
                    Notes = purchase.Notes
                };

                context.Purchase.Add(purchaseEntity);
                context.SaveChanges();

                foreach (var item in items)
                {
                    var purchaseItem = new PurchaseItem
                    {
                        PurchaseId = purchaseEntity.PurchaseId,
                        MaterialId = item.MaterialId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    };

                    context.PurchaseItem.Add(purchaseItem);

                    var material = context.Material.Find(item.MaterialId);
                    if (material != null)
                    {
                        material.CurrentStockQuantity += item.Quantity;
                        material.LastPurchasePrice = item.UnitPrice;
                    }
                }

                context.SaveChanges();
                return purchaseEntity.PurchaseId;
            }
        }
    }
}
