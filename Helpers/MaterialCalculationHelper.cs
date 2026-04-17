using System.Collections.Generic;
using System.Linq;

namespace ProductionManagementSystem.Helpers
{
    public static class MaterialCalculationHelper
    {
        public static List<RequiredMaterialItem> BuildRequiredMaterials(IEnumerable<BillOfMaterials> billOfMaterials, int productQuantity)
        {
            var safeQuantity = productQuantity < 0 ? 0 : productQuantity;

            return billOfMaterials
                .Select(item =>
                {
                    var requiredQuantity = item.QuantityPerUnit * safeQuantity;
                    var currentStock = item.Material != null ? item.Material.CurrentStockQuantity : 0m;
                    var unitPrice = item.Material != null ? item.Material.LastPurchasePrice : 0m;

                    return new RequiredMaterialItem
                    {
                        MaterialId = item.MaterialId,
                        MaterialName = item.Material != null ? item.Material.Name : string.Empty,
                        UnitName = item.Material != null && item.Material.MeasurementUnit != null
                            ? item.Material.MeasurementUnit.ShortName
                            : string.Empty,
                        QuantityPerUnit = item.QuantityPerUnit,
                        RequiredQuantity = requiredQuantity,
                        CurrentStockQuantity = currentStock,
                        StockAfterProduction = currentStock - requiredQuantity,
                        UnitPrice = unitPrice,
                        LineCost = requiredQuantity * unitPrice
                    };
                })
                .OrderBy(item => item.MaterialName)
                .ToList();
        }

        public static decimal CalculateEstimatedCost(IEnumerable<RequiredMaterialItem> requiredMaterials)
        {
            return requiredMaterials.Sum(item => item.LineCost);
        }
    }
}
