namespace src
{
    class DbRepository
    {
        public static string connectionString;
 
        static DbRepository() {
            ConfigurationManager configuration = new ConfigurationManager();
            connectionString = configuration.GetConnectionString();
        }

        public void GetData()
        {
            Console.WriteLine("connectionString: " + connectionString);
        }
    }

    class ConfigurationManager
    {
        public string GetConnectionString()
        {
            return "local DB";
        }
    }
}