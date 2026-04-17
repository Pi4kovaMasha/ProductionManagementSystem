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
    public class ProductionOrdersViewModel : BaseViewModel
    {
        private readonly ProductionOrderRepository _productionOrderRepository;
        private readonly ProductRepository _productRepository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<ProductionOrder> _orders;
        private ObservableCollection<Customer> _customers;
        private ObservableCollection<Product> _products;
        private ObservableCollection<ProductionOrderStatus> _statuses;
        private ObservableCollection<RequiredMaterialItem> _requiredMaterials;
        private ProductionOrder _selectedOrder;
        private int _editingOrderId;
        private string _orderNumber;
        private int _selectedCustomerId;
        private int _selectedProductId;
        private int _orderQuantity;
        private DateTime _startDate;
        private DateTime _endDate;
        private int _selectedStatusId;
        private string _orderNotes;
        private decimal _estimatedMaterialCost;

        public ProductionOrdersViewModel()
        {
            _productionOrderRepository = new ProductionOrderRepository();
            _productRepository = new ProductRepository();
            _lookupRepository = new LookupRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewCommand = new RelayCommand(parameter => CreateNewOrder());
            SaveCommand = new RelayCommand(parameter => SaveOrder());
            DeleteCommand = new RelayCommand(parameter => DeleteOrder(), parameter => SelectedOrder != null && SelectedOrder.ProductionOrderId > 0);

            LoadData();
            CreateNewOrder();
        }

        public ObservableCollection<ProductionOrder> Orders
        {
            get { return _orders; }
            set { SetProperty(ref _orders, value); }
        }

        public ObservableCollection<Customer> Customers
        {
            get { return _customers; }
            set { SetProperty(ref _customers, value); }
        }

        public ObservableCollection<Product> Products
        {
            get { return _products; }
            set { SetProperty(ref _products, value); }
        }

        public ObservableCollection<ProductionOrderStatus> Statuses
        {
            get { return _statuses; }
            set { SetProperty(ref _statuses, value); }
        }

        public ObservableCollection<RequiredMaterialItem> RequiredMaterials
        {
            get { return _requiredMaterials; }
            set { SetProperty(ref _requiredMaterials, value); }
        }

        public ProductionOrder SelectedOrder
        {
            get { return _selectedOrder; }
            set
            {
                if (SetProperty(ref _selectedOrder, value) && value != null)
                {
                    EditingOrderId = value.ProductionOrderId;
                    OrderNumber = value.OrderNumber;
                    SelectedCustomerId = value.CustomerId;
                    SelectedProductId = value.ProductId;
                    OrderQuantity = value.Quantity;
                    StartDate = value.StartDate;
                    EndDate = value.EndDate;
                    SelectedStatusId = value.ProductionOrderStatusId;
                    OrderNotes = value.Notes;
                    EstimatedMaterialCost = value.EstimatedMaterialCost;
                    CalculateRequiredMaterials();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public int EditingOrderId
        {
            get { return _editingOrderId; }
            set { SetProperty(ref _editingOrderId, value); }
        }

        public string OrderNumber
        {
            get { return _orderNumber; }
            set { SetProperty(ref _orderNumber, value); }
        }

        public int SelectedCustomerId
        {
            get { return _selectedCustomerId; }
            set { SetProperty(ref _selectedCustomerId, value); }
        }

        public int SelectedProductId
        {
            get { return _selectedProductId; }
            set
            {
                if (SetProperty(ref _selectedProductId, value))
                {
                    CalculateRequiredMaterials();
                }
            }
        }

        public int OrderQuantity
        {
            get { return _orderQuantity; }
            set
            {
                if (SetProperty(ref _orderQuantity, value))
                {
                    CalculateRequiredMaterials();
                }
            }
        }

        public DateTime StartDate
        {
            get { return _startDate; }
            set { SetProperty(ref _startDate, value); }
        }

        public DateTime EndDate
        {
            get { return _endDate; }
            set { SetProperty(ref _endDate, value); }
        }

        public int SelectedStatusId
        {
            get { return _selectedStatusId; }
            set { SetProperty(ref _selectedStatusId, value); }
        }

        public string OrderNotes
        {
            get { return _orderNotes; }
            set { SetProperty(ref _orderNotes, value); }
        }

        public decimal EstimatedMaterialCost
        {
            get { return _estimatedMaterialCost; }
            set { SetProperty(ref _estimatedMaterialCost, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand DeleteCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedOrderId = SelectedOrder != null ? SelectedOrder.ProductionOrderId : 0;

                Customers = new ObservableCollection<Customer>(_lookupRepository.GetCustomers());
                Products = new ObservableCollection<Product>(_lookupRepository.GetProducts());
                Statuses = new ObservableCollection<ProductionOrderStatus>(_lookupRepository.GetProductionOrderStatuses());
                Orders = new ObservableCollection<ProductionOrder>(_productionOrderRepository.GetOrders());

                if (selectedOrderId > 0)
                {
                    SelectedOrder = Orders.FirstOrDefault(item => item.ProductionOrderId == selectedOrderId);
                }
                else
                {
                    RequiredMaterials = new ObservableCollection<RequiredMaterialItem>();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить производственные заказы.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewOrder()
        {
            EditingOrderId = 0;
            OrderNumber = string.Empty;
            SelectedCustomerId = Customers != null && Customers.Any() ? Customers.First().CustomerId : 0;
            SelectedProductId = Products != null && Products.Any() ? Products.First().ProductId : 0;
            OrderQuantity = 1;
            StartDate = DateTime.Today;
            EndDate = DateTime.Today.AddDays(7);
            SelectedStatusId = Statuses != null && Statuses.Any() ? Statuses.First().ProductionOrderStatusId : 0;
            OrderNotes = string.Empty;
            SelectedOrder = null;
            CalculateRequiredMaterials();
        }

        private void CalculateRequiredMaterials()
        {
            if (SelectedProductId <= 0 || OrderQuantity <= 0)
            {
                RequiredMaterials = new ObservableCollection<RequiredMaterialItem>();
                EstimatedMaterialCost = 0;
                return;
            }

            var billOfMaterials = _productRepository.GetBillOfMaterials(SelectedProductId);
            var materials = MaterialCalculationHelper.BuildRequiredMaterials(billOfMaterials, OrderQuantity);

            RequiredMaterials = new ObservableCollection<RequiredMaterialItem>(materials);
            EstimatedMaterialCost = MaterialCalculationHelper.CalculateEstimatedCost(materials);
        }

        private void SaveOrder()
        {
            if (SelectedCustomerId <= 0)
            {
                MessageBox.Show("Выберите клиента.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedProductId <= 0)
            {
                MessageBox.Show("Выберите продукцию.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OrderQuantity <= 0)
            {
                MessageBox.Show("Количество должно быть больше нуля.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedStatusId <= 0)
            {
                MessageBox.Show("Выберите статус заказа.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var order = new ProductionOrder
                {
                    ProductionOrderId = EditingOrderId,
                    OrderNumber = string.IsNullOrWhiteSpace(OrderNumber)
                        ? "PO-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                        : OrderNumber,
                    CustomerId = SelectedCustomerId,
                    ProductId = SelectedProductId,
                    Quantity = OrderQuantity,
                    StartDate = StartDate,
                    EndDate = EndDate,
                    ProductionOrderStatusId = SelectedStatusId,
                    EstimatedMaterialCost = EstimatedMaterialCost,
                    ActualMaterialCost = EditingOrderId == 0 ? 0 : SelectedOrder != null ? SelectedOrder.ActualMaterialCost : 0,
                    Notes = OrderNotes
                };

                var orderId = order.ProductionOrderId;
                if (order.ProductionOrderId == 0)
                {
                    _productionOrderRepository.Add(order);
                    orderId = order.ProductionOrderId;
                }
                else
                {
                    _productionOrderRepository.Update(order);
                }

                LoadData();
                SelectedOrder = Orders.FirstOrDefault(item => item.ProductionOrderId == orderId);
                if (SelectedOrder == null)
                {
                    CreateNewOrder();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить производственный заказ.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteOrder()
        {
            if (SelectedOrder == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранный заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _productionOrderRepository.DeleteById(SelectedOrder.ProductionOrderId);
                LoadData();
                CreateNewOrder();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить заказ.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
