using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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

#region group join
//var query = context.Departments
//    .GroupJoin(context.Employees,
//               department => department.Id,
//               employee => employee.dept_Id,
//               (department, employees) => new
//               {
//                   Department = department,
//                   Employee = employees
//               })
//    .ToList();

//foreach (var item in query)
//{
//    Console.WriteLine($"{item.Department.Id} - {item.Department.Name}");
//    foreach (var item1 in item.Employee)
//    {
//        Console.WriteLine($"  Employee: {item1.Name}");  // Assuming Employee has a Name property
//    }
//}
//var result = (from dept in context.Departments
//             join emps in context.Employees
//             on dept.Id equals emps.dept_Id
//          into groupEmps
//          where groupEmps.Count() > 0
//             select new
//             {
//                 Employees = groupEmps,
//                   Department = dept
//             }).ToList();



//foreach (var item in result)
//{
//    Console.WriteLine($"{item.Department.Id} - {item.Department.Name}");
//    foreach (var item1 in item.Employees)
//    {
//        Console.WriteLine($"  Employee: {item1.Name}");  // Assuming Employee has a Name property
//    }
//}

//var result = (from dept in context.Departments
//              join emp in context.Employees on dept.Id equals emp.dept_Id
//                    into groupsEmp
//              select new
//              {
//                  Employees= groupsEmp,
//                  dept
//              }
//            ).ToList();

//foreach (var item in result)
//{
//    Console.WriteLine($"{item.dept.Id} - {item.dept.Name}");
//    foreach (var item1 in item.Employees)
//    {
//        Console.WriteLine($"  Employee: {item1.Name}");  // Assuming Employee has a Name property
//    }
//}
//into x
//where x.Employees.count() >= 1
//select new
//{
//    Employees = x,
//    Department = x.Department
//};

#endregion

#region Left join
//var result = context.Departments.GroupJoin(context.Employees,
//         department => department.Id,
//               employee => employee.dept_Id,
//               (department, employees) => new
//               {
//                   Department = department,
//                   Employees = employees
//               }).SelectMany(x => x.Employees.DefaultIfEmpty(), (x, Employee) => new
//               {
//                  Name= Employee.Name !=null ? Employee.Name : "No Employee",
//                 deptName=  x.Department.Name,
//                 deptId=  x.Department.Id
//               });


//foreach (var item in result)
//{
//    Console.WriteLine($"  {item.deptId}=>  {item.deptName}  , {item.Name}");  // Assuming Employee has a Name property
//}

//var result = (from dept in context.Departments
//              join emp in context.Employees on dept.Id equals emp.dept_Id
//            into groupsEmp
//              select new
//              {
//                  departements = dept,
//                  employees = groupsEmp.DefaultIfEmpty(),
//              } into flattenEmployees
//              from employee in flattenEmployees.employees
//              select new
//              {
//                  Name = employee.Name != null ? employee.Name : "No Employee",
//                  deptId = flattenEmployees.departements.Id,
//                  deptName = flattenEmployees.departements.Name
//              }

//           ).ToList();





//foreach (var item in result)
//{
//    Console.WriteLine($"  {item.deptId}=>  {item.deptName}  , {item.Name}");  // Assuming Employee has a Name property
//}

#endregion
#region rigth join
//var result = (from emp in context.Employees
//              join dept in context.Departments.DefaultIfEmpty() on emp.dept_Id equals dept.Id
//            into groupsDept
//              select new
//              {
//                emp,
//                  groupsDept
//              }

//              into flattenEmployees
//              from dept in flattenEmployees.groupsDept
//              select new
//              {
//                  Name = flattenEmployees.emp.Name != null ? flattenEmployees.emp.Name : "No Employee",
//                  deptId = dept.Id,
//                  deptName = dept.Name
//              }

//           ).ToList();
//foreach (var item in result)
//{
//    Console.WriteLine($"  {item.deptId}=>  {item.deptName}  , {item.Name}");  // Assuming Employee has a Name property
//}
#endregion
#region cross join

//var result = from dept in context.Departments
//              from  emp in context.Employees    
//              select new
//                     {
//                          empName = emp.Name,
//deptName = dept.Name

//                     };


//var result = context.Employees.SelectMany(emp => context.Departments, (emp, dept) => new 
//{
//    empName = emp.Name,
//     deptName = dept.Name
//});
//foreach (var item in result)
//    Console.WriteLine($"{item.empName}=>  {item.deptName}");
   
#endregion