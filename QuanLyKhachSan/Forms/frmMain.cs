using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QuanLyKhachSan.Common;

namespace QuanLyKhachSan.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblNguoiDung.Text = $"{Session.HoTen}\n({Session.VaiTro})";
            PhanQuyen();

        }
        private void PhanQuyen()
        {
            // Quản lý thấy hết; các vai trò khác ẩn bớt nút không thuộc quyền
            if (Session.VaiTro == "Lễ tân")
            {
                btnNhanVien.Visible = false;
                btnThongKe.Visible = false;
            }
            else if (Session.VaiTro == "Thủ kho")
            {
                btnNhanVien.Visible = false;
                btnDatPhong.Visible = false;
                btnHoaDon.Visible = false;
            }
            else if (Session.VaiTro == "Kế toán")
            {
                btnNhanVien.Visible = false;
                btnDatPhong.Visible = false;
            }
        }

        // Hàm dùng chung để sau này bấm nút nào thì mở Form con vào giữa pnlContent
        private void MoFormCon(Form formCon)
        {
            pnlContent.Controls.Clear();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(formCon);
            formCon.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Session.Clear();
            this.Close();

        }

        private void btnPhong_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmPhong());
        }

        private void btnLoaiPhong_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmLoaiPhong());
        }
    }
}
