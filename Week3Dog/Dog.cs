using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3Dog
{
    internal class Dog
    {
        //public string barkSound;
        //public string breed;
        //public string speech;

        private string barkSound;
        private string breed;
        private string speech;
        public Dog()
        {
            barkSound = "Woof!";
            breed = "Bergie";
            speech = "Bark!";
        }

        public Dog(string barkS, string br)
        {
            barkSound = barkS;
            breed = br;
        }

        public string getSpeech()
        {
            return speech;
        }

        public void setSpeech(string sp)
        {
            speech = sp;
        }

        public string getBreed()
        {
            return breed;
        }

        public void setBreed(string br)
        {
            breed = br;
        }

        public string bark()
        {
            return barkSound;
        }   

        public string talk()
        {
            return speech;
        }
    }
}
