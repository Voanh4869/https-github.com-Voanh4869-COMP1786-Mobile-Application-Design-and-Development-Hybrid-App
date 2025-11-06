namespace Lecture4Execise
{
    class Dice {
        public int Sides { get; set; }
        public string Type { get; set; }

        public Dice()
        {
            Sides = 6;
            Type = "Standard Dice";
        }

        public Dice(int nSides) 
        {
            Sides = nSides;
            Type = "Custom Dice";
        }

        public int roll()
        {
            Random random = new Random();
            return random.Next(1, Sides + 1);
        }
    }

    class Player
    {
        public string FirstName { get; set; } = "DefaultFirstName";
        public string LastName { get; set; } = "DefaultFirstName";
        public int age { get; set; }
        public int rolltheDice(Dice dice)
        {
            return dice.roll();
        }
    }

    class Program 
    {
        static void Main(string[] args)
        {
            Dice dice = new Dice(10);
            Player player1 = new Player();
            Player player2 = new Player();

            int value1 = player1.rolltheDice(dice);
            int value2 = player2.rolltheDice(dice);
            Console.WriteLine($"Player 1 rolled: {value1}");
            Console.WriteLine($"Player 2 rolled: {value2}");

        }
    }
}


