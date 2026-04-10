using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Models;
public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public int TabNumber { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public List<Salary> Salaries { get; set; } = new();
}
