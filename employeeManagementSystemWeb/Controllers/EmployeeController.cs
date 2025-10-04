using employeeManagementSystemWeb.Models;
using employeeManagementSystemWeb.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace employeeManagementSystemWeb.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _service = new EmployeeService();

        // GET: /Employee
        public ActionResult Index()
        {
            var list = _service.GetAll();
            return View(list); // views/Employee/Index.cshtml (scaffolded)
        }

        // GET: /Employee/Create (web)
        public ActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Employee model)
        {
            if (!ModelState.IsValid) return View(model);
            _service.Create(model);
            return RedirectToAction("Index");
        }

        // GET: /Employee/Edit/5
        public ActionResult Edit(int id)
        {
            var e = _service.Get(id);
            if (e == null) return HttpNotFound();
            return View(e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        // POST: /Employee/Edit/5
        public ActionResult Edit(Employee model)
        {
            if (!ModelState.IsValid) return View(model);
            _service.Update(model);
            return RedirectToAction("Index");
        }

        // GET: /Employee/Delete/5
        public ActionResult Delete(int id)
        {
            var e = _service.Get(id);
            if (e == null) return HttpNotFound();
            return View(e);
        }

        // POST: /Employee/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }

        // --- JSON API endpoints for AJAX / Postman ---

        // GET: /Employee/GetAllJson
        public JsonResult GetAllJson()
        {
            var list = _service.GetAll();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // GET: /Employee/GetJson/5
        public JsonResult GetJson(int id)
        {
            var e = _service.Get(id);
            return Json(e, JsonRequestBehavior.AllowGet);
        }

        // POST: /Employee/AddJson
        [HttpPost]
        public JsonResult AddJson(Employee employee)
        {
            _service.Create(employee);
            return Json(new { success = true });
        }

        // POST: /Employee/UpdateJson
        [HttpPost]
        public JsonResult UpdateJson(Employee employee)
        {
            _service.Update(employee);
            return Json(new { success = true });
        }

        // POST: /Employee/DeleteJson/5
        [HttpPost]
        public JsonResult DeleteJson(int id)
        {
            _service.Delete(id);
            return Json(new { success = true });
        }
    }
}