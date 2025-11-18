using EmployeeCoreApp.Models;
using EmployeeCoreApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeCoreApp.Controllers
{
    public class EmployeeController : Controller
    {
        static List<Employee> allEmployees = new List<Employee>();
        static List<Department> allDepartments = new List<Department>()
        {
            new Department(){ DepartmentID=1, DepartmentName="HR"},
            new Department(){ DepartmentID=2, DepartmentName="IT"},
            new Department(){ DepartmentID=3, DepartmentName="Finance"},
            new Department(){ DepartmentID=4, DepartmentName="Marketing"},
        };

        public EmployeeController()
        {
            if (!allEmployees.Any())
            {
                allEmployees.Add(new Employee
                {
                    ID = 1,
                    EmployeeName = "Oscar Lopez",
                    HourlyWage = 20.00m,
                    Department = allDepartments.Single(d => d.DepartmentID == 2)
                });
            }
        }

        public IActionResult AllEmployee()
        {
            return View(allEmployees);
        }

        public IActionResult AddAnEmployee()
        {
            var departments = allDepartments;

            var vm = new EmployeeAddViewModel
            {
                DepartmentList = new SelectList(departments, "DepartmentID", "DepartmentName")
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult AddAnEmployee(EmployeeAddViewModel vm)
        {
            var department = allDepartments
                                    .SingleOrDefault(d => d.DepartmentID == vm.DepartmentID);

            int nextId = allEmployees.Any() ? allEmployees.Max(e => e.ID) + 1 : 1;
            vm.Employee.ID = nextId;

            vm.Employee.Department = department;

            allEmployees.Add(vm.Employee);

            return RedirectToAction("AllEmployee");
        }
    }
}