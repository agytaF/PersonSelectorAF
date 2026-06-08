using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonSelectorAF.Models
{
    public class Student
    {
        public string Name { get; set; }
        public bool IsPresent { get; set; } = true;
        public bool WasCalled { get; set; } = false;
        public int Cooldown { get; set; } = 0;

    }
}
