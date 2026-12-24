using System.IO;
using System.Collections;
namespace UpcastingAndDowncasting
{
    class Program
    {
        static void Main(string[] args)
        {
            Text text = new Text();
            Shape shape = text;

            text.Width = 200;
            shape.Width = 100;

            Console.WriteLine("Text width: " + text.Width); // 100


            StreamReader reader = new StreamReader(new MemoryStream());

            var list = new ArrayList();
            list.Add(1);
            list.Add("Amir");
            list.Add(new Text());

            var anotherList = new List<Shape>();

            // Downcasting
            Shape shape1 = new Text();
            Text text1 = (Text) shape1;
            text1.FontSize = 16;
        }
    }
}