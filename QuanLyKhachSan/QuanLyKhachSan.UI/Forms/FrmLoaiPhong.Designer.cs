
namespace QuanLyKhachSan.UI.Forms
{
    partial class FrmLoaiPhong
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
            dgvLoaiPhong = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            txtTimKiem = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtMaLoai = new TextBox();
            txtGiaNgay = new TextBox();
            txtMoTa = new TextBox();
            txtTenLoai = new TextBox();
            txtGiaGio = new TextBox();
            btnTimKiem = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).BeginInit();
            SuspendLayout();
            // 
            // dgvLoaiPhong
            // 
            dgvLoaiPhong.AllowUserToAddRows = false;
            dgvLoaiPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiPhong.Dock = DockStyle.Bottom;
            dgvLoaiPhong.Location = new Point(0, 291);
            dgvLoaiPhong.Name = "dgvLoaiPhong";
            dgvLoaiPhong.ReadOnly = true;
            dgvLoaiPhong.RowHeadersWidth = 51;
            dgvLoaiPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiPhong.Size = new Size(842, 242);
            dgvLoaiPhong.TabIndex = 0;
            dgvLoaiPhong.CellClick += dgvLoaiPhong_CellClick;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(30, 58, 95);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(356, 42);
            label1.TabIndex = 1;
            label1.Text = "QUẢN LÝ LOẠI PHÒNG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(427, 12);
            label2.Name = "label2";
            label2.Size = new Size(83, 23);
            label2.TabIndex = 2;
            label2.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(526, 10);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(217, 27);
            txtTimKiem.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F);
            label3.Location = new Point(44, 82);
            label3.Name = "label3";
            label3.Size = new Size(125, 23);
            label3.TabIndex = 4;
            label3.Text = "Mã loại phòng:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F);
            label4.Location = new Point(44, 145);
            label4.Name = "label4";
            label4.Size = new Size(116, 23);
            label4.TabIndex = 5;
            label4.Text = "Đơn giá ngày:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F);
            label5.Location = new Point(44, 210);
            label5.Name = "label5";
            label5.Size = new Size(59, 23);
            label5.TabIndex = 6;
            label5.Text = "Mô tả:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F);
            label6.Location = new Point(417, 82);
            label6.Name = "label6";
            label6.Size = new Size(132, 23);
            label6.TabIndex = 7;
            label6.Text = " Tên loại phòng:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F);
            label7.Location = new Point(427, 144);
            label7.Name = "label7";
            label7.Size = new Size(103, 23);
            label7.TabIndex = 8;
            label7.Text = "Đơn giá giờ:";
            // 
            // txtMaLoai
            // 
            txtMaLoai.Location = new Point(176, 85);
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.Size = new Size(210, 27);
            txtMaLoai.TabIndex = 9;
            // 
            // txtGiaNgay
            // 
            txtGiaNgay.Location = new Point(176, 144);
            txtGiaNgay.Name = "txtGiaNgay";
            txtGiaNgay.Size = new Size(210, 27);
            txtGiaNgay.TabIndex = 10;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(176, 209);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(589, 27);
            txtMoTa.TabIndex = 11;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(555, 85);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(210, 27);
            txtTenLoai.TabIndex = 12;
            // 
            // txtGiaGio
            // 
            txtGiaGio.Location = new Point(555, 143);
            txtGiaGio.Name = "txtGiaGio";
            txtGiaGio.Size = new Size(210, 27);
            txtGiaGio.TabIndex = 13;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(30, 58, 95);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(749, 10);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(60, 29);
            btnTimKiem.TabIndex = 14;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(176, 249);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(103, 36);
            btnThem.TabIndex = 15;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.SteelBlue;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(336, 249);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(103, 36);
            btnSua.TabIndex = 16;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Crimson;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(498, 249);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(103, 36);
            btnXoa.TabIndex = 17;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DimGray;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(662, 249);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(103, 36);
            btnLamMoi.TabIndex = 18;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // FrmLoaiPhong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(842, 533);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(btnTimKiem);
            Controls.Add(txtGiaGio);
            Controls.Add(txtTenLoai);
            Controls.Add(txtMoTa);
            Controls.Add(txtGiaNgay);
            Controls.Add(txtMaLoai);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtTimKiem);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvLoaiPhong);
            Name = "FrmLoaiPhong";
            Text = "FrmLoaiPhong";
            Load += FrmLoaiPhong_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLoaiPhong;
        private Label label1;
        private Label label2;
        private TextBox txtTimKiem;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtMaLoai;
        private TextBox txtGiaNgay;
        private TextBox txtMoTa;
        private TextBox txtTenLoai;
        private TextBox txtGiaGio;
        private Button btnTimKiem;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
    }
}