using DTO;
using QLNS.DAO;
using System.Data.SqlClient;
using System.Data;
using System;

public class BangLuong_DAO
{
    public static DataTable TinhLuongTheoChamCong(int thang, int nam)
    {
        string query = @"
        SELECT nv.MaNhanVien, nv.HoTen,
               COUNT(cc.DiemDanh) AS SoNgayLam,
               (SELECT COUNT(*) FROM ChamCong cc2 
                WHERE cc2.MaNhanVien = nv.MaNhanVien 
                  AND MONTH(cc2.NgayLam) = @Thang AND YEAR(cc2.NgayLam) = @Nam 
                  AND cc2.DiemDanh = 0) AS SoNgayNghi,
               cv.LuongCoBan,
               0 AS Thuong,
               0 AS KhauTru,
               (COUNT(cc.DiemDanh) * cv.LuongCoBan / 30) AS LuongThucNhan
        FROM NhanVien nv
        JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
        LEFT JOIN ChamCong cc ON nv.MaNhanVien = cc.MaNhanVien 
                               AND MONTH(cc.NgayLam) = @Thang 
                               AND YEAR(cc.NgayLam) = @Nam 
                               AND cc.DiemDanh = 1
        WHERE nv.MaNhanVien <> 'AD0001'
        GROUP BY nv.MaNhanVien, nv.HoTen, cv.LuongCoBan";

        SqlParameter[] para = {
        new SqlParameter("@Thang", thang),
        new SqlParameter("@Nam", nam)
    };

        return DataProvider.ExecuteQuery(query, para);
    }

    public static DataTable TinhLuongTheoThang(int thang, int nam)
    {
        string query = @"
    SELECT 
        l.MaLuong,
        nv.MaNhanVien,
        nv.HoTen,
        nv.GioiTinh,
        nv.NgaySinh,
        cv.TenChucVu,
        l.SoNgayLam,
        l.SoNgayNghi,
        l.LuongCoBan,
        l.Thuong,
        l.KhauTru,
        l.LuongThucNhan,
        tk.Quyen
    FROM Luong l
    JOIN NhanVien nv ON l.MaNhanVien = nv.MaNhanVien
    JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
    JOIN TaiKhoan tk ON l.MaNhanVien = tk.MaNhanVien
    WHERE MONTH(l.TuNgay) = @Thang AND YEAR(l.TuNgay) = @Nam";

        SqlParameter[] para = {
        new SqlParameter("@Thang", thang),
        new SqlParameter("@Nam", nam)
    };

        return DataProvider.ExecuteQuery(query, para);
    }

    public static bool ThemOrCapNhat(BangLuong_DTO bl)
    {
        string query = @"
                MERGE Luong AS target
                USING (SELECT @MaLuong AS MaLuong) AS source
                ON (target.MaLuong = source.MaLuong)
                WHEN MATCHED THEN
                    UPDATE SET Thuong = @Thuong, KhauTru = @KhauTru, LuongThucNhan = @LuongThucNhan, SoNgaylam = @SoNgayLam, SoNgayNghi = @SoNgayNghi
                WHEN NOT MATCHED THEN
                    INSERT (MaLuong, MaNhanVien,SoNgaylam, SoNgayNghi, LuongCoBan, TuNgay, DenNgay, Thuong, KhauTru, LuongThucNhan)
                    VALUES (@MaLuong, @MaNhanVien,@SoNgayLam, @SoNgayNghi, @LuongCoBan, @TuNgay, @DenNgay, @Thuong, @KhauTru, @LuongThucNhan);";

        SqlParameter[] para = {
                new SqlParameter("@MaLuong", bl.MaLuong),
                new SqlParameter("@MaNhanVien", bl.MaNhanVien),
                new SqlParameter("@LuongCoBan", bl.LuongCoBan),
                new SqlParameter("@SoNgayLam",bl.SoNgayLam),
                new SqlParameter("@SoNgayNghi", bl.SoNgayNghi),
                new SqlParameter("@TuNgay", bl.TuNgay),
                new SqlParameter("@DenNgay", bl.DenNgay),
                new SqlParameter("@Thuong", bl.Thuong),
                new SqlParameter("@KhauTru", bl.KhauTru),
                new SqlParameter("@LuongThucNhan", bl.LuongThucNhan)
            };

        return DataProvider.ExecuteNonQuery(query, para) > 0;

    }
    public static decimal LayLuongCoBan(string maNV)
    {
        string query = @"
        SELECT cv.LuongCoBan 
        FROM NhanVien nv
        JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
        WHERE nv.MaNhanVien = @Ma";

        SqlParameter[] param = { new SqlParameter("@Ma", maNV) };
        object result = DataProvider.ExecuteScalar(query, param);
        return result != null ? Convert.ToDecimal(result) : 0;
    }
    public static int DemSoNgayLam(string maNV, DateTime tuNgay, DateTime denNgay)
    {
        string query = @"
        SELECT COUNT(*) 
        FROM ChamCong 
        WHERE MaNhanVien = @MaNV 
            AND NgayLam BETWEEN @TuNgay AND @DenNgay 
            AND DiemDanh = 1";

        SqlParameter[] parameters =
        {
        new SqlParameter("@MaNV", maNV),
        new SqlParameter("@TuNgay", tuNgay),
        new SqlParameter("@DenNgay", denNgay)
    };

        object result = DataProvider.ExecuteScalar(query, parameters);
        return result != null ? Convert.ToInt32(result) : 0;
    }

    public static int DemSoNgayNghi(string maNV, DateTime tuNgay, DateTime denNgay)
    {
        string query = @"
        SELECT COUNT(*) 
        FROM ChamCong 
        WHERE MaNhanVien = @MaNV 
            AND NgayLam BETWEEN @TuNgay AND @DenNgay 
            AND DiemDanh = 0";

        SqlParameter[] parameters =
        {
        new SqlParameter("@MaNV", maNV),
        new SqlParameter("@TuNgay", tuNgay),
        new SqlParameter("@DenNgay", denNgay)
    };

        object result = DataProvider.ExecuteScalar(query, parameters);
        return result != null ? Convert.ToInt32(result) : 0;
    }
    public static bool DaCoBangLuong(string maNV, DateTime tuNgay, DateTime denNgay)
    {
        string query = @"
        SELECT COUNT(*) FROM Luong
        WHERE MaNhanVien = @Ma
        AND MONTH(TuNgay) = @Thang AND YEAR(TuNgay) = @Nam";

        SqlParameter[] para = {
        new SqlParameter("@Ma", maNV),
        new SqlParameter("@Thang", tuNgay.Month),
        new SqlParameter("@Nam", tuNgay.Year)
    };

        int count = (int)DataProvider.ExecuteScalar(query, para);
        return count > 0;
    }

    


}
