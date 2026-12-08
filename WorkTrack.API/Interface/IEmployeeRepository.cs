using WorkTrack.API.Models;

namespace WorkTrack.API.Interfaces
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();

        Employee? GetById(int id);

        void Add(Employee employee);

        void Delete(int id);

        void Update(Employee employee);

        Task AddAsync(Employee employee);

        Task<List<Employee>> GetAllAsync();

        Task<Employee?> GetByIdAsync(int id);

        Task UpdateAsync(Employee employee);

        Task DeleteAsync(Employee employee);

        IEnumerable<Employee> GetEmployeesUsingIEnumerable();

        IQueryable<Employee> GetEmployeesUsingIQueryable();

        List<Employee> GetEmployeesBySalary();

        object GetEmployeeNameAndEmail();

        Employee? GetEmployeeByName(string name);

        Employee? GetEmployeeByEmail(string email);

        bool EmployeeExists(string email);

        int GetEmployeeCount();

        int GetEmployeeCountByDepartment(string department);

        List<Employee> GetEmployeesOrderByName();

        List<Employee> GetEmployeesOrderByNameDescending();


        Task<bool> EmployeeExistsAsync(string email);

        Task<bool> EmployeeExistsAsync(string email, int employeeId);

    }
}