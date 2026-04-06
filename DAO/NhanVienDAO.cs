using DTO;
using QLNS.DAO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class NhanVienDAO
    {
        public static List<NhanVienDTO> GetAll()
        {
            string query = @"
                SELECT NS.*, CV.TenChucVu
                FROM NhanVien NS
                JOIN ChucVu CV ON NS.MaChucVu = CV.MaChucVu
                WHERE NS.MaNhanVien <> 'AD0001'";

            DataTable dt = DataProvider.ExecuteQuery(query);
            List<NhanVienDTO> list = new List<NhanVienDTO>();

            foreach (DataRow row in dt.Rows)
            {
                NhanVienDTO nv = new NhanVienDTO
                {
                    MaNhanVien = row["MaNhanVien"].ToString(),
                    HoTen = row["HoTen"].ToString(),
                    GioiTinh = row["GioiTinh"].ToString(),
                    NgaySinh = row.Field<DateTime>("NgaySinh"),
                    SoDienThoai = row["SoDienThoai"].ToString(),
                    Email = row["Email"].ToString(),
                    DiaChi = row["DiaChi"].ToString(),
                    MaChucVu = row["MaChucVu"].ToString(),
                    NgayVaoLam = row.Field<DateTime>("NgayVaoLam"),
                    TenChucVu = row["TenChucVu"].ToString()
                };
                list.Add(nv);
            }

            return list;
        }


        public static bool Insert(NhanVienDTO nv)
        {
            string query = @"INSERT INTO NhanVien 
                (MaNhanVien, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, MaChucVu, NgayVaoLam) 
                VALUES 
                (@Ma, @Ten, @GT, @NS, @SDT, @Email, @DiaChi, @MaCV, @NVL)";

            SqlParameter[] parameters = {
                new SqlParameter("@Ma", nv.MaNhanVien),
                new SqlParameter("@Ten", nv.HoTen),
                new SqlParameter("@GT", nv.GioiTinh),
                new SqlParameter("@NS", nv.NgaySinh),
                new SqlParameter("@SDT", nv.SoDienThoai),
                new SqlParameter("@Email", nv.Email),
                new SqlParameter("@DiaChi", nv.DiaChi),
                new SqlParameter("@MaCV", nv.MaChucVu),
                new SqlParameter("@NVL", nv.NgayVaoLam)
            };

            return DataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool Update(NhanVienDTO nv)
        {
            string query = @"UPDATE NhanVien SET 
                HoTen = @Ten, GioiTinh = @GT, NgaySinh = @NS, SoDienThoai = @SDT, 
                Email = @Email, DiaChi = @DiaChi, MaChucVu = @MaCV, NgayVaoLam = @NVL
                WHERE MaNhanVien = @Ma";

            SqlParameter[] parameters = {
                new SqlParameter("@Ma", nv.MaNhanVien),
                new SqlParameter("@Ten", nv.HoTen),
                new SqlParameter("@GT", nv.GioiTinh),
                new SqlParameter("@NS", nv.NgaySinh),
                new SqlParameter("@SDT", nv.SoDienThoai),
                new SqlParameter("@Email", nv.Email),
                new SqlParameter("@DiaChi", nv.DiaChi),
                new SqlParameter("@MaCV", nv.MaChucVu),
                new SqlParameter("@NVL", nv.NgayVaoLam)
            };

            return DataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool Delete(string maNV)
        {
            string query =@"DELETE FROM ChamCong WHERE MaNhanVien = @Ma;
                           DELETE FROM Luong WHERE MaNhanVien = @Ma;
                          DELETE FROM TaiKhoan WHERE MaNhanVien = @Ma;
                          DELETE FROM NhanVien WHERE MaNhanVien = @Ma;";
            SqlParameter[] param = { new SqlParameter("@Ma", maNV) };
            return DataProvider.ExecuteNonQuery(query, param) > 0;
        }
        public static string SinhMaTheoChucVu(string maChucVu)
        {
            string prefix = maChucVu.Substring(0, 2).ToUpper(); // Ví dụ: NV, QL
            string query = $"SELECT MAX(MaNhanVien) FROM NhanVien WHERE MaNhanVien LIKE '{prefix}%'";
            object result = DataProvider.ExecuteScalar(query);

            int nextNumber = 1;

            if (result != DBNull.Value && result != null)
            {
                string maxMa = result.ToString();
                string numberPart = maxMa.Substring(prefix.Length); // Bỏ prefix
                if (int.TryParse(numberPart, out int currentMax))
                {
                    nextNumber = currentMax + 1;
                }
            }

            return $"{prefix}{nextNumber.ToString("D4")}";
        }
        public static DataTable TimKiem(string keyword)
        {
            string query = @"
        SELECT * FROM NhanVien
        WHERE MaNhanVien LIKE @kw OR HoTen LIKE @kw OR Email LIKE @kw OR SoDienThoai LIKE @kw OR DiaChi LIKE @kw";

            SqlParameter[] param = {
        new SqlParameter("@kw", $"%{keyword}%")
    };

            return DataProvider.ExecuteQuery(query, param);
        }
        public DataTable LayDanhSachNhanVienChamCong()
        {
            string sql = @"
    SELECT 
        NV.MaNhanVien,
        NV.HoTen,
        CV.TenChucVu
    FROM 
        NhanVien NV
        JOIN ChucVu CV ON NV.MaChucVu = CV.MaChucVu
    WHERE 
        NV.MaNhanVien <> 'AD0001'
    ORDER BY 
        NV.HoTen";

            return DataProvider.ExecuteQuery(sql);

        }
        public static DataTable LayNhanVienTheoMa(string maNV)
        {
            string query = "SELECT HoTen FROM NhanVien WHERE MaNhanVien = @Ma";
            SqlParameter[] param = { new SqlParameter("@Ma", maNV) };
            return DataProvider.ExecuteQuery(query, param);
        }

    }
    public class ChucVuDAO
    {
        public static DataTable GetAll()
        {
            string query = "SELECT * FROM ChucVu";
            return DataProvider.ExecuteQuery(query);
        }
    }

}

