using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProductionManagementSystem.Commands;
using ProductionManagementSystem.Repositories;

namespace ProductionManagementSystem.ViewModels
{
    public class AssignmentsViewModel : BaseViewModel
    {
        private readonly OrderAssignmentRepository _orderAssignmentRepository;
        private readonly ProductionOrderRepository _productionOrderRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly EquipmentRepository _equipmentRepository;
        private ObservableCollection<OrderAssignment> _assignments;
        private ObservableCollection<ProductionOrder> _orders;
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<Equipment> _equipmentItems;
        private OrderAssignment _selectedAssignment;
        private int _editingAssignmentId;
        private int _selectedOrderId;
        private int? _selectedEmployeeId;
        private int? _selectedEquipmentId;
        private DateTime _assignedFrom;
        private DateTime? _assignedTo;
        private string _assignmentNotes;

        public AssignmentsViewModel()
        {
            _orderAssignmentRepository = new OrderAssignmentRepository();
            _productionOrderRepository = new ProductionOrderRepository();
            _employeeRepository = new EmployeeRepository();
            _equipmentRepository = new EquipmentRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewCommand = new RelayCommand(parameter => CreateNewAssignment());
            SaveCommand = new RelayCommand(parameter => SaveAssignment());
            DeleteCommand = new RelayCommand(parameter => DeleteAssignment(), parameter => SelectedAssignment != null && SelectedAssignment.OrderAssignmentId > 0);

            LoadData();
            CreateNewAssignment();
        }

        public ObservableCollection<OrderAssignment> Assignments
        {
            get { return _assignments; }
            set { SetProperty(ref _assignments, value); }
        }

        public ObservableCollection<ProductionOrder> Orders
        {
            get { return _orders; }
            set { SetProperty(ref _orders, value); }
        }

        public ObservableCollection<Employee> Employees
        {
            get { return _employees; }
            set { SetProperty(ref _employees, value); }
        }

        public ObservableCollection<Equipment> EquipmentItems
        {
            get { return _equipmentItems; }
            set { SetProperty(ref _equipmentItems, value); }
        }

        public OrderAssignment SelectedAssignment
        {
            get { return _selectedAssignment; }
            set
            {
                if (SetProperty(ref _selectedAssignment, value) && value != null)
                {
                    EditingAssignmentId = value.OrderAssignmentId;
                    SelectedOrderId = value.ProductionOrderId;
                    SelectedEmployeeId = value.EmployeeId;
                    SelectedEquipmentId = value.EquipmentId;
                    AssignedFrom = value.AssignedFrom;
                    AssignedTo = value.AssignedTo;
                    AssignmentNotes = value.Notes;
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public int EditingAssignmentId
        {
            get { return _editingAssignmentId; }
            set { SetProperty(ref _editingAssignmentId, value); }
        }

        public int SelectedOrderId
        {
            get { return _selectedOrderId; }
            set { SetProperty(ref _selectedOrderId, value); }
        }

        public int? SelectedEmployeeId
        {
            get { return _selectedEmployeeId; }
            set { SetProperty(ref _selectedEmployeeId, value); }
        }

        public int? SelectedEquipmentId
        {
            get { return _selectedEquipmentId; }
            set { SetProperty(ref _selectedEquipmentId, value); }
        }

        public DateTime AssignedFrom
        {
            get { return _assignedFrom; }
            set { SetProperty(ref _assignedFrom, value); }
        }

        public DateTime? AssignedTo
        {
            get { return _assignedTo; }
            set { SetProperty(ref _assignedTo, value); }
        }

        public string AssignmentNotes
        {
            get { return _assignmentNotes; }
            set { SetProperty(ref _assignmentNotes, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand DeleteCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedAssignmentId = SelectedAssignment != null ? SelectedAssignment.OrderAssignmentId : 0;

                Orders = new ObservableCollection<ProductionOrder>(_productionOrderRepository.GetOrders());
                Employees = new ObservableCollection<Employee>(_employeeRepository.GetActiveEmployees());
                EquipmentItems = new ObservableCollection<Equipment>(_equipmentRepository.GetEquipment());
                Assignments = new ObservableCollection<OrderAssignment>(_orderAssignmentRepository.GetAssignments());

                if (selectedAssignmentId > 0)
                {
                    SelectedAssignment = Assignments.FirstOrDefault(item => item.OrderAssignmentId == selectedAssignmentId);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить назначения.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewAssignment()
        {
            EditingAssignmentId = 0;
            SelectedOrderId = Orders != null && Orders.Any() ? Orders.First().ProductionOrderId : 0;
            SelectedEmployeeId = null;
            SelectedEquipmentId = null;
            AssignedFrom = DateTime.Today;
            AssignedTo = null;
            AssignmentNotes = string.Empty;
            SelectedAssignment = null;
        }

        private void SaveAssignment()
        {
            if (SelectedOrderId <= 0)
            {
                MessageBox.Show("Выберите производственный заказ.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!SelectedEmployeeId.HasValue && !SelectedEquipmentId.HasValue)
            {
                MessageBox.Show("Выберите сотрудника или оборудование.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var assignment = new OrderAssignment
                {
                    OrderAssignmentId = EditingAssignmentId,
                    ProductionOrderId = SelectedOrderId,
                    EmployeeId = SelectedEmployeeId,
                    EquipmentId = SelectedEquipmentId,
                    AssignedFrom = AssignedFrom,
                    AssignedTo = AssignedTo,
                    Notes = AssignmentNotes
                };

                var assignmentId = assignment.OrderAssignmentId;
                if (assignment.OrderAssignmentId == 0)
                {
                    _orderAssignmentRepository.Add(assignment);
                    assignmentId = assignment.OrderAssignmentId;
                }
                else
                {
                    _orderAssignmentRepository.Update(assignment);
                }

                LoadData();
                SelectedAssignment = Assignments.FirstOrDefault(item => item.OrderAssignmentId == assignmentId);
                if (SelectedAssignment == null)
                {
                    CreateNewAssignment();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить назначение.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteAssignment()
        {
            if (SelectedAssignment == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранное назначение?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _orderAssignmentRepository.DeleteById(SelectedAssignment.OrderAssignmentId);
                LoadData();
                CreateNewAssignment();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить назначение.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
