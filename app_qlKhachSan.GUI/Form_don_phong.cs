using app_qlKhachSan.BUS;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace app_qlKhachSan
{
    public partial class Form_don_phong : Form
    {
        // ===== BUS =====
        DonPhongBUS donPhongBUS = new DonPhongBUS();
        NhanVienBUS nhanVienBUS = new NhanVienBUS();


        public Form_don_phong()
        {
            InitializeComponent();
        }


        // ===== LOAD FORM =====
        private void Form_don_phong_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;

            LoadDanhSachDonPhong();
            LoadNhanVien();

            StyleDataGridView(dgvDonPhong);

            StyleButton(guna2Button3, 75, 85, 99);     // Nhận đơn
            StyleButton(guna2Button1, 107, 114, 128);  // Hoàn thành
            StyleButton(guna2Button2, 209, 213, 219, false); // Reload
        }


        // ===== LOAD DANH SÁCH PHÒNG CẦN DỌN =====
        void LoadDanhSachDonPhong()
        {
            dgvDonPhong.DataSource =
                donPhongBUS.GetDonPhongCanDon();

            dgvDonPhong.ClearSelection();
        }


        // ===== LOAD NHÂN VIÊN =====
        void LoadNhanVien()
        {
            DataTable dt = nhanVienBUS.GetNhanVien();

            DataRow r = dt.NewRow();
            r["MaNhanVien"] = 0;
            r["TenNhanVien"] = "-- Chọn nhân viên --";
            r["DienThoai"] = "";
            r["ChucVu"] = "";
            r["TrangThai"] = ""; // ⚠️ sửa ở đây (KHÔNG dùng TrangThaiText)
            dt.Rows.InsertAt(r, 0);

            cmbNhanVien.DataSource = dt;
            cmbNhanVien.DisplayMember = "TenNhanVien";
            cmbNhanVien.ValueMember = "MaNhanVien";
            cmbNhanVien.SelectedIndex = 0;
        }



        // ===== CHỌN NHÂN VIÊN → HIỂN THỊ THÔNG TIN =====
        private void cmbNhanVien_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbNhanVien.SelectedItem == null) return;

            DataRowView row =
                cmbNhanVien.SelectedItem as DataRowView;

            if (row == null) return;

            txtTenNhanVien.Text =
                row["TenNhanVien"].ToString();

            txtSDT.Text =
                row["DienThoai"].ToString();

            txtChucVu.Text =
                row["ChucVu"].ToString();

            txtTrangThai.Text =
    row["TrangThai"].ToString();
        }


        // ===== CLICK DÒNG PHÒNG =====
        private void dgvDonPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtGhiChu.Text =
                dgvDonPhong.Rows[e.RowIndex]
                .Cells["GhiChu"]
                .Value?.ToString();
        }


        // ===== NHẬN ĐƠN =====
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (dgvDonPhong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn phòng.");
                return;
            }

            if (cmbNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.");
                return;
            }

            int maDonPhong =
                Convert.ToInt32(
                dgvDonPhong.CurrentRow
                .Cells["MaDonPhong"].Value);

            int maNhanVien =
                Convert.ToInt32(
                cmbNhanVien.SelectedValue);

            bool ketQua =
                donPhongBUS.NhanDon(
                    maDonPhong,
                    maNhanVien);

            if (ketQua)
            {
                MessageBox.Show("Nhận đơn thành công.");

                LoadDanhSachDonPhong();
            }
            else
            {
                MessageBox.Show("Nhận đơn thất bại.");
            }
        }


        // ===== HOÀN THÀNH DỌN =====
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dgvDonPhong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn phòng.");
                return;
            }

            int maDonPhong =
                Convert.ToInt32(
                dgvDonPhong.CurrentRow
                .Cells["MaDonPhong"].Value);

            string ghiChu =
                txtGhiChu.Text.Trim();

            bool ketQua =
                donPhongBUS.HoanThanhDon(
                    maDonPhong,
                    ghiChu);

            if (ketQua)
            {
                MessageBox.Show("Hoàn thành dọn phòng.");

                LoadDanhSachDonPhong();

                txtGhiChu.Clear();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại.");
            }
        }


        // ===== RELOAD =====
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            LoadDanhSachDonPhong();

            LoadNhanVien();

            txtTenNhanVien.Clear();

            txtSDT.Clear();

            txtChucVu.Clear();

            txtTrangThai.Clear();

            txtGhiChu.Clear();
        }
        void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(55, 65, 81);

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10F, FontStyle.Bold);

            dgv.ColumnHeadersDefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;

            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.BackColor =
            Color.FromArgb(249, 250, 251);

            dgv.DefaultCellStyle.ForeColor =
            Color.FromArgb(31, 41, 55);

            dgv.DefaultCellStyle.Font =
            new Font("Segoe UI", 10F);

            dgv.RowTemplate.Height = 40;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(243, 244, 246);

            dgv.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(107, 114, 128);

            dgv.DefaultCellStyle.SelectionForeColor =
            Color.White;

            dgv.GridColor =
            Color.FromArgb(229, 231, 235);

            dgv.BorderStyle = BorderStyle.None;

            dgv.CellBorderStyle =
            DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            dgv.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;

            dgv.AllowUserToAddRows = false;

            dgv.AllowUserToResizeRows = false;

            dgv.RowHeadersVisible = false;

            dgv.BackgroundColor = Color.White;
        }
        void StyleButton(Guna.UI2.WinForms.Guna2Button btn,
int r, int g, int b, bool textWhite = true)
        {
            btn.BorderRadius = 14;

            btn.FillColor = Color.FromArgb(r, g, b);

            btn.ForeColor =
            textWhite ? Color.White : Color.Black;

            btn.Font =
            new Font("Segoe UI", 10F, FontStyle.Bold);

            btn.Animated = true;

            btn.ShadowDecoration.Enabled = false;
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            Form_them_nhan_vien f = new Form_them_nhan_vien();

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadNhanVien(); // reload lại danh sách
            }
        }

        private void txtTenNhanVien_TextChanged(object sender, EventArgs e)
        {

        }
    }
}