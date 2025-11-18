using EmployeeCoreApp.Data;
using EmployeeCoreApp.Models;
using EmployeeCoreApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeCoreApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeContext _context;

        public EmployeeController(EmployeeContext context)
        {
            _context = context;
        }

        // 1. Listar todos los empleados (Read)
        public async Task<IActionResult> AllEmployee()
        {
            var employees = await _context.Employees
                                          .Include(e => e.Department)
                                          .ToListAsync();

            return View(employees);
        }

        // 2. Mostrar el formulario para añadir un empleado (Create - GET)
        public async Task<IActionResult> AddAnEmployee()
        {
            var departments = await _context.Departments.ToListAsync();

            var vm = new EmployeeAddViewModel
            {
                DepartmentList = new SelectList(departments, "DepartmentID", "DepartmentName")
            };

            return View(vm);
        }

        // 3. Procesar el formulario para añadir un empleado (Create - POST)
        [HttpPost]
        public async Task<IActionResult> AddAnEmployee(EmployeeAddViewModel vm)
        {
            var department = await _context.Departments
                                           .SingleOrDefaultAsync(d => d.DepartmentID == vm.DepartmentID);

            vm.Employee.Department = department;
            vm.Employee.DepartmentID = vm.DepartmentID;

            _context.Employees.Add(vm.Employee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(AllEmployee));
        }

        // 4. Mostrar el formulario para editar un empleado (Update - GET)
        public async Task<IActionResult> EditEmployee(int id)
        {
            var employeeToEdit = await _context.Employees
                                               .Include(e => e.Department)
                                               .SingleOrDefaultAsync(e => e.ID == id);

            if (employeeToEdit == null)
            {
                return NotFound();
            }

            var departments = await _context.Departments.ToListAsync();

            var vm = new EmployeeAddViewModel
            {
                Employee = employeeToEdit,
                DepartmentID = employeeToEdit.DepartmentID,
                DepartmentList = new SelectList(departments, "DepartmentID", "DepartmentName")
            };

            return View(vm);
        }

        // 5. Procesar el formulario de edición (Update - POST)
        [HttpPost]
        public async Task<IActionResult> EditEmployee(EmployeeAddViewModel vm)
        {
            var existingEmployee = await _context.Employees.FindAsync(vm.Employee.ID);

            if (existingEmployee == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                                           .SingleOrDefaultAsync(d => d.DepartmentID == vm.DepartmentID);

            existingEmployee.EmployeeName = vm.Employee.EmployeeName;
            existingEmployee.HourlyWage = vm.Employee.HourlyWage;
            existingEmployee.Department = department;
            existingEmployee.DepartmentID = vm.DepartmentID;

            _context.Employees.Update(existingEmployee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(AllEmployee));
        }

        // 6. Eliminar un empleado (Delete)
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employeeToRemove = await _context.Employees.FindAsync(id);

            if (employeeToRemove != null)
            {
                _context.Employees.Remove(employeeToRemove);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(AllEmployee));
        }
    }
}