using employeeManagementSystemWeb.Models;
using employeeManagementSystemWeb.Repositories.Interfaces;
using employeeManagementSystemWeb.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        // You can replace this with DI later. For now constructor creates repo.
        public EmployeeService()
        {
            _repo = new EmployeeRepository();
        }

        public IEnumerable<Employee> GetAll() => _repo.GetAll();
        public Employee Get(int id) => _repo.GetById(id);
        public void Create(Employee employee) => _repo.Add(employee);
        public void Update(Employee employee) => _repo.Update(employee);
        public void Delete(int id) => _repo.Delete(id);
    }
}