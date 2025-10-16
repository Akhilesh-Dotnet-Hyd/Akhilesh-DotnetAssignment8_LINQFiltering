using DotnetAssignment8_LINQFiltering;
using System.Linq;

List<Employee> employees = new List<Employee>
{
    new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 60000, DepartmentId = 1 },
    new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 80000, DepartmentId = 2 },
    new Employee { Id = 3, Name = "Charlie", Department = "Finance", Salary = 75000, DepartmentId = 3 },
    new Employee { Id = 4, Name = "David", Department = "IT", Salary = 90000, DepartmentId = 2 },
    new Employee { Id = 5, Name = "Alice", Department = "HR", Salary = 65000, DepartmentId = 1 },
    new Employee { Id = 6, Name = "Eve", Department = "HR", Salary = 62000, DepartmentId = 1 }
};
List<Department> departments = new List<Department>
{
    new Department { DepartmentId = 1, DepartmentName = "HR" },
    new Department { DepartmentId = 2, DepartmentName = "IT" },
    new Department { DepartmentId = 3, DepartmentName = "Finance" }
};


Console.WriteLine("Employees with salary more than 60000");
Console.WriteLine(string.Join("\n", employees.Where(e => e.Salary > 60000).Select(e => $"{e.Name} {e.Salary}")));
Console.WriteLine("====================================");


Console.WriteLine("Selecting Employees with Name and Salary");
Console.WriteLine(string.Join("\n", employees.Select(e => $"{e.Name}: {e.Salary}")));
Console.WriteLine("====================================");


Console.WriteLine("Sorting Employees by Name");
Console.WriteLine(string.Join("\n", employees.OrderBy(e => e.Name).Select(e => $"{e.Name}: {e.Salary}")));
Console.WriteLine("====================================");


Console.WriteLine("Sorting Employees by Salary Descending");
Console.WriteLine(string.Join("\n", employees.OrderByDescending(e => e.Salary).Select(e => $"{e.Name}: {e.Salary}")));
Console.WriteLine("====================================");


Console.WriteLine("Employees-GroupBy");
foreach (var group in employees.GroupBy(e => e.Department))
{
    Console.WriteLine($"Department: {group.Key}");
    Console.WriteLine(string.Join("\n", group.Select(e => $"{e.Name}: {e.Salary}")));
}
Console.WriteLine("====================================");


Console.WriteLine("Employees with Department Names (Join):");
var employeeDepartmentJoin = employees.Join(
    departments,
    e => e.DepartmentId,
    d => d.DepartmentId,
    (e, d) => new { e.Name, DepartmentName = d.DepartmentName, e.Salary }
);
Console.WriteLine(string.Join("\n", employeeDepartmentJoin.Select(ed => $"{ed.Name}: {ed.DepartmentName}, Salary: {ed.Salary}")));
Console.WriteLine("====================================");


Console.WriteLine("Distinct Employee Names");
Console.WriteLine(string.Join("\n", employees.Select(e => e.Name).Distinct()));
Console.WriteLine("====================================");


Console.WriteLine("Pagination");
Console.WriteLine("Employees 2 and 3");
Console.WriteLine(string.Join("\n", employees.Select(e=>e.Name).Skip(2).Take(2)));