using MySql.Data.MySqlClient;

namespace KanbanServer.Repositories
{
    public static class Db
    {
        public static string ConnectionString = "Server=localhost;Database=kanban_db;Uid=root;Pwd=1234;Charset=utf8;";
        
        public static MySqlConnection CreateConnection()
        {
            MySqlConnection connection = new MySqlConnection(ConnectionString);
            return connection;
        }
    }
}