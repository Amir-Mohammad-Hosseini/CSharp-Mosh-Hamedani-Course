namespace Classes
{
    public class Person
    {
        public string Name;
        public void Introduce (string to)
        {
            Console.WriteLine($"Hi {to}, I am {Name}");
        }
        public static Person Parse (string str)
        {
            var person = new Person ();
            person.Name = str;
            return person;
        }
    }
    class Program
    {
        static void Main(string[] args) 
        {
            var person = new Person();
            person.Name = "Amir";
            person.Introduce("Mosh");

            var p = Person.Parse("Amirmohammad");
            p.Introduce("Ava");
        }
    }
}