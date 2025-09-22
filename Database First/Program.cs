using Database_First.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        var options = new DbContextOptionsBuilder<EmpBDContext>()
            .UseSqlServer("Server=.;Database=EmpBD;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        using var context = new EmpBDContext(options);

        var results = context.Database.SqlQuery<EmpData>($"select Id,Name from Employees");
         

        foreach (var item in results)
        {
            Console.WriteLine($"{item.Id} => {item.Name}");
        }
        //update
        context.Database.ExecuteSqlRaw("update Employees set Name='Alia' where Id=1");
    }
}
