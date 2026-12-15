using System.Text;
namespace StringBuilders
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = new StringBuilder();
            builder.Append('-', 10);
            builder.AppendLine();
            builder.Append("Header");
            builder.AppendLine();
            builder.Append('-', 10);
            builder.AppendLine();

            Console.WriteLine(builder);

            builder.Replace('-', '+');
            Console.WriteLine(builder);

            builder.Remove(0, 10);
            Console.WriteLine(builder);

            builder.Insert(0 , new string('-' , 10));
            Console.WriteLine(builder);
        }
    }
}