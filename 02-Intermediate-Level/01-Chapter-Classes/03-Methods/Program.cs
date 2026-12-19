namespace Methods
{
    class Program
    {
        static void Main(string[] args)
        {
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

            }catch (Exception)
            {
                Console.WriteLine("An unexpected error occurred");
            }

        }
    }
}