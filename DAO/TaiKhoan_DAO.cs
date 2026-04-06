using System;
using System.Data;
using DTO;
using System.Data.SqlClient;
using QLNS.DAO;
using System.Linq;
using System.Net.Mail;
using System.Net;

namespace DAO
{
    public class TaiKhoan_DAO
    {
        public static DataTable GetAll()
        {
            string query = @"
        SELECT tk.TenDangNhap,tk.MatKhau, tk.MaNhanVien, nv.HoTen, tk.Quyen
        FROM TaiKhoan tk
        JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
        WHERE tk.Quyen <> 'Admin'";
            return DataProvider.ExecuteQuery(query);
        }

        public TaiKhoan_DTO DangNhap(string tenDangNhap, string matKhau)
        {
            string query = @"SELECT tk.TenDangNhap, tk.MaNhanVien, tk.Quyen, nv.HoTen, tk.MatKhau
                            FROM TaiKhoan tk
                            JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                            WHERE tk.TenDangNhap = @TenDangNhap AND tk.MatKhau = @MatKhau";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau)
            };

            DataTable dt = DataProvider.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new TaiKhoan_DTO
                {
                    TenDangNhap = row["TenDangNhap"].ToString(),
                    MatKhau = row["MatKhau"].ToString(),
                    Quyen = row["Quyen"].ToString(),
                    MaNhanVien = row["MaNhanVien"].ToString(),
                    HoTen = row["HoTen"].ToString()
                };
            }
            return null; // Đăng nhập thất bại
        }
        public static void Them(string maNhanVien, string tenDangNhap, string matKhau, string quyen)
        {
            string query = "INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, Quyen) VALUES (@maNV, @tdn, @mk, @quyen)";
            SqlParameter[] parameters = {
        new SqlParameter("@maNV", maNhanVien),
        new SqlParameter("@tdn", tenDangNhap),
        new SqlParameter("@mk", matKhau),
        new SqlParameter("@quyen", quyen)
    };

            DataProvider.ExecuteNonQuery(query, parameters);
        }


        public static bool CapNhat(TaiKhoan_DTO tk)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @mk, Quyen = @q WHERE TenDangNhap = @tdn";
            SqlParameter[] parameters = {
            new SqlParameter("@tdn", tk.TenDangNhap),
            new SqlParameter("@mk", tk.MatKhau),
            new SqlParameter("@q", tk.Quyen)
        };
            return DataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool Xoa(string tenDangNhap)
        {
            string query = "DELETE FROM TaiKhoan WHERE TenDangNhap = @tdn";
            SqlParameter[] parameters = {
            new SqlParameter("@tdn", tenDangNhap)
        };
            return DataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool DoiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE TenDangNhap = @TenDangNhap";
            SqlParameter[] parameters = {
                new SqlParameter("@MatKhauMoi", matKhauMoi),
                new SqlParameter("@TenDangNhap", tenDangNhap)
            };

            return DataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public static string LayEmailNhanVien(string tenDangNhap)
        {
            string query = @"SELECT Email 
                             FROM NhanVien nv
                             JOIN TaiKhoan tk ON nv.MaNhanVien = tk.MaNhanVien
                             WHERE tk.TenDangNhap = @TenDangNhap";

            SqlParameter[] parameters = {
                new SqlParameter("@TenDangNhap", tenDangNhap)
            };

            object result = DataProvider.ExecuteScalar(query, parameters);
            return result?.ToString();
        }
        public static string LayHoTenNhanVien(string tenDangNhap)
        {
            string query = @"SELECT HoTen 
                             FROM NhanVien nv
                             JOIN TaiKhoan tk ON nv.MaNhanVien = tk.MaNhanVien
                             WHERE tk.TenDangNhap = @TenDangNhap";

            SqlParameter[] parameters = {
                new SqlParameter("@TenDangNhap", tenDangNhap)
            };

            object result = DataProvider.ExecuteScalar(query, parameters);
            return result?.ToString();
        }
        public static bool KiemTraMatKhau(string tenDangNhap, string matKhauMaHoa)
        {
            string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";

            SqlParameter[] parameters =
            {
        new SqlParameter("@TenDangNhap", tenDangNhap),
        new SqlParameter("@MatKhau", matKhauMaHoa)
    };

            int result = (int)DataProvider.ExecuteScalar(query, parameters);
            return result > 0;
        }

        public static bool GuiEmailKhoiPhuc(string email, string username, string newPassword)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("hydrajr57@gmail.com", "nydv jrkn cjsp xcju"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("hydrajr57@gmail.com", "Hệ Thống QLNS"),
                    Subject = "Khôi Phục Mật Khẩu",
                    Body = $"Tên đăng nhập: {username}\nMật khẩu mới: {newPassword}",
                    IsBodyHtml = false,
                };
                mailMessage.To.Add(email);

                smtpClient.Send(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                // Ghi log lỗi
                System.Diagnostics.Debug.WriteLine($"Lỗi gửi mail: {ex.Message}");
                return false;
            }
        }
        public static (string, string) DatLaiMatKhauBangEmail(string email)
        {
            string username = "";

            string query = @"
        SELECT a.TenDangNhap
        FROM TaiKhoan a
        JOIN NhanVien ns ON a.MaNhanVien = ns.MaNhanVien
        WHERE ns.Email = @Email";

            SqlParameter[] parameters = {
        new SqlParameter("@Email", email)
    };

            using (SqlDataReader reader = DataProvider.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    username = reader["TenDangNhap"].ToString();
                }
            }

            return (username, "");
        }
        private static string GenerateRandomPassword()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, 8).Select(s => s[random.Next(s.Length)]).ToArray());
        }
        // Trong TaiKhoan_DAO.cs
        public static bool KiemTraEmailTonTai(string email)
        {
            string query = "SELECT COUNT(*) FROM NhanVien WHERE Email = @Email";
            SqlParameter[] parameters = { new SqlParameter("@Email", email) };

            object result = DataProvider.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

    }

}
