namespace IterationStatements
{
    class Program
    {
        static void Main (string[] args)
        {
            // =============== For loop ===============
            for (var i = 1; i < 11; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }

            for (var i = 10; i > 0; i--)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }

            // =============== Foreach loop ===============
            var name = "Amir Hosseini";
            foreach (var character in name)
            {
                Console.WriteLine(character);
            }

            var numbers = new int[] { 1, 2, 3, 4, 5, 6 };
            foreach (var number in numbers)
            {
                Console.Write(number + " ");
            }

            // =============== While loop ===============
            var counter = 0;
            while (counter < 11)
            {
                if ( counter % 2 == 0)
                {
                    Console.WriteLine(counter);
                }
                counter++;
            }

            // =============== While loop Example ===============
            while (true)
            {
                Console.Write("Enter your name: ");
                var input = Console.ReadLine();

                if (!String.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("@Echo: " + input);
                    continue;
                }
                break;
            }

            // =============== Random class ===============
            var random = new Random();
            var limitedRandom = random.Next(97, 122);
            Console.WriteLine(limitedRandom);
            Console.WriteLine((char) limitedRandom);

            // =============== Random class Exercise ===============
            var buffer = new char[10];
            for (var j = 0; j < 10; j++)
            {
                var randomNumber = new Random();
                var randomChar = (char) ('a' +randomNumber.Next(0, 26));
                buffer[j] = randomChar;
            }
            var randomString = String.Join("", buffer);
            Console.WriteLine(randomString);
        }
    }
}