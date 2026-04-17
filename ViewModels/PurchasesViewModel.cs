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
    public class PurchasesViewModel : BaseViewModel
    {
        private readonly PurchaseRepository _purchaseRepository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Purchase> _purchases;
        private ObservableCollection<Supplier> _suppliers;
        private ObservableCollection<Material> _materials;
        private ObservableCollection<PurchaseItemDraft> _draftItems;
        private Purchase _selectedPurchase;
        private PurchaseItemDraft _selectedDraftItem;
        private int _selectedSupplierId;
        private DateTime _purchaseDate;
        private string _documentNumber;
        private string _notes;
        private int _selectedMaterialId;
        private decimal _itemQuantity;
        private decimal _itemUnitPrice;

        public PurchasesViewModel()
        {
            _purchaseRepository = new PurchaseRepository();
            _lookupRepository = new LookupRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewPurchaseCommand = new RelayCommand(parameter => CreateNewPurchase());
            AddItemCommand = new RelayCommand(parameter => AddItem());
            RemoveItemCommand = new RelayCommand(parameter => RemoveItem(), parameter => SelectedDraftItem != null);
            SavePurchaseCommand = new RelayCommand(parameter => SavePurchase());

            LoadData();
            CreateNewPurchase();
        }

        public ObservableCollection<Purchase> Purchases
        {
            get { return _purchases; }
            set { SetProperty(ref _purchases, value); }
        }

        public ObservableCollection<Supplier> Suppliers
        {
            get { return _suppliers; }
            set { SetProperty(ref _suppliers, value); }
        }

        public ObservableCollection<Material> Materials
        {
            get { return _materials; }
            set { SetProperty(ref _materials, value); }
        }

        public ObservableCollection<PurchaseItemDraft> DraftItems
        {
            get { return _draftItems; }
            set
            {
                if (SetProperty(ref _draftItems, value))
                {
                    OnPropertyChanged(nameof(DraftTotal));
                }
            }
        }

        public Purchase SelectedPurchase
        {
            get { return _selectedPurchase; }
            set { SetProperty(ref _selectedPurchase, value); }
        }

        public PurchaseItemDraft SelectedDraftItem
        {
            get { return _selectedDraftItem; }
            set
            {
                if (SetProperty(ref _selectedDraftItem, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public int SelectedSupplierId
        {
            get { return _selectedSupplierId; }
            set { SetProperty(ref _selectedSupplierId, value); }
        }

        public DateTime PurchaseDate
        {
            get { return _purchaseDate; }
            set { SetProperty(ref _purchaseDate, value); }
        }

        public string DocumentNumber
        {
            get { return _documentNumber; }
            set { SetProperty(ref _documentNumber, value); }
        }

        public string Notes
        {
            get { return _notes; }
            set { SetProperty(ref _notes, value); }
        }

        public int SelectedMaterialId
        {
            get { return _selectedMaterialId; }
            set { SetProperty(ref _selectedMaterialId, value); }
        }

        public decimal ItemQuantity
        {
            get { return _itemQuantity; }
            set { SetProperty(ref _itemQuantity, value); }
        }

        public decimal ItemUnitPrice
        {
            get { return _itemUnitPrice; }
            set { SetProperty(ref _itemUnitPrice, value); }
        }

        public decimal DraftTotal
        {
            get { return DraftItems == null ? 0 : DraftItems.Sum(item => item.LineTotal); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewPurchaseCommand { get; private set; }

        public ICommand AddItemCommand { get; private set; }

        public ICommand RemoveItemCommand { get; private set; }

        public ICommand SavePurchaseCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                Purchases = new ObservableCollection<Purchase>(_purchaseRepository.GetPurchases());
                Suppliers = new ObservableCollection<Supplier>(_lookupRepository.GetSuppliers());
                Materials = new ObservableCollection<Material>(_lookupRepository.GetMaterials());
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить поставки.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewPurchase()
        {
            DraftItems = new ObservableCollection<PurchaseItemDraft>();
            SelectedSupplierId = Suppliers != null && Suppliers.Any() ? Suppliers.First().SupplierId : 0;
            PurchaseDate = DateTime.Today;
            DocumentNumber = string.Empty;
            Notes = string.Empty;
            SelectedMaterialId = Materials != null && Materials.Any() ? Materials.First().MaterialId : 0;
            ItemQuantity = 1;
            ItemUnitPrice = 0;
            SelectedDraftItem = null;
            OnPropertyChanged(nameof(DraftTotal));
        }

        private void AddItem()
        {
            if (SelectedMaterialId <= 0)
            {
                MessageBox.Show("Выберите материал.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ItemQuantity <= 0)
            {
                MessageBox.Show("Количество должно быть больше нуля.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ItemUnitPrice < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var material = Materials.FirstOrDefault(item => item.MaterialId == SelectedMaterialId);
            if (material == null)
            {
                return;
            }

            var existingItem = DraftItems.FirstOrDefault(item => item.MaterialId == SelectedMaterialId);
            if (existingItem == null)
            {
                DraftItems.Add(new PurchaseItemDraft
                {
                    MaterialId = material.MaterialId,
                    MaterialName = material.Name,
                    UnitName = material.MeasurementUnit != null ? material.MeasurementUnit.ShortName : string.Empty,
                    Quantity = ItemQuantity,
                    UnitPrice = ItemUnitPrice
                });
            }
            else
            {
                existingItem.Quantity += ItemQuantity;
                existingItem.UnitPrice = ItemUnitPrice;
                DraftItems = new ObservableCollection<PurchaseItemDraft>(DraftItems.ToList());
            }

            ItemQuantity = 1;
            ItemUnitPrice = 0;
            OnPropertyChanged(nameof(DraftTotal));
        }

        private void RemoveItem()
        {
            if (SelectedDraftItem == null)
            {
                return;
            }

            DraftItems.Remove(SelectedDraftItem);
            SelectedDraftItem = null;
            OnPropertyChanged(nameof(DraftTotal));
        }

        private void SavePurchase()
        {
            if (SelectedSupplierId <= 0)
            {
                MessageBox.Show("Выберите поставщика.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DraftItems == null || !DraftItems.Any())
            {
                MessageBox.Show("Добавьте хотя бы одну позицию поставки.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var purchase = new Purchase
                {
                    SupplierId = SelectedSupplierId,
                    PurchaseDate = PurchaseDate,
                    DocumentNumber = DocumentNumber,
                    Notes = Notes
                };

                var purchaseItems = DraftItems.Select(item => new PurchaseItem
                {
                    MaterialId = item.MaterialId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList();

                _purchaseRepository.CreatePurchase(purchase, purchaseItems);

                LoadData();
                CreateNewPurchase();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить поставку.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
