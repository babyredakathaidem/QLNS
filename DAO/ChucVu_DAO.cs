using QLNS.DAO;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class ChucVu_DAO
    {
        public static DataTable LayTatCa()
        {
            string query = "SELECT MaChucVu, TenChucVu FROM ChucVu";
            return DataProvider.ExecuteQuery(query);
        }
    }
}
