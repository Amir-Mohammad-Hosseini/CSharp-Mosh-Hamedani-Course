namespace ExtensionMethods
{
    class Program
    {
        static void Main(string[] args)
        {
            string post = "This is supposed to be a very long blog post biah biah biah...";
            var shortedPost = post.Shorten(5);

            Console.WriteLine(shortedPost);

            IEnumerable<int> numbers = new List<int>() { 20 , 70 , 43 , 55};
            var max = numbers.Max();
            Console.WriteLine(max);
        }
    }
}