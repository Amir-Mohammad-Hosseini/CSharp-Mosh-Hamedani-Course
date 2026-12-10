namespace Operators
{
    class Program
    {
        static void Main(string[] args)
        {
            var a = 10;
            var b = 3;
            var c = 2;

            Console.WriteLine(a+b);
            Console.WriteLine(a/b);
            Console.WriteLine((float)a/(float)b);

            Console.WriteLine(a + b*c); // 7 
            Console.WriteLine((a + b) * c); // 9

            Console.WriteLine(a < b); // False
            Console.WriteLine(!(a != b)); // False

            Console.WriteLine(a > b && a > c); // True

        }
    }
}