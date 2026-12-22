namespace QuanLyKhachSan.UI.Forms
{
    partial class FrmHoaDon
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
            tabs = new TabControl();
            trangTT = new TabPage();
            lblPolicy = new Label();
            lblPhieu = new Label();
            cboPhieu = new ComboBox();
            lblKM = new Label();
            cboKM = new ComboBox();
            lblPhuThu = new Label();
            numPhuThu = new NumericUpDown();
            lblTT = new Label();
            cboTT = new ComboBox();
            btnTinh = new Button();
            lblChiTiet = new Label();
            txtKetQua = new TextBox();
            btnThanhToan = new Button();
            btnTaiLai = new Button();
            trangKM = new TabPage();
            dgvKM = new DataGridView();
            lblMaKM = new Label();
            txtMaKM = new TextBox();
            lblTenKM = new Label();
            txtTenKM = new TextBox();
            lblGiam = new Label();
            numGiam = new NumericUpDown();
            lblBatDau = new Label();
            dtBatDau = new DateTimePicker();
            lblKetThuc = new Label();
            dtKetThuc = new DateTimePicker();
            chkApDung = new CheckBox();
            btnMoiKM = new Button();
            btnLuuKM = new Button();
            tabs.SuspendLayout();
            trangTT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPhuThu).BeginInit();
            trangKM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKM).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiam).BeginInit();
            SuspendLayout();
            // 
            // tabs
            // 
            tabs.Controls.Add(trangTT);
            tabs.Controls.Add(trangKM);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(800, 530);
            tabs.TabIndex = 0;
            // 
            // trangTT
            // 
            trangTT.AutoScroll = true;
            trangTT.Controls.Add(lblPolicy);
            trangTT.Controls.Add(lblPhieu);
            trangTT.Controls.Add(cboPhieu);
            trangTT.Controls.Add(lblKM);
            trangTT.Controls.Add(cboKM);
            trangTT.Controls.Add(lblPhuThu);
            trangTT.Controls.Add(numPhuThu);
            trangTT.Controls.Add(lblTT);
            trangTT.Controls.Add(cboTT);
            trangTT.Controls.Add(btnTinh);
            trangTT.Controls.Add(lblChiTiet);
            trangTT.Controls.Add(txtKetQua);
            trangTT.Controls.Add(btnThanhToan);
            trangTT.Controls.Add(btnTaiLai);
            trangTT.Location = new Point(4, 24);
            trangTT.Name = "trangTT";
            trangTT.Size = new Size(792, 502);
            trangTT.TabIndex = 0;
            trangTT.Text = "Thanh toán check-out";
            // 
            // lblPolicy
            // 
            lblPolicy.Location = new Point(20, 15);
            lblPolicy.Name = "lblPolicy";
            lblPolicy.Size = new Size(740, 40);
            lblPolicy.TabIndex = 0;
            lblPolicy.Text = "Giá phòng làm tròn lên giờ/ngày thực tế (tối thiểu 1). Giảm % trên phòng + dịch vụ + phụ thu.";
            // 
            // lblPhieu
            // 
            lblPhieu.Location = new Point(20, 65);
            lblPhieu.Name = "lblPhieu";
            lblPhieu.Size = new Size(180, 25);
            lblPhieu.TabIndex = 1;
            lblPhieu.Text = "Phiếu đặt phòng";
            // 
            // cboPhieu
            // 
            cboPhieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhieu.Location = new Point(220, 62);
            cboPhieu.Name = "cboPhieu";
            cboPhieu.Size = new Size(420, 23);
            cboPhieu.TabIndex = 2;
            // 
            // lblKM
            // 
            lblKM.Location = new Point(20, 105);
            lblKM.Name = "lblKM";
            lblKM.Size = new Size(180, 25);
            lblKM.TabIndex = 3;
            lblKM.Text = "Khuyến mãi";
            // 
            // cboKM
            // 
            cboKM.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKM.Location = new Point(220, 102);
            cboKM.Name = "cboKM";
            cboKM.Size = new Size(420, 23);
            cboKM.TabIndex = 4;
            // 
            // lblPhuThu
            // 
            lblPhuThu.Location = new Point(20, 145);
            lblPhuThu.Name = "lblPhuThu";
            lblPhuThu.Size = new Size(180, 25);
            lblPhuThu.TabIndex = 5;
            lblPhuThu.Text = "Phụ thu";
            // 
            // numPhuThu
            // 
            numPhuThu.Location = new Point(220, 142);
            numPhuThu.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            numPhuThu.Name = "numPhuThu";
            numPhuThu.Size = new Size(200, 23);
            numPhuThu.TabIndex = 6;
            numPhuThu.ThousandsSeparator = true;
            // 
            // lblTT
            // 
            lblTT.Location = new Point(20, 185);
            lblTT.Name = "lblTT";
            lblTT.Size = new Size(180, 25);
            lblTT.TabIndex = 7;
            lblTT.Text = "Phương thức thanh toán";
            // 
            // cboTT
            // 
            cboTT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTT.Location = new Point(220, 182);
            cboTT.Name = "cboTT";
            cboTT.Size = new Size(200, 23);
            cboTT.TabIndex = 8;
            // 
            // btnTinh
            // 
            btnTinh.Location = new Point(220, 220);
            btnTinh.Name = "btnTinh";
            btnTinh.Size = new Size(120, 32);
            btnTinh.TabIndex = 9;
            btnTinh.Text = "Tính tiền";
            // 
            // lblChiTiet
            // 
            lblChiTiet.Location = new Point(20, 265);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(180, 25);
            lblChiTiet.TabIndex = 10;
            lblChiTiet.Text = "Chi tiết";
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(220, 262);
            txtKetQua.Multiline = true;
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.ScrollBars = ScrollBars.Vertical;
            txtKetQua.Size = new Size(500, 120);
            txtKetQua.TabIndex = 11;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(220, 405);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(190, 32);
            btnThanhToan.TabIndex = 12;
            btnThanhToan.Text = "Thanh toán và trả phòng";
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(425, 405);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(100, 32);
            btnTaiLai.TabIndex = 13;
            btnTaiLai.Text = "Tải lại";
            // 
            // trangKM
            // 
            trangKM.AutoScroll = true;
            trangKM.Controls.Add(dgvKM);
            trangKM.Controls.Add(lblMaKM);
            trangKM.Controls.Add(txtMaKM);
            trangKM.Controls.Add(lblTenKM);
            trangKM.Controls.Add(txtTenKM);
            trangKM.Controls.Add(lblGiam);
            trangKM.Controls.Add(numGiam);
            trangKM.Controls.Add(lblBatDau);
            trangKM.Controls.Add(dtBatDau);
            trangKM.Controls.Add(lblKetThuc);
            trangKM.Controls.Add(dtKetThuc);
            trangKM.Controls.Add(chkApDung);
            trangKM.Controls.Add(btnMoiKM);
            trangKM.Controls.Add(btnLuuKM);
            trangKM.Location = new Point(4, 24);
            trangKM.Name = "trangKM";
            trangKM.Size = new Size(192, 72);
            trangKM.TabIndex = 1;
            trangKM.Text = "Quản lý khuyến mãi";
            // 
            // dgvKM
            // 
            dgvKM.AllowUserToAddRows = false;
            dgvKM.Location = new Point(20, 15);
            dgvKM.MultiSelect = false;
            dgvKM.Name = "dgvKM";
            dgvKM.ReadOnly = true;
            dgvKM.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKM.Size = new Size(750, 165);
            dgvKM.TabIndex = 0;
            // 
            // lblMaKM
            // 
            lblMaKM.Location = new Point(20, 200);
            lblMaKM.Name = "lblMaKM";
            lblMaKM.Size = new Size(180, 25);
            lblMaKM.TabIndex = 1;
            lblMaKM.Text = "Mã khuyến mãi";
            // 
            // txtMaKM
            // 
            txtMaKM.Location = new Point(220, 197);
            txtMaKM.MaxLength = 20;
            txtMaKM.Name = "txtMaKM";
            txtMaKM.Size = new Size(200, 23);
            txtMaKM.TabIndex = 2;
            // 
            // lblTenKM
            // 
            lblTenKM.Location = new Point(20, 235);
            lblTenKM.Name = "lblTenKM";
            lblTenKM.Size = new Size(180, 25);
            lblTenKM.TabIndex = 3;
            lblTenKM.Text = "Tên khuyến mãi";
            // 
            // txtTenKM
            // 
            txtTenKM.Location = new Point(220, 232);
            txtTenKM.MaxLength = 100;
            txtTenKM.Name = "txtTenKM";
            txtTenKM.Size = new Size(300, 23);
            txtTenKM.TabIndex = 4;
            // 
            // lblGiam
            // 
            lblGiam.Location = new Point(20, 270);
            lblGiam.Name = "lblGiam";
            lblGiam.Size = new Size(180, 25);
            lblGiam.TabIndex = 5;
            lblGiam.Text = "Phần trăm giảm";
            // 
            // numGiam
            // 
            numGiam.DecimalPlaces = 2;
            numGiam.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numGiam.Location = new Point(220, 267);
            numGiam.Name = "numGiam";
            numGiam.Size = new Size(120, 23);
            numGiam.TabIndex = 6;
            // 
            // lblBatDau
            // 
            lblBatDau.Location = new Point(20, 305);
            lblBatDau.Name = "lblBatDau";
            lblBatDau.Size = new Size(180, 25);
            lblBatDau.TabIndex = 7;
            lblBatDau.Text = "Ngày bắt đầu";
            // 
            // dtBatDau
            // 
            dtBatDau.Format = DateTimePickerFormat.Short;
            dtBatDau.Location = new Point(220, 302);
            dtBatDau.Name = "dtBatDau";
            dtBatDau.Size = new Size(200, 23);
            dtBatDau.TabIndex = 8;
            // 
            // lblKetThuc
            // 
            lblKetThuc.Location = new Point(20, 340);
            lblKetThuc.Name = "lblKetThuc";
            lblKetThuc.Size = new Size(180, 25);
            lblKetThuc.TabIndex = 9;
            lblKetThuc.Text = "Ngày kết thúc";
            // 
            // dtKetThuc
            // 
            dtKetThuc.Format = DateTimePickerFormat.Short;
            dtKetThuc.Location = new Point(220, 337);
            dtKetThuc.Name = "dtKetThuc";
            dtKetThuc.Size = new Size(200, 23);
            dtKetThuc.TabIndex = 10;
            // 
            // chkApDung
            // 
            chkApDung.AutoSize = true;
            chkApDung.Checked = true;
            chkApDung.CheckState = CheckState.Checked;
            chkApDung.Location = new Point(220, 372);
            chkApDung.Name = "chkApDung";
            chkApDung.Size = new Size(72, 19);
            chkApDung.TabIndex = 11;
            chkApDung.Text = "Áp dụng";
            // 
            // btnMoiKM
            // 
            btnMoiKM.Location = new Point(220, 410);
            btnMoiKM.Name = "btnMoiKM";
            btnMoiKM.Size = new Size(130, 32);
            btnMoiKM.TabIndex = 12;
            btnMoiKM.Text = "Mới";
            // 
            // btnLuuKM
            // 
            btnLuuKM.Location = new Point(360, 410);
            btnLuuKM.Name = "btnLuuKM";
            btnLuuKM.Size = new Size(130, 32);
            btnLuuKM.TabIndex = 13;
            btnLuuKM.Text = "Lưu khuyến mãi";
            // 
            // FrmHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 530);
            Controls.Add(tabs);
            Name = "FrmHoaDon";
            Text = "Hóa đơn - Khuyến mãi và check-out";
            Load += FrmHoaDon_Load;
            tabs.ResumeLayout(false);
            trangTT.ResumeLayout(false);
            trangTT.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPhuThu).EndInit();
            trangKM.ResumeLayout(false);
            trangKM.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKM).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiam).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private TabControl tabs;
        private TabPage trangTT;
        private Label lblPolicy;
        private Label lblPhieu;
        private ComboBox cboPhieu;
        private Label lblKM;
        private ComboBox cboKM;
        private Label lblPhuThu;
        private NumericUpDown numPhuThu;
        private Label lblTT;
        private ComboBox cboTT;
        private Button btnTinh;
        private Label lblChiTiet;
        private TextBox txtKetQua;
        private Button btnThanhToan;
        private Button btnTaiLai;
        private TabPage trangKM;
        private DataGridView dgvKM;
        private Label lblMaKM;
        private TextBox txtMaKM;
        private Label lblTenKM;
        private TextBox txtTenKM;
        private Label lblGiam;
        private NumericUpDown numGiam;
        private Label lblBatDau;
        private DateTimePicker dtBatDau;
        private Label lblKetThuc;
        private DateTimePicker dtKetThuc;
        private CheckBox chkApDung;
        private Button btnMoiKM;
        private Button btnLuuKM;

    }
}