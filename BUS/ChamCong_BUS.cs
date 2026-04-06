using DTO;
using System.Data;
using System;

public class ChamCong_BUS
{
    public static DataTable LayChamCongTheoNgay(DateTime ngay)
    {
        return ChamCong_DAO.LayChamCongTheoNgay(ngay);
    }

    public static bool LuuChamCong(ChamCong_DTO cc)
    {
        return ChamCong_DAO.LuuChamCong(cc);
    }

    public static string TaoMaChamCong()
    {
        return ChamCong_DAO.TaoMaChamCong();
    }
    public static bool CapNhatChamCong(ChamCong_DTO cc)
    {
        return ChamCong_DAO.CapNhatChamCong(cc);
    }
    public static bool KiemTraChamCong(string maNhanVien, DateTime ngayLam)
    {
        return ChamCong_DAO.KiemTraChamCong(maNhanVien, ngayLam);
    }
    public static DataTable LayChamCongChoQuanLy(string maQuanLy, DateTime ngay)
    {
        return ChamCong_DAO.LayChamCongChoQuanLy(maQuanLy, ngay);
    }
    public static DataTable LayChamCongTheoNhanVien(string maNV, DateTime ngay)
    {
        return ChamCong_DAO.LayChamCongTheoNhanVien(maNV, ngay);
    }



}
