using employeeManagementSystemWeb.Models;
using employeeManagementSystemWeb.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Repositories
{
    public class HolidayRepository : IHolidayRepository
    {
        public IEnumerable<Holiday> GetAll()
        {
            using (var db = new employeeDBEntities1())
            {
                return db.Holidays.AsNoTracking().OrderBy(h => h.HolidayDate).ToList();
            }
        }

        public IEnumerable<DateTime> GetHolidayDatesBetween(DateTime from, DateTime to)
        {
            using (var db = new employeeDBEntities1())
            {
                // Truncate time to be safe
                var q = db.Holidays
                          .Where(h => DbFunctions.TruncateTime(h.HolidayDate) >= DbFunctions.TruncateTime(from)
                                   && DbFunctions.TruncateTime(h.HolidayDate) <= DbFunctions.TruncateTime(to))
                          .Select(h => DbFunctions.TruncateTime(h.HolidayDate).Value);
                return q.ToList();
            }
        }

        // Add a new holiday
        public void Add(Holiday holiday)
        {
            using (var db = new employeeDBEntities1())
            {
                db.Holidays.Add(holiday);
                db.SaveChanges();
            }
        }

        // Delete a holiday by ID
        public void Delete(int id)
        {
            using (var db = new employeeDBEntities1())
            {
                var ent = db.Holidays.Find(id);
                if (ent != null)
                {
                    db.Holidays.Remove(ent);
                    db.SaveChanges();
                }
            }
        }
    }
}