using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3Car
{
    internal class Car
    {
        // Description of the car
        public string brand; // Brand of the car
        public int currentSpeed;
        public int colour;
        public int currentGear;
        public int registrationNumber;

        // Describe the car behaviour
        // constructor

        public Car()
        {
        }

        public Car(int rn)
        {
            registrationNumber = rn;
        }
        public void Brake()
        {
        }

        public void Accelerate()
        {
        }

        public int ChangeGear(int newGear)
        {
            currentGear = newGear;
            return newGear;
        }
    }
}
