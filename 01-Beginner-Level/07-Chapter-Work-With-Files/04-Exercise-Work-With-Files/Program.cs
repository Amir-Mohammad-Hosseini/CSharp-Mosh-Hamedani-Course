namespace ExerciseWorkWithFiles
{
    class Program
    {
        static readonly string path = @"K:\Cisco.Packet.Tracer.v8.2.1.0.118.x64_p30download.com\Read Me.txt";
        static readonly string content = File.ReadAllText(path);
        static readonly List<string> contentWords = content.Split(" " , StringSplitOptions.RemoveEmptyEntries).ToList();

        static void Exercise1 ()
        {

            Console.WriteLine("Number Of Words: " + contentWords.Count);
        }

        static void Exercise2()
        {
            var longestWord = "";
            foreach (var word in contentWords)
            {
                if (word.Length > longestWord.Length)
                    longestWord = word;
            }
            Console.WriteLine("Longest word: " + longestWord);
        }
        static void Main(string[] args)
        {
            Exercise1();
            Exercise2();
        }
    }
}