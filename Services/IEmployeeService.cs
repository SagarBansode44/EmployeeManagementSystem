using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public interface IEmployeeService
    {
        List<Employee> GetAll(string? search, int page,int pageSize);
        Employee GetById(int id);
        void Add(Employee employee) ;

        void Update(Employee employee);

        void Delete(int id);
    }
}
