namespace ExerciseStackOverflowPostProject
{
    public class Post
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime CreatedDate
        { get; private set; }
        private int _vote = 0;
        public int Vote
        {
            get
            {
                return _vote;
            }
        }

        public Post()
        {
            CreatedDate = DateTime.Now;
        }

        public void VoteUp()
        {
            _vote += 1;
        }
        public void VoteDown()
        {
            _vote -= 1;
        }

    }
}