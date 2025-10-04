using System;
using System.Linq;
using System.Web.Mvc;

namespace employeeManagementSystemWeb.Controllers
{
    
        public class WorkingDaysResult
        {
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }

            public int TotalDays { get; set; }          
            public int ExcludedWeekends { get; set; }  
            public int ExcludedHolidays { get; set; }  
            public int WorkingDays { get; set; }        
        }
    }

