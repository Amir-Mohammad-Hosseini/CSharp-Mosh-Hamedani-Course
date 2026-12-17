namespace FileAndFileInfo
{
    class Program
    {
        static void Main(string[] args)
        {
            var path = @"C:\Users\pc\Pictures\Saved Pictures\herm-Socrates-half-original-Greek-Capitoline-Museums.jpg";
            var path1 = @"K:\C#\exercise_files\exercise_files\8. Working with Text __ 8.1 Working With Text Solutions\Strings.cs";

            File.Copy(@"C:\Users\pc\Pictures\Saved Pictures\photo_9_2026-10-06_23-25-13.jpg", @"C:\Users\pc\Pictures\Saved Pictures\Amir-Temp-Picture.jpg" ,true);

            File.Delete(path);
            if (File.Exists(path))
            {
                // ...
            }
            var content = File.ReadAllText(path1);
            Console.WriteLine(content);

            var fileInfo = new FileInfo(path);
            fileInfo.CopyTo("...");
            fileInfo.Delete();

            if (fileInfo.Exists)
            {
                // ...
            }
        }
    }
}