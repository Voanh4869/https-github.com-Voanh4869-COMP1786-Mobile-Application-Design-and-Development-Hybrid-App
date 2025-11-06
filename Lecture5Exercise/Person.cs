using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture5Exercise
{
    internal class Person
    {
        private string FirstName = "";
        private string LastName = "";

        public string getFirstName() { return FirstName; }
        public string getLastName() { return LastName; }

        public void setFirstName(string firstName) { FirstName = firstName; }
        public void setLastName(string lastName) { LastName = lastName; }
    }
}
