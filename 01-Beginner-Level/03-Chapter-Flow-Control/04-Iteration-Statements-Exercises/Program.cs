namespace IterationStatementsExercises
{
    class Program
    {
        static void Exercise1()
        {
            var dividedBy3Count = 0;
            for ( var i = 1; i <= 100; i++ )
            {
                if (i % 3 == 0)
                {
                    dividedBy3Count ++;
                }
            }
            Console.WriteLine("Numbers count of divided by 3: " + dividedBy3Count);
        }

        static void Exercise2()
        {
            var sumEnteredNumbers = 0;
            int intNumber;
            while (true)
            {
                Console.Write("Enter a number or enter ok: ");
                var input = Console.ReadLine();
                bool isNumber = int.TryParse(input, out intNumber );
                if (isNumber)
                {
                    sumEnteredNumbers += intNumber;
                    continue;
                }else if (input == "ok")
                {
                    continue;
                }

                break;
            }
            Console.WriteLine("Sum of entered numbers: " + sumEnteredNumbers);
        }

        static void Exercise3()
        {
            int factorial = 1;

            Console.Write("Please enter a number: ");
            var inputNumber = Convert.ToInt32(Console.ReadLine());

            for (var i = 1; i <= inputNumber; i++)
            {
                factorial *= i;
            }

            Console.WriteLine("Factorial of {0} is: {1}" , inputNumber , factorial);
        }

        static void Exercise4()
        {
            var randomNumber = new Random().Next(1, 10);
            int remainedChances = 4;

            bool isWon = false;

            while (remainedChances > 0)
            {
                Console.Write("Guess a number between 1 to 10: ");
                var userGuess = Convert.ToInt32(Console.ReadLine());
                if ( userGuess == randomNumber)
                {
                    isWon = true;
                    break;
                }
                remainedChances--;
            }
            if (isWon)
            {
                Console.WriteLine("You won!");
            }else
            {
                Console.WriteLine("You lost!");
            }

        }

        static void Exercise5()
        {
            var max = 0;
            Console.Write("Please enter a series of numbers: ");
            var seriesOfNumbersStr = Console.ReadLine();
            var numbersArray = seriesOfNumbersStr.Split(",");
            foreach (var item in numbersArray)
            {
                var number = Convert.ToInt32(item);
                max = max > number ? max : number;
            }

            Console.WriteLine("The maximum number is: " + max);
        }

        static void Main(string[] args)
        {
            Exercise1 ();
            Exercise2 ();
            Exercise3 ();
            Exercise4 ();
            Exercise5 ();
        }
    }
}