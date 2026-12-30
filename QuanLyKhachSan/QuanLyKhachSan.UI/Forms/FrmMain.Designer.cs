
namespace QuanLyKhachSan.UI.Forms
{
    partial class FrmMain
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
            pnlMenu = new Panel();
            button1 = new Button();
            btnNhanVien = new Button();
            btnThongKe = new Button();
            btnHoaDon = new Button();
            btnDichVu = new Button();
            btnDatPhong = new Button();
            btnKhachHang = new Button();
            btnPhong = new Button();
            btnLoaiPhong = new Button();
            btnSoDoPhong = new Button();
            lblNguoiDung = new Label();
            pnlContent = new Panel();
            pnlHeader = new Panel();
            label1 = new Label();
            pnlMenu.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(30, 58, 95);
            pnlMenu.Controls.Add(button1);
            pnlMenu.Controls.Add(btnNhanVien);
            pnlMenu.Controls.Add(btnThongKe);
            pnlMenu.Controls.Add(btnHoaDon);
            pnlMenu.Controls.Add(btnDichVu);
            pnlMenu.Controls.Add(btnDatPhong);
            pnlMenu.Controls.Add(btnKhachHang);
            pnlMenu.Controls.Add(btnPhong);
            pnlMenu.Controls.Add(btnLoaiPhong);
            pnlMenu.Controls.Add(btnSoDoPhong);
            pnlMenu.Controls.Add(lblNguoiDung);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 51);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(184, 582);
            pnlMenu.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(45, 78, 120);
            button1.ForeColor = Color.White;
            button1.Location = new Point(9, 479);
            button1.Name = "button1";
            button1.Size = new Size(166, 29);
            button1.TabIndex = 10;
            button1.Text = "Đăng xuất";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.FromArgb(45, 78, 120);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(9, 435);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(166, 29);
            btnNhanVien.TabIndex = 9;
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(45, 78, 120);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(9, 391);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(166, 29);
            btnThongKe.TabIndex = 8;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.FromArgb(45, 78, 120);
            btnHoaDon.ForeColor = Color.White;
            btnHoaDon.Location = new Point(9, 347);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(166, 29);
            btnHoaDon.TabIndex = 7;
            btnHoaDon.Text = "Hóa đơn";
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnDichVu
            // 
            btnDichVu.BackColor = Color.FromArgb(45, 78, 120);
            btnDichVu.ForeColor = Color.White;
            btnDichVu.Location = new Point(9, 303);
            btnDichVu.Name = "btnDichVu";
            btnDichVu.Size = new Size(166, 29);
            btnDichVu.TabIndex = 6;
            btnDichVu.Text = "Dịch vụ / Kho";
            btnDichVu.UseVisualStyleBackColor = false;
            btnDichVu.Click += btnDichVu_Click;
            // 
            // btnDatPhong
            // 
            btnDatPhong.BackColor = Color.FromArgb(45, 78, 120);
            btnDatPhong.ForeColor = Color.White;
            btnDatPhong.Location = new Point(9, 259);
            btnDatPhong.Name = "btnDatPhong";
            btnDatPhong.Size = new Size(166, 29);
            btnDatPhong.TabIndex = 5;
            btnDatPhong.Text = "Đặt / Nhận phòng";
            btnDatPhong.UseVisualStyleBackColor = false;
            btnDatPhong.Click += btnDatPhong_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.FromArgb(45, 78, 120);
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Location = new Point(9, 213);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(166, 29);
            btnKhachHang.TabIndex = 4;
            btnKhachHang.Text = "Khách hàng";
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnPhong
            // 
            btnPhong.BackColor = Color.FromArgb(45, 78, 120);
            btnPhong.ForeColor = Color.White;
            btnPhong.Location = new Point(9, 171);
            btnPhong.Name = "btnPhong";
            btnPhong.Size = new Size(166, 29);
            btnPhong.TabIndex = 3;
            btnPhong.Text = "Quản lý phòng";
            btnPhong.UseVisualStyleBackColor = false;
            btnPhong.Click += btnPhong_Click;
            // 
            // btnLoaiPhong
            // 
            btnLoaiPhong.BackColor = Color.FromArgb(45, 78, 120);
            btnLoaiPhong.ForeColor = Color.White;
            btnLoaiPhong.Location = new Point(9, 125);
            btnLoaiPhong.Name = "btnLoaiPhong";
            btnLoaiPhong.Size = new Size(166, 29);
            btnLoaiPhong.TabIndex = 2;
            btnLoaiPhong.Text = "Loại phòng";
            btnLoaiPhong.UseVisualStyleBackColor = false;
            btnLoaiPhong.Click += btnLoaiPhong_Click;
            // 
            // btnSoDoPhong
            // 
            btnSoDoPhong.BackColor = Color.FromArgb(45, 78, 120);
            btnSoDoPhong.ForeColor = Color.White;
            btnSoDoPhong.Location = new Point(9, 81);
            btnSoDoPhong.Name = "btnSoDoPhong";
            btnSoDoPhong.Size = new Size(166, 29);
            btnSoDoPhong.TabIndex = 1;
            btnSoDoPhong.Text = "Sơ đồ phòng";
            btnSoDoPhong.UseVisualStyleBackColor = false;
            btnSoDoPhong.Click += btnSoDoPhong_Click;
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNguoiDung.ForeColor = Color.White;
            lblNguoiDung.Location = new Point(9, 3);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(166, 75);
            lblNguoiDung.TabIndex = 0;
            lblNguoiDung.Text = "Xin chào";
            lblNguoiDung.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.WhiteSmoke;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(184, 51);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(898, 582);
            pnlContent.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(20, 42, 70);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1082, 51);
            pnlHeader.TabIndex = 2;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1082, 51);
            label1.TabIndex = 0;
            label1.Text = "HỆ THỐNG QUẢN LÝ KHÁCH SẠN HOÀNG GIA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 633);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Khách Sạn";
            Load += frmMain_Load;
            pnlMenu.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlContent;
        private Panel pnlHeader;
        private Label label1;
        private Button btnKhachHang;
        private Button btnPhong;
        private Button btnLoaiPhong;
        private Button btnSoDoPhong;
        private Label lblNguoiDung;
        private Button button1;
        private Button btnNhanVien;
        private Button btnThongKe;
        private Button btnHoaDon;
        private Button btnDichVu;
        private Button btnDatPhong;
    }
}