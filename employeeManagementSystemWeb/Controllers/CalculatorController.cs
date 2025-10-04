using employeeManagementSystemWeb.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace employeeManagementSystemWeb.Controllers
{
    public class CalculatorController : Controller
    {
        private readonly CalculatorService _service = new CalculatorService();

        // GET: /Calculator
        public ActionResult Index()
        {
            return View();
        }

        // POST: /Calculator
        [HttpPost]
        public ActionResult Index(DateTime startDate, DateTime endDate)
        {
            try
            {
                var result = _service.CalculateWorkingDays(startDate, endDate);
                return View("Result", result);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View();
            }
        }

        // Optional JSON endpoint (AJAX)
        [HttpPost]
        public JsonResult CalculateJson(DateTime startDate, DateTime endDate)
        {
            try
            {
                var result = _service.CalculateWorkingDays(startDate, endDate);
                return Json(result);
            }
            catch (ArgumentException ex)
            {
                Response.StatusCode = 400;
                return Json(new { error = ex.Message });
            }
        }
    }
}