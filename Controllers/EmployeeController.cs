using AutoMapper;
using EmployeeManagementSystem.DTOs;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        private readonly IMapper _mapper;

        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(IEmployeeService employeeService, IMapper mapper, ILogger<EmployeeController> logger)
        {
            _employeeService = employeeService;

            _mapper = mapper;

            _logger = logger;
        }

        [Authorize]

        [HttpGet]

        public IActionResult GetEmployees(string? search, int page=1,int pageSize=5)
        {
            //throw new Exception("Test Error");
            var employees = _employeeService.GetAll(search, page, pageSize);

            _logger.LogInformation("Employee API called");
            if (employees == null)
            {
                _logger.LogError("Employee not found");
                throw new Exception("Employee not found");
                
            }
            return Ok(employees);
        }

        [HttpGet("{id}")]

        public IActionResult GetEmployeeById(int id)
        {
            var employee= _employeeService.GetById(id);

            if (employee == null)
            {
                return NotFound();
            }

            var employeeDto = _mapper.Map<EmployeeDto>(employee);

            //var dto = new EmployeeDto
            //{
            //    Name = employee.Name,
            //    Email = employee.Email,
            //    Department = employee.Department
            //};

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(employeeDto);
        }

        [HttpPost]

        public IActionResult AddEmployees(Employee employee)
        {
            _employeeService.Add(employee);
            _logger.LogInformation("Employee Added");
            return Ok(employee);
        }

        [HttpPost("Create")]
        public IActionResult Create(EmployeeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok();
        }

        [HttpPut("{id}")]

        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            if (id != employee.Id) {
            return BadRequest();
            }
            _employeeService.Update(employee);
            _logger.LogInformation("Employee Updated");
            return Ok("Employee Updated");
        }

        [Authorize(Roles = "Admin")]

        [HttpDelete("{id}")]

        public IActionResult DeleteEmployees(int id)
        {
            _employeeService.Delete(id);
            _logger.LogInformation("Employee Deleted");
            return Ok("Employee Deleted");
        }
    }
}
