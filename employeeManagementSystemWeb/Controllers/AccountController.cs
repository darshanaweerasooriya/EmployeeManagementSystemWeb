using System.Linq;
using System.Web.Mvc;
using employeeManagementSystemWeb.Models;

namespace employeeManagementSystemWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly employeeDBEntities1 _context = new employeeDBEntities1();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            // 1️⃣ Admin hardcoded login
            if (email == "admin" && password == "admin123")
            {
                Session["Role"] = "Admin";
                return RedirectToAction("Index", "Employee"); // Admin dashboard
            }

            // 2️⃣ Employee login from database
            var user = _context.Employees
                        .FirstOrDefault(e => e.Email == email && e.Password == password); // Make sure you have a Password column

            if (user != null)
            {
                Session["Role"] = "Employee";
                Session["EmployeeId"] = user.Id;
                return RedirectToAction("Profile", "Account"); // Employee dashboard/profile
            }

            ViewBag.Error = "Invalid email or password!";
            return View();
        }

        // GET: /Account/Profile
        public ActionResult Profile()
        {
            if (Session["Role"]?.ToString() != "Employee")
                return RedirectToAction("Login");

            int id = (int)Session["EmployeeId"];
            var employee = _context.Employees.Find(id);
            return View(employee);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
