using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProductionManagementSystem.Commands;
using ProductionManagementSystem.Repositories;

namespace ProductionManagementSystem.ViewModels
{
    public class MaterialsViewModel : BaseViewModel
    {
        private readonly MaterialRepository _materialRepository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Material> _materials;
        private ObservableCollection<MeasurementUnit> _measurementUnits;
        private Material _selectedMaterial;
        private Material _editableMaterial;

        public MaterialsViewModel()
        {
            _materialRepository = new MaterialRepository();
            _lookupRepository = new LookupRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewCommand = new RelayCommand(parameter => CreateNewMaterial());
            SaveCommand = new RelayCommand(parameter => SaveMaterial());
            DeleteCommand = new RelayCommand(parameter => DeleteMaterial(), parameter => SelectedMaterial != null && SelectedMaterial.MaterialId > 0);

            LoadData();
            CreateNewMaterial();
        }

        public ObservableCollection<Material> Materials
        {
            get { return _materials; }
            set { SetProperty(ref _materials, value); }
        }

        public ObservableCollection<MeasurementUnit> MeasurementUnits
        {
            get { return _measurementUnits; }
            set { SetProperty(ref _measurementUnits, value); }
        }

        public Material SelectedMaterial
        {
            get { return _selectedMaterial; }
            set
            {
                if (SetProperty(ref _selectedMaterial, value) && value != null)
                {
                    EditableMaterial = CloneMaterial(value);
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public Material EditableMaterial
        {
            get { return _editableMaterial; }
            set { SetProperty(ref _editableMaterial, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand DeleteCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedId = SelectedMaterial != null ? SelectedMaterial.MaterialId : 0;

                MeasurementUnits = new ObservableCollection<MeasurementUnit>(_lookupRepository.GetMeasurementUnits());
                Materials = new ObservableCollection<Material>(_materialRepository.GetActiveMaterials());

                if (selectedId > 0)
                {
                    SelectedMaterial = Materials.FirstOrDefault(item => item.MaterialId == selectedId);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить материалы.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewMaterial()
        {
            EditableMaterial = new Material
            {
                MeasurementUnitId = MeasurementUnits != null && MeasurementUnits.Any() ? MeasurementUnits.First().MeasurementUnitId : 0,
                MinimumStockQuantity = 0,
                CurrentStockQuantity = 0,
                LastPurchasePrice = 0,
                IsActive = true
            };
            SelectedMaterial = null;
        }

        private void SaveMaterial()
        {
            if (EditableMaterial == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableMaterial.Name))
            {
                MessageBox.Show("Введите наименование материала.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditableMaterial.MeasurementUnitId <= 0)
            {
                MessageBox.Show("Выберите единицу измерения.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var material = CloneMaterial(EditableMaterial);
                var materialId = material.MaterialId;

                if (material.MaterialId == 0)
                {
                    material.IsActive = true;
                    _materialRepository.Add(material);
                    materialId = material.MaterialId;
                }
                else
                {
                    _materialRepository.Update(material);
                }

                LoadData();
                SelectedMaterial = Materials.FirstOrDefault(item => item.MaterialId == materialId);
                if (SelectedMaterial == null)
                {
                    CreateNewMaterial();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить материал.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteMaterial()
        {
            if (SelectedMaterial == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранный материал?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _materialRepository.SoftDelete(SelectedMaterial.MaterialId);
                LoadData();
                CreateNewMaterial();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить материал.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static Material CloneMaterial(Material source)
        {
            if (source == null)
            {
                return null;
            }

            return new Material
            {
                MaterialId = source.MaterialId,
                Name = source.Name,
                MeasurementUnitId = source.MeasurementUnitId,
                MinimumStockQuantity = source.MinimumStockQuantity,
                CurrentStockQuantity = source.CurrentStockQuantity,
                LastPurchasePrice = source.LastPurchasePrice,
                IsActive = source.IsActive
            };
        }
    }
}
