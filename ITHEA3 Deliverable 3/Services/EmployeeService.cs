using System.Collections.Generic;
using System.Linq;
using ITHEA3_Deliverable_3.Models;

namespace ITHEA3_Deliverable_3.Services
{
    public class EmployeeService
    {
        private readonly List<Employee> _employees = new List<Employee>();
        private int _nextId = 1;

        public EmployeeService()
        {
            
            _employees.Add(new Employee { EmployeeID = _nextId++, FullName = "Mohale Serote", EmailAddress = "mmserote18@gmail.com", JobTitle = "Developer", Department = "IT" });
            _employees.Add(new Employee { EmployeeID = _nextId++, FullName = "Kaelo Serote", EmailAddress = "kmserote12@gmail.com", JobTitle = "Manager", Department = "HR" });
        }

        public List<Employee> GetAll()
        {
            return _employees;
        }

        public Employee GetById(int id)
        {
            return _employees.FirstOrDefault(e => e.EmployeeID == id);
        }

        public void Add(Employee employee)
        {
            employee.EmployeeID = _nextId++;
            _employees.Add(employee);
        }

        public void Update(Employee employee)
        {
            var existing = GetById(employee.EmployeeID);
            if (existing != null)
            {
                existing.FullName = employee.FullName;
                existing.EmailAddress = employee.EmailAddress;
                existing.JobTitle = employee.JobTitle;
                existing.Department = employee.Department;
            }
        }

        public void Delete(int id)
        {
            var employee = GetById(id);
            if (employee != null)

            { _employees.Remove(employee); }
            
        }
    }
}
