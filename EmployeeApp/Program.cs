using EmployeeApp.Data;
using EmployeeApp.Models;
using Microsoft.EntityFrameworkCore;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

using (ApplicationContext db = new ApplicationContext())
{
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

 
    if (!db.Departments.Any())
    {
        // создаю отделы
        var itDept = new Department { Name = "IT Отдел" };
        var hrDept = new Department { Name = "Бухгалтерия" };
        db.Departments.AddRange(itDept, hrDept);
        db.SaveChanges();

        // создаю сотрудников
        var emp1 = new Employee { FullName = "Иванов Иван", TabNumber = 101, DepartmentId = itDept.Id };
        var emp2 = new Employee { FullName = "Петров Петр", TabNumber = 102, DepartmentId = itDept.Id };
        var emp3 = new Employee { FullName = "Сидоров Сидор", TabNumber = 103, DepartmentId = itDept.Id };
        var emp4 = new Employee { FullName = "Анна Смирнова", TabNumber = 201, DepartmentId = hrDept.Id };
        var emp5 = new Employee { FullName = "Елена Кузнецова", TabNumber = 202, DepartmentId = hrDept.Id };
        var emp6 = new Employee { FullName = "Ольга Попова", TabNumber = 203, DepartmentId = hrDept.Id };

        db.Employees.AddRange(emp1, emp2, emp3, emp4, emp5, emp6);
        db.SaveChanges();

        // создаю выплаты
        var random = new Random();
        var allEmployees = new List<Employee> { emp1, emp2, emp3, emp4, emp5, emp6 };

        foreach (var emp in allEmployees)
        {
            db.Salaries.Add(new Salary { Amount = random.Next(50000, 70000), Date = DateTime.Now.AddMonths(-1), EmployeeId = emp.Id });
            db.Salaries.Add(new Salary { Amount = random.Next(10000, 30000), Date = DateTime.Now, EmployeeId = emp.Id });
        }

        db.SaveChanges();
        Console.WriteLine(">>> База успешно наполнена: 2 отдела, 6 сотрудников, 12 выплат.");
    }

    Console.WriteLine("\n--- СПИСОК СОТРУДНИКОВ ---");
    var employees = db.Employees.Include(e => e.Department).ToList();
    foreach (var e in employees)
    {
        Console.WriteLine($"{e.FullName} | Отдел: {e.Department.Name} | Таб. №: {e.TabNumber}");
    }

        var report = db.Departments
        .Select(d => new
        {
            DeptName = d.Name,
            Count = d.Employees.Count,
            TotalCash = d.Employees.SelectMany(e => e.Salaries).Sum(s => s.Amount)
        })
        .ToList();

    Console.WriteLine("\n--- ИТОГОВЫЙ ОТЧЕТ (АГРЕГАЦИЯ) ---");
    foreach (var item in report)
    {
        Console.WriteLine($"Отдел: {item.DeptName}");
        Console.WriteLine($"  Всего сотрудников: {item.Count}");
        Console.WriteLine($"  Выплачено всего: {item.TotalCash:N2} руб.");
        Console.WriteLine("----------------------------------");
    }
    // меняю данные - повышаю зп первому сотруднику
    var firstSalary = db.Salaries.FirstOrDefault();
    if (firstSalary != null)
    {
        firstSalary.Amount += 5000; // добавляю премию 5000
        db.SaveChanges();
        Console.WriteLine("\n>>> ДАННЫЕ ОБНОВЛЕНЫ: Первая выплата в базе увеличена на 5000.");
    }

    // удаляю последнего сотрудника (проверяю)
    var lastEmployee = db.Employees.OrderBy(e => e.Id).LastOrDefault();
    if (lastEmployee != null)
    {
        db.Employees.Remove(lastEmployee);
        db.SaveChanges();
        Console.WriteLine($">>> ДАННЫЕ УДАЛЕНЫ: Сотрудник {lastEmployee.FullName} удален из базы.");
    }
}

Console.WriteLine("\nГотово! Нажми любую клавишу для выхода...");
Console.ReadKey();
