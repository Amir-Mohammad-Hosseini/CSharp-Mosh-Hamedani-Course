namespace ExerciseStackOverflowPostProject
{
    class Program
    {
        static void Main(string[] args)
        {
            var post = new Post();
            post.Title = "How to code with C#";
            post.Description = "I have a question in this session: How can I write code with C# ? Is it easy ?";
            Console.WriteLine(@$"{post.Title}
{post.Description}
{post.CreatedDate}");
            
                        post.VoteDown();
            
                        post.VoteUp();
                        post.VoteUp();
                        post.VoteUp();
                        post.VoteUp();
                        post.VoteUp();
            
                        post.VoteDown();
                        post.VoteDown();

            post.VoteUp();
            post.VoteUp();
            post.VoteUp();

            Console.WriteLine($"Votes in this posts are: {post.Vote}");
        }
    }
}