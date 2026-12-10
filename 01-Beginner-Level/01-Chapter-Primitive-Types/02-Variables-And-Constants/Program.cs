namespace VariablesAndConstants
{
    class Program
    {
        static void Main(string[] args)
        {
            const float Pi = 3.14f;

            byte number = 2;
            int count = 10;
            float totalPrice = 20.95f;
            char character = 'A';
            string firstName = "Amir";
            bool isWorking = false;

            Console.WriteLine("Pi " + Pi);

            Console.WriteLine(number);
            Console.WriteLine(count);
            Console.WriteLine(totalPrice);
            Console.WriteLine(character);
            Console.WriteLine(firstName);
            Console.WriteLine(isWorking);

            //Format String
            Console.WriteLine("{0} {1}" , byte.MinValue , byte.MaxValue);
            Console.WriteLine("{0} {1}", float.MinValue, float.MaxValue);


        }
    }
}