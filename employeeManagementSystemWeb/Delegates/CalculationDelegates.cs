using employeeManagementSystemWeb.Controllers;
using employeeManagementSystemWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace employeeManagementSystemWeb.Delegates
{
    public class CalculationDelegates
    {
        public delegate WorkingDaysResult CalculateWorkingDaysDelegate(DateTime start, DateTime end);
    }
}