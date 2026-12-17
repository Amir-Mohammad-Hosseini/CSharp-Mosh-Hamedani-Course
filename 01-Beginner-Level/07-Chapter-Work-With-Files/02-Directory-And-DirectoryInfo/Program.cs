namespace DirectoryAndDirectoryInfo
{
    class Program
    {
        static void Main(string[] args)
        {
            var path = @"K:\C#";
            var path1 = @"K:\Term-7";
            Directory.CreateDirectory(path);
            var files = Directory.GetFiles(path1, "*.*", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                Console.WriteLine(file);
            }

            var directories = Directory.GetDirectories(path1 , "*.*" , SearchOption.AllDirectories);
            foreach (var directory in directories)
            {
                Console.WriteLine(directory);
            }

            Directory.Exists("...");

            var directoreInfo = new DirectoryInfo(path1);
            directoreInfo.GetFiles();
            directoreInfo.GetDirectories();
        }
    }
}