using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3Dog
{
    internal class DogChorus
    {
        Dog maleDog;
        Dog ladyDog;

        public DogChorus(Dog maleDog, Dog ladyDog)
        {
            this.maleDog = maleDog;
            this.ladyDog = ladyDog;
        }

        public string chorusTalk()
        {
            return $"{maleDog.talk()}\n{ladyDog.talk()}";
        }

    }
}
