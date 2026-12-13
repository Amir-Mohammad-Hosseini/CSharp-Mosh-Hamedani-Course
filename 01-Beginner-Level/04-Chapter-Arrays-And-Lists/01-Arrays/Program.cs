namespace Arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            var numbers = new int[6] { 7, 18, 19, 21, 15, 98 };

            // Length --> static method
            Console.WriteLine(numbers.Length);

            // IndexOf()
            var targetIndex = Array.IndexOf(numbers, 21); // returnes index of 21
            Console.WriteLine(targetIndex);

            // Clear()

            Array.Clear(numbers, 0, 2); // set item from index 0 in length of 2 (they will be zero)
            Console.WriteLine("Clear of numbers array: ");
            foreach (var number in numbers) 
            {
                Console.WriteLine(number);
            }

            // Copy()
            var anotherArray = new int[3];
            Array.Copy(numbers, anotherArray, 3);
            Console.WriteLine("Effect of copy: ");
            foreach (var number in anotherArray)
            {
                Console.WriteLine(number);
            }

            // Sort()
            var ages = new int[6] {21 , 33 , 54 , 61 , 19 , 11};
            Array.Sort(ages);
            Console.WriteLine("Effect of sort: ");
            foreach (var age in ages)
            {
                Console.WriteLine(age);
            }

            // Reverse()
            Array.Reverse(ages);
            Console.WriteLine("Effect of reverse: ");
            foreach (var age in ages)
            {
                Console.WriteLine(age);
            }
        }
    }
}