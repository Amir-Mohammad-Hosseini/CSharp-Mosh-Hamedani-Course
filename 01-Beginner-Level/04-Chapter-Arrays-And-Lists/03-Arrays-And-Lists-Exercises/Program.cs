namespace ArraysAndListsExercises
{
    class Program
    {
        static void Exercise1()
        {
            var names = new List<string>();

            while (true)
            {
                Console.Write("Enter a name (or press Enter to finish): ");
                var input = Console.ReadLine();

                var isNotInputValid = String.IsNullOrWhiteSpace(input);

                if (isNotInputValid)
                {
                    break;
                }
                names.Add(input);
            }

            if (names.Count == 1)
            {
                Console.WriteLine($"{names[0]} Likes your post");
            }
            else if (names.Count == 2)
            {
                Console.WriteLine($"{names[0]} and {names[1]} like your post");
            }
            else if (names.Count > 2)
            {
                Console.WriteLine($"{names[0]}, {names[1]} and {names.Count - 2} others like your post");

            }
        }

        static void Exercise2 ()
        {
            Console.Write("Please enter a name: ");
            var input = Console.ReadLine();
            var nameCharsArray = input.ToCharArray();
            nameCharsArray.Reverse();
            var reversedNameStr = new string(nameCharsArray);
            Console.WriteLine(reversedNameStr);
        }

        static void Exercise3()
        {
            var numbers = new List<int>();
            while (numbers.Count <5)
            {
                Console.Write("Please enter a unique number: ");
                var input = Console.ReadLine();
                int userNumber = Convert.ToInt32(input);

                if (numbers.Contains(userNumber))
                {
                    Console.WriteLine("Number already exists. Please enter a unique number.");
                    continue;
                }
                numbers.Add(userNumber);
            }
            numbers.Sort();
            Console.WriteLine(String.Join(", ", numbers));
        }

        static void Exercise4()
        {
            var numbers = new List<int>();
            var uniqueNumbers = new List<int>();
            while (true)
            {
                Console.Write("Please enter a number (or type 'Quit' to finish): ");
                var input = Console.ReadLine();
                if ( input.ToLower() == "quit")
                {
                    break;
                }
                var userNumber = Convert.ToInt32(input);
                numbers.Add(userNumber);
            }

            foreach (var number in numbers)
            {
                if (!uniqueNumbers.Contains(number))
                {
                    uniqueNumbers.Add(number);
                }
            }
            Console.WriteLine("Unique numbers: " + String.Join(", ", uniqueNumbers));
        }

        static void Exercise5()
        {
            var inputElements = new List<string>();
            var numbers = new List<int>();

            while (true)
            {
                Console.Write("Enter a list of numbers(seperated by comma): ");
                var input = Console.ReadLine();
                if (!String.IsNullOrWhiteSpace(input))
                {
                    inputElements = input.Split(",").ToList();
                }

                if (inputElements.Count >= 5)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid List. Please enter at least 5 numbers.");
                }

            }

            foreach (var element in inputElements)
            {
                numbers.Add(Convert.ToInt32(element));
            }

            numbers.Sort();
            for ( var i = 0; i < 3; i++)
            {
                Console.WriteLine(numbers[i]);
            }
        }

        static void Main(string[] args)
        {
            Exercise1();
            Exercise2();
            Exercise3();
<<<<<<< HEAD
            Exercise4();
=======
            Exercice4();
>>>>>>> bcc0442cf6224a19f241fce01a665e900b989b82
            Exercise5();
        }
    }
}
