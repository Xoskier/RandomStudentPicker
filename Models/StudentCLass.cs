using System;
using System.Collections.Generic;
using System.Text;

namespace RandomStudentPicker.Models
{
    public class StudentClass
    {
        public string ClassName { get; set; }
        public List<string> Students { get; set; }

        public StudentClass()
        {
            Students = new List<string>();
        }
    }
}