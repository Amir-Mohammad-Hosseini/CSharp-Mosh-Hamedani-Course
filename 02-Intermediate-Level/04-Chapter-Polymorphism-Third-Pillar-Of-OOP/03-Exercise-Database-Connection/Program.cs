namespace ExerciseDatabaseConnection
{
    class Program
    {
        static void Main(string[] args)
        {
            var sqlConnection = new SqlConnection("SQL DATABASE CONNECTION");
            var oracleConnection = new OracleConnection("ORACLE DATABASE CONNECTION");

            sqlConnection.Open();
            sqlConnection.Close();

            oracleConnection.Open();
            oracleConnection.Close();

            try
            {
                var invalidSqlConnection = new SqlConnection(null);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                var invalidOracleConnection = new OracleConnection("     ");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}