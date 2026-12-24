namespace QuanLyKhachSan.UI
{
    partial class FrmDichVuKho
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
            tabControlChinh = new TabControl();
            tabDichVu = new TabPage();
            dgvDichVu = new DataGridView();
            colMaDV = new DataGridViewTextBoxColumn();
            colTenDV = new DataGridViewTextBoxColumn();
            colLoaiDV = new DataGridViewTextBoxColumn();
            colDonViTinh = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuongTon = new DataGridViewTextBoxColumn();
            colLaHangHoa = new DataGridViewCheckBoxColumn();
            grpThongTinDichVu = new GroupBox();
            grpGoiDichVu = new GroupBox();
            btnGoiDichVu = new Button();
            nudSoLuongGoi = new NumericUpDown();
            cboDichVuGoi = new ComboBox();
            cboPhongDangO = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnTimKiem = new Button();
            txtTimKiemDichVu = new TextBox();
            lblTimKiem = new Label();
            chkLaHangHoa = new CheckBox();
            txtSoLuongTon = new TextBox();
            txtDonGia = new TextBox();
            txtDonViTinh = new TextBox();
            lblSoLuongTon = new Label();
            lblDonGia = new Label();
            lblDonViTinh = new Label();
            txtLoaiDV = new TextBox();
            lblLoaiDV = new Label();
            txtTenDV = new TextBox();
            lblTenDV = new Label();
            txtMaDV = new TextBox();
            lblMaDV = new Label();
            tabNhaCungCap = new TabPage();
            dgvNhaCungCap = new DataGridView();
            colMaNCC = new DataGridViewTextBoxColumn();
            colTenNCC = new DataGridViewTextBoxColumn();
            colSoDienThoaiNCC = new DataGridViewTextBoxColumn();
            colDiaChiNCC = new DataGridViewTextBoxColumn();
            grpThongTinNCC = new GroupBox();
            btnLamMoiNCC = new Button();
            btnXoaNCC = new Button();
            btnSuaNCC = new Button();
            btnThemNCC = new Button();
            btnTimKiemNCC = new Button();
            txtTimKiemNCC = new TextBox();
            label8 = new Label();
            txtDiaChiNCC = new TextBox();
            txtSoDienThoaiNCC = new TextBox();
            txtTenNCC = new TextBox();
            txtMaNCC = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            tabPhieuNhap = new TabPage();
            grpChiTietPhieuNhap = new GroupBox();
            txtTongTienNhap = new TextBox();
            label16 = new Label();
            btnLamMoiPhieuNhap = new Button();
            btnLapPhieuNhap = new Button();
            dgvChiTietPhieuNhap = new DataGridView();
            colDichVuNhap = new DataGridViewTextBoxColumn();
            colSoLuongNhap = new DataGridViewTextBoxColumn();
            colDonGiaNhap = new DataGridViewTextBoxColumn();
            colThanhTienNhap = new DataGridViewTextBoxColumn();
            btnThemChiTietPN = new Button();
            nudSoLuongNhap = new NumericUpDown();
            cboDichVuNhap = new ComboBox();
            txtDonGiaNhap = new TextBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            grpThongTinPhieuNhap = new GroupBox();
            txtGhiChu = new TextBox();
            label12 = new Label();
            dtpNgayNhap = new DateTimePicker();
            cboNhaCungCap = new ComboBox();
            txtMaPN = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            tabControlChinh.SuspendLayout();
            tabDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            grpThongTinDichVu.SuspendLayout();
            grpGoiDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongGoi).BeginInit();
            tabNhaCungCap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).BeginInit();
            grpThongTinNCC.SuspendLayout();
            tabPhieuNhap.SuspendLayout();
            grpChiTietPhieuNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPhieuNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongNhap).BeginInit();
            grpThongTinPhieuNhap.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlChinh
            // 
            tabControlChinh.Controls.Add(tabDichVu);
            tabControlChinh.Controls.Add(tabNhaCungCap);
            tabControlChinh.Controls.Add(tabPhieuNhap);
            tabControlChinh.Dock = DockStyle.Fill;
            tabControlChinh.Location = new Point(0, 0);
            tabControlChinh.Name = "tabControlChinh";
            tabControlChinh.SelectedIndex = 0;
            tabControlChinh.Size = new Size(1084, 661);
            tabControlChinh.TabIndex = 0;
            // 
            // tabDichVu
            // 
            tabDichVu.Controls.Add(dgvDichVu);
            tabDichVu.Controls.Add(grpThongTinDichVu);
            tabDichVu.Location = new Point(4, 24);
            tabDichVu.Name = "tabDichVu";
            tabDichVu.Padding = new Padding(3);
            tabDichVu.Size = new Size(1076, 633);
            tabDichVu.TabIndex = 0;
            tabDichVu.Text = "Dịch vụ & Minibar";
            tabDichVu.UseVisualStyleBackColor = true;
            // 
            // dgvDichVu
            // 
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.Columns.AddRange(new DataGridViewColumn[] { colMaDV, colTenDV, colLoaiDV, colDonViTinh, colDonGia, colSoLuongTon, colLaHangHoa });
            dgvDichVu.Dock = DockStyle.Fill;
            dgvDichVu.Location = new Point(3, 221);
            dgvDichVu.MultiSelect = false;
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.ReadOnly = true;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Size = new Size(1070, 409);
            dgvDichVu.TabIndex = 1;
            dgvDichVu.CellClick += dgvDichVu_CellClick;
            // 
            // colMaDV
            // 
            colMaDV.DataPropertyName = "MaDV";
            colMaDV.HeaderText = "Mã dịch vụ";
            colMaDV.Name = "colMaDV";
            colMaDV.ReadOnly = true;
            // 
            // colTenDV
            // 
            colTenDV.DataPropertyName = "TenDV";
            colTenDV.HeaderText = "Tên dịch vụ";
            colTenDV.Name = "colTenDV";
            colTenDV.ReadOnly = true;
            // 
            // colLoaiDV
            // 
            colLoaiDV.DataPropertyName = "LoaiDV";
            colLoaiDV.HeaderText = "Loại dịch vụ";
            colLoaiDV.Name = "colLoaiDV";
            colLoaiDV.ReadOnly = true;
            // 
            // colDonViTinh
            // 
            colDonViTinh.DataPropertyName = "DonViTinh";
            colDonViTinh.HeaderText = "Đơn vị tính";
            colDonViTinh.Name = "colDonViTinh";
            colDonViTinh.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGia";
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colSoLuongTon
            // 
            colSoLuongTon.DataPropertyName = "SoLuongTon";
            colSoLuongTon.HeaderText = "Tồn kho";
            colSoLuongTon.Name = "colSoLuongTon";
            colSoLuongTon.ReadOnly = true;
            // 
            // colLaHangHoa
            // 
            colLaHangHoa.DataPropertyName = "LaHangHoa";
            colLaHangHoa.HeaderText = "Hàng hóa / minibar";
            colLaHangHoa.Name = "colLaHangHoa";
            colLaHangHoa.ReadOnly = true;
            // 
            // grpThongTinDichVu
            // 
            grpThongTinDichVu.Controls.Add(grpGoiDichVu);
            grpThongTinDichVu.Controls.Add(btnLamMoi);
            grpThongTinDichVu.Controls.Add(btnXoa);
            grpThongTinDichVu.Controls.Add(btnSua);
            grpThongTinDichVu.Controls.Add(btnThem);
            grpThongTinDichVu.Controls.Add(btnTimKiem);
            grpThongTinDichVu.Controls.Add(txtTimKiemDichVu);
            grpThongTinDichVu.Controls.Add(lblTimKiem);
            grpThongTinDichVu.Controls.Add(chkLaHangHoa);
            grpThongTinDichVu.Controls.Add(txtSoLuongTon);
            grpThongTinDichVu.Controls.Add(txtDonGia);
            grpThongTinDichVu.Controls.Add(txtDonViTinh);
            grpThongTinDichVu.Controls.Add(lblSoLuongTon);
            grpThongTinDichVu.Controls.Add(lblDonGia);
            grpThongTinDichVu.Controls.Add(lblDonViTinh);
            grpThongTinDichVu.Controls.Add(txtLoaiDV);
            grpThongTinDichVu.Controls.Add(lblLoaiDV);
            grpThongTinDichVu.Controls.Add(txtTenDV);
            grpThongTinDichVu.Controls.Add(lblTenDV);
            grpThongTinDichVu.Controls.Add(txtMaDV);
            grpThongTinDichVu.Controls.Add(lblMaDV);
            grpThongTinDichVu.Dock = DockStyle.Top;
            grpThongTinDichVu.Location = new Point(3, 3);
            grpThongTinDichVu.Name = "grpThongTinDichVu";
            grpThongTinDichVu.Size = new Size(1070, 218);
            grpThongTinDichVu.TabIndex = 0;
            grpThongTinDichVu.TabStop = false;
            grpThongTinDichVu.Text = "Thông tin dịch vụ / minibar";
            // 
            // grpGoiDichVu
            // 
            grpGoiDichVu.Controls.Add(btnGoiDichVu);
            grpGoiDichVu.Controls.Add(nudSoLuongGoi);
            grpGoiDichVu.Controls.Add(cboDichVuGoi);
            grpGoiDichVu.Controls.Add(cboPhongDangO);
            grpGoiDichVu.Controls.Add(label3);
            grpGoiDichVu.Controls.Add(label2);
            grpGoiDichVu.Controls.Add(label1);
            grpGoiDichVu.Location = new Point(613, 22);
            grpGoiDichVu.Name = "grpGoiDichVu";
            grpGoiDichVu.Size = new Size(380, 150);
            grpGoiDichVu.TabIndex = 16;
            grpGoiDichVu.TabStop = false;
            grpGoiDichVu.Text = "Gọi dịch vụ cho phòng";
            // 
            // btnGoiDichVu
            // 
            btnGoiDichVu.Location = new Point(229, 87);
            btnGoiDichVu.Name = "btnGoiDichVu";
            btnGoiDichVu.Size = new Size(107, 48);
            btnGoiDichVu.TabIndex = 3;
            btnGoiDichVu.Text = "Gọi dịch vụ";
            btnGoiDichVu.UseVisualStyleBackColor = true;
            btnGoiDichVu.Click += btnGoiDichVu_Click;
            // 
            // nudSoLuongGoi
            // 
            nudSoLuongGoi.Location = new Point(109, 75);
            nudSoLuongGoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuongGoi.Name = "nudSoLuongGoi";
            nudSoLuongGoi.Size = new Size(89, 23);
            nudSoLuongGoi.TabIndex = 2;
            nudSoLuongGoi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cboDichVuGoi
            // 
            cboDichVuGoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVuGoi.FormattingEnabled = true;
            cboDichVuGoi.Location = new Point(109, 45);
            cboDichVuGoi.Name = "cboDichVuGoi";
            cboDichVuGoi.Size = new Size(227, 23);
            cboDichVuGoi.TabIndex = 1;
            // 
            // cboPhongDangO
            // 
            cboPhongDangO.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhongDangO.FormattingEnabled = true;
            cboPhongDangO.Location = new Point(109, 16);
            cboPhongDangO.Name = "cboPhongDangO";
            cboPhongDangO.Size = new Size(227, 23);
            cboPhongDangO.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 77);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 0;
            label3.Text = "Số Lượng :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 48);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 0;
            label2.Text = "Dịch vụ :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 19);
            label1.Name = "label1";
            label1.Size = new Size(88, 15);
            label1.TabIndex = 0;
            label1.Text = "Phòng đang ở :";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(468, 144);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 68);
            btnLamMoi.TabIndex = 15;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(360, 144);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 68);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(251, 144);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 68);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(147, 144);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 68);
            btnThem.TabIndex = 15;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(48, 144);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(75, 68);
            btnTimKiem.TabIndex = 15;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiemDichVu
            // 
            txtTimKiemDichVu.Location = new Point(96, 108);
            txtTimKiemDichVu.Name = "txtTimKiemDichVu";
            txtTimKiemDichVu.Size = new Size(175, 23);
            txtTimKiemDichVu.TabIndex = 14;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(8, 111);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(82, 15);
            lblTimKiem.TabIndex = 13;
            lblTimKiem.Text = "Tìm mã / tên :";
            // 
            // chkLaHangHoa
            // 
            chkLaHangHoa.AutoSize = true;
            chkLaHangHoa.Location = new Point(332, 103);
            chkLaHangHoa.Name = "chkLaHangHoa";
            chkLaHangHoa.Size = new Size(147, 19);
            chkLaHangHoa.TabIndex = 12;
            chkLaHangHoa.Text = "Là Hàng Hóa / minibar";
            chkLaHangHoa.UseVisualStyleBackColor = true;
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.Location = new Point(332, 74);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.ReadOnly = true;
            txtSoLuongTon.Size = new Size(149, 23);
            txtSoLuongTon.TabIndex = 11;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(332, 45);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(149, 23);
            txtDonGia.TabIndex = 10;
            // 
            // txtDonViTinh
            // 
            txtDonViTinh.Location = new Point(85, 74);
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.Size = new Size(149, 23);
            txtDonViTinh.TabIndex = 9;
            // 
            // lblSoLuongTon
            // 
            lblSoLuongTon.AutoSize = true;
            lblSoLuongTon.Location = new Point(245, 77);
            lblSoLuongTon.Name = "lblSoLuongTon";
            lblSoLuongTon.Size = new Size(81, 15);
            lblSoLuongTon.TabIndex = 8;
            lblSoLuongTon.Text = "Số lượng tồn :";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(272, 48);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(54, 15);
            lblDonGia.TabIndex = 7;
            lblDonGia.Text = "Đơn giá :";
            // 
            // lblDonViTinh
            // 
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Location = new Point(8, 77);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Size = new Size(71, 15);
            lblDonViTinh.TabIndex = 6;
            lblDonViTinh.Text = "Đơn vị tính :";
            // 
            // txtLoaiDV
            // 
            txtLoaiDV.Location = new Point(332, 16);
            txtLoaiDV.Name = "txtLoaiDV";
            txtLoaiDV.Size = new Size(149, 23);
            txtLoaiDV.TabIndex = 5;
            // 
            // lblLoaiDV
            // 
            lblLoaiDV.AutoSize = true;
            lblLoaiDV.Location = new Point(249, 19);
            lblLoaiDV.Name = "lblLoaiDV";
            lblLoaiDV.Size = new Size(77, 15);
            lblLoaiDV.TabIndex = 4;
            lblLoaiDV.Text = "Loại dịch vụ :";
            // 
            // txtTenDV
            // 
            txtTenDV.Location = new Point(84, 45);
            txtTenDV.Name = "txtTenDV";
            txtTenDV.Size = new Size(149, 23);
            txtTenDV.TabIndex = 3;
            // 
            // lblTenDV
            // 
            lblTenDV.AutoSize = true;
            lblTenDV.Location = new Point(6, 48);
            lblTenDV.Name = "lblTenDV";
            lblTenDV.Size = new Size(74, 15);
            lblTenDV.TabIndex = 2;
            lblTenDV.Text = "Tên dịch vụ :";
            // 
            // txtMaDV
            // 
            txtMaDV.Location = new Point(84, 16);
            txtMaDV.Name = "txtMaDV";
            txtMaDV.Size = new Size(150, 23);
            txtMaDV.TabIndex = 1;
            // 
            // lblMaDV
            // 
            lblMaDV.AutoSize = true;
            lblMaDV.Location = new Point(6, 19);
            lblMaDV.Name = "lblMaDV";
            lblMaDV.Size = new Size(72, 15);
            lblMaDV.TabIndex = 0;
            lblMaDV.Text = "Mã dịch vụ :";
            // 
            // tabNhaCungCap
            // 
            tabNhaCungCap.Controls.Add(dgvNhaCungCap);
            tabNhaCungCap.Controls.Add(grpThongTinNCC);
            tabNhaCungCap.Location = new Point(4, 24);
            tabNhaCungCap.Name = "tabNhaCungCap";
            tabNhaCungCap.Padding = new Padding(3);
            tabNhaCungCap.Size = new Size(1076, 633);
            tabNhaCungCap.TabIndex = 1;
            tabNhaCungCap.Text = "Nhà cung cấp";
            tabNhaCungCap.UseVisualStyleBackColor = true;
            // 
            // dgvNhaCungCap
            // 
            dgvNhaCungCap.AllowUserToAddRows = false;
            dgvNhaCungCap.AllowUserToResizeRows = false;
            dgvNhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhaCungCap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhaCungCap.Columns.AddRange(new DataGridViewColumn[] { colMaNCC, colTenNCC, colSoDienThoaiNCC, colDiaChiNCC });
            dgvNhaCungCap.Dock = DockStyle.Fill;
            dgvNhaCungCap.Location = new Point(3, 183);
            dgvNhaCungCap.MultiSelect = false;
            dgvNhaCungCap.Name = "dgvNhaCungCap";
            dgvNhaCungCap.ReadOnly = true;
            dgvNhaCungCap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhaCungCap.Size = new Size(1070, 447);
            dgvNhaCungCap.TabIndex = 1;
            dgvNhaCungCap.CellClick += dgvNhaCungCap_CellClick;
            // 
            // colMaNCC
            // 
            colMaNCC.DataPropertyName = "MaNCC";
            colMaNCC.HeaderText = "Mã nhà cung cấp";
            colMaNCC.Name = "colMaNCC";
            colMaNCC.ReadOnly = true;
            // 
            // colTenNCC
            // 
            colTenNCC.DataPropertyName = "TenNCC";
            colTenNCC.HeaderText = "Tên nhà cung cấp";
            colTenNCC.Name = "colTenNCC";
            colTenNCC.ReadOnly = true;
            // 
            // colSoDienThoaiNCC
            // 
            colSoDienThoaiNCC.DataPropertyName = "SoDienThoai";
            colSoDienThoaiNCC.HeaderText = "Số Điện Thoại";
            colSoDienThoaiNCC.Name = "colSoDienThoaiNCC";
            colSoDienThoaiNCC.ReadOnly = true;
            // 
            // colDiaChiNCC
            // 
            colDiaChiNCC.DataPropertyName = "DiaChi";
            colDiaChiNCC.HeaderText = "Địa chỉ";
            colDiaChiNCC.Name = "colDiaChiNCC";
            colDiaChiNCC.ReadOnly = true;
            // 
            // grpThongTinNCC
            // 
            grpThongTinNCC.Controls.Add(btnLamMoiNCC);
            grpThongTinNCC.Controls.Add(btnXoaNCC);
            grpThongTinNCC.Controls.Add(btnSuaNCC);
            grpThongTinNCC.Controls.Add(btnThemNCC);
            grpThongTinNCC.Controls.Add(btnTimKiemNCC);
            grpThongTinNCC.Controls.Add(txtTimKiemNCC);
            grpThongTinNCC.Controls.Add(label8);
            grpThongTinNCC.Controls.Add(txtDiaChiNCC);
            grpThongTinNCC.Controls.Add(txtSoDienThoaiNCC);
            grpThongTinNCC.Controls.Add(txtTenNCC);
            grpThongTinNCC.Controls.Add(txtMaNCC);
            grpThongTinNCC.Controls.Add(label7);
            grpThongTinNCC.Controls.Add(label6);
            grpThongTinNCC.Controls.Add(label5);
            grpThongTinNCC.Controls.Add(label4);
            grpThongTinNCC.Dock = DockStyle.Top;
            grpThongTinNCC.Location = new Point(3, 3);
            grpThongTinNCC.Name = "grpThongTinNCC";
            grpThongTinNCC.Size = new Size(1070, 180);
            grpThongTinNCC.TabIndex = 0;
            grpThongTinNCC.TabStop = false;
            grpThongTinNCC.Text = "Thông tin nhà cung cấp";
            // 
            // btnLamMoiNCC
            // 
            btnLamMoiNCC.Location = new Point(989, 107);
            btnLamMoiNCC.Name = "btnLamMoiNCC";
            btnLamMoiNCC.Size = new Size(75, 67);
            btnLamMoiNCC.TabIndex = 16;
            btnLamMoiNCC.Text = "Làm mới";
            btnLamMoiNCC.UseVisualStyleBackColor = true;
            btnLamMoiNCC.Click += btnLamMoiNCC_Click;
            // 
            // btnXoaNCC
            // 
            btnXoaNCC.Location = new Point(881, 107);
            btnXoaNCC.Name = "btnXoaNCC";
            btnXoaNCC.Size = new Size(75, 67);
            btnXoaNCC.TabIndex = 17;
            btnXoaNCC.Text = "Xóa";
            btnXoaNCC.UseVisualStyleBackColor = true;
            btnXoaNCC.Click += btnXoaNCC_Click;
            // 
            // btnSuaNCC
            // 
            btnSuaNCC.Location = new Point(772, 107);
            btnSuaNCC.Name = "btnSuaNCC";
            btnSuaNCC.Size = new Size(75, 67);
            btnSuaNCC.TabIndex = 18;
            btnSuaNCC.Text = "Sửa";
            btnSuaNCC.UseVisualStyleBackColor = true;
            btnSuaNCC.Click += btnSuaNCC_Click;
            // 
            // btnThemNCC
            // 
            btnThemNCC.Location = new Point(668, 107);
            btnThemNCC.Name = "btnThemNCC";
            btnThemNCC.Size = new Size(75, 67);
            btnThemNCC.TabIndex = 19;
            btnThemNCC.Text = "Thêm";
            btnThemNCC.UseVisualStyleBackColor = true;
            btnThemNCC.Click += btnThemNCC_Click;
            // 
            // btnTimKiemNCC
            // 
            btnTimKiemNCC.Location = new Point(460, 30);
            btnTimKiemNCC.Name = "btnTimKiemNCC";
            btnTimKiemNCC.Size = new Size(75, 23);
            btnTimKiemNCC.TabIndex = 20;
            btnTimKiemNCC.Text = "Tìm";
            btnTimKiemNCC.UseVisualStyleBackColor = true;
            btnTimKiemNCC.Click += btnTimKiemNCC_Click;
            // 
            // txtTimKiemNCC
            // 
            txtTimKiemNCC.Location = new Point(329, 30);
            txtTimKiemNCC.Name = "txtTimKiemNCC";
            txtTimKiemNCC.Size = new Size(100, 23);
            txtTimKiemNCC.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(239, 33);
            label8.Name = "label8";
            label8.Size = new Size(84, 15);
            label8.TabIndex = 2;
            label8.Text = "Tìm mã / Tên :";
            // 
            // txtDiaChiNCC
            // 
            txtDiaChiNCC.Location = new Point(123, 117);
            txtDiaChiNCC.Name = "txtDiaChiNCC";
            txtDiaChiNCC.Size = new Size(100, 23);
            txtDiaChiNCC.TabIndex = 1;
            // 
            // txtSoDienThoaiNCC
            // 
            txtSoDienThoaiNCC.Location = new Point(123, 88);
            txtSoDienThoaiNCC.Name = "txtSoDienThoaiNCC";
            txtSoDienThoaiNCC.Size = new Size(100, 23);
            txtSoDienThoaiNCC.TabIndex = 1;
            // 
            // txtTenNCC
            // 
            txtTenNCC.Location = new Point(123, 59);
            txtTenNCC.Name = "txtTenNCC";
            txtTenNCC.Size = new Size(100, 23);
            txtTenNCC.TabIndex = 1;
            // 
            // txtMaNCC
            // 
            txtMaNCC.Location = new Point(123, 30);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.Size = new Size(100, 23);
            txtMaNCC.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(68, 120);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 0;
            label7.Text = "Địa chỉ :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(35, 91);
            label6.Name = "label6";
            label6.Size = new Size(82, 15);
            label6.TabIndex = 0;
            label6.Text = "Số điện thoại :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 62);
            label5.Name = "label5";
            label5.Size = new Size(107, 15);
            label5.TabIndex = 0;
            label5.Text = "Tên nhà cung cấp :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 33);
            label4.Name = "label4";
            label4.Size = new Size(105, 15);
            label4.TabIndex = 0;
            label4.Text = "Mã nhà cung cấp :";
            // 
            // tabPhieuNhap
            // 
            tabPhieuNhap.Controls.Add(grpChiTietPhieuNhap);
            tabPhieuNhap.Controls.Add(grpThongTinPhieuNhap);
            tabPhieuNhap.Location = new Point(4, 24);
            tabPhieuNhap.Name = "tabPhieuNhap";
            tabPhieuNhap.Padding = new Padding(3);
            tabPhieuNhap.Size = new Size(1076, 633);
            tabPhieuNhap.TabIndex = 2;
            tabPhieuNhap.Text = "Phiếu nhập kho";
            tabPhieuNhap.UseVisualStyleBackColor = true;
            // 
            // grpChiTietPhieuNhap
            // 
            grpChiTietPhieuNhap.Controls.Add(txtTongTienNhap);
            grpChiTietPhieuNhap.Controls.Add(label16);
            grpChiTietPhieuNhap.Controls.Add(btnLamMoiPhieuNhap);
            grpChiTietPhieuNhap.Controls.Add(btnLapPhieuNhap);
            grpChiTietPhieuNhap.Controls.Add(dgvChiTietPhieuNhap);
            grpChiTietPhieuNhap.Controls.Add(btnThemChiTietPN);
            grpChiTietPhieuNhap.Controls.Add(nudSoLuongNhap);
            grpChiTietPhieuNhap.Controls.Add(cboDichVuNhap);
            grpChiTietPhieuNhap.Controls.Add(txtDonGiaNhap);
            grpChiTietPhieuNhap.Controls.Add(label15);
            grpChiTietPhieuNhap.Controls.Add(label14);
            grpChiTietPhieuNhap.Controls.Add(label13);
            grpChiTietPhieuNhap.Dock = DockStyle.Fill;
            grpChiTietPhieuNhap.Location = new Point(3, 133);
            grpChiTietPhieuNhap.Name = "grpChiTietPhieuNhap";
            grpChiTietPhieuNhap.Size = new Size(1070, 497);
            grpChiTietPhieuNhap.TabIndex = 1;
            grpChiTietPhieuNhap.TabStop = false;
            grpChiTietPhieuNhap.Text = "Chi tiết phiếu nhập";
            // 
            // txtTongTienNhap
            // 
            txtTongTienNhap.Location = new Point(350, 151);
            txtTongTienNhap.Name = "txtTongTienNhap";
            txtTongTienNhap.ReadOnly = true;
            txtTongTienNhap.Size = new Size(213, 23);
            txtTongTienNhap.TabIndex = 10;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(280, 154);
            label16.Name = "label16";
            label16.Size = new Size(64, 15);
            label16.TabIndex = 9;
            label16.Text = "Tổng tiền :";
            // 
            // btnLamMoiPhieuNhap
            // 
            btnLamMoiPhieuNhap.Location = new Point(167, 102);
            btnLamMoiPhieuNhap.Name = "btnLamMoiPhieuNhap";
            btnLamMoiPhieuNhap.Size = new Size(105, 72);
            btnLamMoiPhieuNhap.TabIndex = 8;
            btnLamMoiPhieuNhap.Text = "Làm mới";
            btnLamMoiPhieuNhap.UseVisualStyleBackColor = true;
            btnLamMoiPhieuNhap.Click += btnLamMoiPhieuNhap_Click;
            // 
            // btnLapPhieuNhap
            // 
            btnLapPhieuNhap.Location = new Point(38, 102);
            btnLapPhieuNhap.Name = "btnLapPhieuNhap";
            btnLapPhieuNhap.Size = new Size(105, 72);
            btnLapPhieuNhap.TabIndex = 8;
            btnLapPhieuNhap.Text = "Lưu phiếu nhập";
            btnLapPhieuNhap.UseVisualStyleBackColor = true;
            btnLapPhieuNhap.Click += btnLapPhieuNhap_Click;
            // 
            // dgvChiTietPhieuNhap
            // 
            dgvChiTietPhieuNhap.AllowUserToAddRows = false;
            dgvChiTietPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietPhieuNhap.Columns.AddRange(new DataGridViewColumn[] { colDichVuNhap, colSoLuongNhap, colDonGiaNhap, colThanhTienNhap });
            dgvChiTietPhieuNhap.Dock = DockStyle.Bottom;
            dgvChiTietPhieuNhap.Location = new Point(3, 195);
            dgvChiTietPhieuNhap.Name = "dgvChiTietPhieuNhap";
            dgvChiTietPhieuNhap.ReadOnly = true;
            dgvChiTietPhieuNhap.Size = new Size(1064, 299);
            dgvChiTietPhieuNhap.TabIndex = 7;
            // 
            // colDichVuNhap
            // 
            colDichVuNhap.DataPropertyName = "DichVuId";
            colDichVuNhap.HeaderText = "Dịch vụ / hàng hóa";
            colDichVuNhap.Name = "colDichVuNhap";
            colDichVuNhap.ReadOnly = true;
            // 
            // colSoLuongNhap
            // 
            colSoLuongNhap.DataPropertyName = "SoLuong";
            colSoLuongNhap.HeaderText = "Số lượng";
            colSoLuongNhap.Name = "colSoLuongNhap";
            colSoLuongNhap.ReadOnly = true;
            // 
            // colDonGiaNhap
            // 
            colDonGiaNhap.DataPropertyName = "DonGiaNhap";
            colDonGiaNhap.HeaderText = "Đơn giá nhập";
            colDonGiaNhap.Name = "colDonGiaNhap";
            colDonGiaNhap.ReadOnly = true;
            // 
            // colThanhTienNhap
            // 
            colThanhTienNhap.HeaderText = "Thành tiền";
            colThanhTienNhap.Name = "colThanhTienNhap";
            colThanhTienNhap.ReadOnly = true;
            // 
            // btnThemChiTietPN
            // 
            btnThemChiTietPN.Location = new Point(858, 45);
            btnThemChiTietPN.Name = "btnThemChiTietPN";
            btnThemChiTietPN.Size = new Size(119, 25);
            btnThemChiTietPN.TabIndex = 6;
            btnThemChiTietPN.Text = "Thêm mặt hàng :";
            btnThemChiTietPN.UseVisualStyleBackColor = true;
            btnThemChiTietPN.Click += btnThemChiTietPN_Click;
            // 
            // nudSoLuongNhap
            // 
            nudSoLuongNhap.Location = new Point(391, 48);
            nudSoLuongNhap.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuongNhap.Name = "nudSoLuongNhap";
            nudSoLuongNhap.Size = new Size(168, 23);
            nudSoLuongNhap.TabIndex = 5;
            nudSoLuongNhap.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cboDichVuNhap
            // 
            cboDichVuNhap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVuNhap.FormattingEnabled = true;
            cboDichVuNhap.Location = new Point(141, 47);
            cboDichVuNhap.Name = "cboDichVuNhap";
            cboDichVuNhap.Size = new Size(168, 23);
            cboDichVuNhap.TabIndex = 4;
            // 
            // txtDonGiaNhap
            // 
            txtDonGiaNhap.Location = new Point(671, 47);
            txtDonGiaNhap.Name = "txtDonGiaNhap";
            txtDonGiaNhap.Size = new Size(168, 23);
            txtDonGiaNhap.TabIndex = 3;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(581, 50);
            label15.Name = "label15";
            label15.Size = new Size(84, 15);
            label15.TabIndex = 2;
            label15.Text = "Đơn giá nhập :";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(325, 50);
            label14.Name = "label14";
            label14.Size = new Size(60, 15);
            label14.TabIndex = 1;
            label14.Text = "Số lượng :";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(19, 50);
            label13.Name = "label13";
            label13.Size = new Size(116, 15);
            label13.TabIndex = 0;
            label13.Text = "Dịch vụ / Hàng hóa :";
            // 
            // grpThongTinPhieuNhap
            // 
            grpThongTinPhieuNhap.Controls.Add(txtGhiChu);
            grpThongTinPhieuNhap.Controls.Add(label12);
            grpThongTinPhieuNhap.Controls.Add(dtpNgayNhap);
            grpThongTinPhieuNhap.Controls.Add(cboNhaCungCap);
            grpThongTinPhieuNhap.Controls.Add(txtMaPN);
            grpThongTinPhieuNhap.Controls.Add(label11);
            grpThongTinPhieuNhap.Controls.Add(label10);
            grpThongTinPhieuNhap.Controls.Add(label9);
            grpThongTinPhieuNhap.Dock = DockStyle.Top;
            grpThongTinPhieuNhap.Location = new Point(3, 3);
            grpThongTinPhieuNhap.Name = "grpThongTinPhieuNhap";
            grpThongTinPhieuNhap.Size = new Size(1070, 130);
            grpThongTinPhieuNhap.TabIndex = 0;
            grpThongTinPhieuNhap.TabStop = false;
            grpThongTinPhieuNhap.Text = "Thông tin phiếu nhập";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(410, 26);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(285, 45);
            txtGhiChu.TabIndex = 7;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(350, 29);
            label12.Name = "label12";
            label12.Size = new Size(54, 15);
            label12.TabIndex = 6;
            label12.Text = "Ghi chú :";
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.CustomFormat = "dd/MM/yyyy";
            dtpNgayNhap.Format = DateTimePickerFormat.Custom;
            dtpNgayNhap.Location = new Point(112, 89);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(200, 23);
            dtpNgayNhap.TabIndex = 5;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(112, 55);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(160, 23);
            cboNhaCungCap.TabIndex = 4;
            // 
            // txtMaPN
            // 
            txtMaPN.Location = new Point(112, 26);
            txtMaPN.Name = "txtMaPN";
            txtMaPN.Size = new Size(160, 23);
            txtMaPN.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(35, 89);
            label11.Name = "label11";
            label11.Size = new Size(71, 15);
            label11.TabIndex = 2;
            label11.Text = "Ngày nhập :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(19, 58);
            label10.Name = "label10";
            label10.Size = new Size(87, 15);
            label10.TabIndex = 1;
            label10.Text = "Nhà cung cấp :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(43, 29);
            label9.Name = "label9";
            label9.Size = new Size(63, 15);
            label9.TabIndex = 0;
            label9.Text = "Mã phiếu :";
            // 
            // FrmDichVuKho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 661);
            Controls.Add(tabControlChinh);
            Name = "FrmDichVuKho";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý dịch vụ và kho";
            Load += FrmDichVuKho_Load;
            tabControlChinh.ResumeLayout(false);
            tabDichVu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            grpThongTinDichVu.ResumeLayout(false);
            grpThongTinDichVu.PerformLayout();
            grpGoiDichVu.ResumeLayout(false);
            grpGoiDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongGoi).EndInit();
            tabNhaCungCap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).EndInit();
            grpThongTinNCC.ResumeLayout(false);
            grpThongTinNCC.PerformLayout();
            tabPhieuNhap.ResumeLayout(false);
            grpChiTietPhieuNhap.ResumeLayout(false);
            grpChiTietPhieuNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPhieuNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongNhap).EndInit();
            grpThongTinPhieuNhap.ResumeLayout(false);
            grpThongTinPhieuNhap.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlChinh;
        private TabPage tabDichVu;
        private TabPage tabNhaCungCap;
        private GroupBox grpThongTinDichVu;
        private TabPage tabPhieuNhap;
        private Label lblMaDV;
        private TextBox txtTenDV;
        private Label lblTenDV;
        private TextBox txtMaDV;
        private Label lblSoLuongTon;
        private Label lblDonGia;
        private Label lblDonViTinh;
        private TextBox txtLoaiDV;
        private Label lblLoaiDV;
        private TextBox txtSoLuongTon;
        private TextBox txtDonGia;
        private TextBox txtDonViTinh;
        private CheckBox chkLaHangHoa;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnTimKiem;
        private TextBox txtTimKiemDichVu;
        private Label lblTimKiem;
        private DataGridView dgvDichVu;
        private GroupBox grpGoiDichVu;
        private Button btnGoiDichVu;
        private NumericUpDown nudSoLuongGoi;
        private ComboBox cboDichVuGoi;
        private ComboBox cboPhongDangO;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox grpThongTinNCC;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtDiaChiNCC;
        private TextBox txtSoDienThoaiNCC;
        private TextBox txtTenNCC;
        private TextBox txtMaNCC;
        private TextBox txtTimKiemNCC;
        private Label label8;
        private Button btnThemNCC;
        private Button btnSuaNCC;
        private Button btnXoaNCC;
        private Button btnLamMoiNCC;
        private Button btnTimKiemNCC;
        private DataGridView dgvNhaCungCap;
        private GroupBox grpThongTinPhieuNhap;
        private ComboBox cboNhaCungCap;
        private TextBox txtMaPN;
        private Label label11;
        private Label label10;
        private Label label9;
        private DateTimePicker dtpNgayNhap;
        private TextBox txtGhiChu;
        private Label label12;
        private GroupBox grpChiTietPhieuNhap;
        private Label label15;
        private Label label14;
        private Label label13;
        private Button btnThemChiTietPN;
        private NumericUpDown nudSoLuongNhap;
        private ComboBox cboDichVuNhap;
        private TextBox txtDonGiaNhap;
        private DataGridView dgvChiTietPhieuNhap;
        private DataGridViewTextBoxColumn colDichVuNhap;
        private DataGridViewTextBoxColumn colSoLuongNhap;
        private DataGridViewTextBoxColumn colDonGiaNhap;
        private DataGridViewTextBoxColumn colThanhTienNhap;
        private DataGridViewTextBoxColumn colMaDV;
        private DataGridViewTextBoxColumn colTenDV;
        private DataGridViewTextBoxColumn colLoaiDV;
        private DataGridViewTextBoxColumn colDonViTinh;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoLuongTon;
        private DataGridViewCheckBoxColumn colLaHangHoa;
        private DataGridViewTextBoxColumn colMaNCC;
        private DataGridViewTextBoxColumn colTenNCC;
        private DataGridViewTextBoxColumn colSoDienThoaiNCC;
        private DataGridViewTextBoxColumn colDiaChiNCC;
        private Button btnLamMoiPhieuNhap;
        private Button btnLapPhieuNhap;
        private TextBox txtTongTienNhap;
        private Label label16;
    }
}