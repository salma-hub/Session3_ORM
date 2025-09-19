using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Session3_ORM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3_ORM.Configuration
{
    public class DepartementConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            //builder.HasData(new Department { Id = 10 ,Name="HR",DateOfCreation=DateTime.Now, Serial =1},
            //    new Department { Id = 20, Name = "PR", DateOfCreation = DateTime.Now, Serial = 2 }


            //    );
        }
    }
}
