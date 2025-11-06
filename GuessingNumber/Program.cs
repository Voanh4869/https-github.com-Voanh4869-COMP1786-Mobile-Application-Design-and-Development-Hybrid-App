Random random = new Random();
bool playAgain = true;
int min = 0;
int max = 100;
int guessCount;
int guess;
int number;
String response;

while (playAgain)
{
    number = random.Next(min, max + 1);
    guessCount = 0;
    guess = 0;
    response = "";
    Console.WriteLine($"Welcome to the Number Guessing Game! Try to guess the number between {min} and {max}.");

    while (guess != number)
    {
        Console.WriteLine($"Guess a number between {min} and {max}.");
        guess = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"You guessed: {guess}");

        if (guess > number)
        {
            Console.WriteLine($"{guess} is too high! Try again.");
        }
        else if (guess < number)
        {
            Console.WriteLine($"{guess} is too low! Try again.");
        }
        guessCount++;
    }
    Console.WriteLine($"Congratulations! You guessed the number {number} in {guessCount} tries.");
    Console.WriteLine("Would you like to play again? (Y/N): ");
    response = Console.ReadLine();
    response = response.ToUpper();


    if (response == "Y")
    {
        playAgain = true;
        Console.WriteLine("Great! Let's play again.");
    }
    else
    {
        playAgain = false;
        Console.WriteLine("Thanks for playing! Goodbye!");
    }
}
