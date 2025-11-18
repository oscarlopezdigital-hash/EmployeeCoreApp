using EmployeeCoreApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeCoreApp.ViewModels
{
    public class EmployeeAddViewModel
    {
        public Employee Employee { get; set; } = new Employee();
        public int DepartmentID { get; set; }
        public SelectList? DepartmentList { get; set; }
    }
}
