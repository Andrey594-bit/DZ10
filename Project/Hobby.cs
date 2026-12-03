using System;
using System.Collections.Generic;

namespace Project
{
    public class Hobby
    {
        public string Name { get; }
        public string Reaction { get; }

        public Hobby(string name, string reaction)
        {
            Name = name;
            Reaction = reaction;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}