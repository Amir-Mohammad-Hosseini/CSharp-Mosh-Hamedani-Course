namespace Delegates
{
    class Program
    {
        static void Main(string[] args)
        {
            var photoProcess = new PhotoProcessor();
            photoProcess.Process("C:photos\\image1.png");
        }
    }
}