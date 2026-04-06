using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Common;
using DAO;
using DTO;

namespace BUS
{
    public class TaiKhoan_BUS
    {
        public static DataTable LayTatCa()
        {
            return TaiKhoan_DAO.GetAll();
        }

        private readonly TaiKhoan_DAO _taiKhoanDAO = new TaiKhoan_DAO();

        public async Task<TaiKhoan_DTO> DangNhapAsync(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                throw new ArgumentException("Tên đăng nhập và mật khẩu không được để trống");

            string matKhauMaHoa = MaHoaHelper.MaHoaMatKhau(matKhau);
            return await Task.Run(() => _taiKhoanDAO.DangNhap(tenDangNhap, matKhauMaHoa));
        }

        public static void ThemMoi(string maNhanVien, string tenDangNhap, string matKhau, string quyen)
        {
            string matKhauMaHoa = MaHoaHelper.MaHoaMatKhau(matKhau);
            TaiKhoan_DAO.Them(maNhanVien, tenDangNhap, matKhauMaHoa, quyen);

            string hoTen = TaiKhoan_DAO.LayHoTenNhanVien(tenDangNhap);
            string email = TaiKhoan_DAO.LayEmailNhanVien(tenDangNhap);
            if (!string.IsNullOrEmpty(email))
            {
                string subject = "Tài khoản đã được tạo";
                string body = $"Xin chào {hoTen},\n\nTài khoản của bạn đã được tạo thành công.\nTên đăng nhập: {tenDangNhap}\nMật khẩu: {matKhau}\nVui lòng đăng nhập vào hệ thống và thay đổi mật khẩu để tăng tính bảo mật của tài khoản/n Xin Chân Thành Cảm Ơn!!!!!!!!!!!!!!!!!!!!!";
                MailHelper.SendMail(email, subject, body);
            }
            // Mã hóa mật khẩu trước khi lưu
            
        }

        public static bool CapNhatTaiKhoan(TaiKhoan_DTO tk)
        {
            return TaiKhoan_DAO.CapNhat(tk);
        }

        public static bool XoaTaiKhoan(string tenDangNhap)
        {
            return TaiKhoan_DAO.Xoa(tenDangNhap);
        }

        public static bool DoiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            string matKhauMaHoa = MaHoaHelper.MaHoaMatKhau(matKhauMoi);
            bool doiThanhCong = TaiKhoan_DAO.DoiMatKhau(tenDangNhap, matKhauMaHoa);

            if (doiThanhCong)
            {
                string hoTen = TaiKhoan_DAO.LayHoTenNhanVien(tenDangNhap);
                string email = TaiKhoan_DAO.LayEmailNhanVien(tenDangNhap);
                if (!string.IsNullOrEmpty(email))
                {
                    string subject = "Thông báo đổi mật khẩu";
                    string body = $"Xin chào {hoTen},\n\nMật khẩu của bạn đã được thay đổi thành công vào lúc {DateTime.Now}. Nếu không phải bạn thực hiện, hãy liên hệ quản trị ngay.";

                    MailHelper.SendMail(email, subject, body);
                }
            }

            return doiThanhCong;
        }

        public static bool KiemTraMatKhauCu(string tenDangNhap, string matKhauCu)
        {
            string matKhauMaHoa = MaHoaHelper.MaHoaMatKhau(matKhauCu);
            return TaiKhoan_DAO.KiemTraMatKhau(tenDangNhap, matKhauMaHoa);
        }

        // Thêm phương thức xử lý quên mật khẩu hoàn chỉnh
        public static bool QuenMatKhau(string email)
        {
            
            string newPassword = TaiKhoan_DTO.GenerateRandomPassword();

            
            string hashedPassword = MaHoaHelper.MaHoaMatKhau(newPassword);

            
            var (username, _) = TaiKhoan_DAO.DatLaiMatKhauBangEmail(email);

            if (string.IsNullOrEmpty(username))
                return false;

            
            bool updateResult = TaiKhoan_DAO.DoiMatKhau(username, hashedPassword);

            if (!updateResult)
                return false;

            
            return TaiKhoan_DAO.GuiEmailKhoiPhuc(email, username, newPassword);
        }

        public static bool GuiEmailKhoiPhuc(string email, string username, string password)
        {
            return TaiKhoan_DAO.GuiEmailKhoiPhuc(email, username, password);
        }
    }
}
