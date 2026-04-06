using QLNS.DAO;
using System;
using System.Data.SqlClient;

namespace DAO
{
    public class HeThong_DAO
    {
        public static void BackupDatabase(string path)
        {
            string query = $"BACKUP DATABASE QUANLYNS TO DISK = '{path}'";
            DataProvider.ExecuteNonQuery(query);
        }

        public static void RestoreDatabase(string path)
        {
            string dbName = "QUANLYNS";
            string query = $@"
                            USE master;
                            ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                            RESTORE DATABASE [{dbName}] FROM DISK = N'{path}' WITH REPLACE;
                            ALTER DATABASE [{dbName}] SET MULTI_USER;
                            ";

            DataProvider.ExecuteNonQuery(query);
        }
    }
}
