namespace Generics
{
    class Program
    {
        static void Main(string[] args)
        {
            var utitlities = new Utilities<int>();
            var max = utitlities.Max(20, 15);

            var number = new Nullable<int>(5);
            Console.WriteLine("Has value? " + number.HasValue);
            Console.WriteLine("Value: " + number.GetValueOrDefault());

            var number1 = new Nullable<int>();
            Console.WriteLine("Has value? " + number1.HasValue);
            Console.WriteLine("Value: " + number1.GetValueOrDefault());
        }
    }
}