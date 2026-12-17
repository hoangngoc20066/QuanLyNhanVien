namespace QuanLyNhanVien
{
    partial class frmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMaNV = new TextBox();
            txtTenNV = new TextBox();
            txtLuong = new TextBox();
            btnDongY = new Button();
            btnBoQua = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 15);
            label1.Name = "label1";
            label1.Size = new Size(87, 32);
            label1.TabIndex = 0;
            label1.Text = "MSNV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 58);
            label2.Name = "label2";
            label2.Size = new Size(170, 32);
            label2.TabIndex = 1;
            label2.Text = "Tên nhân viên:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 106);
            label3.Name = "label3";
            label3.Size = new Size(177, 32);
            label3.TabIndex = 2;
            label3.Text = "Lương căn bản:";
            label3.Click += label3_Click;
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(153, 16);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(240, 39);
            txtMaNV.TabIndex = 3;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(191, 61);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(240, 39);
            txtTenNV.TabIndex = 4;
            // 
            // txtLuong
            // 
            txtLuong.Location = new Point(191, 106);
            txtLuong.Name = "txtLuong";
            txtLuong.Size = new Size(240, 39);
            txtLuong.TabIndex = 5;
            // 
            // btnDongY
            // 
            btnDongY.Location = new Point(46, 151);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new Size(150, 46);
            btnDongY.TabIndex = 6;
            btnDongY.Text = "Đồng ý";
            btnDongY.UseVisualStyleBackColor = true;
            // 
            // btnBoQua
            // 
            btnBoQua.AccessibleRole = AccessibleRole.RadioButton;
            btnBoQua.Location = new Point(243, 151);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(150, 46);
            btnBoQua.TabIndex = 7;
            btnBoQua.Text = "Bỏ qua";
            btnBoQua.UseVisualStyleBackColor = true;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 189);
            Controls.Add(btnBoQua);
            Controls.Add(btnDongY);
            Controls.Add(txtLuong);
            Controls.Add(txtTenNV);
            Controls.Add(txtMaNV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nhân viên";
            Load += frmNhanVien_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtMaNV;
        private TextBox txtTenNV;
        private TextBox txtLuong;
        private Button btnDongY;
        private Button btnBoQua;
    }
}