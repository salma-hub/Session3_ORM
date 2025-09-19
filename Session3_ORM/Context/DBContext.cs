using Microsoft.EntityFrameworkCore;
using Session3_ORM.Configuration;
using Session3_ORM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3_ORM.Context
{
    public class DBContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("server=.;database=DemoBD;Trusted_Connection=True;TrustServerCertificate=true;")
                .UseLazyLoadingProxies(true);
        }
        //create DBSET
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Cousre { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
             .HasOne(e => e.department)               // Employee has one Department
             .WithMany(d => d.Employees)              // Department has many Employees
             .HasForeignKey(e => e.dept_Id);
            //   modelBuilder.Entity<Course>().HasMany(c => c.Students).WithMany(c => c.Courses);
            //   modelBuilder.Entity<CourseStudent>().HasKey(x => new { x.crs_id, x.std_Id });
            modelBuilder.Entity<CourseStudent>().HasOne(x=>x.student).WithMany(x=>x.CourseStudent).HasForeignKey(cs=>cs.std_Id
          );
            modelBuilder.Entity<CourseStudent>().HasOne(x => x.Course).WithMany(x => x.CourseStudent).HasForeignKey(cs => cs.crs_id
                   );

            modelBuilder.ApplyConfiguration(new DepartementConfig());

        }


        
    }
    }