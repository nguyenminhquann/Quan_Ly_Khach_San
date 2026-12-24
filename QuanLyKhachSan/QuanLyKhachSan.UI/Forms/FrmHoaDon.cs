using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QuanLyKhachSan.BLL;

using QuanLyKhachSan.UI.Common;
namespace QuanLyKhachSan.UI.Forms;

public partial class FrmHoaDon : Form
{
    private int? kmDangSua;
    private BangTinh? bangTinh;
    private bool dangTai;
    private sealed class LuaChon
    {
        public int? Id;
        public string Ten = "";
        public override string ToString() => Ten;
    }
    private readonly HoaDonBLL hoaDonBLL = new HoaDonBLL();
    private readonly KhuyenMaiBLL khuyenMaiBLL = new KhuyenMaiBLL();
    public FrmHoaDon()
    {
        InitializeComponent();
        TaoGiaoDien();
        Load += (_, _) => { PhanQuyenKM(); TaiDuLieu(); };
    }
    private void PhanQuyenKM()
    {
        bool duocSua = false;
        try { duocSua = khuyenMaiBLL.CoQuyenSua(Session.NguoiDungHienTai?.ChucVu); }
        catch (Exception ex) { MessageBox.Show("Không kiểm tra được quyền: " + ex.Message); }
        txtMaKM.ReadOnly = !duocSua;
        txtTenKM.ReadOnly = !duocSua;
        numGiam.Enabled = duocSua;
        dtBatDau.Enabled = duocSua;
        dtKetThuc.Enabled = duocSua;
        chkApDung.Enabled = duocSua;
        btnMoiKM.Enabled = duocSua;
        btnLuuKM.Enabled = duocSua;
        dgvKM.ReadOnly = true;
    }

    private void TaoGiaoDien()
    {

        cboTT.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
        cboTT.SelectedIndex = 0;
        cboPhieu.SelectedIndexChanged += (_, _) => XoaBangTinh();
        cboKM.SelectedIndexChanged += (_, _) => XoaBangTinh();
        numPhuThu.ValueChanged += (_, _) => XoaBangTinh();
        dgvKM.SelectionChanged += (_, _) => ChonKM();
        btnTinh.Click += (_, _) => TinhTien();
        btnThanhToan.Click += (_, _) => ThanhToan();
        btnTaiLai.Click += (_, _) => TaiDuLieu();
        btnMoiKM.Click += (_, _) => MoiKM();
        btnLuuKM.Click += (_, _) => LuuKM();

    }
    private void XoaBangTinh()
    {
        if (dangTai) return;
        bangTinh = null;
        txtKetQua.Clear();
    }
    private void TaiDuLieu()
    {
        try
        {
            dangTai = true;
            var phieus = hoaDonBLL.LayPhieuChoThanhToan();
            cboPhieu.DataSource = phieus.Select(p => new LuaChon { Id = p.Id, Ten = p.MaPhieu }).ToList();
            var ds = khuyenMaiBLL.LayDangApDung(DateTime.Today);
            var luaChon = ds.Select(k => new LuaChon { Id = k.Id, Ten = k.TenKM + " (" + k.PhanTramGiam + "%)" }).ToList();
            luaChon.Insert(0, new LuaChon { Id = null, Ten = "Không áp dụng" });
            cboKM.DataSource = luaChon;
            dgvKM.DataSource = khuyenMaiBLL.LayTatCa();
            dangTai = false;
            MoiKM();
            XoaBangTinh();
        }
        catch (Exception ex)
        {
            dangTai = false;
            MessageBox.Show("Không tải được dữ liệu: " + ex.Message);
        }
    }
    private void MoiKM()
    {
        dangTai = true;
        dgvKM.ClearSelection();
        kmDangSua = null;
        txtMaKM.Clear();
        txtTenKM.Clear();
        numGiam.Value = 0;
        dtBatDau.Value = DateTime.Today;
        dtKetThuc.Value = DateTime.Today;
        chkApDung.Checked = true;
        dangTai = false;
    }
    private void ChonKM()
    {
        if (dangTai || dgvKM.CurrentRow?.DataBoundItem is not KhuyenMaiThongTin k) return;
        kmDangSua = k.Id;
        txtMaKM.Text = k.MaKM;
        txtTenKM.Text = k.TenKM;
        numGiam.Value = Math.Clamp(k.PhanTramGiam, 0, 100);
        dtBatDau.Value = k.NgayBatDau;
        dtKetThuc.Value = k.NgayKetThuc;
        chkApDung.Checked = k.TrangThai;
    }
    private void LuuKM()
    {
        try
        {
            khuyenMaiBLL.Luu(kmDangSua, txtMaKM.Text, txtTenKM.Text, numGiam.Value, dtBatDau.Value, dtKetThuc.Value, chkApDung.Checked, Session.NguoiDungHienTai?.ChucVu);
            TaiDuLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không lưu được khuyến mãi: " + ex.Message);
        }
    }

    private void TinhTien()
    {
        try
        {
            var phieu = cboPhieu.SelectedItem as LuaChon;
            var ketQuaTinh = hoaDonBLL.TinhTien(phieu?.Id, (cboKM.SelectedItem as LuaChon)?.Id, numPhuThu.Value);
            bangTinh = ketQuaTinh;
            txtKetQua.Height = 125;
            if (txtKetQua.Parent != null)
                txtKetQua.Parent.Height = 133;
            txtKetQua.Text = $"Phiếu: {phieu?.Ten} - Giờ trả: {ketQuaTinh.NgayTra:g}\r\nTiền phòng: {ketQuaTinh.Phong:N0}    Dịch vụ: {ketQuaTinh.DichVu:N0}    Phụ thu: {ketQuaTinh.PhuThu:N0}\r\nGiảm giá: {ketQuaTinh.Giam:N0}    Cọc: {ketQuaTinh.Coc:N0}\r\nCòn thanh toán: {ketQuaTinh.Tong:N0}";
            if (!string.IsNullOrEmpty(ketQuaTinh.ThongBao)) MessageBox.Show(ketQuaTinh.ThongBao);
        }
        catch (Exception ex)
        {
            XoaBangTinh();
            MessageBox.Show("Không tính được tiền: " + ex.Message);
        }
    }
    private void ThanhToan()
    {
        try
        {
            hoaDonBLL.KiemTraThanhToan(bangTinh, Session.NguoiDungHienTai?.Id);
            if (MessageBox.Show($"Thanh toán {bangTinh!.Tong:N0} và trả tất cả phòng trong phiếu?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var maHD = hoaDonBLL.ThanhToan(bangTinh, Session.NguoiDungHienTai?.Id, cboTT.Text);
            MessageBox.Show("Thanh toán thành công. Mã hóa đơn: " + maHD);
            TaiDuLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thanh toán được: " + ex.Message);
        }
    }
    private void FrmHoaDon_Load(object sender, EventArgs e)
    {

    }
}