using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProductionManagementSystem.Commands;
using ProductionManagementSystem.Repositories;

namespace ProductionManagementSystem.ViewModels
{
    public class SuppliersViewModel : BaseViewModel
    {
        private readonly SupplierRepository _supplierRepository;
        private ObservableCollection<Supplier> _suppliers;
        private Supplier _selectedSupplier;
        private Supplier _editableSupplier;

        public SuppliersViewModel()
        {
            _supplierRepository = new SupplierRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewCommand = new RelayCommand(parameter => CreateNewSupplier());
            SaveCommand = new RelayCommand(parameter => SaveSupplier());
            DeleteCommand = new RelayCommand(parameter => DeleteSupplier(), parameter => SelectedSupplier != null && SelectedSupplier.SupplierId > 0);

            LoadData();
            CreateNewSupplier();
        }

        public ObservableCollection<Supplier> Suppliers
        {
            get { return _suppliers; }
            set { SetProperty(ref _suppliers, value); }
        }

        public Supplier SelectedSupplier
        {
            get { return _selectedSupplier; }
            set
            {
                if (SetProperty(ref _selectedSupplier, value) && value != null)
                {
                    EditableSupplier = CloneSupplier(value);
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public Supplier EditableSupplier
        {
            get { return _editableSupplier; }
            set { SetProperty(ref _editableSupplier, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand DeleteCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedSupplierId = SelectedSupplier != null ? SelectedSupplier.SupplierId : 0;

                Suppliers = new ObservableCollection<Supplier>(_supplierRepository.GetSuppliers());

                if (selectedSupplierId > 0)
                {
                    SelectedSupplier = Suppliers.FirstOrDefault(item => item.SupplierId == selectedSupplierId);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить поставщиков.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewSupplier()
        {
            EditableSupplier = new Supplier();
            SelectedSupplier = null;
        }

        private void SaveSupplier()
        {
            if (EditableSupplier == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableSupplier.Name))
            {
                MessageBox.Show("Введите название поставщика.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var supplier = CloneSupplier(EditableSupplier);
                var supplierId = supplier.SupplierId;

                if (supplier.SupplierId == 0)
                {
                    _supplierRepository.Add(supplier);
                    supplierId = supplier.SupplierId;
                }
                else
                {
                    _supplierRepository.Update(supplier);
                }

                LoadData();
                SelectedSupplier = Suppliers.FirstOrDefault(item => item.SupplierId == supplierId);
                if (SelectedSupplier == null)
                {
                    CreateNewSupplier();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить поставщика.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteSupplier()
        {
            if (SelectedSupplier == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранного поставщика?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _supplierRepository.DeleteById(SelectedSupplier.SupplierId);
                LoadData();
                CreateNewSupplier();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить поставщика.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static Supplier CloneSupplier(Supplier source)
        {
            if (source == null)
            {
                return null;
            }

            return new Supplier
            {
                SupplierId = source.SupplierId,
                Name = source.Name,
                ContactPerson = source.ContactPerson,
                Phone = source.Phone,
                Email = source.Email,
                Address = source.Address
            };
        }
    }
}
