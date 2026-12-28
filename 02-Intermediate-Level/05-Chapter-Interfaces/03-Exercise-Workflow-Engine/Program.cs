namespace ExerciseWorkflowEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            var engine = new WorkflowEngine();

            var videoWorkflow = new Workflow();
            var sendEmailWorkflow = new Workflow();

            videoWorkflow.Activities.Add(new UploadVideo());
            videoWorkflow.Activities.Add(new SendEmail());

            engine.Run(videoWorkflow);
        }
    }
}