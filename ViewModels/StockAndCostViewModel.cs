using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProductionManagementSystem.Commands;
using ProductionManagementSystem.Helpers;
using ProductionManagementSystem.Repositories;

namespace ProductionManagementSystem.ViewModels
{
    public class StockAndCostViewModel : BaseViewModel
    {
        private readonly MaterialRepository _materialRepository;
        private readonly ProductRepository _productRepository;
        private readonly ProductionOrderRepository _productionOrderRepository;
        private ObservableCollection<Material> _materials;
        private ObservableCollection<vw_ProductEstimatedMaterialCost> _productCosts;
        private ObservableCollection<ProductionOrder> _orders;
        private ObservableCollection<RequiredMaterialItem> _selectedOrderMaterials;
        private ProductionOrder _selectedOrder;
        private decimal _selectedOrderEstimatedCost;

        public StockAndCostViewModel()
        {
            _materialRepository = new MaterialRepository();
            _productRepository = new ProductRepository();
            _productionOrderRepository = new ProductionOrderRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());

            LoadData();
        }

        public ObservableCollection<Material> Materials
        {
            get { return _materials; }
            set { SetProperty(ref _materials, value); }
        }

        public ObservableCollection<vw_ProductEstimatedMaterialCost> ProductCosts
        {
            get { return _productCosts; }
            set { SetProperty(ref _productCosts, value); }
        }

        public ObservableCollection<ProductionOrder> Orders
        {
            get { return _orders; }
            set { SetProperty(ref _orders, value); }
        }

        public ObservableCollection<RequiredMaterialItem> SelectedOrderMaterials
        {
            get { return _selectedOrderMaterials; }
            set { SetProperty(ref _selectedOrderMaterials, value); }
        }

        public ProductionOrder SelectedOrder
        {
            get { return _selectedOrder; }
            set
            {
                if (SetProperty(ref _selectedOrder, value))
                {
                    LoadSelectedOrderMaterials();
                }
            }
        }

        public decimal SelectedOrderEstimatedCost
        {
            get { return _selectedOrderEstimatedCost; }
            set { SetProperty(ref _selectedOrderEstimatedCost, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedOrderId = SelectedOrder != null ? SelectedOrder.ProductionOrderId : 0;

                Materials = new ObservableCollection<Material>(_materialRepository.GetActiveMaterials());
                ProductCosts = new ObservableCollection<vw_ProductEstimatedMaterialCost>(_productRepository.GetEstimatedMaterialCosts());
                Orders = new ObservableCollection<ProductionOrder>(_productionOrderRepository.GetOrders());

                if (selectedOrderId > 0)
                {
                    SelectedOrder = Orders.FirstOrDefault(item => item.ProductionOrderId == selectedOrderId);
                }
                else
                {
                    SelectedOrder = Orders.FirstOrDefault();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить остатки и себестоимость.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSelectedOrderMaterials()
        {
            if (SelectedOrder == null)
            {
                SelectedOrderMaterials = new ObservableCollection<RequiredMaterialItem>();
                SelectedOrderEstimatedCost = 0;
                return;
            }

            var billOfMaterials = _productRepository.GetBillOfMaterials(SelectedOrder.ProductId);
            var materials = MaterialCalculationHelper.BuildRequiredMaterials(billOfMaterials, SelectedOrder.Quantity);

            SelectedOrderMaterials = new ObservableCollection<RequiredMaterialItem>(materials);
            SelectedOrderEstimatedCost = MaterialCalculationHelper.CalculateEstimatedCost(materials);
        }
    }
}
