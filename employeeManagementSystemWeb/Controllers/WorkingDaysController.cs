using System;
using System.Web.Mvc;
using employeeManagementSystemWeb.Models;

namespace employeeManagementSystemWeb.Controllers
{
    public class WorkingDaysController : Controller
    {
        //// Redirect Index to Calculate (optional)
        //public ActionResult Index()
        //{
        //    return RedirectToAction("Calculate");
        //}

        // GET: /WorkingDays/Calculate
        [HttpGet]
        public ActionResult Calculate()
        {
            // Employee-only access
            if (Session["Role"]?.ToString() != "Employee")
                return RedirectToAction("EIndex", "WorkingDays");

            return View("Calculate"); // explicitly use Calculate.cshtml
        }

        // POST: /WorkingDays/Calculate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Calculate(DateTime startDate, DateTime endDate)
        {
            if (Session["Role"]?.ToString() != "Employee")
                return RedirectToAction("Index", "Employee");

            if (endDate < startDate)
            {
                ViewBag.Error = "End date must be after start date.";
                return View("Calculate");
            }

            int totalDays = 0;
            // Count total days excluding weekends

            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    totalDays++;
            }

            //  Prepare result model
            var result = new WorkingDaysResult
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalDays = totalDays
            };

            return View("Result", result);
        }
    }
}
