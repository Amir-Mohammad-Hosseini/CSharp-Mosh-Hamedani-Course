namespace Indexers
{
    class Program
    {
        static void Main(string[] args)
        {
            var cookie = new HttpCookie();
            cookie["name"] = "Amir";
            Console.WriteLine(cookie["name"]);
        }
    }
}