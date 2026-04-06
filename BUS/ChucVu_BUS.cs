using DAO;
using System.Data;

namespace BUS
{
    public class ChucVu_BUS
    {
        public static DataTable LayTatCa()
        {
            return ChucVu_DAO.LayTatCa();
        }
    }
}
