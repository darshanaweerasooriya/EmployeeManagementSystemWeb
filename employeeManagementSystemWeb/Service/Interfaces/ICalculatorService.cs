using employeeManagementSystemWeb.Controllers;
using employeeManagementSystemWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Service
{
    public interface ICalculatorService
    {
        WorkingDaysResult CalculateWorkingDays(DateTime startDate, DateTime endDate);
    }
}