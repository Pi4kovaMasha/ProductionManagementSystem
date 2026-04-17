namespace ProductionManagementSystem.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public MainViewModel()
        {
            MaterialsViewModel = new MaterialsViewModel();
            ProductsViewModel = new ProductsViewModel();
            SuppliersViewModel = new SuppliersViewModel();
            PurchasesViewModel = new PurchasesViewModel();
            ProductionOrdersViewModel = new ProductionOrdersViewModel();
            EmployeesViewModel = new EmployeesViewModel();
            EquipmentViewModel = new EquipmentViewModel();
            AssignmentsViewModel = new AssignmentsViewModel();
            StockAndCostViewModel = new StockAndCostViewModel();
        }

        public MaterialsViewModel MaterialsViewModel { get; private set; }

        public ProductsViewModel ProductsViewModel { get; private set; }

        public SuppliersViewModel SuppliersViewModel { get; private set; }

        public PurchasesViewModel PurchasesViewModel { get; private set; }

        public ProductionOrdersViewModel ProductionOrdersViewModel { get; private set; }

        public EmployeesViewModel EmployeesViewModel { get; private set; }

        public EquipmentViewModel EquipmentViewModel { get; private set; }

        public AssignmentsViewModel AssignmentsViewModel { get; private set; }

        public StockAndCostViewModel StockAndCostViewModel { get; private set; }
    }
}
