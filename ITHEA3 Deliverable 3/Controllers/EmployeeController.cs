using Microsoft.AspNetCore.Mvc;
using ITHEA3_Deliverable_3.Services;
using ITHEA3_Deliverable_3.Models;
using Microsoft.AspNetCore.Http;

namespace ITHEA3_Deliverable_3.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

          private bool IsAuthenticated() => HttpContext.Session.GetString("admin") != null;

        public IActionResult Index()
        {
          if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            var employees = _employeeService.GetAll();
                return View(employees);
        }

        public IActionResult Create()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
       public IActionResult Create(Employee employee)
        {
            if (!IsAuthenticated())
              return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                _employeeService.Add(employee);
                return RedirectToAction(nameof(Index));
            }
           return View(employee);
        }

       public IActionResult Edit(int id)
        {
           if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            var employee = _employeeService.GetById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee employee)
        {
          if (!IsAuthenticated())
               return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                _employeeService.Update(employee);
              return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        public IActionResult Delete(int id)
        {
            if (!IsAuthenticated())
               return RedirectToAction("Login", "Auth");

            var employee = _employeeService.GetById(id);
            if (employee == null)
            {
             return NotFound();
            }
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int employeeID)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            _employeeService.Delete(employeeID);
            return RedirectToAction(nameof(Index));
        }
    }
}
