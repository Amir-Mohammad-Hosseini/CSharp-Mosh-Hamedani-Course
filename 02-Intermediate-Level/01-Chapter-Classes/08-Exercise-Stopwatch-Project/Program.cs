using System.Threading.Tasks;
namespace ExerciseStopwatchProject
{
    partial class Program
    {
        static async Task Main(string[] args)
        {
            var stopWatch = new Stopwatch();

            try
            {
                // First time Stopwatch duration
                stopWatch.Start();

                await Task.Delay(2000);

                stopWatch.Stop();

                Console.WriteLine("Duration: " + stopWatch.Duration.TotalSeconds);

                // Second time Stopwatch duration
                stopWatch.Start();

                await Task.Delay(2000);
                Console.WriteLine("Duration: " + stopWatch.Duration.TotalSeconds);

                stopWatch.Stop();

                Console.WriteLine("Duration: " + stopWatch.Duration.TotalSeconds);

            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }

        }
    }
}