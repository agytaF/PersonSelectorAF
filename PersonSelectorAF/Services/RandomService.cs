using PersonSelectorAF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonSelectorAF.Services
{
    public class RandomService
    {
        Random random = new Random();
        public Student SelectRandomStudent(List<Student> students)
        {
            var availableStudents = students.Where(s => s.IsPresent && !s.WasCalled).ToList();
            if(availableStudents.Count == 0)
            {
                return null; 
            }
            int index = random.Next(availableStudents.Count);
            Student SelectedStudent = availableStudents[index];
            SelectedStudent.WasCalled = true;
            return SelectedStudent;
        }
    }
}
