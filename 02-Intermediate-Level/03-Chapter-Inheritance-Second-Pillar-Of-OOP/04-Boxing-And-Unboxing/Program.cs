using System.Collections;

namespace BoxingAndUnboxing
{
    class Program
    {
        static void Main(string[] args)
        {
            var list = new ArrayList();

            list.Add(15); // Boxing happens here -> convert 15 (a number) to a reference
            list.Add("Amir"); //Boxing is not going to happen here
            list.Add(DateTime.Now); // Boxing happens here

            var number = (int)list[0]; // Unboxing happens here
        }
    }
}