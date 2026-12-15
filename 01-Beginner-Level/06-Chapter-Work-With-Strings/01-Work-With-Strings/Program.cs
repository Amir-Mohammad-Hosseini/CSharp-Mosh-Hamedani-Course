namespace WorkWithStrings
{
    class Program
    {
        static void Main(string[] args)
        {
            // ================= String methods =================
            var fullName = "Amir Hosseini   ";
            Console.WriteLine("Trim: " + fullName.Trim());
            Console.WriteLine("ToUpper: " + fullName.Trim().ToUpper());

            var index = fullName.IndexOf(' ');
            var firstName = fullName.Substring(0, index);
            Console.WriteLine("First name: " + firstName);
            var lastName = fullName.Substring(index + 1);
            Console.WriteLine("Last name: " + lastName);

            var names = fullName.Split(" ");
            Console.WriteLine("First name: " + names[0]);
            Console.WriteLine("Last name: " + names[1]);

            Console.WriteLine(fullName.Replace("Amir", "Amirmohammad"));

            if (String.IsNullOrEmpty("  ")) // This block does not execute
            {
                Console.WriteLine("Invalid");
            }

            if (String.IsNullOrWhiteSpace("   "))
            {
                Console.WriteLine("Invalid");
            }

            var str = "21";
            var age = Convert.ToInt32(str);

            float price = 29.95f;

            Console.WriteLine(price.ToString("C"));

            // ================= Summarization Texts =================

            var sentence = "This is going to be a really really really really really long text.";
            var summerizedSentence = StringUtility.SummerizeText(sentence);
            Console.WriteLine(summerizedSentence);
        }

    }
}