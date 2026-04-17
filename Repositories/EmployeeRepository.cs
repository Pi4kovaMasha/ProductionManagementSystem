using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>
    {
        public List<Employee> GetActiveEmployees()
        {
            using (var context = CreateContext())
            {
                return context.Employee
                    .Include(item => item.Department)
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.FullName)
                    .ToList();
            }
        }

        public void SoftDelete(int employeeId)
        {
            using (var context = CreateContext())
            {
                var employee = context.Employee.Find(employeeId);
                if (employee == null)
                {
                    return;
                }

                employee.IsActive = false;
                context.SaveChanges();
            }
        }
    }
}
