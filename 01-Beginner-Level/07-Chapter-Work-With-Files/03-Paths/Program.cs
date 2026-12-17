namespace Paths {
    class Program
{
    static void Main(string[] args)
    {
            var path = @"K:\C#\exercise_files\exercise_files\8. Working with Text __ 8.1 Working With Text Solutions\Strings.cs";

            var lastDotIndex = path.LastIndexOf(".");
            var extension = path.Substring(lastDotIndex);
            Console.WriteLine("Extension: " + extension);

            Console.WriteLine("Extension: " + Path.GetExtension(path));
            Console.WriteLine("File Name: " + Path.GetFileName(path));
            Console.WriteLine("File Name Without Extension: " + Path.GetFileNameWithoutExtension(path));
            Console.WriteLine("Directory Name: " + Path.GetDirectoryName(path));



        }
    }
}