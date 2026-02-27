using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppGestion.Models
{
    internal class TaskItem
    {
        public string Description { get; }

        public TaskItem(string description)
        {
            Description = description;
        }

        public override string ToString() => Description;
    }
}
