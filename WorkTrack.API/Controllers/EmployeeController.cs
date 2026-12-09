using Microsoft.AspNetCore.Mvc;
using WorkTrack.API.DTOs;
using WorkTrack.API.DTOs.Employee;
using WorkTrack.API.Interfaces;
using WorkTrack.API.Models;
using WorkTrack.API.Repositories;
using AutoMapper;

namespace WorkTrack.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;

        public EmployeeController(
            IEmployeeRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // GET: api/Employee
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = _repository.GetAll();
            return Ok(employees);
        }

        // GET: api/Employee/1
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _repository.GetById(id);

            if (employee == null)
                return NotFound(new { message = "Employee not found" });

            return Ok(employee);
        }

        // POST: api/Employee
        [HttpPost]
        public IActionResult CreateEmployee(Employee employee)
        {
            _repository.Add(employee);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.Id },
                employee);
        }

        // PUT: api/Employee/1
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            var existingEmployee = _repository.GetById(id);

            if (existingEmployee == null)
                return NotFound();

            employee.Id = id;
            _repository.Update(employee);

            return Ok(employee);
        }

        // DELETE: api/Employee/1
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _repository.GetById(id);

            if (employee == null)
                return NotFound();

            _repository.Delete(id);

            return Ok("Employee deleted successfully");
        }


        [HttpPost("async")]
        public async Task<IActionResult> CreateEmployeeAsync(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            await _repository.AddAsync(employee);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.Id },
                employee);
        }


        [HttpGet("async")]
        public async Task<IActionResult> GetAllAsync()
        {
            var employees = await _repository.GetAllAsync();

            return Ok(employees);
        }

        [HttpGet("async/{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }



            return Ok(employee);
        }

        [HttpPut("async/{id}")]
        public async Task<IActionResult> UpdateAsync(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest("Employee ID mismatch");
            }

            var existingEmployee = await _repository.GetByIdAsync(id);

            if (existingEmployee == null)
            {
                return NotFound("Employee not found");
            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            existingEmployee.Department = employee.Department;
            existingEmployee.Salary = employee.Salary;

            await _repository.UpdateAsync(existingEmployee);

            return Ok(existingEmployee);
        }

        [HttpDelete("async/{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            await _repository.DeleteAsync(employee);

            return Ok("Employee deleted successfully");
        }

        // GET: api/Employee/linq/ienumerable
        [HttpGet("linq/ienumerable")]
        public IActionResult GetEmployeesUsingIEnumerable()
        {
            var employees = _repository.GetEmployeesUsingIEnumerable();

            return Ok(employees);
        }


        // GET: api/Employee/linq/iqueryable
        [HttpGet("linq/iqueryable")]
        public IActionResult GetEmployeesUsingIQueryable()
        {
            var employees = _repository.GetEmployeesUsingIQueryable();

            return Ok(employees);
        }

        [HttpGet("salary-filter")]
        public IActionResult GetEmployeesBySalary()
        {
            var employees = _repository.GetEmployeesBySalary();

            return Ok(employees);
        }

        [HttpGet("name-email")]
        public IActionResult GetEmployeeNameAndEmail()
        {
            var employees = _repository.GetEmployeeNameAndEmail();

            return Ok(employees);
        }

        [HttpGet("search-by-name")]
        public IActionResult GetEmployeeByName(string name)
        {
            var employee = _repository.GetEmployeeByName(name);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            return Ok(employee);
        }

        [HttpGet("search-by-email")]
        public IActionResult GetEmployeeByEmail(string email)
        {
            var employee = _repository.GetEmployeeByEmail(email);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            return Ok(employee);
        }

        [HttpGet("exists")]
        public IActionResult EmployeeExists(string email)
        {
            bool exists = _repository.EmployeeExists(email);

            return Ok(exists);
        }

        [HttpGet("count")]
        public IActionResult GetEmployeeCount()
        {
            int count = _repository.GetEmployeeCount();

            return Ok(count);
        }

        [HttpGet("count-by-department")]
        public IActionResult GetEmployeeCountByDepartment(string department)
        {
            int count = _repository.GetEmployeeCountByDepartment(department);

            return Ok(count);
        }

        [HttpGet("order-by-name")]
        public IActionResult GetEmployeesOrderByName()
        {
            var employees = _repository.GetEmployeesOrderByName();

            return Ok(employees);
        }

        [HttpGet("order-by-name-desc")]
        public IActionResult GetEmployeesOrderByNameDescending()
        {
            var employees = _repository.GetEmployeesOrderByNameDescending();

            return Ok(employees);
        }

        // GET: api/Employee/dto
        [HttpGet("dto")]
        public IActionResult GetAllEmployeesWithDTO()
        {
            var employees = _repository.GetAll();

            var employeeDtos = employees.Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email
            }).ToList();

            return Ok(employeeDtos);
        }

        // GET: api/Employee/dto/1
        [HttpGet("dto/{id}")]
        public IActionResult GetEmployeeDTOById(int id)
        {
            var employee = _repository.GetById(id);

            if (employee == null)
                return NotFound();



            var employeeDto = new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email
            };

            return Ok(employeeDto);
        }

        // POST: api/Employee/dto

        [HttpPost("dto")]
        public async Task<IActionResult> CreateEmployeeWithDTO(CreateEmployeeDto dto)
        {
            if (await _repository.EmployeeExistsAsync(dto.Email))
            {
                return BadRequest("Email already exists.");
            }

            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            await _repository.AddAsync(employee);

            var employeeDto = new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email
            };

            return CreatedAtAction(
                nameof(GetEmployeeDTOById),
                new { id = employee.Id },
                employeeDto);
        }


        [HttpPut("dto/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            var employee = _repository.GetById(id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            if (await _repository.EmployeeExistsAsync(dto.Email, id))
            {
                return BadRequest("Email already exists for another employee.");
            }

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Department = dto.Department;
            employee.Salary = dto.Salary;

            _repository.Update(employee);

            return Ok(employee);
        }

        [HttpPost("automapper")]
        public IActionResult CreateEmployeeUsingAutoMapper(CreateEmployeeDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);

            _repository.Add(employee);

            return Ok(employee);
        }

        [HttpGet("automapper/{id}")]
        public IActionResult GetEmployeeUsingAutoMapper(int id)
        {
            var employee = _repository.GetById(id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            var response = _mapper.Map<EmployeeResponseDto>(employee);

            return Ok(response);
        }

        [HttpPut("automapper/{id}")]
        public IActionResult UpdateEmployeeUsingAutoMapper(
    int id, UpdateEmployeeDto dto)
        {
            var employee = _repository.GetById(id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }


            _mapper.Map(dto, employee);

            _repository.Update(employee);

            var response = _mapper.Map<EmployeeResponseDto>(employee);

            return Ok(response);
        }


    }
}