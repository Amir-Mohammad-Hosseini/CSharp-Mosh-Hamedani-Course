namespace ConditionalStatements
{
    class Program
    {
        static void Main(string[] args)
        {
            int hour = 10;
            if (hour > 0 && hour < 12)
            {
                Console.WriteLine("It's morning.");
            }
            else if (hour >= 12 && hour < 18)
            {
                Console.WriteLine("It's afternoon.");
            }
            else
            {
                Console.WriteLine("It's evening");
            }

            bool isoldCustomer = true;
            float price;

            //if (isoldCustomer)
            //{
            //    price = 19.95f;
            //}
            //else
            //{
            //    price = 29.95f;
            //}

            price = (isoldCustomer) ? 19.95f : 29.95f;
            Console.WriteLine(price);


            var season = Season.Autumn;
            switch (season)
            {
                case Season.Autumn:
                    Console.WriteLine("It's autumn and a beautiful season.");
                    break;
                case Season.Spring:
                    Console.WriteLine("It's time to watch the flowers.");
                    break;
                default:
                    Console.WriteLine("It's a beautiful season.");
                    break;
            }
        }
    }
}