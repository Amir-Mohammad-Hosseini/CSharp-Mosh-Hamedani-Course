using System.Text;

namespace StringAndStringBuildersExercise
{
    class Program
    {
        static void Exercise1()
        {
            Console.Write("Enter a few numbers(separated by a hyphen): ");
            var input = Console.ReadLine();

            var itemsArray = input.Split('-');
            var numbersList = new List<int>();

            foreach (var item in itemsArray)
            {
                numbersList.Add(Convert.ToInt32(item));
            }

            var isConsecutive = true;
            var tempNumber = numbersList[0];

            for (var i = 1; i < numbersList.Count ;i++)
            {
                var isConsecutiveItem = (numbersList[i] == tempNumber + 1) || (numbersList[i] == tempNumber - 1) ;
                if (!isConsecutiveItem)
                {
                    isConsecutive = false;
                    break;
                }
                tempNumber = numbersList[i];
            }
            Console.WriteLine(isConsecutive ? "Consecutive" : "Not Consecutive");

        }

        static void Exercise2()
        {
            Console.Write("Enter a few numbers(separated by a hyphen): ");
            var input = Console.ReadLine();

            if (String.IsNullOrWhiteSpace(input))
            {
                return;
            }

            var itemsArray = input.Split('-');
            var numbersList = new List<int>();
            var uniqueNumbers = new List<int>();
            var isDuplicated = false;

            foreach (var item in itemsArray)
            {
                numbersList.Add(Convert.ToInt32(item));
            }

            foreach (var number in numbersList)
            {
                if (uniqueNumbers.Contains(number))
                {
                    isDuplicated = true;
                    break;
                }
                uniqueNumbers.Add(number);
            }

            Console.WriteLine(isDuplicated ?"Duplicate" : "Not Duplicate");
        }

        static void Exercise3()
        {
            Console.Write("Enter a time value in the 24-hour time format: ");
            var input = Console.ReadLine();

            if (String.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid");
                return;
            }

            var times = input.Split(":");

            var hour = Convert.ToInt32(times[0]);
            var minute = Convert.ToInt32(times[1]);

            var isTimeValid = hour >= 0 && hour < 24 && minute >= 0 && minute < 60;
            if (isTimeValid)
            {
                Console.WriteLine("OK!");
            }
            else
            {
                Console.WriteLine("Invalid");
            }

        }

        static void Exercise4()
        {
            Console.Write("enter a few words separated by a space: ");
            var input = Console.ReadLine().ToLower().Trim();
            if (String.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid!");
                return;
            }

            var wordsList = input.Split(" " , StringSplitOptions.RemoveEmptyEntries);

            var pascalCaseStr = new StringBuilder();
            foreach (var word in wordsList)
            {
                var capitalizedWord = char.ToUpper(word[0]) + word.Substring(1);
                pascalCaseStr.Append(capitalizedWord);
            }
            Console.WriteLine(pascalCaseStr);
        }

        static void Exercise5()
        {
            const string vowels = "aouie";
            var vowelsCount = 0;

            Console.Write("Enter an English word: ");
            var input = Console.ReadLine().ToLower().Trim();

            if (String.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid!");
                return;
            }

            foreach (var character in input)
            {
                if (vowels.Contains(character))
                {
                    vowelsCount++;
                }
            }

            Console.WriteLine("Count of vowels: " + vowelsCount);
        }

        static void Main(string[] args)
        {
            Exercise1();
            Exercise2();
            Exercise3();
            Exercise4();
            Exercise5();
        }
    }
}