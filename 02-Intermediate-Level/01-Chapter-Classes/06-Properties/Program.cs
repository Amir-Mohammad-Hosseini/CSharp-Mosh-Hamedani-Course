namespace Properties
{
    class Program
    {
        static void Main(string[] args)
        {
            var person = new Person(new DateTime(2005, 09, 06));
            Console.WriteLine(person.Age);
        }
    }
}