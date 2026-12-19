namespace Methods
{
    class Program
    {
        static void Main(string[] args)
        {

            try
            {
                var num = int.Parse("abc");
            }
            catch (Exception)
            {
                Console.WriteLine("Conversion failed");
            }

            // Out modifier

            int number;
            var result = int.TryParse("abc", out number);
            if (result)
            {
                Console.WriteLine(number);
            }
            else
            {
                Console.WriteLine("Conversion failed");
            }
        }

        static void UseParams()
        {
            var calculator = new Calculator();
            Console.WriteLine(calculator.Add(18, 18, 15, 33, 70));
            Console.WriteLine(calculator.Add(1, 12, 43, 66, 60));
        }

        static void UsePoint()
        {
            try
            {
                var point = new Point(10, 20);
                point.Move(null);
                Console.WriteLine($"Point is at ({point.X} {point.Y})");

                point.Move(100, 200);
                Console.WriteLine($"Point is at ({point.X} {point.Y})");

            }
            catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred");
            }

        }
    }
}