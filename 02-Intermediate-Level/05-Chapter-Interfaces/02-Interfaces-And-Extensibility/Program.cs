namespace InterfacesAndExtensibility
{
    class Program
    {
        static void Main(string[] args)
        {
            var dbMigrator = new DbMigrator(new ConsoleLogger());
            dbMigrator.Migrate();

            var dbMigrator1 = new DbMigrator(new FileLogger(@"C:\Users\pc\Downloads\log.txt"));
            dbMigrator1.Migrate();

        }
    }
}