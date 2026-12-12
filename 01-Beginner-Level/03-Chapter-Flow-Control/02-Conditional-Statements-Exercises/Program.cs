namespace ConditionalStatementsExercises
{
    public enum ImageOrientation
    {
        Landscape,
        Portrait,
    }
    class Program
    {
        static void Exercise1()
        {
            Console.Write("Enter a number between 1 to 10: ");
            var userInput = Console.ReadLine();
            var isUserInputValid = Convert.ToInt32(userInput) >= 1 && Convert.ToInt32(userInput) <= 10;
            if (isUserInputValid)
            {
                Console.WriteLine("Valid");
            }
            else
            {
                Console.WriteLine("Invalid");
            }
        }

        static void Exercise2()
        {
            Console.Write("Enter the first number: ");
            var number1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Now Enter the secend number: ");
            var number2 = Convert.ToInt32(Console.ReadLine());

            int max = number1 >= number2 ? number1 : number2;
            Console.WriteLine(max);
        }

        static void Exercise3()
        {
            Console.Write("Image width: ");
            var width = Convert.ToInt32(Console.ReadLine());

            Console.Write("Image height: ");
            var height = Convert.ToInt32(Console.ReadLine());

            var imageOrientation = width > height ? ImageOrientation.Landscape :ImageOrientation.Portrait;

            Console.WriteLine("Image orientation is: " + imageOrientation);

        }

        static void Exercise4()
        {
            Console.Write("What is the speed limit? ");
            int speedLimit = Convert.ToInt32(Console.ReadLine());

            Console.Write("What is the speed of the car? ");
            int carSpeed = Convert.ToInt32(Console.ReadLine());

            if (carSpeed < speedLimit)
            {
                Console.WriteLine("Ok");
            }
            else
            {
                const int kmPerDemeritPoint = 5;

                int demeritPoints = (carSpeed - speedLimit) / kmPerDemeritPoint;
                if (demeritPoints > 12)
                {
                    Console.WriteLine("License Suspended");
                }
                else
                {
                    Console.WriteLine("Demerit points: " + demeritPoints);
                }
            }
        }

        static void Main(string[] args) {
            Exercise1();
            Exercise2();
            Exercise3();
            Exercise4();
        }


    }
}