using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InhertanceMapping.Models
{
    public class FullTimeEmp:Employee
    {
        public decimal salary { get; set; }
        public DateOnly startdate { get; set; }
       
    }
}
