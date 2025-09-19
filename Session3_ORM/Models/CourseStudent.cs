using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3_ORM.Models
{
    [PrimaryKey(nameof(std_Id), nameof(crs_id))]
    public class CourseStudent
    {
      
        public int std_Id { get; set; }
        public virtual Student student {get; set;}
        public int crs_id { get; set; }
        public virtual Course Course { get; set; }
        public int grade
        {
            get; set;
        }
    }

}