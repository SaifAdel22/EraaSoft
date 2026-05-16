using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EraSoft
{
    internal class Instructor
    {
        public int InstructorId { get; private set; }
        public string Name { get; private set; }
        public string Specialization { get; private set; }

        public Instructor(int instructorId, string name, string specialization)
        {
            InstructorId = instructorId;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Specialization = specialization ?? string.Empty;
        }

        public string PrintDetails()
        {
            string print = InstructorId + " " + Name + "\n";
            return print;
        }
    }
}
