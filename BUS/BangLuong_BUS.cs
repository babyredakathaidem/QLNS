using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class BangLuong_BUS
    {
        public static DataTable TinhLuongTheoThang(int thang, int nam)
        {
            return BangLuong_DAO.TinhLuongTheoThang(thang, nam);
        }

        public static bool LuuLuong(BangLuong_DTO dto)
        {
            return BangLuong_DAO.ThemOrCapNhat(dto);
        }
        public static decimal LayLuongCoBan(string maNV)
        {
            return BangLuong_DAO.LayLuongCoBan(maNV);
        }
        public static int DemSoNgayLam(string maNV, DateTime tuNgay, DateTime denNgay)
        {
            return BangLuong_DAO.DemSoNgayLam(maNV, tuNgay, denNgay);
        }
        public static int DemSoNgayNghi(string maNV, DateTime tuNgay, DateTime denNgay)
        {
            return BangLuong_DAO.DemSoNgayNghi(maNV, tuNgay, denNgay);
        }
        public static DataTable TinhLuongTheoChamCong(int thang, int nam)
        {
            return BangLuong_DAO.TinhLuongTheoChamCong(thang, nam);
        }
        public static bool DaCoBangLuong(string maNV, DateTime tuNgay, DateTime denNgay)
        {
            return BangLuong_DAO.DaCoBangLuong(maNV, tuNgay, denNgay);
        }


    }
}
