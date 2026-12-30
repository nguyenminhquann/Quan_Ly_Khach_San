namespace QuanLyKhachSan.UI
{
    partial class FrmSoDoPhong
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
            pnlTop = new Panel();
            lblDemBaoTri = new Label();
            pnlBaoTri = new Panel();
            lblDemDangDon = new Label();
            pnlDangDon = new Panel();
            lblDemDaDat = new Label();
            pnlDaDat = new Panel();
            pnlDangO = new Panel();
            lblDemDangO = new Label();
            pnlTrong = new Panel();
            lblDemTrong = new Label();
            btnLamMoi = new Button();
            cboLocTrangThai = new ComboBox();
            lblLocTrangThai = new Label();
            cboLocTang = new ComboBox();
            lblLocTang = new Label();
            lblTieuDe = new Label();
            pnlChiTiet = new Panel();
            btnCapNhatTrangThai = new Button();
            cboTrangThaiMoi = new ComboBox();
            lblDoiTrangThai = new Label();
            lblGiaGio = new Label();
            lblGiaNgay = new Label();
            lblLoaiPhong = new Label();
            lblTang = new Label();
            lblSoPhong = new Label();
            pnlDuongKe = new Panel();
            lblChiTietTieuDe = new Label();
            flpSoDoPhong = new FlowLayoutPanel();
            pnlTop.SuspendLayout();
            pnlChiTiet.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblDemBaoTri);
            pnlTop.Controls.Add(pnlBaoTri);
            pnlTop.Controls.Add(lblDemDangDon);
            pnlTop.Controls.Add(pnlDangDon);
            pnlTop.Controls.Add(lblDemDaDat);
            pnlTop.Controls.Add(pnlDaDat);
            pnlTop.Controls.Add(pnlDangO);
            pnlTop.Controls.Add(lblDemDangO);
            pnlTop.Controls.Add(pnlTrong);
            pnlTop.Controls.Add(lblDemTrong);
            pnlTop.Controls.Add(btnLamMoi);
            pnlTop.Controls.Add(cboLocTrangThai);
            pnlTop.Controls.Add(lblLocTrangThai);
            pnlTop.Controls.Add(cboLocTang);
            pnlTop.Controls.Add(lblLocTang);
            pnlTop.Controls.Add(lblTieuDe);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(882, 95);
            pnlTop.TabIndex = 0;
            // 
            // lblDemBaoTri
            // 
            lblDemBaoTri.AutoSize = true;
            lblDemBaoTri.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDemBaoTri.Location = new Point(452, 72);
            lblDemBaoTri.Name = "lblDemBaoTri";
            lblDemBaoTri.Size = new Size(45, 20);
            lblDemBaoTri.TabIndex = 10;
            lblDemBaoTri.Text = "BT: 0";
            // 
            // pnlBaoTri
            // 
            pnlBaoTri.BackColor = Color.Purple;
            pnlBaoTri.Location = new Point(432, 75);
            pnlBaoTri.Name = "pnlBaoTri";
            pnlBaoTri.Size = new Size(14, 14);
            pnlBaoTri.TabIndex = 0;
            // 
            // lblDemDangDon
            // 
            lblDemDangDon.AutoSize = true;
            lblDemDangDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDemDangDon.Location = new Point(332, 72);
            lblDemDangDon.Name = "lblDemDangDon";
            lblDemDangDon.Size = new Size(94, 20);
            lblDemDangDon.TabIndex = 9;
            lblDemDangDon.Text = "Đang dọn: 0";
            // 
            // pnlDangDon
            // 
            pnlDangDon.BackColor = Color.Gray;
            pnlDangDon.Location = new Point(312, 75);
            pnlDangDon.Name = "pnlDangDon";
            pnlDangDon.Size = new Size(14, 14);
            pnlDangDon.TabIndex = 0;
            // 
            // lblDemDaDat
            // 
            lblDemDaDat.AutoSize = true;
            lblDemDaDat.BackColor = SystemColors.Window;
            lblDemDaDat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDemDaDat.Location = new Point(234, 72);
            lblDemDaDat.Name = "lblDemDaDat";
            lblDemDaDat.Size = new Size(72, 20);
            lblDemDaDat.TabIndex = 0;
            lblDemDaDat.Text = "Đã đặt: 0";
            // 
            // pnlDaDat
            // 
            pnlDaDat.BackColor = Color.FromArgb(255, 128, 0);
            pnlDaDat.Location = new Point(214, 75);
            pnlDaDat.Name = "pnlDaDat";
            pnlDaDat.Size = new Size(14, 14);
            pnlDaDat.TabIndex = 0;
            // 
            // pnlDangO
            // 
            pnlDangO.BackColor = Color.Firebrick;
            pnlDangO.Location = new Point(107, 75);
            pnlDangO.Name = "pnlDangO";
            pnlDangO.Size = new Size(14, 14);
            pnlDangO.TabIndex = 0;
            // 
            // lblDemDangO
            // 
            lblDemDangO.AutoSize = true;
            lblDemDangO.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDemDangO.ForeColor = SystemColors.ControlText;
            lblDemDangO.Location = new Point(127, 72);
            lblDemDangO.Name = "lblDemDangO";
            lblDemDangO.Size = new Size(76, 20);
            lblDemDangO.TabIndex = 8;
            lblDemDangO.Text = "Đang ở: 0";
            // 
            // pnlTrong
            // 
            pnlTrong.BackColor = Color.LimeGreen;
            pnlTrong.Location = new Point(14, 75);
            pnlTrong.Name = "pnlTrong";
            pnlTrong.Size = new Size(14, 14);
            pnlTrong.TabIndex = 7;
            // 
            // lblDemTrong
            // 
            lblDemTrong.AutoSize = true;
            lblDemTrong.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDemTrong.Location = new Point(34, 72);
            lblDemTrong.Name = "lblDemTrong";
            lblDemTrong.Size = new Size(67, 20);
            lblDemTrong.TabIndex = 6;
            lblDemTrong.Text = "Trống: 0";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.BackColor = Color.FromArgb(0, 0, 192);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(776, 16);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 32);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(531, 16);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(122, 28);
            cboLocTrangThai.TabIndex = 4;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Location = new Point(447, 24);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(78, 20);
            lblLocTrangThai.TabIndex = 3;
            lblLocTrangThai.Text = "Trạng thái:";
            // 
            // cboLocTang
            // 
            cboLocTang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTang.FormattingEnabled = true;
            cboLocTang.Location = new Point(300, 16);
            cboLocTang.Name = "cboLocTang";
            cboLocTang.Size = new Size(116, 28);
            cboLocTang.TabIndex = 2;
            cboLocTang.SelectedIndexChanged += cboLocTang_SelectedIndexChanged;
            // 
            // lblLocTang
            // 
            lblLocTang.AutoSize = true;
            lblLocTang.Location = new Point(245, 24);
            lblLocTang.Name = "lblLocTang";
            lblLocTang.Size = new Size(49, 20);
            lblLocTang.TabIndex = 1;
            lblLocTang.Text = "Tầng :";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.DodgerBlue;
            lblTieuDe.Location = new Point(14, 10);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(214, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "SƠ ĐỒ PHÒNG";
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.BackColor = Color.White;
            pnlChiTiet.Controls.Add(btnCapNhatTrangThai);
            pnlChiTiet.Controls.Add(cboTrangThaiMoi);
            pnlChiTiet.Controls.Add(lblDoiTrangThai);
            pnlChiTiet.Controls.Add(lblGiaGio);
            pnlChiTiet.Controls.Add(lblGiaNgay);
            pnlChiTiet.Controls.Add(lblLoaiPhong);
            pnlChiTiet.Controls.Add(lblTang);
            pnlChiTiet.Controls.Add(lblSoPhong);
            pnlChiTiet.Controls.Add(pnlDuongKe);
            pnlChiTiet.Controls.Add(lblChiTietTieuDe);
            pnlChiTiet.Dock = DockStyle.Right;
            pnlChiTiet.Location = new Point(642, 95);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Size = new Size(240, 418);
            pnlChiTiet.TabIndex = 1;
            // 
            // btnCapNhatTrangThai
            // 
            btnCapNhatTrangThai.BackColor = Color.RoyalBlue;
            btnCapNhatTrangThai.FlatStyle = FlatStyle.Flat;
            btnCapNhatTrangThai.ForeColor = Color.White;
            btnCapNhatTrangThai.Location = new Point(20, 339);
            btnCapNhatTrangThai.Name = "btnCapNhatTrangThai";
            btnCapNhatTrangThai.Size = new Size(194, 29);
            btnCapNhatTrangThai.TabIndex = 9;
            btnCapNhatTrangThai.Text = "Cập nhật trạng thái";
            btnCapNhatTrangThai.UseVisualStyleBackColor = false;
            btnCapNhatTrangThai.Click += btnCapNhatTrangThai_Click;
            // 
            // cboTrangThaiMoi
            // 
            cboTrangThaiMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiMoi.FormattingEnabled = true;
            cboTrangThaiMoi.Location = new Point(0, 291);
            cboTrangThaiMoi.Name = "cboTrangThaiMoi";
            cboTrangThaiMoi.Size = new Size(237, 28);
            cboTrangThaiMoi.TabIndex = 8;
            cboTrangThaiMoi.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;
            // 
            // lblDoiTrangThai
            // 
            lblDoiTrangThai.AutoSize = true;
            lblDoiTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoiTrangThai.Location = new Point(0, 268);
            lblDoiTrangThai.Name = "lblDoiTrangThai";
            lblDoiTrangThai.Size = new Size(158, 20);
            lblDoiTrangThai.TabIndex = 7;
            lblDoiTrangThai.Text = "Đổi trạng thái nhanh:";
            // 
            // lblGiaGio
            // 
            lblGiaGio.AutoSize = true;
            lblGiaGio.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGiaGio.Location = new Point(6, 229);
            lblGiaGio.Name = "lblGiaGio";
            lblGiaGio.Size = new Size(72, 25);
            lblGiaGio.TabIndex = 6;
            lblGiaGio.Text = "Giá giờ:";
            // 
            // lblGiaNgay
            // 
            lblGiaNgay.AutoSize = true;
            lblGiaNgay.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGiaNgay.Location = new Point(6, 191);
            lblGiaNgay.Name = "lblGiaNgay";
            lblGiaNgay.Size = new Size(85, 25);
            lblGiaNgay.TabIndex = 5;
            lblGiaNgay.Text = "Giá ngày:";
            // 
            // lblLoaiPhong
            // 
            lblLoaiPhong.AutoSize = true;
            lblLoaiPhong.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoaiPhong.Location = new Point(6, 145);
            lblLoaiPhong.Name = "lblLoaiPhong";
            lblLoaiPhong.Size = new Size(106, 25);
            lblLoaiPhong.TabIndex = 4;
            lblLoaiPhong.Text = "Loại phòng:";
            // 
            // lblTang
            // 
            lblTang.AutoSize = true;
            lblTang.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTang.Location = new Point(6, 105);
            lblTang.Name = "lblTang";
            lblTang.Size = new Size(55, 25);
            lblTang.TabIndex = 3;
            lblTang.Text = "Tầng:";
            // 
            // lblSoPhong
            // 
            lblSoPhong.AutoSize = true;
            lblSoPhong.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSoPhong.Location = new Point(6, 61);
            lblSoPhong.Name = "lblSoPhong";
            lblSoPhong.Size = new Size(68, 25);
            lblSoPhong.TabIndex = 2;
            lblSoPhong.Text = "Phòng:";
            // 
            // pnlDuongKe
            // 
            pnlDuongKe.BackColor = SystemColors.ScrollBar;
            pnlDuongKe.Location = new Point(20, 37);
            pnlDuongKe.Name = "pnlDuongKe";
            pnlDuongKe.Size = new Size(208, 1);
            pnlDuongKe.TabIndex = 1;
            // 
            // lblChiTietTieuDe
            // 
            lblChiTietTieuDe.AutoSize = true;
            lblChiTietTieuDe.BackColor = Color.White;
            lblChiTietTieuDe.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChiTietTieuDe.ForeColor = Color.FromArgb(0, 0, 192);
            lblChiTietTieuDe.Location = new Point(34, 14);
            lblChiTietTieuDe.Name = "lblChiTietTieuDe";
            lblChiTietTieuDe.Size = new Size(151, 20);
            lblChiTietTieuDe.TabIndex = 0;
            lblChiTietTieuDe.Text = "THÔNG TIN PHÒNG";
            // 
            // flpSoDoPhong
            // 
            flpSoDoPhong.AutoScroll = true;
            flpSoDoPhong.Dock = DockStyle.Fill;
            flpSoDoPhong.Location = new Point(0, 95);
            flpSoDoPhong.Name = "flpSoDoPhong";
            flpSoDoPhong.Padding = new Padding(12);
            flpSoDoPhong.Size = new Size(642, 418);
            flpSoDoPhong.TabIndex = 2;
            // 
            // FrmSoDoPhong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(882, 513);
            Controls.Add(flpSoDoPhong);
            Controls.Add(pnlChiTiet);
            Controls.Add(pnlTop);
            Name = "FrmSoDoPhong";
            Text = "Sơ đồ phòng";
            Load += FrmSoDoPhong_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlChiTiet.ResumeLayout(false);
            pnlChiTiet.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Panel pnlChiTiet;
        private Label lblTieuDe;
        private FlowLayoutPanel flowLayoutPanel1;
        private ComboBox cboLocTang;
        private Label lblLocTang;
        private Button btnLamMoi;
        private ComboBox cboLocTrangThai;
        private Label lblLocTrangThai;
        private Label lblDemTrong;
        private Label lblChiTietTieuDe;
        private Label lblTang;
        private Label lblSoPhong;
        private Panel pnlDuongKe;
        private Label lblGiaGio;
        private Label lblGiaNgay;
        private Label lblLoaiPhong;
        private Button btnCapNhatTrangThai;
        private ComboBox cboTrangThaiMoi;
        private Label lblDoiTrangThai;
        private System.Windows.Forms.FlowLayoutPanel flpSoDoPhong;
        private Panel pnlDangO;
        private Label lblDemDangO;
        private Panel pnlTrong;
        private Panel pnlDaDat;
        private Label lblDemBaoTri;
        private Panel pnlBaoTri;
        private Label lblDemDangDon;
        private Panel pnlDangDon;
        private Label lblDemDaDat;
    }
}