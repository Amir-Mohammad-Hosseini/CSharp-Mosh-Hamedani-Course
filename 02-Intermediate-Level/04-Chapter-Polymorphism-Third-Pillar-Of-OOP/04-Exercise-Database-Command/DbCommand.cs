namespace ExerciseDatabaseCommand
{
    public class DbCommand
    {
        public DbConnection Connection { get; private set; }
        public string Instruction { get; private set; }

        public DbCommand(DbConnection dbConnection, string instruction)
        {
            if (dbConnection == null)
            {
                throw new ArgumentNullException(nameof(dbConnection) , "Database connection must not be null");
            }
            if (String.IsNullOrWhiteSpace(instruction))
            {
                throw new ArgumentException("Instruction is invalid" , nameof(instruction));
            }
            Connection = dbConnection;
            Instruction = instruction;
        }
        public void Execute ()
        {
                Connection.Open();
                Console.WriteLine(Instruction);
                Connection.Close();
        }
    }
}