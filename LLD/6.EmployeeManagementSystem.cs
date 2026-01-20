using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementSystem
{
    // =========================
    // DOMAIN ENTITIES
    // =========================
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfJoining { get; set; }
        public int DepartmentId { get; set; }
        public int RoleId { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } // Admin, HR, Employee
    }

    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }

    // =========================
    // DTOs
    // =========================

    public class CreateEmployeeRequest
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public int DepartmentId { get; set; }
        public int RoleId { get; set; }
        public decimal Salary { get; set; }
    }

    // =========================
    // REPOSITORY LAYER
    // =========================

    public interface IEmployeeRepository
    {
        void Add(Employee employee);
        Employee GetById(int employeeId);
        List<Employee> GetAll();
        void Update(Employee employee);
        void Delete(int employeeId);
    }

    // In-memory repository for simplicity
    public class EmployeeRepository : IEmployeeRepository
    {
        private static readonly List<Employee> _employees = new();
        private static int _idCounter = 1;

        public void Add(Employee employee)
        {
            employee.EmployeeId = _idCounter++;
            employee.EmployeeCode = $"EMP{employee.EmployeeId:000}";
            _employees.Add(employee);
        }

        public Employee GetById(int employeeId)
        {
            return _employees.FirstOrDefault(e => e.EmployeeId == employeeId && e.IsActive);
        }

        public List<Employee> GetAll()
        {
            return _employees.Where(e => e.IsActive).ToList();
        }

        public void Update(Employee employee)
        {
            var existing = GetById(employee.EmployeeId);
            if (existing == null) return;

            existing.FullName = employee.FullName;
            existing.Email = employee.Email;
            existing.DepartmentId = employee.DepartmentId;
            existing.RoleId = employee.RoleId;
            existing.Salary = employee.Salary;
        }

        public void Delete(int employeeId)
        {
            var employee = GetById(employeeId);
            if (employee != null)
            {
                employee.IsActive = false; // Soft delete
            }
        }
    }

    // =========================
    // SERVICE LAYER
    // =========================

    public interface IEmployeeService
    {
        void CreateEmployee(CreateEmployeeRequest request);
        Employee GetEmployee(int id);
        List<Employee> GetAllEmployees();
        void DeleteEmployee(int id);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public void CreateEmployee(CreateEmployeeRequest request)
        {
            var employee = new Employee
            {
                FullName = request.FullName,
                Email = request.Email,
                DepartmentId = request.DepartmentId,
                RoleId = request.RoleId,
                Salary = request.Salary,
                DateOfJoining = DateTime.UtcNow,
                IsActive = true
            };

            _repository.Add(employee);
        }

        public Employee GetEmployee(int id)
        {
            return _repository.GetById(id);
        }

        public List<Employee> GetAllEmployees()
        {
            return _repository.GetAll();
        }

        public void DeleteEmployee(int id)
        {
            _repository.Delete(id);
        }
    }

    // =========================
    // CONTROLLER / ENTRY POINT
    // =========================

    class Program
    {
        static void Main2323(string[] args)
        {
            IEmployeeRepository repository = new EmployeeRepository();
            IEmployeeService service = new EmployeeService(repository);

            // Create Employee
            service.CreateEmployee(new CreateEmployeeRequest
            {
                FullName = "Raghav Sharma",
                Email = "raghav@example.com",
                DepartmentId = 1,
                RoleId = 2,
                Salary = 75000
            });

            // Fetch Employees
            var employees = service.GetAllEmployees();
            Console.WriteLine("Employees List:");
            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.EmployeeCode} - {emp.FullName} - {emp.Email}");
            }

            // Delete Employee
            service.DeleteEmployee(1);
        }
    }
}
