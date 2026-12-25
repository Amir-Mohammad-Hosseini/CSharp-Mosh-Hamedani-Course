namespace ExerciseDatabaseCommand
{
    public class DbCommand
    {
        public DbConnection DbConnection { get; private set; }
        public string Instruction { get; private set; }

        public DbCommand(DbConnection dbConnection, string instruction)
        {
            if (dbConnection == null)
            {
                throw new ArgumentNullException("Database connection must not be null");
            }
            if (String.IsNullOrWhiteSpace(instruction))
            {
                throw new ArgumentException("Instruction is invalid");
            }
            DbConnection = dbConnection;
            Instruction = instruction;
        }
        public void Execute ()
        {
            if (DbConnection is DbConnection)
            {
                DbConnection.Open();
                Console.WriteLine(Instruction);
                DbConnection.Close();
            }
        }
    }
}