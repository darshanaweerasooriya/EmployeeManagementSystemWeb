using employeeManagementSystemWeb.Models;
using employeeManagementSystemWeb.Repositories.Interfaces;
using employeeManagementSystemWeb.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Service
{
    public class HolidayService : IHolidayService
    {
        private readonly IHolidayRepository _repo;

        public HolidayService()
        {
            _repo = new HolidayRepository();
        }

        public IEnumerable<Holiday> GetAll() => _repo.GetAll();
        public void Create(Holiday holiday) => _repo.Add(holiday);
        public void Delete(int id) => _repo.Delete(id);
        public IEnumerable<DateTime> GetHolidayDatesBetween(DateTime from, DateTime to) => _repo.GetHolidayDatesBetween(from, to);
    }
}