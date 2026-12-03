using System;
using System.Collections.Generic;

namespace Project 
{
    public class Person
    {
        public string Name { get; }
        public List<Hobby> Hobbies { get; }

        public Person(string name)
        {
            Name = name;
            Hobbies = new List<Hobby>();
        }

        public void AddHobby(Hobby hobby)
        {
            Hobbies.Add(hobby);
        }

        public bool IsInterestedIn(string eventName)
        {
            foreach (Hobby h in Hobbies)
            {
                if (string.Equals(h.Name, eventName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public string GetReaction(string eventName)
        {
            foreach (Hobby h in Hobbies)
            {
                if (string.Equals(h.Name, eventName, StringComparison.OrdinalIgnoreCase))
                {
                    return h.Reaction;
                }
            }
            return "не интересуется";
        }

        public override string ToString()
        {
            return $"{Name}, увлечения: {string.Join(", ", Hobbies)}";
        }
    }
}