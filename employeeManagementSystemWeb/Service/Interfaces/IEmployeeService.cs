using employeeManagementSystemWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Service
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetAll();
        Employee Get(int id);
        void Create(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}