using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Repositories
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll(string? search, int page,int pageSize);

        Employee GetById(int id);

        void Add(Employee employee);

        void Update(Employee employee);

        void Delete(int id);
    }
}
