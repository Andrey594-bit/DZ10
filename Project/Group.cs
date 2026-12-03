using Project;
using System;
using System.Collections.Generic;

namespace Project
{
    public class Group
    {
        public string Name { get; }
        public List<Student> Students { get; }

        public Group(string name)
        {
            Name = name;
            Students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public override string ToString()
        {
            return $"Группа {Name}, студентов: {Students.Count}";
        }
    }
}