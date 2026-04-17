using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class LookupRepository
    {
        public List<MeasurementUnit> GetMeasurementUnits()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.MeasurementUnit
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<Supplier> GetSuppliers()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Supplier
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<Customer> GetCustomers()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Customer
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<Product> GetProducts()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Product
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<Material> GetMaterials()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Material
                    .Include(item => item.MeasurementUnit)
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<Department> GetDepartments()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Department
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<ProductionOrderStatus> GetProductionOrderStatuses()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.ProductionOrderStatus
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<EquipmentStatus> GetEquipmentStatuses()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.EquipmentStatus
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<Employee> GetEmployees()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Employee
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.FullName)
                    .ToList();
            }
        }

        public List<Equipment> GetEquipment()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.Equipment
                    .OrderBy(item => item.Name)
                    .ToList();
            }
        }

        public List<ProductionOrder> GetProductionOrders()
        {
            using (var context = DbContextFactory.Create())
            {
                return context.ProductionOrder
                    .OrderByDescending(item => item.StartDate)
                    .ToList();
            }
        }
    }
}
