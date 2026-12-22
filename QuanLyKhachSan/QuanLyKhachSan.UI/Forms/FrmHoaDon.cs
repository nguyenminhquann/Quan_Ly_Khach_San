using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Common;
namespace QuanLyKhachSan.UI.Forms;

public partial class FrmHoaDon : Form
{
    private int? kmDangSua;
    private BangTinh? bangTinh;
    private bool dangTai;
    private sealed class LuaChon { public int? Id; public string Ten = ""; public override string ToString() => Ten; }
    private sealed class BangTinh { public int PhieuId; public int? KMId; public DateTime NgayTra; public decimal Phong, DichVu, PhuThu, Giam, Coc, Tong; public string DauVet = ""; }
    public FrmHoaDon()
    {
        InitializeComponent();
        TaoGiaoDien();
        Load += (_, _) => TaiDuLieu();
    }
private void TaoGiaoDien()
    {
        cboTT.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" }); cboTT.SelectedIndex = 0;
        cboPhieu.SelectedIndexChanged += (_, _) => XoaBangTinh(); cboKM.SelectedIndexChanged += (_, _) => XoaBangTinh();
        numPhuThu.ValueChanged += (_, _) => XoaBangTinh(); dgvKM.SelectionChanged += (_, _) => ChonKM();
        btnTinh.Click += (_, _) => TinhTien(); btnThanhToan.Click += (_, _) => ThanhToan(); btnTaiLai.Click += (_, _) => TaiDuLieu();
        btnMoiKM.Click += (_, _) => MoiKM(); btnLuuKM.Click += (_, _) => LuuKM();

    }
    private void XoaBangTinh() { if (!dangTai) { bangTinh = null; txtKetQua.Clear(); } }
    private void TaiDuLieu()
    {
        try
        {
            dangTai = true;
            using var db = new QuanLyKhachSanDbContext();
            var phieus = db.PhieuDatPhongs.AsNoTracking().Where(p => !db.HoaDons.Any(h => h.PhieuDatPhongId == p.Id) && db.ChiTietDatPhongs.Any(c => c.PhieuDatPhongId == p.Id && c.NgayNhanThucTe != null && c.NgayTraThucTe == null)).OrderBy(p => p.MaPhieu).ToList();
            cboPhieu.DataSource = phieus.Select(p => new LuaChon { Id = p.Id, Ten = p.MaPhieu }).ToList();
            var homNay = DateTime.Today;
            var ds = db.KhuyenMais.AsNoTracking().Where(k => k.TrangThai && k.NgayBatDau.Date <= homNay && k.NgayKetThuc.Date >= homNay).OrderBy(k => k.MaKM).ToList();
            var luaChon = ds.Select(k => new LuaChon { Id = k.Id, Ten = k.ToString() }).ToList();
            luaChon.Insert(0, new LuaChon { Id = null, Ten = "Không áp dụng" }); cboKM.DataSource = luaChon;
            dgvKM.DataSource = db.KhuyenMais.AsNoTracking().OrderBy(k => k.MaKM).ToList();
            dangTai = false; MoiKM(); XoaBangTinh();
        }
        catch (Exception ex) { dangTai = false; MessageBox.Show("Không tải được dữ liệu: " + ex.Message); }
    }
    private void MoiKM()
    {
        dangTai = true; dgvKM.ClearSelection(); kmDangSua = null;
        txtMaKM.Clear(); txtTenKM.Clear(); numGiam.Value = 0;
        dtBatDau.Value = DateTime.Today; dtKetThuc.Value = DateTime.Today; chkApDung.Checked = true; dangTai = false;
    }
    private void ChonKM()
    {
        if (dangTai || dgvKM.CurrentRow?.DataBoundItem is not KhuyenMai k) return;
        kmDangSua = k.Id; txtMaKM.Text = k.MaKM; txtTenKM.Text = k.TenKM;
        numGiam.Value = Math.Clamp(k.PhanTramGiam, 0, 100); dtBatDau.Value = k.NgayBatDau; dtKetThuc.Value = k.NgayKetThuc; chkApDung.Checked = k.TrangThai;
    }
    private void LuuKM()
    {
        try
        {
            var ma = txtMaKM.Text.Trim(); var ten = txtTenKM.Text.Trim();
            if (ma.Length == 0 || ten.Length == 0 || dtBatDau.Value.Date > dtKetThuc.Value.Date) throw new InvalidOperationException("Nhập mã, tên và thời gian hợp lệ.");
            using var db = new QuanLyKhachSanDbContext();
            if (db.KhuyenMais.Any(k => k.MaKM == ma && k.Id != (kmDangSua ?? 0))) throw new InvalidOperationException("Mã khuyến mãi đã tồn tại.");
            var k = kmDangSua.HasValue ? db.KhuyenMais.Find(kmDangSua.Value) : new KhuyenMai();
            if (k == null) throw new InvalidOperationException("Khuyến mãi không còn tồn tại.");
            if (!kmDangSua.HasValue) db.KhuyenMais.Add(k);
            k.MaKM = ma; k.TenKM = ten; k.PhanTramGiam = numGiam.Value;
            k.NgayBatDau = dtBatDau.Value.Date; k.NgayKetThuc = dtKetThuc.Value.Date; k.TrangThai = chkApDung.Checked;
            db.SaveChanges(); TaiDuLieu();
        }
        catch (Exception ex) { MessageBox.Show("Không lưu được khuyến mãi: " + ex.Message); }
    }
    private BangTinh LapBangTinh(QuanLyKhachSanDbContext db, int id, int? kmId, decimal phuThu, DateTime lucTra)
    {
        var phieu = db.PhieuDatPhongs.Find(id) ?? throw new InvalidOperationException("Phiếu không tồn tại.");
        if (db.HoaDons.Any(h => h.PhieuDatPhongId == id)) throw new InvalidOperationException("Phiếu đã có hóa đơn.");
        var phong = db.ChiTietDatPhongs.Where(c => c.PhieuDatPhongId == id).OrderBy(c => c.Id).ToList();
        if (phong.Count == 0 || phong.Any(c => c.NgayNhanThucTe == null || c.NgayTraThucTe != null)) throw new InvalidOperationException("Tất cả phòng trong phiếu phải đã nhận và chưa trả.");
        if (phong.Select(c => c.PhongId).Distinct().Count() != phong.Count) throw new InvalidOperationException("Phiếu có phòng trùng.");
        var b = new BangTinh { PhieuId = id, KMId = kmId, NgayTra = lucTra, PhuThu = phuThu, Coc = phieu.TienCoc };
        if (b.Coc < 0 || phuThu < 0) throw new InvalidOperationException("Cọc hoặc phụ thu không hợp lệ.");
        foreach (var c in phong)
        {
            if (c.NgayNhanThucTe!.Value > lucTra || c.DonGiaLucDat < 0) throw new InvalidOperationException("Giờ nhận hoặc đơn giá phòng không hợp lệ.");
            if (db.ChiTietDatPhongs.Any(x => x.PhongId == c.PhongId && x.PhieuDatPhongId != id && x.NgayNhanThucTe != null && x.NgayTraThucTe == null)) throw new InvalidOperationException("Phòng đang gắn với một lượt thuê khác.");
            var tg = lucTra - c.NgayNhanThucTe.Value;
            double donVi;
            if (c.HinhThucThue == "Theo ngày") donVi = tg.TotalDays;
            else if (c.HinhThucThue == "Theo giờ") donVi = tg.TotalHours;
            else throw new InvalidOperationException("Chưa hỗ trợ hình thức thuê: " + c.HinhThucThue);
            b.Phong += c.DonGiaLucDat * (decimal)Math.Max(1, Math.Ceiling(donVi));
        }
        var dv = db.ChiTietDichVus.Where(d => d.PhieuDatPhongId == id).OrderBy(d => d.Id).ToList();
        if (dv.Any(d => d.SoLuong < 0 || d.DonGiaLucBan < 0)) throw new InvalidOperationException("Chi tiết dịch vụ không hợp lệ.");
        b.DichVu = dv.Sum(d => d.SoLuong * d.DonGiaLucBan);
        if (kmId.HasValue)
        {
            var k = db.KhuyenMais.Find(kmId.Value) ?? throw new InvalidOperationException("Không tìm thấy khuyến mãi.");
            if (!k.TrangThai || k.NgayBatDau.Date > lucTra.Date || k.NgayKetThuc.Date < lucTra.Date || k.PhanTramGiam < 0 || k.PhanTramGiam > 100) throw new InvalidOperationException("Khuyến mãi không còn hợp lệ.");
            b.Giam = decimal.Round((b.Phong + b.DichVu + b.PhuThu) * k.PhanTramGiam / 100m, 0, MidpointRounding.AwayFromZero);
        }
        b.Tong = b.Phong + b.DichVu + b.PhuThu - b.Giam - b.Coc;
        b.DauVet = string.Join("|", phong.Select(c => $"{c.Id},{c.PhongId},{c.NgayNhanThucTe?.Ticks},{c.HinhThucThue},{c.DonGiaLucDat}")) + "#" + string.Join("|", dv.Select(d => $"{d.Id},{d.PhongId},{d.SoLuong},{d.DonGiaLucBan}"));
        return b;
    }
    private void TinhTien()
    {
        try
        {
            var phieu = cboPhieu.SelectedItem as LuaChon;
            if (phieu?.Id == null) throw new InvalidOperationException("Chọn phiếu đặt phòng.");
            using var db = new QuanLyKhachSanDbContext();
            var b = LapBangTinh(db, phieu.Id.Value, (cboKM.SelectedItem as LuaChon)?.Id, numPhuThu.Value, DateTime.Now);
            bangTinh = b; txtKetQua.Height = 125; if (txtKetQua.Parent != null) txtKetQua.Parent.Height = 133;
            txtKetQua.Text = $"Phiếu: {phieu.Ten} - Giờ trả: {b.NgayTra:g}\r\nTiền phòng: {b.Phong:N0}    Dịch vụ: {b.DichVu:N0}    Phụ thu: {b.PhuThu:N0}\r\nGiảm giá: {b.Giam:N0}    Cọc: {b.Coc:N0}\r\nCòn thanh toán: {b.Tong:N0}";
            if (b.Tong < 0) MessageBox.Show("Cọc vượt số tiền phải trả. Cần xử lý hoàn cọc trước khi thanh toán.");
        }
        catch (Exception ex) { XoaBangTinh(); MessageBox.Show("Không tính được tiền: " + ex.Message); }
    }
    private void ThanhToan()
    {
        try
        {
            var b = bangTinh ?? throw new InvalidOperationException("Hãy tính tiền trước.");
            if (b.Tong < 0) throw new InvalidOperationException("Cọc dư; cần xử lý hoàn cọc trước.");
            var nv = Session.NguoiDungHienTai ?? throw new InvalidOperationException("Cần đăng nhập để thanh toán.");
            if (MessageBox.Show($"Thanh toán {b.Tong:N0} và trả tất cả phòng trong phiếu?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (DateTime.Now < b.NgayTra || DateTime.Now - b.NgayTra > TimeSpan.FromMinutes(5) || DateTime.Today != b.NgayTra.Date) throw new InvalidOperationException("Bảng tính đã cũ, hãy tính lại.");
            using var db = new QuanLyKhachSanDbContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            if (!db.NhanViens.Any(n => n.Id == nv.Id)) throw new InvalidOperationException("Nhân viên không còn tồn tại.");
            var moi = LapBangTinh(db, b.PhieuId, b.KMId, b.PhuThu, b.NgayTra);
            if (moi.DauVet != b.DauVet || moi.Phong != b.Phong || moi.DichVu != b.DichVu || moi.Giam != b.Giam || moi.Coc != b.Coc || moi.Tong != b.Tong) throw new InvalidOperationException("Dữ liệu đã thay đổi, hãy tính lại.");
            var phieu = db.PhieuDatPhongs.Find(b.PhieuId) ?? throw new InvalidOperationException("Phiếu không tồn tại.");
            foreach (var ct in db.ChiTietDatPhongs.Where(c => c.PhieuDatPhongId == b.PhieuId).ToList())
            {
                var p = db.Phongs.Find(ct.PhongId) ?? throw new InvalidOperationException("Phòng không tồn tại.");
                ct.NgayTraThucTe = b.NgayTra; ct.TrangThai = "Đã trả"; p.TrangThai = "Trống";
            }
            phieu.TrangThai = "Đã hoàn thành";
            var hd = new HoaDon { MaHD = "HD" + Guid.NewGuid().ToString("N").Substring(0, 18), PhieuDatPhongId = b.PhieuId, NhanVienId = nv.Id, KhuyenMaiId = b.KMId, NgayLap = DateTime.Now };
            hd.TienPhong = b.Phong; hd.TienDichVu = b.DichVu; hd.PhuThu = b.PhuThu; hd.GiamGia = b.Giam; hd.TienCocTru = b.Coc; hd.TongThanhToan = b.Tong;
            hd.PhuongThucTT = cboTT.Text; hd.TrangThai = "Đã thanh toán"; db.HoaDons.Add(hd);
            db.SaveChanges(); tx.Commit(); MessageBox.Show("Đã thanh toán: " + hd.MaHD); TaiDuLieu();
        }
        catch (Exception ex) { XoaBangTinh(); MessageBox.Show("Không thanh toán được: " + ex.Message); }
    }

    private void FrmHoaDon_Load(object sender, EventArgs e)
    {

    }
}