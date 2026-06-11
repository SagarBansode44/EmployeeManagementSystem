using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService:IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public List<Employee> GetAll(string? search, int page,int pageSize)
        {
            return _repository.GetAll(search, page,pageSize);
        }

        public Employee GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Employee employee)
        {
            _repository.Add(employee);
        }


        public void Update(Employee employee)
        {
            _repository.Update(employee);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}
