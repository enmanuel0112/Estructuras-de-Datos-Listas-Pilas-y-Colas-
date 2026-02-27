using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppGestion.Models
{
    internal class Client
    {
        public string Name { get;}
        public Client(string name)
        {
            Name = name;
        }

        public override string ToString() => Name;
    }
}
