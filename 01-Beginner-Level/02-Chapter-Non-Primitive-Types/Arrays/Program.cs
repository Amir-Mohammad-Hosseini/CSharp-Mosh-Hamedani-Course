namespace Arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            var numbers = new int[3];
            numbers[0] = 1;

            Console.WriteLine(numbers[0]); // 1
            Console.WriteLine(numbers[1]); // 0
            Console.WriteLine(numbers[2]); // 0

            var flags = new bool[3];
            flags[0] = true;
            Console.WriteLine(flags[0]); // True
            Console.WriteLine(flags[1]); // False
            Console.WriteLine(flags[2]); // False

            var names = new string[3] {"Amir" , "Ava" , "Jeri" };

            var firstName = "Amir";
            var name = string.Format("My first name is {0}", firstName);
            Console.WriteLine(name);

        }
    }
}