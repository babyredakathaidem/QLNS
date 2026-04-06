using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLNS.DAO;
namespace BUS
{
    public class NhanVienBUS
    {
        public static List<NhanVienDTO> LayDanhSach()
        {
            return NhanVienDAO.GetAll();
        }

        public static bool Them(NhanVienDTO nv)
        {
            return NhanVienDAO.Insert(nv);
        }

        public static bool CapNhat(NhanVienDTO nv)
        {
            return NhanVienDAO.Update(nv);
        }

        public static bool Xoa(string maNV)
        {
            return NhanVienDAO.Delete(maNV);
        }
        public static string SinhMaNhanVien(string maChucVu)
        {
            return NhanVienDAO.SinhMaTheoChucVu(maChucVu);
        }
        public static DataTable LayDanhSachChucVu()
        {
            return ChucVuDAO.GetAll();
        }
        public static List<NhanVienDTO> TimKiemNhanVien(string keyword)
        {
            DataTable dt = NhanVienDAO.TimKiem(keyword);
            List<NhanVienDTO> list = new List<NhanVienDTO>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new NhanVienDTO
                {
                    MaNhanVien = row["MaNhanVien"].ToString(),
                    HoTen = row["HoTen"].ToString(),
                    GioiTinh = row["GioiTinh"].ToString(),
                    NgaySinh = row.Field<DateTime>("NgaySinh"),
                    SoDienThoai = row["SoDienThoai"].ToString(),
                    Email = row["Email"].ToString(),
                    DiaChi = row["DiaChi"].ToString(),
                    MaChucVu = row["MaChucVu"].ToString(),
                    NgayVaoLam = row.Field<DateTime>("NgayVaoLam")
                });
            }

            return list;
        }
        public static string LayTenNhanVien(string maNV)
        {
            DataTable dt = NhanVienDAO.LayNhanVienTheoMa(maNV);
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["HoTen"].ToString();
            return string.Empty;
        }

    }
}

