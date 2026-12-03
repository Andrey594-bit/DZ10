using Project;
using System;
using System.Collections.Generic;
using System.IO;

namespace Project
{
    public class StudentRepository
    {
        private readonly Dictionary<string, Group> _groups = new Dictionary<string, Group>();
        private readonly List<Student> _students = new List<Student>();

        public IReadOnlyList<Student> Students
        {
            get
            {
                return _students;
            }
        }

        public IReadOnlyDictionary<string, Group> Groups
        {
            get
            {
                return _groups;
            }
        }

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Файл не найден: {path}");
            }
            else
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }
                    else
                    {
                        string[] parts = line.Split(';');
                        if (parts.Length < 2)
                        {
                            continue;
                        }
                        else
                        {
                            string name = parts[0].Trim();
                            string groupName = parts[1].Trim();
                            Student student = new Student(name, groupName);
                            _students.Add(student);

                            if (!_groups.ContainsKey(groupName))
                            {
                                _groups[groupName] = new Group(groupName);
                            }
                            _groups[groupName].AddStudent(student);
                        }
                    }
                }
            }
        }

        public void MarkWantsToParticipate(string studentName)
        {
            foreach (Student s in _students)
            {
                if (s.Name == studentName)
                {
                    s.WantsToParticipate = true;
                }
            }
        }
    }
}