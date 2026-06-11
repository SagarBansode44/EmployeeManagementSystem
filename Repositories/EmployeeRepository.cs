using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Employee> GetAll(string? search, int page, int pageSize)
        {
            IQueryable<Employee> query = _context.employees;

            if(!string.IsNullOrEmpty(search))
            {
                query=query.Where(x=>x.Name.Contains(search));
            }

            return query.OrderBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            //IQueryable<Employee> query = _context.employees;
            //if (!string.IsNullOrEmpty(search))
            //{
            //    query = query.Where(x => x.Name.Contains(search));
            //}
            //return query.ToList();
            // return _context.employees.ToList(search);
        }

        public Employee GetById(int id)
        {
            return _context.employees.SingleOrDefault(x => x.Id == id);
        }

        public void Add(Employee employee)
        {
            _context.employees.Add(employee);
            _context.SaveChanges();
        }

        public void Update(Employee employee)
        {
            _context.employees.Update(employee);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var emp = _context.employees.Find(id);

            if (emp != null)
            {
                _context.employees.Remove(emp);
                _context.SaveChanges();
            }
        }
    }
}
