using System.Collections;

namespace ExerciseWorkflowEngine
{
    public class Workflow
    {
        public List<IActivity> Activities { get; } = new List<IActivity>();
        public void Execute(IActivity activity)
        {
                Console.WriteLine(activity);
        }
    }
}