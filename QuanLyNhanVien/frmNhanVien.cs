
using System;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class frmNhanVien : Form
    {
        // Lấy mã nhân viên
        public string MaNV
        {
            get { return txtMaNV.Text.Trim(); }
        }

        // Lấy tên nhân viên
        public string TenNV
        {
            get { return txtTenNV.Text.Trim(); }
        }

        // Lấy lương căn bản
        public decimal LuongCanBan
        {
            get
            {
                decimal.TryParse(txtLuong.Text, out decimal luong);
                return luong;
            }
        }

        // Khởi tạo Form thêm nhân viên
        public frmNhanVien()
        {
            InitializeComponent();

            btnDongY.Click += btnDongY_Click;
            btnBoQua.Click += btnBoQua_Click;
        }

        // Khởi tạo Form sửa nhân viên
        public frmNhanVien(NhanVien nv) : this()
        {
            txtMaNV.Text = nv.MaNV;
            txtTenNV.Text = nv.TenNV;
            txtLuong.Text = nv.LuongCanBan.ToString();

            // Không cho sửa mã nhân viên
            txtMaNV.ReadOnly = true;
        }

        // Nút Đồng ý
        private void btnDongY_Click(object? sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!");
                txtMaNV.Focus();
                return;
            }

            if (txtTenNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!");
                txtTenNV.Focus();
                return;
            }

            if (!decimal.TryParse(txtLuong.Text, out decimal luong)
                || luong < 0)
            {
                MessageBox.Show("Lương căn bản không hợp lệ!");
                txtLuong.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Nút Bỏ qua
        private void btnBoQua_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Các sự kiện cũ do Designer tạo
        private void label2_Click(object? sender, EventArgs e)
        {
        }

        private void frmNhanVien_Load(object? sender, EventArgs e)
        {
        }
    }
}
