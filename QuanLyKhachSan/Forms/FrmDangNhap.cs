using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyKhachSan.Common;
using QuanLyKhachSan.DAL;

namespace QuanLyKhachSan.Forms
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (tenDN == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            string sql = @"SELECT MaNV, HoTen, VaiTro 
               FROM NhanVien 
               WHERE TenDangNhap = @TenDN AND MatKhau = @MatKhau AND TrangThai = 1";

            SqlParameter[] prms = {
    new SqlParameter("@TenDN", tenDN),
    new SqlParameter("@MatKhau", matKhau)
};

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, prms);

            if (dt.Rows.Count > 0)
            {
                Session.MaNV = dt.Rows[0]["MaNV"].ToString() ?? "";
                Session.HoTen = dt.Rows[0]["HoTen"].ToString() ?? "";
                Session.VaiTro = dt.Rows[0]["VaiTro"].ToString() ?? "";

                this.Hide();
                frmMain frmMain = new frmMain();
                frmMain.ShowDialog();
                txtMatKhau.Clear();
                this.Show();

            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }

        }
    }
}
