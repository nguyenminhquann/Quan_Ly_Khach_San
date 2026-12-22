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
        private TabControl tabs;
        private TabPage trangTT, trangKM;
        private ComboBox cboPhieu, cboKM, cboTT;
        private NumericUpDown numPhuThu, numGiam;
        private TextBox txtKetQua, txtMaKM, txtTenKM;
        private DataGridView dgvKM;
        private DateTimePicker dtBatDau, dtKetThuc;
        private CheckBox chkApDung;
        private Button btnTinh, btnThanhToan, btnTaiLai, btnMoiKM, btnLuuKM;
        private Label lblPolicy, lblPhieu, lblKM, lblPhuThu, lblTT, lblChiTiet, lblMaKM, lblTenKM, lblGiam, lblBatDau, lblKetThuc;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // FrmHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "FrmHoaDon";
            Text = "FrmHoaDon";
            Load += FrmHoaDon_Load;
            ResumeLayout(false);
            tabs = new TabControl(); trangTT = new TabPage(); trangKM = new TabPage();
            cboPhieu = new ComboBox(); cboKM = new ComboBox(); cboTT = new ComboBox();
            numPhuThu = new NumericUpDown(); numGiam = new NumericUpDown();
            txtKetQua = new TextBox(); txtMaKM = new TextBox(); txtTenKM = new TextBox();
            dgvKM = new DataGridView(); dtBatDau = new DateTimePicker(); dtKetThuc = new DateTimePicker(); chkApDung = new CheckBox();
            btnTinh = new Button(); btnThanhToan = new Button(); btnTaiLai = new Button(); btnMoiKM = new Button(); btnLuuKM = new Button();
            lblPolicy = new Label(); lblPhieu = new Label(); lblKM = new Label(); lblPhuThu = new Label(); lblTT = new Label(); lblChiTiet = new Label();
            lblMaKM = new Label(); lblTenKM = new Label(); lblGiam = new Label(); lblBatDau = new Label(); lblKetThuc = new Label();
            ClientSize = new Size(800, 530); Text = "Hóa đơn - Khuyến mãi và check-out";
            tabs.Name = "tabs"; tabs.Dock = DockStyle.Fill; tabs.Controls.Add(trangTT); tabs.Controls.Add(trangKM); Controls.Add(tabs);
            trangTT.Name = "trangTT"; trangTT.Text = "Thanh toán check-out"; trangTT.AutoScroll = true;
            trangKM.Name = "trangKM"; trangKM.Text = "Quản lý khuyến mãi"; trangKM.AutoScroll = true;
            trangTT.Controls.AddRange(new Control[] { lblPolicy, lblPhieu, cboPhieu, lblKM, cboKM, lblPhuThu, numPhuThu, lblTT, cboTT, btnTinh, lblChiTiet, txtKetQua, btnThanhToan, btnTaiLai });
            trangKM.Controls.AddRange(new Control[] { dgvKM, lblMaKM, txtMaKM, lblTenKM, txtTenKM, lblGiam, numGiam, lblBatDau, dtBatDau, lblKetThuc, dtKetThuc, chkApDung, btnMoiKM, btnLuuKM });
            lblPolicy.Name = "lblPolicy"; lblPolicy.Location = new Point(20, 15); lblPolicy.Size = new Size(740, 40); lblPolicy.Text = "Giá phòng làm tròn lên giờ/ngày thực tế (tối thiểu 1). Giảm % trên phòng + dịch vụ + phụ thu.";
            lblPhieu.Name = "lblPhieu"; lblPhieu.Location = new Point(20, 65); lblPhieu.Size = new Size(180, 25); lblPhieu.Text = "Phiếu đặt phòng";
            cboPhieu.Name = "cboPhieu"; cboPhieu.Location = new Point(220, 62); cboPhieu.Size = new Size(420, 23); cboPhieu.DropDownStyle = ComboBoxStyle.DropDownList;
            lblKM.Name = "lblKM"; lblKM.Location = new Point(20, 105); lblKM.Size = new Size(180, 25); lblKM.Text = "Khuyến mãi";
            cboKM.Name = "cboKM"; cboKM.Location = new Point(220, 102); cboKM.Size = new Size(420, 23); cboKM.DropDownStyle = ComboBoxStyle.DropDownList;
            lblPhuThu.Name = "lblPhuThu"; lblPhuThu.Location = new Point(20, 145); lblPhuThu.Size = new Size(180, 25); lblPhuThu.Text = "Phụ thu";
            numPhuThu.Name = "numPhuThu"; numPhuThu.Location = new Point(220, 142); numPhuThu.Size = new Size(200, 23); numPhuThu.Maximum = 999999999999M; numPhuThu.ThousandsSeparator = true;
            lblTT.Name = "lblTT"; lblTT.Location = new Point(20, 185); lblTT.Size = new Size(180, 25); lblTT.Text = "Phương thức thanh toán";
            cboTT.Name = "cboTT"; cboTT.Location = new Point(220, 182); cboTT.Size = new Size(200, 23); cboTT.DropDownStyle = ComboBoxStyle.DropDownList;
            btnTinh.Name = "btnTinh"; btnTinh.Location = new Point(220, 220); btnTinh.Size = new Size(120, 32); btnTinh.Text = "Tính tiền";
            lblChiTiet.Name = "lblChiTiet"; lblChiTiet.Location = new Point(20, 265); lblChiTiet.Size = new Size(180, 25); lblChiTiet.Text = "Chi tiết";
            txtKetQua.Name = "txtKetQua"; txtKetQua.Location = new Point(220, 262); txtKetQua.Size = new Size(540, 125); txtKetQua.Multiline = true; txtKetQua.ReadOnly = true; txtKetQua.ScrollBars = ScrollBars.Vertical;
            btnThanhToan.Name = "btnThanhToan"; btnThanhToan.Location = new Point(220, 405); btnThanhToan.Size = new Size(190, 32); btnThanhToan.Text = "Thanh toán và trả phòng";
            btnTaiLai.Name = "btnTaiLai"; btnTaiLai.Location = new Point(425, 405); btnTaiLai.Size = new Size(100, 32); btnTaiLai.Text = "Tải lại";
            txtKetQua.Size = new Size(540, 125); tabs.SelectedIndex = 0;
            dgvKM.Name = "dgvKM"; dgvKM.Location = new Point(20, 15); dgvKM.Size = new Size(750, 165); dgvKM.ReadOnly = true; dgvKM.AllowUserToAddRows = false; dgvKM.MultiSelect = false; dgvKM.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lblMaKM.Name = "lblMaKM"; lblMaKM.Location = new Point(20, 200); lblMaKM.Size = new Size(180, 25); lblMaKM.Text = "Mã khuyến mãi";
            txtMaKM.Name = "txtMaKM"; txtMaKM.Location = new Point(220, 197); txtMaKM.Size = new Size(200, 23); txtMaKM.MaxLength = 20;
            lblTenKM.Name = "lblTenKM"; lblTenKM.Location = new Point(20, 235); lblTenKM.Size = new Size(180, 25); lblTenKM.Text = "Tên khuyến mãi";
            txtTenKM.Name = "txtTenKM"; txtTenKM.Location = new Point(220, 232); txtTenKM.Size = new Size(300, 23); txtTenKM.MaxLength = 100;
            lblGiam.Name = "lblGiam"; lblGiam.Location = new Point(20, 270); lblGiam.Size = new Size(180, 25); lblGiam.Text = "Phần trăm giảm";
            numGiam.Name = "numGiam"; numGiam.Location = new Point(220, 267); numGiam.Size = new Size(120, 23); numGiam.Maximum = 100; numGiam.DecimalPlaces = 2; numGiam.Increment = 0.5M;
            lblBatDau.Name = "lblBatDau"; lblBatDau.Location = new Point(20, 305); lblBatDau.Size = new Size(180, 25); lblBatDau.Text = "Ngày bắt đầu";
            dtBatDau.Name = "dtBatDau"; dtBatDau.Location = new Point(220, 302); dtBatDau.Size = new Size(200, 23); dtBatDau.Format = DateTimePickerFormat.Short;
            lblKetThuc.Name = "lblKetThuc"; lblKetThuc.Location = new Point(20, 340); lblKetThuc.Size = new Size(180, 25); lblKetThuc.Text = "Ngày kết thúc";
            dtKetThuc.Name = "dtKetThuc"; dtKetThuc.Location = new Point(220, 337); dtKetThuc.Size = new Size(200, 23); dtKetThuc.Format = DateTimePickerFormat.Short;
            chkApDung.Name = "chkApDung"; chkApDung.Location = new Point(220, 372); chkApDung.AutoSize = true; chkApDung.Text = "Áp dụng"; chkApDung.Checked = true;
            btnMoiKM.Name = "btnMoiKM"; btnMoiKM.Location = new Point(220, 410); btnMoiKM.Size = new Size(130, 32); btnMoiKM.Text = "Mới";
            btnLuuKM.Name = "btnLuuKM"; btnLuuKM.Location = new Point(360, 410); btnLuuKM.Size = new Size(130, 32); btnLuuKM.Text = "Lưu khuyến mãi";
            txtKetQua.Size = new Size(500, 120);

        }

        #endregion
    }
}