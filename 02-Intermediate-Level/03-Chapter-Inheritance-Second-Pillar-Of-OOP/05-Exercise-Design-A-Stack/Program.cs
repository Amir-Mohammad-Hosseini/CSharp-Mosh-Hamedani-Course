namespace ExerciseDesignAStack
{
    class Program
    {
        static void Main(string[] args)
        {
            var stack = new Stack();

            try
            {
                stack.Push(1);
                stack.Push(15);
                stack.Push("Amir");
                stack.Push("Ava");
                stack.Push(DateTime.Now);

                stack.Push(null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                var firstPop = stack.Pop();
                var secondPop = stack.Pop();
                Console.WriteLine("Pop: " + firstPop);
                Console.WriteLine("Pop: " + secondPop);

                var aPop = stack.Pop();
                var bPop = stack.Pop();
                var cPop = stack.Pop();
                var dPop = stack.Pop();


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


        }
    }
}