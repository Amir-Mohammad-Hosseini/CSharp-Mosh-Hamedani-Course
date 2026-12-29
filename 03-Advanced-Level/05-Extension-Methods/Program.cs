namespace ExtensionMethods
{
    class Program
    {
        static void Main(string[] args)
        {
            string post = "This is supposed to be a very long blog post biah biah biah...";
            var shortedPost = post.Shorten(5);

            Console.WriteLine(shortedPost);
        }
    }
}