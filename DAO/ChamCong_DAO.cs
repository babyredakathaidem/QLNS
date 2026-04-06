using DTO;
using QLNS.DAO;
using System.Data.SqlClient;
using System.Data;
using System;

public class ChamCong_DAO
{
    public static DataTable LayChamCongTheoNgay(DateTime ngay)
    {
        string query = @"
            SELECT ISNULL(CC.MaChamCong, '') AS MaChamCong,  
                   NV.MaNhanVien, NV.HoTen, @Ngay AS NgayLam,
                   CAST(ISNULL(CC.DiemDanh, 0) AS BIT) AS DiemDanh
            FROM NhanVien NV
            LEFT JOIN ChamCong CC ON NV.MaNhanVien = CC.MaNhanVien AND CC.NgayLam = @Ngay
            WHERE NV.MaNhanVien <> 'AD0001'";

        SqlParameter[] para = {
            new SqlParameter("@Ngay", ngay)
        };
        return DataProvider.ExecuteQuery(query, para);
    }

    public static bool LuuChamCong(ChamCong_DTO cc)
    {
        string query = @"
            IF NOT EXISTS (
                SELECT 1 FROM ChamCong WHERE MaNhanVien = @MaNhanVien AND NgayLam = @NgayLam
            )
            INSERT INTO ChamCong (MaChamCong, MaNhanVien, NgayLam, DiemDanh)
            VALUES (@MaChamCong, @MaNhanVien, @NgayLam, @DiemDanh)";

        SqlParameter[] para = {
            new SqlParameter("@MaChamCong", cc.MaChamCong),
            new SqlParameter("@MaNhanVien", cc.MaNhanVien),
            new SqlParameter("@NgayLam", cc.NgayLam),
            new SqlParameter("@DiemDanh", cc.DiemDanh)
        };
        return DataProvider.ExecuteNonQuery(query, para) > 0;
    }

    public static string TaoMaChamCong()
    {
        string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(MaChamCong, 3, LEN(MaChamCong)-2) AS INT)), 0) + 1 FROM ChamCong";
        object result = DataProvider.ExecuteScalar(query);
        return "CC" + ((int)result).ToString("D4");
    }
    public static bool CapNhatChamCong(ChamCong_DTO cc)
    {
        string query = @"
        UPDATE ChamCong 
        SET DiemDanh = @DiemDanh 
        WHERE MaNhanVien = @MaNhanVien AND NgayLam = @NgayLam";

        SqlParameter[] para = {
        new SqlParameter("@DiemDanh", cc.DiemDanh),
        new SqlParameter("@MaNhanVien", cc.MaNhanVien),
        new SqlParameter("@NgayLam", cc.NgayLam)
    };

        return DataProvider.ExecuteNonQuery(query, para) > 0;
    }

    public static bool KiemTraChamCong(string maNhanVien, DateTime ngayLam)
    {
        string query = @"
        SELECT COUNT(*) 
        FROM ChamCong 
        WHERE MaNhanVien = @MaNhanVien AND NgayLam = @NgayLam";

        SqlParameter[] para = {
        new SqlParameter("@MaNhanVien", maNhanVien),
        new SqlParameter("@NgayLam", ngayLam)
    };

        object result = DataProvider.ExecuteScalar(query, para);
        int count = result != null ? Convert.ToInt32(result) : 0;
        return count > 0;
    }
    public static DataTable LayChamCongChoQuanLy(string maQuanLy, DateTime ngay)
    {
        string query = @"
        SELECT ISNULL(CC.MaChamCong, '') AS MaChamCong,
               NV.MaNhanVien, NV.HoTen, @Ngay AS NgayLam,
               CAST(ISNULL(CC.DiemDanh, 0) AS BIT) AS DiemDanh
        FROM NhanVien NV
        LEFT JOIN ChamCong CC ON NV.MaNhanVien = CC.MaNhanVien AND CC.NgayLam = @Ngay
        WHERE NV.MaNhanVien = @MaQuanLy
              OR NV.MaNhanVien LIKE 'NV%'";

        SqlParameter[] para = {
        new SqlParameter("@Ngay", ngay),
        new SqlParameter("@MaQuanLy", maQuanLy)
    };

        return DataProvider.ExecuteQuery(query, para);
    }
    public static DataTable LayChamCongTheoNhanVien(string maNV, DateTime ngay)
    {
        string query = @"
        SELECT ISNULL(CC.MaChamCong, '') AS MaChamCong,  
               NV.MaNhanVien, NV.HoTen, @Ngay AS NgayLam,
               CAST(ISNULL(CC.DiemDanh, 0) AS BIT) AS DiemDanh
        FROM NhanVien NV
        LEFT JOIN ChamCong CC ON NV.MaNhanVien = CC.MaNhanVien AND CC.NgayLam = @Ngay
        WHERE NV.MaNhanVien = @MaNV";

        SqlParameter[] para = {
        new SqlParameter("@Ngay", ngay),
        new SqlParameter("@MaNV", maNV)
    };

        return DataProvider.ExecuteQuery(query, para);
    }

}
