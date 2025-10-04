using employeeManagementSystemWeb.Models;
using employeeManagementSystemWeb.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Repositories
{
    // Uses EF-generated context: employeeDBEntities
    public class EmployeeRepository : IEmployeeRepository
    {
        public IEnumerable<Employee> GetAll()
        {
            using (var db = new employeeDBEntities1())
            {
                return db.Employees.AsNoTracking().ToList();
            }
        }

        public Employee GetById(int id)
        {
            using (var db = new employeeDBEntities1())
            {
                return db.Employees.Find(id);
            }
        }

        public void Add(Employee employee)
        {
            using (var db = new employeeDBEntities1())
            {
                db.Employees.Add(employee);
                db.SaveChanges();
            }
        }

        public void Update(Employee employee)
        {
            using (var db = new employeeDBEntities1())
            {
                db.Entry(employee).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var db = new employeeDBEntities1())
            {
                var ent = db.Employees.Find(id);
                if (ent != null)
                {
                    db.Employees.Remove(ent);
                    db.SaveChanges();
                }
            }
        }
    }
}