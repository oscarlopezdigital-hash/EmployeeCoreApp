namespace EmployeeCoreApp.Models
{
    public class Employee
    {
        public int ID { get; set; }
        public string? EmployeeName { get; set; }
        public decimal HourlyWage { get; set; }
        public Department? Department{ get; set; }
        public int DepartmentID { get; set; }
    }
}
