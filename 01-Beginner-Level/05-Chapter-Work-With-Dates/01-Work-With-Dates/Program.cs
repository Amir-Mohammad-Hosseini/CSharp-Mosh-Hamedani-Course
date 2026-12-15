namespace WorkWithDates
{
    class Program
    {
        static void Main(string[] args)
        {
            // Work with DateTime
            var dateTime = new DateTime();
            Console.WriteLine($"Date Time: {dateTime}");

            var now = DateTime.Now;
            Console.WriteLine($"Now: {now}");

            var tomorrow = now.AddDays(1);
            Console.WriteLine($"Tomorrow: {tomorrow}");

            var yesterday = now.AddDays(-1);
            Console.WriteLine($"Yesterday: {yesterday}");

            Console.WriteLine($"Long Date String: {now.ToLongDateString()}");
            Console.WriteLine($"Short Date String: {now.ToShortDateString()}");
            Console.WriteLine($"Long Time String: {now.ToLongTimeString()}");
            Console.WriteLine($"Short Time String: {now.ToShortTimeString()}");
            Console.WriteLine($"Time String: {now.ToString("yyyy-MM-dd HH:mm")}");


            // Work with TimeSpan
            var timeSpan = new TimeSpan(1, 2, 3); // 1 hour, 2 minutes and 3 seconds
            Console.WriteLine(timeSpan);

            var timeSpan1 = TimeSpan.FromHours(1, 0, 0);
            Console.WriteLine(timeSpan1);
            var timeSpan2 = TimeSpan.FromHours(1);
            Console.WriteLine(timeSpan2);

            var start = DateTime.Now;
            var end = DateTime.Now.AddMinutes(1);

            var duration = end - start;
            Console.WriteLine($"Duration: {duration}");

            // Properties
            Console.WriteLine("Minutes: " + timeSpan.Minutes); // 2
            Console.WriteLine("Total Minutes: " + timeSpan.TotalMinutes); // 1 hour (60 mins) + 2 minutes 

            // Add
            Console.WriteLine("Add Example: " + timeSpan.Add(TimeSpan.FromMinutes(8))); // 2 + 8
            Console.WriteLine("Subtract Example: " + timeSpan.Subtract(TimeSpan.FromMinutes(1))); // 2 - 1

            // ToString
            Console.WriteLine("ToString: " + timeSpan.ToString());

            // Parse
            Console.WriteLine("Parse: " + TimeSpan.Parse("05:04:54"));

        }
    }
}