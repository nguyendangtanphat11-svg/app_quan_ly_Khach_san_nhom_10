using app_qlKhachSan.BUS;
using app_qlKhachSan.DAL;
using app_qlKhachSan.DTO;
using System;
using System.Windows.Forms;

namespace app_qlKhachSan
{
    public partial class Form_them_nhan_vien : Form
    {
        NhanVienBUS bus = new NhanVienBUS();

        public Form_them_nhan_vien()
        {
            InitializeComponent();
        }

        private void Form_them_nhan_vien_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.SelectedIndex = 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // validate
            if (txtTenNV.Text.Trim() == "")
            {
                MessageBox.Show("Nhập tên nhân viên");
                return;
            }

            NhanVienDTO nv = new NhanVienDTO();

            nv.MaNhanVien = txtMaNV.Text;
            nv.TenNhanVien = txtTenNV.Text;
            nv.GioiTinh = cboGioiTinh.Text;
            nv.NgaySinh = dtpNgaySinh.Value;
            nv.DienThoai = txtSDT.Text;
            nv.Email = txtEmail.Text;
            nv.DiaChi = txtDiaChi.Text;
            nv.ChucVu = txtChucVu.Text;
            nv.TrangThai = chkTrangThai.Checked;

            bool kq = bus.Insert(nv);

            if (kq)
            {
                MessageBox.Show("Thêm nhân viên thành công!");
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