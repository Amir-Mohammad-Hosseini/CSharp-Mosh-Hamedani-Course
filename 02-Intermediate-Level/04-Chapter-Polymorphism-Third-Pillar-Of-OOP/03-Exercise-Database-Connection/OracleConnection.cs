namespace ExerciseDatabaseConnection
{
    public class OracleConnection : DbConnection
    {
        public OracleConnection(string connectionString) : base(connectionString)
        {

        }
        public override void Open()
        {
            Console.WriteLine("Open Oracle connection");
        }

        public override void Close()
        {
            Console.WriteLine("Close Oracle connection");
        }
    }
}