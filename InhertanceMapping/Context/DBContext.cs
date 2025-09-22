using InhertanceMapping.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Session3_ORM.Context
{
    public class DBContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("server=.;database=EmpBD;Trusted_Connection=True;TrustServerCertificate=true;");
        }
        //create DBSET
        //    public DbSet<Employee> Employees { get; set; }
        #region Table per concreate type

        //public DbSet<FullTimeEmp> fullTimeEmps { get; set; }
        //public DbSet<PartTimeEmp> partTimeEmps { get; set; }
        #endregion

        #region Table per Hierichale
        #region first apporach 
        //public DbSet<Employee> Employees { get; set; }
        //public DbSet<FullTimeEmp> fullTimeEmps { get; set; }
        //public DbSet<PartTimeEmp> partTimeEmps { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{

        //    modelBuilder.Entity<Employee>().HasDiscriminator<string>("EmpType")
        //        .HasValue<FullTimeEmp>("FullTime").HasValue<PartTimeEmp>("PartTime");

        //}
        #endregion
        #region second apporach
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{

        //    modelBuilder.Entity<FullTimeEmp>().HasBaseType<Employee>();
        //    modelBuilder.Entity<PartTimeEmp>().HasBaseType<Employee>();

        //        modelBuilder.Entity<Employee>().HasDiscriminator<string>("EmpType")
        //           .HasValue<FullTimeEmp>("FullTime").HasValue<PartTimeEmp>("PartTime");
        //        base.OnModelCreating(modelBuilder);

        //  }
        #endregion
        #endregion
        #region Table per type
        public DbSet<Employee> Employees { get; set; }
        public DbSet<FullTimeEmp> fullTimeEmps { get; set; }
        public DbSet<PartTimeEmp> partTimeEmps { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
     
        {
            modelBuilder.Entity<FullTimeEmp>().ToTable ("FullTimeEmp");
            modelBuilder.Entity<PartTimeEmp>().ToTable("PrtTimeEmp");

        }
        #endregion

    }
}