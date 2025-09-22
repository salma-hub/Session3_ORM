
using InhertanceMapping.Models;
using Session3_ORM.Context;
using System;

using (var context = new DBContext())
{
    #region TPT
    // Create instances of FullTimeEmp and PartTimeEmployee
    //FullTimeEmp FullTimeEmployee = new FullTimeEmp()
    //{
    //    Name = "John Doe",
    //    salary = 60000,
    //    startdate = DateOnly.FromDateTime(DateTime.Now),
    //    Address = "123 Main St",
    //    Age = 30
    //};

    //PartTimeEmp parttimeEmployee = new PartTimeEmp()
    //{
    //    Name = "Jane Smith",
    //    HourlyRate = 20,
    //    hourWorks = 120,
    //    Address = "456 Elm St",
    //    Age = 25
    //};

    // Add both employees to the context (using the Employees DbSet for TPH mapping)
    //context.Employees.Add(FullTimeEmployee);
    //context.Employees.Add(parttimeEmployee);
    //context.fullTimeEmps.Add(FullTimeEmployee);
    //context.partTimeEmps.Add(parttimeEmployee);
    // Save changes to the database
    // context.SaveChanges();
    //    var result = context.fullTimeEmps.FirstOrDefault();
    //    if(result is not null)
    //        Console.WriteLine($"{result.Id}=> {result.Name}");
    #endregion
    #region TPH
    // Create instances of FullTimeEmp and PartTimeEmployee
    //FullTimeEmp FullTimeEmployee = new FullTimeEmp()
    //{
    //    Name = "John Doe",
    //    salary = 60000,
    //    startdate = DateOnly.FromDateTime(DateTime.Now),
    //    Address = "123 Main St",
    //    Age = 30
    //};

    //PartTimeEmp parttimeEmployee = new PartTimeEmp()
    //{
    //    Name = "Jane Smith",
    //    HourlyRate = 20,
    //    hourWorks = 120,
    //    Address = "456 Elm St",
    //    Age = 25
    //};

    // Add both employees to the context (using the Employees DbSet for TPH mapping)
    //context.Employees.Add(FullTimeEmployee);
    //context.Employees.Add(parttimeEmployee);
    // Save changes to the database
    // context.SaveChanges();
    //   var result = context.Employees.OfType<fullTimeEmps>.FirstOrDefault();
    //    if(result is not null)
    //        Console.WriteLine($"{result.Id}=> {result.Name}");
    #endregion
    #region TPT
    //   var result =  context.fullTimeEmps.FirstOrDefault();
    //    if(result is not null)
    //        Console.WriteLine($"{result.Id}=> {result.Name}");
    #endregion
}


