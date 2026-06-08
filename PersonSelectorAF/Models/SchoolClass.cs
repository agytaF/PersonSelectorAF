using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonSelectorAF.Models
{
    public class SchoolClass
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();
    }
}
