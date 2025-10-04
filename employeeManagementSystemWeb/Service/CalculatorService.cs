using employeeManagementSystemWeb.Controllers;
using employeeManagementSystemWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static employeeManagementSystemWeb.Delegates.CalculationDelegates;

namespace employeeManagementSystemWeb.Service
{
    public class CalculatorService : ICalculatorService
    {
        private readonly IHolidayService _holidayService;
        private readonly CalculateWorkingDaysDelegate _calculatorDelegate;

        public CalculatorService()
        {
            _holidayService = new HolidayService();

            // assign delegate to default implementation 
            _calculatorDelegate = DefaultCalculate;
        }

        // Main method called by controller
        public WorkingDaysResult CalculateWorkingDays(DateTime startDate, DateTime endDate)
        {
            return _calculatorDelegate(startDate, endDate);
        }

        // default implementation
        private WorkingDaysResult DefaultCalculate(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate) throw new ArgumentException("Start date cannot be after end date."); // Checking start date and end date 
            if (startDate.DayOfWeek == DayOfWeek.Saturday || startDate.DayOfWeek == DayOfWeek.Sunday) // Checking sunday and satureday
                throw new ArgumentException("Start date must be a weekday (not Saturday or Sunday).");

            // use holiday service 
            var holidays = _holidayService.GetHolidayDatesBetween(startDate, endDate).Select(d => d.Date).ToHashSet();

            int totalDays = (endDate.Date - startDate.Date).Days + 1;
            int excludedWeekends = 0;
            int excludedHolidays = 0;
            int workingDays = 0;

            for (var d = startDate.Date; d <= endDate.Date; d = d.AddDays(1))
            {
                //Condition to check weekends and holidays
                if (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)
                {
                    excludedWeekends++;
                    continue;
                }

                if (holidays.Contains(d))
                {
                    excludedHolidays++;
                    continue;
                }

                workingDays++;
            }
            // Prepare result
            

            return new WorkingDaysResult
            {
                TotalDays = totalDays,
                ExcludedWeekends = excludedWeekends,
                ExcludedHolidays = excludedHolidays,
                WorkingDays = workingDays
            };
        }
    }
}