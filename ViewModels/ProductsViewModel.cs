using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProductionManagementSystem.Commands;
using ProductionManagementSystem.Repositories;

namespace ProductionManagementSystem.ViewModels
{
    public class ProductsViewModel : BaseViewModel
    {
        private readonly ProductRepository _productRepository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Product> _products;
        private ObservableCollection<MeasurementUnit> _measurementUnits;
        private ObservableCollection<Material> _materials;
        private ObservableCollection<BillOfMaterials> _billOfMaterialsItems;
        private Product _selectedProduct;
        private Product _editableProduct;
        private BillOfMaterials _selectedBillOfMaterialsItem;
        private BillOfMaterials _editableBillOfMaterialsItem;

        public ProductsViewModel()
        {
            _productRepository = new ProductRepository();
            _lookupRepository = new LookupRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewProductCommand = new RelayCommand(parameter => CreateNewProduct());
            SaveProductCommand = new RelayCommand(parameter => SaveProduct());
            DeleteProductCommand = new RelayCommand(parameter => DeleteProduct(), parameter => SelectedProduct != null && SelectedProduct.ProductId > 0);

            NewBillOfMaterialsCommand = new RelayCommand(parameter => CreateNewBillOfMaterialsItem(), parameter => SelectedProduct != null && SelectedProduct.ProductId > 0);
            SaveBillOfMaterialsCommand = new RelayCommand(parameter => SaveBillOfMaterials(), parameter => SelectedProduct != null && SelectedProduct.ProductId > 0);
            DeleteBillOfMaterialsCommand = new RelayCommand(parameter => DeleteBillOfMaterials(), parameter => SelectedBillOfMaterialsItem != null && SelectedBillOfMaterialsItem.BillOfMaterialsId > 0);

            LoadData();
            CreateNewProduct();
        }

        public ObservableCollection<Product> Products
        {
            get { return _products; }
            set { SetProperty(ref _products, value); }
        }

        public ObservableCollection<MeasurementUnit> MeasurementUnits
        {
            get { return _measurementUnits; }
            set { SetProperty(ref _measurementUnits, value); }
        }

        public ObservableCollection<Material> Materials
        {
            get { return _materials; }
            set { SetProperty(ref _materials, value); }
        }

        public ObservableCollection<BillOfMaterials> BillOfMaterialsItems
        {
            get { return _billOfMaterialsItems; }
            set { SetProperty(ref _billOfMaterialsItems, value); }
        }

        public Product SelectedProduct
        {
            get { return _selectedProduct; }
            set
            {
                if (SetProperty(ref _selectedProduct, value))
                {
                    if (value != null)
                    {
                        EditableProduct = CloneProduct(value);
                    }

                    LoadBillOfMaterials();
                    CreateNewBillOfMaterialsItem();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public Product EditableProduct
        {
            get { return _editableProduct; }
            set { SetProperty(ref _editableProduct, value); }
        }

        public BillOfMaterials SelectedBillOfMaterialsItem
        {
            get { return _selectedBillOfMaterialsItem; }
            set
            {
                if (SetProperty(ref _selectedBillOfMaterialsItem, value) && value != null)
                {
                    EditableBillOfMaterialsItem = CloneBillOfMaterials(value);
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public BillOfMaterials EditableBillOfMaterialsItem
        {
            get { return _editableBillOfMaterialsItem; }
            set { SetProperty(ref _editableBillOfMaterialsItem, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewProductCommand { get; private set; }

        public ICommand SaveProductCommand { get; private set; }

        public ICommand DeleteProductCommand { get; private set; }

        public ICommand NewBillOfMaterialsCommand { get; private set; }

        public ICommand SaveBillOfMaterialsCommand { get; private set; }

        public ICommand DeleteBillOfMaterialsCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedProductId = SelectedProduct != null ? SelectedProduct.ProductId : 0;

                MeasurementUnits = new ObservableCollection<MeasurementUnit>(_lookupRepository.GetMeasurementUnits());
                Materials = new ObservableCollection<Material>(_lookupRepository.GetMaterials());
                Products = new ObservableCollection<Product>(_productRepository.GetActiveProducts());

                if (selectedProductId > 0)
                {
                    SelectedProduct = Products.FirstOrDefault(item => item.ProductId == selectedProductId);
                }
                else
                {
                    BillOfMaterialsItems = new ObservableCollection<BillOfMaterials>();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить продукцию.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadBillOfMaterials()
        {
            if (SelectedProduct == null || SelectedProduct.ProductId <= 0)
            {
                BillOfMaterialsItems = new ObservableCollection<BillOfMaterials>();
                return;
            }

            BillOfMaterialsItems = new ObservableCollection<BillOfMaterials>(_productRepository.GetBillOfMaterials(SelectedProduct.ProductId));
        }

        private void CreateNewProduct()
        {
            EditableProduct = new Product
            {
                MeasurementUnitId = MeasurementUnits != null && MeasurementUnits.Any() ? MeasurementUnits.First().MeasurementUnitId : 0,
                IsActive = true
            };
            SelectedProduct = null;
            BillOfMaterialsItems = new ObservableCollection<BillOfMaterials>();
            CreateNewBillOfMaterialsItem();
        }

        private void SaveProduct()
        {
            if (EditableProduct == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableProduct.Article))
            {
                MessageBox.Show("Введите артикул продукции.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableProduct.Name))
            {
                MessageBox.Show("Введите название продукции.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditableProduct.MeasurementUnitId <= 0)
            {
                MessageBox.Show("Выберите единицу измерения.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var product = CloneProduct(EditableProduct);
                var productId = product.ProductId;

                if (product.ProductId == 0)
                {
                    product.IsActive = true;
                    _productRepository.Add(product);
                    productId = product.ProductId;
                }
                else
                {
                    _productRepository.Update(product);
                }

                LoadData();
                SelectedProduct = Products.FirstOrDefault(item => item.ProductId == productId);
                if (SelectedProduct == null)
                {
                    CreateNewProduct();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить продукцию.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную продукцию?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _productRepository.SoftDelete(SelectedProduct.ProductId);
                LoadData();
                CreateNewProduct();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить продукцию.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewBillOfMaterialsItem()
        {
            EditableBillOfMaterialsItem = new BillOfMaterials
            {
                ProductId = SelectedProduct != null ? SelectedProduct.ProductId : 0,
                MaterialId = Materials != null && Materials.Any() ? Materials.First().MaterialId : 0,
                QuantityPerUnit = 1
            };
            SelectedBillOfMaterialsItem = null;
        }

        private void SaveBillOfMaterials()
        {
            if (SelectedProduct == null || SelectedProduct.ProductId <= 0)
            {
                MessageBox.Show("Сначала сохраните или выберите продукцию.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditableBillOfMaterialsItem == null)
            {
                return;
            }

            if (EditableBillOfMaterialsItem.MaterialId <= 0)
            {
                MessageBox.Show("Выберите материал для спецификации.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditableBillOfMaterialsItem.QuantityPerUnit <= 0)
            {
                MessageBox.Show("Количество материала должно быть больше нуля.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var item = CloneBillOfMaterials(EditableBillOfMaterialsItem);
                item.ProductId = SelectedProduct.ProductId;

                if (item.BillOfMaterialsId == 0)
                {
                    _productRepository.AddBillOfMaterial(item);
                }
                else
                {
                    _productRepository.UpdateBillOfMaterial(item);
                }

                LoadBillOfMaterials();
                CreateNewBillOfMaterialsItem();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить спецификацию.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBillOfMaterials()
        {
            if (SelectedBillOfMaterialsItem == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную строку спецификации?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _productRepository.DeleteBillOfMaterial(SelectedBillOfMaterialsItem.BillOfMaterialsId);
                LoadBillOfMaterials();
                CreateNewBillOfMaterialsItem();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить строку спецификации.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static Product CloneProduct(Product source)
        {
            if (source == null)
            {
                return null;
            }

            return new Product
            {
                ProductId = source.ProductId,
                Article = source.Article,
                Name = source.Name,
                Description = source.Description,
                MeasurementUnitId = source.MeasurementUnitId,
                IsActive = source.IsActive
            };
        }

        private static BillOfMaterials CloneBillOfMaterials(BillOfMaterials source)
        {
            if (source == null)
            {
                return null;
            }

            return new BillOfMaterials
            {
                BillOfMaterialsId = source.BillOfMaterialsId,
                ProductId = source.ProductId,
                MaterialId = source.MaterialId,
                QuantityPerUnit = source.QuantityPerUnit
            };
        }
    }
}
