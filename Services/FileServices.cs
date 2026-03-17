using System;
using System.Collections.Generic;
using System.Text;

using RandomStudentPicker.Models;

namespace RandomStudentPicker.Services
{
    public class FileService
    {
        string folderPath = FileSystem.AppDataDirectory;

        public void SaveClass(StudentClass studentClass)
        {
            string path = Path.Combine(folderPath, studentClass.ClassName + ".txt");

            using StreamWriter writer = new StreamWriter(path);

            writer.WriteLine(studentClass.ClassName);

            foreach (var student in studentClass.Students)
            {
                writer.WriteLine(student);
            }
        }

        public StudentClass LoadClass(string className)
        {
            string path = Path.Combine(folderPath, className + ".txt");

            StudentClass studentClass = new StudentClass();
            studentClass.ClassName = className;

            if (File.Exists(path))
            {
                var lines = File.ReadAllLines(path);

                foreach (var line in lines.Skip(1))
                {
                    studentClass.Students.Add(line);
                }
            }

            return studentClass;
        }

        public List<string> GetClasses()
        {
            return Directory.GetFiles(folderPath, "*.txt")
                .Select(x => Path.GetFileNameWithoutExtension(x))
                .ToList();
        }
    }
}