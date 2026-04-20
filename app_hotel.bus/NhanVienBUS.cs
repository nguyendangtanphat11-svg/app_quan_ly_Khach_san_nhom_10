using System.Data;
using app_qlKhachSan.DAL;
using app_qlKhachSan.DTO;

namespace app_qlKhachSan.BUS
{
    public class NhanVienBUS
    {
        NhanVienDAL dal = new NhanVienDAL();

        public DataTable GetNhanVien()
        {
            return dal.GetNhanVien();
        }
        public bool Insert(NhanVienDTO nv)
        {
            return dal.Insert(nv);
        }
    }
}