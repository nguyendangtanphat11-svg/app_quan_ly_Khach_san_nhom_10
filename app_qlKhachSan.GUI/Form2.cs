using app_qlKhachSan.BUS;
using app_qlKhachSan.DTO;
using System;
using System.Data;
using System.Windows.Forms;

namespace app_qlKhachSan
{
    public partial class Form_them_tai_khoan : Form
    {
        TaiKhoanBUS bus = new TaiKhoanBUS();
        NhanVienBUS nvBUS = new NhanVienBUS();

        public Form_them_tai_khoan()
        {
            InitializeComponent();
        }

        private void Form_them_tai_khoan_Load(object sender, EventArgs e)
        {
            LoadNhanVien();

            chkTrangThai.Checked = true;
        }

        void LoadNhanVien()
        {
            DataTable dt = nvBUS.GetNhanVien();

            cmbNhanVien.DataSource = dt;
            cmbNhanVien.DisplayMember = "TenNhanVien";
            cmbNhanVien.ValueMember = "MaNhanVien";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text.Trim() == "" ||
                txtMatKhau.Text.Trim() == "")
            {
                MessageBox.Show("Nhập đầy đủ thông tin");
                return;
            }

            TaiKhoanDTO tk = new TaiKhoanDTO();

           
            tk.TenDangNhap = txtTenDangNhap.Text;
            tk.MatKhauHash = txtMatKhau.Text; // (có thể hash sau)
            tk.HoTen = txtHoTen.Text;
            tk.SDT = txtSDT.Text;
            tk.TrangThai = chkTrangThai.Checked;
            tk.NgayTao = DateTime.Now;
            tk.MaNhanVien = cmbNhanVien.SelectedValue.ToString();

            bool kq = bus.Insert(tk);

            if (kq)
            {
                MessageBox.Show("Thêm tài khoản thành công!");
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}