using Project;
using System;
using System.Collections.Generic;

namespace Project
{
    public class EventDrawer
    {
        private readonly Random _random = new Random();

        public List<Student> Draw(StudentRepository repo, int participantsPerGroup)
        {
            if (repo.Groups.Count < 2)
            {
                throw new InvalidOperationException("Нужно как минимум две группы.");
            }
            else
            {
                List<Student> selected = new List<Student>();

                List<Student> volunteers = new List<Student>();
                foreach (Student s in repo.Students)
                {
                    if (s.WantsToParticipate)
                    {
                        volunteers.Add(s);
                    }
                }

                foreach (Group group in repo.Groups.Values)
                {
                    List<Student> candidates = new List<Student>();
                    foreach (Student s in group.Students)
                    {
                        if (!s.WantsToParticipate)
                        {
                            candidates.Add(s);
                        }
                    }

                    candidates.Sort(CompareByPriority);

                    int need = participantsPerGroup;
                    int taken = 0;
                    foreach (Student v in volunteers)
                    {
                        if (v.Group == group.Name && taken < need)
                        {
                            selected.Add(v);
                            taken++;
                        }
                    }

                    for (int i = 0; i < candidates.Count && taken < need; i++)
                    {
                        selected.Add(candidates[i]);
                        taken++;
                    }
                }

                return selected;
            }
        }

        private int CompareByPriority(Student left, Student right)
        {
            if (left.Priority > right.Priority)
            {
                return -1;
            }
            else if (left.Priority < right.Priority)
            {
                return 1;
            }
            else
            {
                return _random.Next(-1, 2);
            }
        }
    }
}