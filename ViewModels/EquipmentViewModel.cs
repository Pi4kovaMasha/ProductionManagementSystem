using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProductionManagementSystem.Commands;
using ProductionManagementSystem.Repositories;

namespace ProductionManagementSystem.ViewModels
{
    public class EquipmentViewModel : BaseViewModel
    {
        private readonly EquipmentRepository _equipmentRepository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Equipment> _equipmentItems;
        private ObservableCollection<EquipmentStatus> _equipmentStatuses;
        private Equipment _selectedEquipment;
        private Equipment _editableEquipment;

        public EquipmentViewModel()
        {
            _equipmentRepository = new EquipmentRepository();
            _lookupRepository = new LookupRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewCommand = new RelayCommand(parameter => CreateNewEquipment());
            SaveCommand = new RelayCommand(parameter => SaveEquipment());
            DeleteCommand = new RelayCommand(parameter => DeleteEquipment(), parameter => SelectedEquipment != null && SelectedEquipment.EquipmentId > 0);

            LoadData();
            CreateNewEquipment();
        }

        public ObservableCollection<Equipment> EquipmentItems
        {
            get { return _equipmentItems; }
            set { SetProperty(ref _equipmentItems, value); }
        }

        public ObservableCollection<EquipmentStatus> EquipmentStatuses
        {
            get { return _equipmentStatuses; }
            set { SetProperty(ref _equipmentStatuses, value); }
        }

        public Equipment SelectedEquipment
        {
            get { return _selectedEquipment; }
            set
            {
                if (SetProperty(ref _selectedEquipment, value) && value != null)
                {
                    EditableEquipment = CloneEquipment(value);
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public Equipment EditableEquipment
        {
            get { return _editableEquipment; }
            set { SetProperty(ref _editableEquipment, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand DeleteCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedEquipmentId = SelectedEquipment != null ? SelectedEquipment.EquipmentId : 0;

                EquipmentStatuses = new ObservableCollection<EquipmentStatus>(_lookupRepository.GetEquipmentStatuses());
                EquipmentItems = new ObservableCollection<Equipment>(_equipmentRepository.GetEquipment());

                if (selectedEquipmentId > 0)
                {
                    SelectedEquipment = EquipmentItems.FirstOrDefault(item => item.EquipmentId == selectedEquipmentId);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить оборудование.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewEquipment()
        {
            EditableEquipment = new Equipment
            {
                EquipmentStatusId = EquipmentStatuses != null && EquipmentStatuses.Any() ? EquipmentStatuses.First().EquipmentStatusId : 0
            };
            SelectedEquipment = null;
        }

        private void SaveEquipment()
        {
            if (EditableEquipment == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableEquipment.Name))
            {
                MessageBox.Show("Введите наименование оборудования.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableEquipment.InventoryNumber))
            {
                MessageBox.Show("Введите инвентарный номер.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditableEquipment.EquipmentStatusId <= 0)
            {
                MessageBox.Show("Выберите статус оборудования.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var equipment = CloneEquipment(EditableEquipment);
                var equipmentId = equipment.EquipmentId;

                if (equipment.EquipmentId == 0)
                {
                    _equipmentRepository.Add(equipment);
                    equipmentId = equipment.EquipmentId;
                }
                else
                {
                    _equipmentRepository.Update(equipment);
                }

                LoadData();
                SelectedEquipment = EquipmentItems.FirstOrDefault(item => item.EquipmentId == equipmentId);
                if (SelectedEquipment == null)
                {
                    CreateNewEquipment();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить оборудование.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteEquipment()
        {
            if (SelectedEquipment == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранное оборудование?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _equipmentRepository.DeleteById(SelectedEquipment.EquipmentId);
                LoadData();
                CreateNewEquipment();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить оборудование.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static Equipment CloneEquipment(Equipment source)
        {
            if (source == null)
            {
                return null;
            }

            return new Equipment
            {
                EquipmentId = source.EquipmentId,
                Name = source.Name,
                InventoryNumber = source.InventoryNumber,
                EquipmentStatusId = source.EquipmentStatusId,
                Notes = source.Notes
            };
        }
    }
}
