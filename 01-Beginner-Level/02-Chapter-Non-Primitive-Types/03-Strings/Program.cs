namespace Strings
{
    class Program
    {
        static void Main(string[] args)
        {
            var firstName = "Amir";
            string lastName = "Hosseini";

            var fullName = firstName + " " + lastName;
            Console.WriteLine(fullName);

            string myFullName = string.Format("My name is {0} {1}" , firstName , lastName);
            Console.WriteLine(myFullName);

            var nanmes = new string[3] {"Amir" , "Ava" , "Jeri"};
            string formattedNames = string.Join(", ", nanmes);
            Console.WriteLine(formattedNames);

            var text = "Hi Amir\nLook into the paths\nc:\\projects\\project1\\folder1\nc:\\documents\\document1\\index.html";
            var formattedText = @"
Hi Amir
Look into the paths
c:\projects\project1\folder1
c:\documents\document1\index.html";
            Console.WriteLine(formattedText);

        }
    }
}