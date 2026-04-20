using System.Data;
using System.Data.SqlClient;
using app_qlKhachSan.DTO;

namespace app_qlKhachSan.DAL
{
    public class NhanVienDAL
    {
        // ===== LẤY DANH SÁCH =====
        public DataTable GetNhanVien()
        {
            string sql = @"
            SELECT
                MaNhanVien,
                TenNhanVien,
                DienThoai,
                ChucVu,
                TrangThai
            FROM NhanVien
            WHERE TrangThai = N'Đang làm'
            ";

            return DBHelper.ExecuteQuery(sql);
        }

        // ===== THÊM NHÂN VIÊN =====
        public bool Insert(NhanVienDTO nv)
        {
            string sql = @"INSERT INTO NhanVien
            (MaNhanVien, TenNhanVien, GioiTinh, NgaySinh,
             DienThoai, Email, DiaChi, ChucVu, TrangThai)
            VALUES
            (@MaNhanVien, @TenNhanVien, @GioiTinh, @NgaySinh,
             @DienThoai, @Email, @DiaChi, @ChucVu, @TrangThai)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNhanVien", nv.MaNhanVien),
                new SqlParameter("@TenNhanVien", nv.TenNhanVien),
                new SqlParameter("@GioiTinh", nv.GioiTinh),
                new SqlParameter("@NgaySinh", nv.NgaySinh),
                new SqlParameter("@DienThoai", nv.DienThoai),
                new SqlParameter("@Email", nv.Email),
                new SqlParameter("@DiaChi", nv.DiaChi),
                new SqlParameter("@ChucVu", nv.ChucVu),

                // 🔴 QUAN TRỌNG: bool → string
                new SqlParameter("@TrangThai",
                    nv.TrangThai ? "Đang làm" : "Nghỉ")
            };

            int rows = DBHelper.ExecuteNonQuery(sql, parameters);

            return rows > 0;
        }
    }
}