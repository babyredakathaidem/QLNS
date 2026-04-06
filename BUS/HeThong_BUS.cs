using DAO;

namespace BUS
{
    public class HeThong_BUS
    {
        public static void Backup(string path)
        {
            HeThong_DAO.BackupDatabase(path);
        }

        public static void Restore(string path)
        {
            HeThong_DAO.RestoreDatabase(path);
        }
    }
}
