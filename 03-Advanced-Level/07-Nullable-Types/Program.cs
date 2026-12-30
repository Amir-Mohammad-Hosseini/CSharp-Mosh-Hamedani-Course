namespace NullableTypes
{
    class Program
    {
        static void Main(string[] args)
        {
            DateTime? date = null;

            Console.WriteLine("GetValueOrDefault() " + date.GetValueOrDefault());
            Console.WriteLine("HasValue " + date.HasValue);
            //Console.WriteLine("Value " + date.Value);

            DateTime? date1 = new DateTime(2014, 1, 1);
            DateTime date2 = date1.Value;

            DateTime? date3 = null;
            DateTime date4;

            if (date3 != null)
                date4 = date3.Value;
            else
                date4 = DateTime.Today;

            Console.WriteLine(date4);

        }
    }
}