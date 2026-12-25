namespace QuanLyKhachSan.UI.Forms
{
    partial class FrmThongKe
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

        private void InitializeComponent()
        {
            dtpTu = new DateTimePicker();
            dtpDen = new DateTimePicker();
            cboKieu = new ComboBox();
            btnXem = new Button();
            btnExcel = new Button();
            btnIn = new Button();
            dgvTongHop = new DataGridView();
            dgvHoaDon = new DataGridView();
            pnlBieuDo = new Panel();
            lblTu = new Label();
            lblDen = new Label();
            lblKieu = new Label();
            lblTong = new Label();
            lblHoaDon = new Label();
            SuspendLayout();
            lblTu.AutoSize = true;
            lblTu.Location = new Point(20, 24);
            lblTu.Name = "lblTu";
            lblTu.Text = "Từ ngày";
            dtpTu.Location = new Point(85, 20);
            dtpTu.Size = new Size(120, 23);
            dtpTu.Format = DateTimePickerFormat.Short;
            dtpTu.Name = "dtpTu";
            lblDen.AutoSize = true;
            lblDen.Location = new Point(220, 24);
            lblDen.Name = "lblDen";
            lblDen.Text = "Đến ngày";
            dtpDen.Location = new Point(290, 20);
            dtpDen.Size = new Size(120, 23);
            dtpDen.Format = DateTimePickerFormat.Short;
            dtpDen.Name = "dtpDen";
            lblKieu.AutoSize = true;
            lblKieu.Location = new Point(430, 24);
            lblKieu.Name = "lblKieu";
            lblKieu.Text = "Theo";
            cboKieu.Location = new Point(480, 20);
            cboKieu.Size = new Size(110, 23);
            cboKieu.Name = "cboKieu";
            cboKieu.DropDownStyle = ComboBoxStyle.DropDownList;
            btnXem.Location = new Point(610, 18);
            btnXem.Size = new Size(100, 28);
            btnXem.Name = "btnXem";
            btnXem.Text = "Thống kê";
            btnExcel.Location = new Point(720, 18);
            btnExcel.Size = new Size(100, 28);
            btnExcel.Name = "btnExcel";
            btnExcel.Text = "Xuất Excel";
            btnIn.Location = new Point(830, 18);
            btnIn.Size = new Size(120, 28);
            btnIn.Name = "btnIn";
            btnIn.Text = "In hóa đơn / PDF";
            lblTong.AutoSize = true;
            lblTong.Location = new Point(20, 65);
            lblTong.Name = "lblTong";
            lblTong.Text = "Tổng doanh thu:";
            dgvTongHop.Location = new Point(20, 95);
            dgvTongHop.Size = new Size(470, 220);
            dgvTongHop.Name = "dgvTongHop";
            dgvTongHop.ReadOnly = true;
            dgvTongHop.AllowUserToAddRows = false;
            dgvTongHop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTongHop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            pnlBieuDo.Location = new Point(510, 95);
            pnlBieuDo.Size = new Size(540, 220);
            pnlBieuDo.Name = "pnlBieuDo";
            pnlBieuDo.BorderStyle = BorderStyle.FixedSingle;
            pnlBieuDo.BackColor = Color.White;
            lblHoaDon.AutoSize = true;
            lblHoaDon.Location = new Point(20, 330);
            lblHoaDon.Name = "lblHoaDon";
            lblHoaDon.Text = "Hóa đơn đã thanh toán (chọn một dòng để in)";
            dgvHoaDon.Location = new Point(20, 355);
            dgvHoaDon.Size = new Size(1030, 300);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ClientSize = new Size(1070, 675);
            Controls.AddRange(new Control[] { lblTu, dtpTu, lblDen, dtpDen, lblKieu, cboKieu, btnXem, btnExcel, btnIn, lblTong, dgvTongHop, pnlBieuDo, lblHoaDon, dgvHoaDon });
            Name = "FrmThongKe";
            Text = "Thống kê doanh thu";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }
        private DateTimePicker dtpTu;
        private DateTimePicker dtpDen;
        private ComboBox cboKieu;
        private Button btnXem;
        private Button btnExcel;
        private Button btnIn;
        private DataGridView dgvTongHop;
        private DataGridView dgvHoaDon;
        private Panel pnlBieuDo;
        private Label lblTu;
        private Label lblDen;
        private Label lblKieu;
        private Label lblTong;
        private Label lblHoaDon;
        }
}