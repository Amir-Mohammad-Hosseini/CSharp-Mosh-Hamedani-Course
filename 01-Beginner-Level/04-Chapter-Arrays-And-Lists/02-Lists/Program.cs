namespace Lists
    {
        class Program
        {
            static void Main(string[] args)
            {
                var numbers = new List<int>() { 43, 12, 15, 18, 19 };

                // Add
                numbers.Add(15);

                // AddRange
                numbers.AddRange(new int[3] { 70, 80, 90 });

                foreach (var number in numbers)
                {
                    Console.Write(number + ", ");
                }

                // IndexOf
                var targetIndex = numbers.IndexOf(15); // if 15 does not exist in numbers, it returns -1
                Console.WriteLine("\n");
                Console.WriteLine("Index of 15 is: " + targetIndex);

                // LastIndexOf
                var targetLastIndex = numbers.LastIndexOf(15); // if 15 does not exist in numbers, it returns -1 . It starts searching from lst of the list
                Console.WriteLine("Last index of 15 is: " + targetLastIndex);

                // Count
                Console.WriteLine("Count: " + numbers.Count);

                // Remove
                for (var i = 0; i < numbers.Count; i++)
                {
                    if (numbers[i] == 15)
                    {
                    numbers.Remove(numbers[i]);
                        continue;
                    }
                Console.Write(numbers[i] + ", ");
                }

            // Clear
            numbers.Clear();
            Console.WriteLine("\n");
            Console.WriteLine("Count after clear is: " + numbers.Count);
            foreach (var number in numbers)
            {
                Console.Write(numbers + ", ");
            }
        }
      }
}
