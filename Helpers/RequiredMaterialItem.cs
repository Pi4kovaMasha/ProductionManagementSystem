namespace ProductionManagementSystem.Helpers
{
    public class RequiredMaterialItem
    {
        public int MaterialId { get; set; }
        public string MaterialName { get; set; }
        public string UnitName { get; set; }
        public decimal QuantityPerUnit { get; set; }
        public decimal RequiredQuantity { get; set; }
        public decimal CurrentStockQuantity { get; set; }
        public decimal StockAfterProduction { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineCost { get; set; }
    }
}
