using Classes.Math;

namespace Classes
{
    class Program
    {
        static void Main(string[] args)
        {
            var person = new Person();
            person.FirstName = "Amir";
            person.LastName = "Hosseini";
            person.Introduce();

            var calculator = new Calculator();
            int result = calculator.Add(18, 19);
            Console.WriteLine(result);
        }
    }
}