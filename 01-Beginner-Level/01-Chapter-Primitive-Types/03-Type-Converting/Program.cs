namespace TypeConverting
{
    class Program
    {
        static void Main(string[] args)
        {
            byte b1 = 1;
            int i1 = b1;
            Console.WriteLine(i1);

            int i2 = 7;
            byte b2 = (byte)i2;
            Console.WriteLine(b2);

            int i3 = 1000;
            byte b3 = (byte)i3;
            Console.WriteLine(b3);

            var number = "1234";
            int intConvertedNumber = Convert.ToInt32(number);
            Console.WriteLine(intConvertedNumber);

            try
            {
                string str = "true";
                bool booleanConvertedStr = Convert.ToBoolean(str);
                Console.WriteLine(booleanConvertedStr);

                byte byteConvertedNumber = Convert.ToByte(number);
                Console.WriteLine(byteConvertedNumber);

            }
            catch (Exception) {
                Console.WriteLine("The number could not be converted to a byte.");
            }


            //byte byteConvertedNumber = (byte)Convert.ToInt16(number);
        }
    }
}