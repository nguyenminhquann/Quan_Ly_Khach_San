namespace QuanLyKhachSan.UI
{
    partial class FrmDatPhong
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
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            txtGhiChu = new TextBox();
            label8 = new Label();
            txtTienCoc = new TextBox();
            label7 = new Label();
            dtpNgayTra = new DateTimePicker();
            label6 = new Label();
            dtpNgayNhan = new DateTimePicker();
            label5 = new Label();
            cboPhong = new ComboBox();
            label4 = new Label();
            cboNhanVien = new ComboBox();
            label3 = new Label();
            cboKhachHang = new ComboBox();
            label2 = new Label();
            txtMaPhieu = new TextBox();
            label1 = new Label();
            btnDatPhong = new Button();
            btnNhanPhong = new Button();
            btnHuyDat = new Button();
            btnLamMoi = new Button();
            dgvPhieuDatPhong = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuDatPhong).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.SteelBlue;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(697, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ ĐẶT PHÒNG VÀ NHẬN PHÒNG";
            lblTieuDe.TextAlign = ContentAlignment.TopCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(txtGhiChu);
            grpThongTin.Controls.Add(label8);
            grpThongTin.Controls.Add(txtTienCoc);
            grpThongTin.Controls.Add(label7);
            grpThongTin.Controls.Add(dtpNgayTra);
            grpThongTin.Controls.Add(label6);
            grpThongTin.Controls.Add(dtpNgayNhan);
            grpThongTin.Controls.Add(label5);
            grpThongTin.Controls.Add(cboPhong);
            grpThongTin.Controls.Add(label4);
            grpThongTin.Controls.Add(cboNhanVien);
            grpThongTin.Controls.Add(label3);
            grpThongTin.Controls.Add(cboKhachHang);
            grpThongTin.Controls.Add(label2);
            grpThongTin.Controls.Add(txtMaPhieu);
            grpThongTin.Controls.Add(label1);
            grpThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpThongTin.Location = new Point(0, 51);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(697, 207);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin đặt phòng";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(456, 157);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(181, 27);
            txtGhiChu.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(352, 160);
            label8.Name = "label8";
            label8.Size = new Size(61, 20);
            label8.TabIndex = 15;
            label8.Text = "Ghi chú:";
            // 
            // txtTienCoc
            // 
            txtTienCoc.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTienCoc.Location = new Point(456, 114);
            txtTienCoc.Name = "txtTienCoc";
            txtTienCoc.Size = new Size(181, 27);
            txtTienCoc.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(352, 121);
            label7.Name = "label7";
            label7.Size = new Size(67, 20);
            label7.TabIndex = 13;
            label7.Text = "Tiền cọc:";
            // 
            // dtpNgayTra
            // 
            dtpNgayTra.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayTra.Format = DateTimePickerFormat.Short;
            dtpNgayTra.Location = new Point(456, 73);
            dtpNgayTra.Name = "dtpNgayTra";
            dtpNgayTra.Size = new Size(181, 27);
            dtpNgayTra.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(350, 78);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 11;
            label6.Text = "Ngày trả:";
            // 
            // dtpNgayNhan
            // 
            dtpNgayNhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayNhan.Format = DateTimePickerFormat.Short;
            dtpNgayNhan.Location = new Point(456, 25);
            dtpNgayNhan.Name = "dtpNgayNhan";
            dtpNgayNhan.Size = new Size(181, 27);
            dtpNgayNhan.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(344, 32);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 9;
            label5.Text = "Ngày nhận:";
            // 
            // cboPhong
            // 
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(101, 157);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(166, 28);
            cboPhong.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 165);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 7;
            label4.Text = "Phòng:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(101, 113);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(166, 28);
            cboNhanVien.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 121);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 5;
            label3.Text = "Nhân viên:";
            // 
            // cboKhachHang
            // 
            cboKhachHang.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(101, 70);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(166, 28);
            cboKhachHang.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 78);
            label2.Name = "label2";
            label2.Size = new Size(89, 20);
            label2.TabIndex = 3;
            label2.Text = "Khách hàng:";
            // 
            // txtMaPhieu
            // 
            txtMaPhieu.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaPhieu.Location = new Point(101, 29);
            txtMaPhieu.Name = "txtMaPhieu";
            txtMaPhieu.Size = new Size(166, 27);
            txtMaPhieu.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 32);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã phiếu:";
            // 
            // btnDatPhong
            // 
            btnDatPhong.BackColor = Color.ForestGreen;
            btnDatPhong.FlatStyle = FlatStyle.Flat;
            btnDatPhong.ForeColor = Color.White;
            btnDatPhong.Location = new Point(12, 264);
            btnDatPhong.Name = "btnDatPhong";
            btnDatPhong.Size = new Size(106, 35);
            btnDatPhong.TabIndex = 2;
            btnDatPhong.Text = "Đặt phòng";
            btnDatPhong.UseVisualStyleBackColor = false;
            btnDatPhong.Click += btnDatPhong_Click;
            // 
            // btnNhanPhong
            // 
            btnNhanPhong.BackColor = Color.RoyalBlue;
            btnNhanPhong.FlatStyle = FlatStyle.Flat;
            btnNhanPhong.ForeColor = Color.White;
            btnNhanPhong.Location = new Point(173, 267);
            btnNhanPhong.Name = "btnNhanPhong";
            btnNhanPhong.Size = new Size(106, 35);
            btnNhanPhong.TabIndex = 3;
            btnNhanPhong.Text = "Nhận phòng";
            btnNhanPhong.UseVisualStyleBackColor = false;
            btnNhanPhong.Click += btnNhanPhong_Click;
            // 
            // btnHuyDat
            // 
            btnHuyDat.BackColor = Color.Red;
            btnHuyDat.FlatStyle = FlatStyle.Flat;
            btnHuyDat.ForeColor = Color.White;
            btnHuyDat.Location = new Point(333, 267);
            btnHuyDat.Name = "btnHuyDat";
            btnHuyDat.Size = new Size(106, 35);
            btnHuyDat.TabIndex = 4;
            btnHuyDat.Text = "Hủy đặt";
            btnHuyDat.UseVisualStyleBackColor = false;
            btnHuyDat.Click += btnHuyDat_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.Gray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(504, 267);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(106, 35);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvPhieuDatPhong
            // 
            dgvPhieuDatPhong.AllowUserToAddRows = false;
            dgvPhieuDatPhong.AllowUserToDeleteRows = false;
            dgvPhieuDatPhong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPhieuDatPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuDatPhong.BackgroundColor = Color.White;
            dgvPhieuDatPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieuDatPhong.Location = new Point(0, 313);
            dgvPhieuDatPhong.Name = "dgvPhieuDatPhong";
            dgvPhieuDatPhong.ReadOnly = true;
            dgvPhieuDatPhong.RowHeadersVisible = false;
            dgvPhieuDatPhong.RowHeadersWidth = 51;
            dgvPhieuDatPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuDatPhong.Size = new Size(697, 198);
            dgvPhieuDatPhong.TabIndex = 6;
            dgvPhieuDatPhong.CellClick += dgvPhieuDatPhong_CellClick;
            // 
            // FrmDatPhong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(697, 513);
            Controls.Add(dgvPhieuDatPhong);
            Controls.Add(btnLamMoi);
            Controls.Add(btnHuyDat);
            Controls.Add(btnNhanPhong);
            Controls.Add(btnDatPhong);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            Name = "FrmDatPhong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Đặt phòng";
            Load += FrmDatPhong_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuDatPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label label1;
        private Label label4;
        private ComboBox cboNhanVien;
        private Label label3;
        private ComboBox cboKhachHang;
        private Label label2;
        private TextBox txtMaPhieu;
        private DateTimePicker dtpNgayNhan;
        private Label label5;
        private ComboBox cboPhong;
        private DateTimePicker dtpNgayTra;
        private Label label6;
        private TextBox txtTienCoc;
        private Label label7;
        private TextBox txtGhiChu;
        private Label label8;
        private Button btnDatPhong;
        private Button btnNhanPhong;
        private Button btnHuyDat;
        private Button btnLamMoi;
        private DataGridView dgvPhieuDatPhong;
    }
}