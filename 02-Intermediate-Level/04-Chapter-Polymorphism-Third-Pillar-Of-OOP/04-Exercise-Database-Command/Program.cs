namespace ExerciseDatabaseCommand
{

    class Program
    {
        static void Main(string[] args)
        {
            var sqlConnection = new SqlConnection("SQL DATABASE CONNECTION");
            var oracleConnection = new OracleConnection("ORACLE DATABASE CONNECTION");

            var sqlDbCommand = new DbCommand(sqlConnection , "Execute this command");
            sqlDbCommand.Execute();
        }
    }
}