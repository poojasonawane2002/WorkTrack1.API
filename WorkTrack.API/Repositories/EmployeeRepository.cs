
using Microsoft.EntityFrameworkCore;
using WorkTrack.API.Data;
using WorkTrack.API.Interfaces;
using WorkTrack.API.Models;

namespace WorkTrack.API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly WorkTrackDbContext _context;

        public EmployeeRepository(WorkTrackDbContext context)
        {
            _context = context;
        }

        public List<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        public Employee? GetById(int id)
        {
            return _context.Employees
                .FirstOrDefault(e => e.Id == id);
        }

        public void Add(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var employee = GetById(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }

        public void Update(Employee employee)
        {
            var existingEmployee = GetById(employee.Id);

            if (existingEmployee != null)
            {
                existingEmployee.Name = employee.Name;
                existingEmployee.Email = employee.Email;
                existingEmployee.Department = employee.Department;
                existingEmployee.Salary = employee.Salary;

                _context.SaveChanges();
            }
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Employee employee)
        {
            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();
        }

        public IEnumerable<Employee> GetEmployeesUsingIEnumerable()
        {
            IEnumerable<Employee> employees = _context.Employees.ToList();

            return employees;
        }

        public IQueryable<Employee> GetEmployeesUsingIQueryable()
        {
            IQueryable<Employee> employees = _context.Employees;

            return employees;
        }

        public List<Employee> GetEmployeesBySalary()
        {
            return _context.Employees
                .Where(e => e.Salary > 40000)
                .ToList();
        }

        public object GetEmployeeNameAndEmail()
        {
            var employees = _context.Employees
                .Select(e => new
                {
                    e.Name,
                    e.Email
                })
                .ToList();

            return employees;
        }

        public Employee? GetEmployeeByName(string name)
        {
            return _context.Employees
                .FirstOrDefault(e => e.Name == name);
        }

        public Employee? GetEmployeeByEmail(string email)
        {
            return _context.Employees
                .SingleOrDefault(e => e.Email == email);
        }

        public bool EmployeeExists(string email)
        {
            return _context.Employees
                .Any(e => e.Email == email);
        }

        public bool EmployeeExistss(string email)
        {
            return _context.Employees
                .Any(e => e.Email == email);
        }

        public int GetEmployeeCount()
        {
            return _context.Employees.Count();
        }

        public int GetEmployeeCountByDepartment(string department)
        {
            return _context.Employees
                .Count(e => e.Department == department);
        }

        public List<Employee> GetEmployeesOrderByName()
        {
            return _context.Employees
                .OrderBy(e => e.Name)
                .ToList();
        }

        public List<Employee> GetEmployeesOrderByNameDescending()
        {
            return _context.Employees
                .OrderByDescending(e => e.Name)
                .ToList();
        }


        public async Task<bool> EmployeeExistsAsync(string email)
        {
            return await _context.Employees
                .AnyAsync(e => e.Email == email);
        }


        public async Task<bool> EmployeeExistsAsync(string email, int employeeId)
        {
            return await _context.Employees
                .AnyAsync(e => e.Email == email && e.Id != employeeId);
        }
    }
}
