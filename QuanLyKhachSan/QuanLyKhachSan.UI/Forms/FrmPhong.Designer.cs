namespace QuanLyKhachSan.UI.Forms
{
    partial class FrmPhong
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
            label2 = new Label();
            txtTimKiem = new TextBox();
            cboLocTrangThai = new ComboBox();
            btnTimKiem = new Button();
            label3 = new Label();
            txtSoPhong = new TextBox();
            label4 = new Label();
            numTang = new NumericUpDown();
            label5 = new Label();
            cboLoaiPhong = new ComboBox();
            label6 = new Label();
            cboTrangThai = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvPhong = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numTang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(20, 42, 70);
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(247, 38);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ PHÒNG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(287, 29);
            label2.Name = "label2";
            label2.Size = new Size(42, 23);
            label2.TabIndex = 1;
            label2.Text = "Tìm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(335, 25);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(171, 27);
            txtTimKiem.TabIndex = 2;
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(533, 24);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(151, 28);
            cboLocTrangThai.TabIndex = 3;
            cboLocTrangThai.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.Navy;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(718, 25);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.Location = new Point(39, 89);
            label3.Name = "label3";
            label3.Size = new Size(92, 23);
            label3.TabIndex = 5;
            label3.Text = "Số phòng:";
            // 
            // txtSoPhong
            // 
            txtSoPhong.Location = new Point(137, 88);
            txtSoPhong.Name = "txtSoPhong";
            txtSoPhong.Size = new Size(225, 27);
            txtSoPhong.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.Location = new Point(39, 161);
            label4.Name = "label4";
            label4.Size = new Size(55, 23);
            label4.TabIndex = 7;
            label4.Text = "Tầng:";
            // 
            // numTang
            // 
            numTang.Location = new Point(137, 157);
            numTang.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numTang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTang.Name = "numTang";
            numTang.Size = new Size(225, 27);
            numTang.TabIndex = 8;
            numTang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.Location = new Point(437, 92);
            label5.Name = "label5";
            label5.Size = new Size(105, 23);
            label5.TabIndex = 9;
            label5.Text = "Loại phòng:";
            // 
            // cboLoaiPhong
            // 
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.FormattingEnabled = true;
            cboLoaiPhong.Location = new Point(548, 89);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(225, 28);
            cboLoaiPhong.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.Location = new Point(437, 157);
            label6.Name = "label6";
            label6.Size = new Size(97, 23);
            label6.TabIndex = 11;
            label6.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(548, 152);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(225, 28);
            cboTrangThai.TabIndex = 12;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(137, 226);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(111, 43);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(305, 226);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(111, 43);
            btnSua.TabIndex = 14;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(469, 226);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(111, 43);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(638, 226);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(111, 43);
            btnLamMoi.TabIndex = 16;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvPhong
            // 
            dgvPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhong.Dock = DockStyle.Bottom;
            dgvPhong.Location = new Point(0, 287);
            dgvPhong.Name = "dgvPhong";
            dgvPhong.RowHeadersWidth = 51;
            dgvPhong.Size = new Size(824, 208);
            dgvPhong.TabIndex = 17;
            dgvPhong.CellClick += dgvPhong_CellClick;
            // 
            // FrmPhong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(824, 495);
            Controls.Add(dgvPhong);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(cboTrangThai);
            Controls.Add(label6);
            Controls.Add(cboLoaiPhong);
            Controls.Add(label5);
            Controls.Add(numTang);
            Controls.Add(label4);
            Controls.Add(txtSoPhong);
            Controls.Add(label3);
            Controls.Add(btnTimKiem);
            Controls.Add(cboLocTrangThai);
            Controls.Add(txtTimKiem);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmPhong";
            Text = "Quản Lý Phòng";
            Load += FrmPhong_Load;
            ((System.ComponentModel.ISupportInitialize)numTang).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtTimKiem;
        private ComboBox cboLocTrangThai;
        private Button btnTimKiem;
        private Label label3;
        private TextBox txtSoPhong;
        private Label label4;
        private NumericUpDown numTang;
        private Label label5;
        private ComboBox cboLoaiPhong;
        private Label label6;
        private ComboBox cboTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvPhong;
    }
}