namespace ExerciseDatabaseCommand
{

    class Program
    {
        static void Main(string[] args)
        {
            var sqlConnection = new SqlConnection("SQL DATABASE CONNECTION");
            var oracleConnection = new OracleConnection("ORACLE DATABASE CONNECTION");

            var sqlDbCommand = new DbCommand(sqlConnection , "SELECT * FROM users");
            sqlDbCommand.Execute();

            var oracleDbCommand = new DbCommand(oracleConnection, "SELECT * FROM products");
            oracleDbCommand.Execute();
        }
    }
}