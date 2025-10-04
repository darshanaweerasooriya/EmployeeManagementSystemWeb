using employeeManagementSystemWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Service
{
    public interface IHolidayService
    {
        IEnumerable<Holiday> GetAll();
        void Create(Holiday holiday);
        void Delete(int id);
        IEnumerable<DateTime> GetHolidayDatesBetween(DateTime from, DateTime to);
    }
}