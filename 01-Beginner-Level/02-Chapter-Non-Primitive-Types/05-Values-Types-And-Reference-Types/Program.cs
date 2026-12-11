namespace ValuesTypesAndReferenceTypes
{
    public class Person
    {
        public int Age;
    }
    class Programm
    {
        static void Main(string[] args)
        {
            // =================== Example 1 ===================
            var a = 10;
            var b = a;

            b++;
            Console.WriteLine(string.Format("a: {0}, b: {1}", a, b)); // a = 10 , b = 11

            var array1 = new int[3] { 1, 2, 3 };
            var array2 = array1;

            array1[0] = 0;
            Console.WriteLine(string.Format("array1[0]: {0} , array2[0]: {1}" , array1[0] , array2[0])); // array1[0] = 0 , array2[0] = 0
            // =================================================

            // =================== Example 2 ===================
            var number = 1;
            Increment(number);
            Console.WriteLine(number); // 1

            var person = new Person { Age = 21 };
            MakeOld(person);
            Console.WriteLine(person.Age); // 31
        }

        public static void Increment(int number)
        {
            number += 10;
        }
        public static void MakeOld(Person person) {
            person.Age += 10;
        }
    }
}