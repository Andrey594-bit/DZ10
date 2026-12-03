using Project;
using System;
using System.Collections.Generic;

namespace Project
{
    public class HobbyNotifier
    {
        private readonly List<Person> _people = new List<Person>();

        public IReadOnlyList<Person> People
        {
            get
            {
                return _people;
            }
        }

        public void AddPerson(Person person)
        {
            _people.Add(person);
        }

        public List<string> Notify(string eventName)
        {
            List<string> messages = new List<string>();
            foreach (Person p in _people)
            {
                if (p.IsInterestedIn(eventName))
                {
                    messages.Add($"{p.Name}: {p.GetReaction(eventName)}");
                }
            }
            return messages;
        }
    }
}