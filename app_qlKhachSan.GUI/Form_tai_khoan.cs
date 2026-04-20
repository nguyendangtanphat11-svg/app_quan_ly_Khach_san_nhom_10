using app_qlKhachSan.BUS;
using app_qlKhachSan.DTO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace app_qlKhachSan
{
    public partial class Form_tai_khoan : Form
    {
        TaiKhoanBUS bus = new TaiKhoanBUS();
        NhanVienBUS nvBUS = new NhanVienBUS();
        public Form_tai_khoan()
        {
            InitializeComponent();
        }

        void LoadDanhSach()
        {
            dgvTaiKhoan.DataSource = bus.GetDanhSach();
        }
        void LoadNhanVien()
        {
            cmbNhanVien.DataSource = nvBUS.GetNhanVien();
            cmbNhanVien.DisplayMember = "TenNhanVien";
            cmbNhanVien.ValueMember = "MaNhanVien";
        }

        private void Form_tai_khoan_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;

            StyleGridTaiKhoan();

            LoadDanhSach();
            LoadNhanVien(); // 🔴 thêm dòng này
          

            SetEnable(false);
        }
        bool isEdit = false;

        void SetEnable(bool enable)
        {
            txtTenDangNhap.Enabled = enable;
            txtHoTen.Enabled = enable;
            txtSDT.Enabled = enable;
            cmbNhanVien.Enabled = enable;

            // Không cho sửa ID
            txtMaTaiKhoan.Enabled = false;
        }

        private void dgvTaiKhoan_CellClick(object sender,
        DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaTaiKhoan.Text =
            dgvTaiKhoan.CurrentRow.Cells["MaTaiKhoan"].Value.ToString();

            txtTenDangNhap.Text =
            dgvTaiKhoan.CurrentRow.Cells["TenDangNhap"].Value.ToString();

            txtHoTen.Text =
            dgvTaiKhoan.CurrentRow.Cells["HoTen"].Value.ToString();

            txtSDT.Text =
            dgvTaiKhoan.CurrentRow.Cells["SDT"].Value.ToString();

            cmbNhanVien.SelectedValue =
dgvTaiKhoan.CurrentRow.Cells["MaNhanVien"].Value.ToString();
        }



        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!isEdit)
            {
                isEdit = true;
                SetEnable(true);

                btnSua.Text = "Lưu";
                return;
            }

            TaiKhoanDTO tk = new TaiKhoanDTO();

            tk.MaTaiKhoan = txtMaTaiKhoan.Text;
            tk.TenDangNhap = txtTenDangNhap.Text;
            tk.HoTen = txtHoTen.Text;
            tk.SDT = txtSDT.Text;
            tk.TrangThai = true;

            // 🔴 FIX CHÍNH Ở ĐÂY
            tk.MaNhanVien = cmbNhanVien.SelectedValue.ToString();

            if (bus.Update(tk))
            {
                MessageBox.Show("Cập nhật thành công");

                LoadDanhSach();

                SetEnable(false);
                isEdit = false;
                btnSua.Text = "Sửa";
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaTaiKhoan.Clear();
            txtTenDangNhap.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();

            cmbNhanVien.SelectedIndex = -1; // 🔴 thay vì txtMaNhanVien

            SetEnable(false);
            isEdit = false;
            btnSua.Text = "Sửa";

            txtMaTaiKhoan.Focus();
        }


        void StyleGridTaiKhoan()
        {
            dgvTaiKhoan.EnableHeadersVisualStyles = false;

            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(31, 41, 55);

            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);

            dgvTaiKhoan.ColumnHeadersHeight = 45;

            dgvTaiKhoan.DefaultCellStyle.BackColor = Color.White;

            dgvTaiKhoan.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(59, 130, 246);

            dgvTaiKhoan.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvTaiKhoan.RowTemplate.Height = 40;

            dgvTaiKhoan.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(249, 250, 251);

            dgvTaiKhoan.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            dgvTaiKhoan.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            dgvTaiKhoan.RowHeadersVisible = false;

            dgvTaiKhoan.BorderStyle = BorderStyle.None;
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            Form_them_tai_khoan f = new Form_them_tai_khoan();

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSach();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaTaiKhoan.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa");
                return;
            }

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc muốn xóa tài khoản này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (rs == DialogResult.No) return;

            if (bus.Delete(txtMaTaiKhoan.Text))
            {
                MessageBox.Show("Xóa thành công");

                LoadDanhSach();

                // reset form
                txtMaTaiKhoan.Clear();
                txtTenDangNhap.Clear();
                txtHoTen.Clear();
                txtSDT.Clear();
                cmbNhanVien.SelectedIndex = -1;

                SetEnable(false);
                isEdit = false;
                btnSua.Text = "Sửa";
            }
            else
            {
                MessageBox.Show("Xóa thất bại");
            }
        }
    }
}