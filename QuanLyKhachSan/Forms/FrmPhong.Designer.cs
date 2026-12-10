namespace QuanLyKhachSan.Forms
{
    partial class FrmPhong
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlLoc = new Panel();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            lblKetQua = new Label();
            dgvPhong = new DataGridView();
            pnlLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            SuspendLayout();
            //
            // pnlLoc
            //
            pnlLoc.Controls.Add(lblTrangThai);
            pnlLoc.Controls.Add(cboTrangThai);
            pnlLoc.Controls.Add(lblKetQua);
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Name = "pnlLoc";
            pnlLoc.Size = new Size(898, 52);
            pnlLoc.TabIndex = 0;
            //
            // lblTrangThai
            //
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(12, 16);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.TabIndex = 0;
            lblTrangThai.Text = "Trạng thái:";
            //
            // cboTrangThai
            //
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Phòng trống", "Đang có khách", "Bảo trì" });
            cboTrangThai.Location = new Point(104, 12);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(180, 28);
            cboTrangThai.TabIndex = 1;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            //
            // lblKetQua
            //
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(300, 16);
            lblKetQua.Name = "lblKetQua";
            //
            // dgvPhong
            //
            dgvPhong.AllowUserToAddRows = false;
            dgvPhong.AllowUserToDeleteRows = false;
            dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhong.Dock = DockStyle.Fill;
            dgvPhong.Name = "dgvPhong";
            dgvPhong.ReadOnly = true;
            dgvPhong.RowHeadersVisible = false;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.TabIndex = 1;
            //
            // FrmPhong
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 582);
            Controls.Add(dgvPhong);
            Controls.Add(pnlLoc);
            Name = "FrmPhong";
            Text = "Quản lý phòng";
            Load += FrmPhong_Load;
            pnlLoc.ResumeLayout(false);
            pnlLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLoc;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblKetQua;
        private DataGridView dgvPhong;
    }
}
