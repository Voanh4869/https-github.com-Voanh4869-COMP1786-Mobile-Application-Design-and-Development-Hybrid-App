
//Console.WriteLine("Type your number 1: ");
//double number1 = Convert.ToDouble(Console.ReadLine());
//Console.WriteLine("Type your number 2: ");
//double number2 = Convert.ToDouble(Console.ReadLine());
//double number3 = Math.Sqrt(number1 + number2);
//Console.WriteLine("The result of " + number1 + " and " + number2 + " is " + number3);

//Random random = new Random();
//double number1 = 1 + random.NextDouble() * (10 - 1); // Scale and shift to range [1, 10)
//double number2 = 1 + random.NextDouble() * (10 - 1);
//double number3 = Math.Round(Math.Sqrt(number1 + number2));
//Console.WriteLine(Math.Ceiling(number1));
//Console.WriteLine(Math.Floor(number2));
//Console.WriteLine("The result of " + number1 + " and " + number2 + " is " + number3);

//string name = "John";
//string lastName = "Doe";
//name = name.Replace("John", "Finn");
//lastName = lastName.Replace("Doe", "the Human");
//Console.WriteLine($"Hello {name} {lastName}, welcome to the program!");

//Console.WriteLine("Type your age: ");
//int age = Convert.ToInt32(Console.ReadLine());

//if (age > 100)
//{
//    Console.WriteLine($"You are too old to visit this page");
//}
//else if (age >= 18)
//{
//    Console.WriteLine($"You are old enough to visit this page");
//}
//else if (age < 0)
//{
//    Console.WriteLine($"You are not born yet");
//}
//else
//{
//    Console.WriteLine($"You are not old enough to visit this page");
//}

Console.Write("How many rows: ");
int rows = Convert.ToInt32(Console.ReadLine());
Console.Write("How many columns: ");
int columns = Convert.ToInt32(Console.ReadLine());
Console.Write("Symbol: ");
string symbol = Console.ReadLine();

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < columns; j++)
    {
        Console.Write(symbol);
    }
    Console.WriteLine();
}

Console.ReadKey();
