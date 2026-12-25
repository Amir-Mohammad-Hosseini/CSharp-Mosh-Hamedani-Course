namespace ExerciseDatabaseConnection
{

    public abstract class DbConnection
    {
        public string ConnectionString { get;private set; }
        public TimeSpan Timeout { get; set; }

        public DbConnection(string connectionString)
        {
            if (String.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string is not valid!");
            }
            ConnectionString = connectionString;
        }

        public abstract void Open();
        public abstract void Close();

    }
}