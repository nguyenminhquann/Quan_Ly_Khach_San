namespace QuanLyKhachSan.UI
{
    partial class FrmKhachHang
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
            grpThongTin = new GroupBox();
            txtDiaChi = new TextBox();
            label7 = new Label();
            txtSoDienThoai = new TextBox();
            label6 = new Label();
            txtHoTen = new TextBox();
            label5 = new Label();
            txtEmail = new TextBox();
            label4 = new Label();
            txtCCCD = new TextBox();
            label3 = new Label();
            txtMaKH = new TextBox();
            label2 = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            label8 = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            dgvKhachHang = new DataGridView();
            lblTongSo = new Label();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(334, 38);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(txtDiaChi);
            grpThongTin.Controls.Add(label7);
            grpThongTin.Controls.Add(txtSoDienThoai);
            grpThongTin.Controls.Add(label6);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(label5);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(label4);
            grpThongTin.Controls.Add(txtCCCD);
            grpThongTin.Controls.Add(label3);
            grpThongTin.Controls.Add(txtMaKH);
            grpThongTin.Controls.Add(label2);
            grpThongTin.Location = new Point(12, 66);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(706, 208);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khách hàng";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(457, 143);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(226, 30);
            txtDiaChi.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Black;
            label7.Location = new Point(335, 154);
            label7.Name = "label7";
            label7.Size = new Size(66, 23);
            label7.TabIndex = 10;
            label7.Text = "Địa chỉ:";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(456, 86);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(227, 30);
            txtSoDienThoai.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Black;
            label6.Location = new Point(335, 93);
            label6.Name = "label6";
            label6.Size = new Size(115, 23);
            label6.TabIndex = 8;
            label6.Text = "Số điện thoại:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(456, 32);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(226, 30);
            txtHoTen.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(335, 35);
            label5.Name = "label5";
            label5.Size = new Size(88, 23);
            label5.TabIndex = 6;
            label5.Text = "Họ và tên:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(82, 147);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(228, 30);
            txtEmail.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(6, 150);
            label4.Name = "label4";
            label4.Size = new Size(55, 23);
            label4.TabIndex = 4;
            label4.Text = "Email:";
            // 
            // txtCCCD
            // 
            txtCCCD.Location = new Point(83, 86);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(227, 30);
            txtCCCD.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(6, 93);
            label3.Name = "label3";
            label3.Size = new Size(59, 23);
            label3.TabIndex = 2;
            label3.Text = "CCCD:";
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(82, 32);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(228, 30);
            txtMaKH.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(6, 39);
            label2.Name = "label2";
            label2.Size = new Size(65, 23);
            label2.TabIndex = 0;
            label2.Text = "Mã KH:";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LimeGreen;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(748, 39);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 36);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DarkTurquoise;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(748, 101);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(120, 36);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(748, 159);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 36);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(748, 238);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(120, 36);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Black;
            label8.Location = new Point(12, 287);
            label8.Name = "label8";
            label8.Size = new Size(83, 23);
            label8.TabIndex = 6;
            label8.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(101, 280);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(260, 30);
            txtTimKiem.TabIndex = 7;
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.RoyalBlue;
            btnTim.ForeColor = Color.White;
            btnTim.Location = new Point(379, 280);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(56, 30);
            btnTim.TabIndex = 8;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachHang.Location = new Point(1, 325);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(928, 274);
            dgvKhachHang.TabIndex = 9;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            // 
            // lblTongSo
            // 
            lblTongSo.AutoSize = true;
            lblTongSo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongSo.Location = new Point(688, 284);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(190, 23);
            lblTongSo.TabIndex = 10;
            lblTongSo.Text = "Tổng số khách hàng: 0";
            // 
            // FrmKhachHang
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(929, 636);
            Controls.Add(lblTongSo);
            Controls.Add(dgvKhachHang);
            Controls.Add(btnTim);
            Controls.Add(txtTimKiem);
            Controls.Add(label8);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(grpThongTin);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.MidnightBlue;
            Name = "FrmKhachHang";
            Text = "Quản lý Khách hàng";
            Load += FrmKhachHang_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grpThongTin;
        private Label label4;
        private TextBox txtCCCD;
        private Label label3;
        private TextBox txtMaKH;
        private Label label2;
        private TextBox txtDiaChi;
        private Label label7;
        private TextBox txtSoDienThoai;
        private Label label6;
        private TextBox txtHoTen;
        private Label label5;
        private TextBox txtEmail;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label label8;
        private TextBox txtTimKiem;
        private Button btnTim;
        private DataGridView dgvKhachHang;
        private Label lblTongSo;
    }
}