using Microsoft.EntityFrameworkCore;
using Session3_ORM.Context;
using Session3_ORM.Models;

DBContext context = new DBContext();
//Department[] deptArr = 
//{
//    new Department { Name = "PR2", DateOfCreation = DateTime.Now, Serial = 2 }
//};
//context.AddRange(deptArr);
//context.SaveChanges();

//using file approach
//CompanyDbContextSeed.DataSeeding(context);
#region Lazy Loading
//var emp = context.Employees.FirstOrDefault(x => x.Id == 1);
//if (emp is not null)
//{
//    Console.WriteLine($"{emp.Id} ,{emp.Name}");
//  var dep = context.Departments.FirstOrDefault(x => x.Id == emp.dept_Id);
//  Console.WriteLine(dep.Name);
//}
#endregion
#region eager Loading

//    var emp = context.Employees.Include(x=>x.department).ThenInclude(x=>x.Employees).FirstOrDefault(x => x.Id == 1);
//if(emp is not null)
//Console.WriteLine($"{emp.Id} ,{emp.Name},{emp.department?.Name}");
#endregion
#region explicit loading
//var emp = context.Employees.FirstOrDefault(x => x.Id == 1);
//if (emp is not null)
//{
//context.Entry(emp).Reference(x => x.department).Load();
//  Console.WriteLine($"{emp.Id} ,{emp.Name},{emp.department?.Name}");
//var dep = context.Departments.FirstOrDefault(x => x.Id == 10);
//context.Entry(dep).Collection(x => x.Employees).Load();
//foreach (var item in dep.Employees)
//{
//    Console.WriteLine(item.Id);
//}
//}
#endregion

#region join
//var query = (from employee in context.Employees.AsNoTracking()
//             join department in context.Departments.AsNoTracking()
//             on employee.dept_Id equals department.Id
//             where department.Name == "HR"
//             select new
//             {
//                 EmployeeName = employee.Name,
//                 DepartmentName = department.Name
//             }).ToList();
//var query = context.Employees.Join(
//            context.Departments,
//            employee => employee.dept_Id,
//            department => department.Id,
//            (employee, department) => new
//            {
//                EmployeeName = employee.Name,
//                DepartmentName = department.Name
//            }).Where(x=>x.DepartmentName=="HR").ToList();

//foreach (var item in query)
//{
//    Console.WriteLine($"Employee: {item.EmployeeName}, Department: {item.DepartmentName}");
//}
#endregion