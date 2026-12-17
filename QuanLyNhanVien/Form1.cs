
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class Form1 : Form
    {
        // Danh sách nhân viên
        BindingList<NhanVien> danhSach = new BindingList<NhanVien>();

        public Form1()
        {
            InitializeComponent();

            // Gắn sự kiện cho các nút
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnDong.Click += btnDong_Click;

            // Cấu hình DataGridView
            dgvNhanVien.AutoGenerateColumns = true;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.RowHeadersVisible = false;

            dgvNhanVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Thêm dữ liệu mẫu
            danhSach.Add(new NhanVien(
                "NV001",
                "Nguyễn Thị Thu Hiền",
                8500000
            ));

            // Hiển thị dữ liệu
            dgvNhanVien.DataSource = danhSach;

            // Đặt tên cột
            dgvNhanVien.Columns["MaNV"].HeaderText = "MSNV";
            dgvNhanVien.Columns["TenNV"].HeaderText = "Tên NV";
            dgvNhanVien.Columns["LuongCanBan"].HeaderText = "Lương CB";
        }

        // =========================
        // CHỨC NĂNG THÊM
        // =========================

        private void btnThem_Click(object? sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();

            if (f.ShowDialog(this) == DialogResult.OK)
            {
                // Kiểm tra mã nhân viên trùng
                foreach (NhanVien nv in danhSach)
                {
                    if (nv.MaNV.Equals(
                        f.MaNV,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Mã nhân viên đã tồn tại!");
                        return;
                    }
                }

                // Tạo nhân viên mới
                NhanVien nvMoi = new NhanVien(
                    f.MaNV,
                    f.TenNV,
                    f.LuongCanBan
                );

                danhSach.Add(nvMoi);

                MessageBox.Show("Thêm nhân viên thành công!");
            }
        }

        // =========================
        // CHỨC NĂNG SỬA
        // =========================

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            NhanVien? nv =
                dgvNhanVien.CurrentRow.DataBoundItem as NhanVien;

            if (nv == null)
                return;

            frmNhanVien f = new frmNhanVien(nv);

            if (f.ShowDialog(this) == DialogResult.OK)
            {
                nv.TenNV = f.TenNV;
                nv.LuongCanBan = f.LuongCanBan;

                dgvNhanVien.Refresh();

                MessageBox.Show("Sửa nhân viên thành công!");
            }
        }

        // =========================
        // CHỨC NĂNG XÓA
        // =========================

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            NhanVien? nv =
                dgvNhanVien.CurrentRow.DataBoundItem as NhanVien;

            if (nv == null)
                return;

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa nhân viên "
                + nv.TenNV + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                danhSach.Remove(nv);

                MessageBox.Show("Xóa nhân viên thành công!");
            }
        }

        // =========================
        // CHỨC NĂNG ĐÓNG
        // =========================

        private void btnDong_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

    

        private void button2_Click(object? sender, EventArgs e)
        {
        }

        private void button3_Click(object? sender, EventArgs e)
        {
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }

        private void label2_Click(object? sender, EventArgs e)
        {
        }

        private void label3_Click(object? sender, EventArgs e)
        {
        }
    }
}
