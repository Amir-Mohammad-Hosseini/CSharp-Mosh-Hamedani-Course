namespace ExerciseDatabaseConnection
{
    public class SqlConnection : DbConnection
    {
        public SqlConnection(string connectionString) : base(connectionString)
        {

        }
        public override void Open()
        {
            Console.WriteLine("Open Sql connection");
        }

        public override void Close()
        {
            Console.WriteLine("Close Sql connection");
        }
    }
}