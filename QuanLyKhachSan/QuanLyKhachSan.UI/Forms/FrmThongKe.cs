using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using System;
using System.Collections.Generic;
using ScottPlot.WinForms;
using System.Windows.Forms;
using QuanLyKhachSan.BLL;
namespace QuanLyKhachSan.UI.Forms
{
    public partial class FrmThongKe : Form
    {
        private readonly ThongKeBLL bll = new ThongKeBLL();
        private readonly FormsPlot bieuDo = new FormsPlot { Dock = DockStyle.Fill };
        private List<DongThongKe> tongHop = new List<DongThongKe>();
        private bool theoThang;
        private string DinhDangKy => theoThang ? "MM/yyyy" : "dd/MM/yyyy";
        private DateTime tuNgayThongKe, denNgayThongKe;
        public FrmThongKe()
        {
            InitializeComponent();
            AutoScroll = true;
            cboKieu.Items.AddRange(new object[] { "Ngày", "Tháng" });
            cboKieu.SelectedIndex = 0;
            dtpTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDen.Value = DateTime.Today;
            btnXem.Click += BtnXem_Click;
            btnExcel.Click += BtnExcel_Click;
            btnIn.Click += BtnIn_Click;
            pnlBieuDo.Controls.Add(bieuDo);
            Load += BtnXem_Click;
        }
        private void BtnXem_Click(object? sender, EventArgs e)
        {
            try
            {
                var hoaDon = bll.LayHoaDon(dtpTu.Value, dtpDen.Value);
                theoThang = cboKieu.SelectedIndex == 1;
                tongHop = bll.TongHop(hoaDon, theoThang);
                tuNgayThongKe = dtpTu.Value.Date;
                denNgayThongKe = dtpDen.Value.Date;
                dgvTongHop.DataSource = tongHop;
                dgvHoaDon.DataSource = hoaDon;
                var cotKy = dgvTongHop.Columns["Ky"];
                if (cotKy != null)
                    cotKy.DefaultCellStyle.Format = DinhDangKy;
                var cotDoanhThu = dgvTongHop.Columns["DoanhThu"];
                if (cotDoanhThu != null)
                    cotDoanhThu.DefaultCellStyle.Format = "N0";
                lblTong.Text = "Tổng doanh thu: " + bll.TinhTongDoanhThu(tongHop).ToString("N0") + " đ";
                VeBieuDo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void VeBieuDo()
        {
            var plot = bieuDo.Plot;
            plot.Clear();
            plot.Title(tongHop.Count == 0 ? "Chưa có dữ liệu" :
                (theoThang ? "Doanh thu theo tháng" : "Doanh thu theo ngày"));
            plot.YLabel("Doanh thu (đ)");

            var ticks = new List<ScottPlot.Tick>();
            double[] doanhThu = new double[tongHop.Count];
            string dinhDang = theoThang ? "MM/yyyy" : "dd/MM";
            int buoc = Math.Max(1, (int)Math.Ceiling(tongHop.Count / 6.0));

            for (int i = 0; i < tongHop.Count; i++)
            {
                doanhThu[i] = (double)tongHop[i].DoanhThu;
                if (i % buoc == 0)
                    ticks.Add(new ScottPlot.Tick(i, tongHop[i].Ky.ToString(dinhDang)));
            }

            if (doanhThu.Length > 0)
                plot.Add.Bars(doanhThu);

            plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            plot.Axes.Bottom.MajorTickStyle.Length = 0;
            var trucY = new ScottPlot.TickGenerators.NumericAutomatic();
            trucY.LabelFormatter = x => x.ToString("N0");
            plot.Axes.Left.TickGenerator = trucY;
            plot.Axes.Margins(bottom: 0);

            if (tongHop.Count == 0)
                plot.Axes.SetLimits(0, 1, 0, 1);
            else
                plot.Axes.AutoScale();

            bieuDo.Refresh();
        }

        private void BtnExcel_Click(object? sender, EventArgs e)
        {
            if (tongHop.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất"); return; }
            using var hop = new SaveFileDialog();
            hop.Filter = "Excel (*.xlsx)|*.xlsx";
            hop.FileName = "ThongKe.xlsx";
            if (hop.ShowDialog() != DialogResult.OK) return;
            try
            {
                using var book = new XLWorkbook();
                var sheet = book.Worksheets.Add("Doanh thu");
                sheet.Range("A1:C1").Merge();
                sheet.Cell(1, 1).Value = "BÁO CÁO DOANH THU";
                sheet.Range("A2:C2").Merge();
                sheet.Cell(2, 1).Value = $"Từ {tuNgayThongKe:dd/MM/yyyy} đến {denNgayThongKe:dd/MM/yyyy} | Theo {(theoThang ? "tháng" : "ngày")}";
                sheet.Cell(4, 1).Value = "Kỳ";
                sheet.Cell(4, 2).Value = "Số hóa đơn";
                sheet.Cell(4, 3).Value = "Doanh thu (đ)";
                int dong = 5;
                foreach (var muc in tongHop)
                {
                    sheet.Cell(dong, 1).Value = muc.Ky.ToString(DinhDangKy);
                    sheet.Cell(dong, 2).Value = muc.SoHoaDon;
                    sheet.Cell(dong, 3).Value = muc.DoanhThu;
                    dong++;
                }
                int dongTong = dong;
                sheet.Cell(dongTong, 1).Value = "TỔNG CỘNG";
                sheet.Cell(dongTong, 2).Value = bll.TinhTongSoHoaDon(tongHop);
                sheet.Cell(dongTong, 3).Value = bll.TinhTongDoanhThu(tongHop);
                var tieuDe = sheet.Range("A1:C1");
                tieuDe.Style.Font.Bold = true;
                tieuDe.Style.Font.FontSize = 16;
                sheet.Range("A1:C2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                var tieuDeCot = sheet.Range("A4:C4");
                tieuDeCot.Style.Font.Bold = true;
                tieuDeCot.Style.Font.FontColor = XLColor.White;
                tieuDeCot.Style.Fill.BackgroundColor = XLColor.SteelBlue;
                var bang = sheet.Range(4, 1, dongTong, 3);
                bang.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                bang.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                sheet.Range(dongTong, 1, dongTong, 3).Style.Font.Bold = true;
                sheet.Range(5, 3, dongTong, 3).Style.NumberFormat.Format = "#,##0";
                sheet.Column(1).Width = 20;
                sheet.Column(2).Width = 20;
                sheet.Column(3).Width = 26;
                book.SaveAs(hop.FileName);
                MessageBox.Show("Đã xuất Excel");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnIn_Click(object? sender, EventArgs e)
        {
            var hd = dgvHoaDon.CurrentRow?.DataBoundItem as HoaDonThongKe;
            if (hd == null) { MessageBox.Show("Chọn hóa đơn cần in"); return; }
            using var hop = new SaveFileDialog();
            hop.Filter = "PDF (*.pdf)|*.pdf";
            hop.FileName = "HoaDon.pdf";
            if (hop.ShowDialog() != DialogResult.OK) return;
            try
            {
                QuestPDF.Settings.License = LicenseType.Community;
                Document.Create(taiLieu =>
                {
                    taiLieu.Page(trang =>
                    {
                        trang.Size(PageSizes.A4);
                        trang.Margin(40);
                        trang.DefaultTextStyle(x => x.FontFamily("Lato").FontSize(11));
                        trang.Content().Column(cot =>
                        {
                            cot.Spacing(10);
                            cot.Item().AlignCenter().Text("HÓA ĐƠN THANH TOÁN").FontSize(20).Bold();
                            cot.Item().Text($"Mã hóa đơn: {hd.MaHD}       Phiếu đặt phòng: {hd.PhieuDatPhongId}");
                            cot.Item().Text($"Ngày lập: {hd.NgayLap:dd/MM/yyyy HH:mm}       Phương thức: {hd.PhuongThucTT}");
                            cot.Item().LineHorizontal(1);
                            cot.Item().Background(Colors.Blue.Lighten5).Padding(8).Text("NỘI DUNG THANH TOÁN").Bold();
                            DongHoaDon(cot, "Tiền phòng", $"{hd.TienPhong:N0} đ");
                            DongHoaDon(cot, "Tiền dịch vụ", $"{hd.TienDichVu:N0} đ");
                            DongHoaDon(cot, "Phụ thu", $"{hd.PhuThu:N0} đ");
                            DongHoaDon(cot, "Giảm giá", $"- {hd.GiamGia:N0} đ");
                            cot.Item().LineHorizontal(1);
                            DongHoaDon(cot, "Doanh thu (trước cọc)", $"{hd.DoanhThu:N0} đ");
                            DongHoaDon(cot, "Tiền cọc đã trả", $"- {hd.TienCocTru:N0} đ");
                            cot.Item().PaddingTop(3).Row(hang =>
                            {
                                hang.RelativeItem().Text("THANH TOÁN SAU CỌC").Bold();
                                hang.ConstantItem(150).AlignRight().Text($"{hd.TongThanhToan:N0} đ").Bold();
                            });
                            cot.Item().PaddingTop(10).Text("Doanh thu trước cọc = tiền phòng + dịch vụ + phụ thu - giảm giá.").FontSize(9).Italic();
                        });
                    });
                }).GeneratePdf(hop.FileName);
                MessageBox.Show("Đã xuất hóa đơn PDF.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xuất được PDF: " + ex.Message);
            }
        }

        private void DongHoaDon(ColumnDescriptor cot, string ten, string giaTri)
        {
            cot.Item().Row(hang =>
            {
                hang.RelativeItem().Text(ten);
                hang.ConstantItem(150).AlignRight().Text(giaTri);
            });
        }
    }
}
