using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProductionManagementSystem.Commands;
using ProductionManagementSystem.Repositories;

namespace ProductionManagementSystem.ViewModels
{
    public class EmployeesViewModel : BaseViewModel
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<Department> _departments;
        private Employee _selectedEmployee;
        private Employee _editableEmployee;

        public EmployeesViewModel()
        {
            _employeeRepository = new EmployeeRepository();
            _lookupRepository = new LookupRepository();

            RefreshCommand = new RelayCommand(parameter => LoadData());
            NewCommand = new RelayCommand(parameter => CreateNewEmployee());
            SaveCommand = new RelayCommand(parameter => SaveEmployee());
            DeleteCommand = new RelayCommand(parameter => DeleteEmployee(), parameter => SelectedEmployee != null && SelectedEmployee.EmployeeId > 0);

            LoadData();
            CreateNewEmployee();
        }

        public ObservableCollection<Employee> Employees
        {
            get { return _employees; }
            set { SetProperty(ref _employees, value); }
        }

        public ObservableCollection<Department> Departments
        {
            get { return _departments; }
            set { SetProperty(ref _departments, value); }
        }

        public Employee SelectedEmployee
        {
            get { return _selectedEmployee; }
            set
            {
                if (SetProperty(ref _selectedEmployee, value) && value != null)
                {
                    EditableEmployee = CloneEmployee(value);
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public Employee EditableEmployee
        {
            get { return _editableEmployee; }
            set { SetProperty(ref _editableEmployee, value); }
        }

        public ICommand RefreshCommand { get; private set; }

        public ICommand NewCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand DeleteCommand { get; private set; }

        private void LoadData()
        {
            try
            {
                var selectedEmployeeId = SelectedEmployee != null ? SelectedEmployee.EmployeeId : 0;

                Departments = new ObservableCollection<Department>(_lookupRepository.GetDepartments());
                Employees = new ObservableCollection<Employee>(_employeeRepository.GetActiveEmployees());

                if (selectedEmployeeId > 0)
                {
                    SelectedEmployee = Employees.FirstOrDefault(item => item.EmployeeId == selectedEmployeeId);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось загрузить сотрудников.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewEmployee()
        {
            EditableEmployee = new Employee
            {
                DepartmentId = Departments != null && Departments.Any() ? Departments.First().DepartmentId : 0,
                Rate = 0,
                HireDate = DateTime.Today,
                IsActive = true
            };
            SelectedEmployee = null;
        }

        private void SaveEmployee()
        {
            if (EditableEmployee == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableEmployee.FullName))
            {
                MessageBox.Show("Введите ФИО сотрудника.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableEmployee.PositionTitle))
            {
                MessageBox.Show("Введите должность сотрудника.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditableEmployee.DepartmentId <= 0)
            {
                MessageBox.Show("Выберите отдел.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var employee = CloneEmployee(EditableEmployee);
                var employeeId = employee.EmployeeId;

                if (employee.EmployeeId == 0)
                {
                    employee.IsActive = true;
                    _employeeRepository.Add(employee);
                    employeeId = employee.EmployeeId;
                }
                else
                {
                    _employeeRepository.Update(employee);
                }

                LoadData();
                SelectedEmployee = Employees.FirstOrDefault(item => item.EmployeeId == employeeId);
                if (SelectedEmployee == null)
                {
                    CreateNewEmployee();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось сохранить сотрудника.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteEmployee()
        {
            if (SelectedEmployee == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранного сотрудника?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _employeeRepository.SoftDelete(SelectedEmployee.EmployeeId);
                LoadData();
                CreateNewEmployee();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось удалить сотрудника.\n" + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static Employee CloneEmployee(Employee source)
        {
            if (source == null)
            {
                return null;
            }

            return new Employee
            {
                EmployeeId = source.EmployeeId,
                FullName = source.FullName,
                PositionTitle = source.PositionTitle,
                DepartmentId = source.DepartmentId,
                Rate = source.Rate,
                HireDate = source.HireDate,
                IsActive = source.IsActive
            };
        }
    }
}
