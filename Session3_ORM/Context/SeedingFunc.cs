


using Session3_ORM.Models;
using System.Text.Json;
using Session3_ORM.Context;
public static class CompanyDbContextSeed
    {
        public static bool DataSeeding(DBContext dbContext)
        {
            try
            {
                // Seed Employees if not already in DB
                if (!dbContext.Employees.Any())
                {
                    var employeesData = File.ReadAllText("C:/Users/My Lab/source/repos/Session3_ORM/Session3_ORM/Data/Emp.json");

                    var employees = JsonSerializer.Deserialize<List<Employee>>(employeesData);

                    if (employees != null && employees.Count > 0)
                    {
                        dbContext.Employees.AddRange(employees);
                        dbContext.SaveChanges();
                    }
                }

                // Seed Departments if not already in DB
                //if (!dbContext.Departments.Any())
                //{
                //    var departmentsData = File.ReadAllText("Data/Files/departments.json");

                //    var departments = JsonSerializer.Deserialize<List<Department>>(departmentsData);

                //    if (departments != null && departments.Count > 0)
                //    {
                //        dbContext.Departments.AddRange(departments);
                //        dbContext.SaveChanges();
                //    }
                //}

                return true;
            }
        catch (Exception ex)
        {
            Console.WriteLine("Seeding failed!");
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.InnerException?.Message); // Shows FK/PK details
            return false;
        }
    }
    }
