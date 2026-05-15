using System;
using MySql.Data.MySqlClient;

namespace EventIS
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Server=localhost;Port=3306;Database=eventdb;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection() => new MySqlConnection(connectionString);
    }
}