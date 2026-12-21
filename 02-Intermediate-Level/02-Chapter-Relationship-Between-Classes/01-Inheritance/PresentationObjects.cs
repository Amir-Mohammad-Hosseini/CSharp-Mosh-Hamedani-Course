namespace Inheritance
{
    public class PresentationObjects
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public void Copy()
        {
            Console.WriteLine("Obejct copied to clipboard.");
        }
        public void Duplicate()
        {
            Console.WriteLine("object was duplicated.");
        }

    }
}