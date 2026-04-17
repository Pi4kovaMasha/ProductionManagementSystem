namespace ProductionManagementSystem.Helpers
{
    public class PurchaseItemDraft
    {
        public int MaterialId { get; set; }
        public string MaterialName { get; set; }
        public string UnitName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal
        {
            get { return Quantity * UnitPrice; }
        }
    }
}
