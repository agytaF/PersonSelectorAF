using PersonSelectorAF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using PersonSelectorAF.Models;

namespace PersonSelectorAF.Services
{
    public class FileService
    {
        public string folderPath = Path.Combine(FileSystem.AppDataDirectory, "Classes");

        public FileService()
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

        }
        public List<string> GetClassNames()
        {
            if (!Directory.Exists(folderPath))
            {
                return new List<string>();
            }
            var files = Directory.GetFiles(folderPath, "*.txt");
            return files.Select(f => Path.GetFileNameWithoutExtension(f)).ToList();
        }
        public void SaveClass(SchoolClass schoolClass)
        {
            string filePath = Path.Combine(folderPath, $"{schoolClass.Name}.txt");
            List<string> lines = new();
            foreach (var student in schoolClass.Students)
            {
                lines.Add($"{student.Name};{student.IsPresent};{student.WasCalled};{student.Cooldown}");
            }
            File.WriteAllLines(filePath, lines);
        }

        public SchoolClass LoadClass(string className)
        {
            string filePath = Path.Combine(folderPath, $"{className}.txt");

            SchoolClass schoolClass = new SchoolClass();
            schoolClass.Name = className;
            if (File.Exists(filePath)) { 
            var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    
                   var parts = line.Split(';');
                    Student student = new Student
                    {
                        Name = parts[0],
                        IsPresent = bool.Parse(parts[1]),
                        WasCalled = bool.Parse(parts[2]),
                        Cooldown = int.Parse(parts[3]) >= 4 ? int.Parse(parts[3]) : 0
                    };
                   schoolClass.Students.Add(student);
                }
            }
            return schoolClass;
        }
    }
}
