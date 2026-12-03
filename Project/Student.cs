using System;
using System.Collections.Generic;

namespace Project
{
    public class Student
    {
        public string Name { get; }
        public string Group { get; }
        public int MissedEvents { get; private set; }
        public int Participations { get; private set; }
        public bool WantsToParticipate { get; set; }

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
            MissedEvents = 0;
            Participations = 0;
            WantsToParticipate = false;
        }

        public void RegisterParticipation()
        {
            Participations++;
            MissedEvents = 0;
        }

        public void RegisterMissedEvent()
        {
            MissedEvents++;
        }

        public double Priority
        {
            get
            {
                double priority = MissedEvents * 10.0 + (10.0 - Participations);
                if (WantsToParticipate)
                {
                    priority += 100.0;
                }
                return priority;
            }
        }

        public override string ToString()
        {
            return $"{Name} (группа {Group})";
        }
    }
}