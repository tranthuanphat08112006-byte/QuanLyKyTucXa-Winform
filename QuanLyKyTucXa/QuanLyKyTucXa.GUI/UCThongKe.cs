using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyKyTucXa.BLL;
using QuanLyKyTucXa.DTO;

namespace QuanLyKyTucXa.GUI
{
    public partial class UCThongKe : UserControl
    {
        private readonly ThongKeBLL thongKeBLL = new ThongKeBLL();

        private bool dangNapBoLoc = false;

        public UCThongKe()
        {
            InitializeComponent();
        }

        private void UCThongKe_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            DinhDangBangDoanhThu(dgvDashRevMonth);
            DinhDangBangDoanhThu(dgvDashRevQuarter);

            NapDanhSachNam();
            TaiDashboard();
        }

        private static void DinhDangBangDoanhThu(DataGridView dgv)
        {
            UIHelper.FormatModernDataGridView(dgv);
            dgv.ReadOnly = true;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height = 28;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        }

        public void RefreshAllData()
        {
            NapDanhSachNam();
            TaiDashboard();
        }

        private void NapDanhSachNam()
        {
            bool prev = dangNapBoLoc;
            dangNapBoLoc = true;
            try
            {
                List<int> dsNam = thongKeBLL.GetDanhSachNam();
                CapNhatComboNam(cboDashYear, dsNam);
            }
            catch
            {
                if (cboDashYear.Items.Count == 0) { cboDashYear.Items.Add(DateTime.Today.Year); cboDashYear.SelectedIndex = 0; }
            }
            finally
            {
                dangNapBoLoc = prev;
            }
        }

        private static void CapNhatComboNam(ComboBox cbo, List<int> dsNam)
        {
            object cur = cbo.SelectedItem;
            cbo.Items.Clear();
            if (dsNam != null)
            {
                foreach (int y in dsNam) cbo.Items.Add(y);
            }
            if (cbo.Items.Count == 0) cbo.Items.Add(DateTime.Today.Year);
            if (cur != null && cbo.Items.Contains(cur)) cbo.SelectedItem = cur;
            else cbo.SelectedIndex = 0;
        }

        // =====================================================================
        // TỔNG QUAN DASHBOARD
        // =====================================================================

        private void TaiDashboard()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                int nam = LayNam(cboDashYear);
                DashboardThongKeDTO dash = thongKeBLL.GetDashboard(nam);
                ThongKePhongTongQuanDTO phong = dash?.Phong ?? new ThongKePhongTongQuanDTO();
                BaoCaoDoanhThuDTO doanhThu = dash?.DoanhThu ?? new BaoCaoDoanhThuDTO();
                KetQuaCongNoDTO congNo = dash?.CongNo ?? new KetQuaCongNoDTO();

                // 7 thẻ chỉ số tổng quan
                lblDashSVVal.Text = phong.SoSinhVienDangLuuTru.ToString("N0");
                lblDashSVSub.Text = $"Giường đang dùng: {phong.SoGiuongDangSuDung:N0}/{phong.TongSoGiuong:N0}";

                lblDashRoomVal.Text = phong.TongSoPhong.ToString("N0");
                lblDashRoomSub.Text = $"Trống: {phong.SoPhongTrong} | Còn chỗ: {phong.SoPhongConCho}";

                lblDashEmptyBedVal.Text = phong.SoGiuongTrong.ToString("N0");
                lblDashEmptyBedSub.Text = $"Tỷ lệ lấp đầy: {phong.TyLeLapDay:0.#}%";

                lblDashFullRoomVal.Text = phong.SoPhongDaDay.ToString("N0");
                lblDashFullRoomSub.Text = phong.SoPhongBatThuong > 0
                    ? $"Bất thường: {phong.SoPhongBatThuong} phòng"
                    : $"Trên tổng {phong.TongSoPhong} phòng";

                lblDashRevVal.Text = DinhDangTienRutGon(doanhThu.TongDoanhThu);
                lblDashRevSub.Text = $"Năm {nam} ({doanhThu.SoGiaoDichThanhCong} giao dịch)";

                lblDashDebtSVVal.Text = congNo.TongSoSinhVienNo.ToString("N0");
                lblDashDebtSVSub.Text = $"Quá hạn: {congNo.SoSinhVienQuaHan} sinh viên";

                lblDashDebtMoneyVal.Text = DinhDangTienRutGon(congNo.TongConNo);
                lblDashDebtMoneySub.Text = $"Quá hạn: {congNo.TongNoQuaHan:N0} đ";

                // Khu vực 2: ProgressBar tình trạng phòng & tỷ lệ lấp đầy
                CapNhatProgressBarPhong(phong);

                // Cảnh báo tổng hợp
                List<string> cb = new List<string>();
                if (phong.CanhBao != null) cb.AddRange(phong.CanhBao);
                if (doanhThu.CanhBao != null) cb.AddRange(doanhThu.CanhBao);
                if (congNo.CanhBao != null) cb.AddRange(congNo.CanhBao);
                HienThiCanhBao(lblDashWarning, cb);

                // Khu vực 3: Bảng thống kê doanh thu theo tháng & quý
                NapBangDoanhThuThang(doanhThu.TheoThang);
                NapBangDoanhThuQuy(doanhThu.TheoQuy);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu thống kê: " + ex.Message,
                    "Lỗi thống kê", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void CapNhatProgressBarPhong(ThongKePhongTongQuanDTO phong)
        {
            if (phong == null)
            {
                GanProgressBar(pbTyLeLapDay, lblPbLapDayVal, 0, "0/0 giường");
                GanProgressBar(pbPhongDaDay, lblPbPhongDaDayVal, 0, "0/0 phòng");
                GanProgressBar(pbPhongConCho, lblPbPhongConChoVal, 0, "0/0 phòng");
                GanProgressBar(pbPhongTrong, lblPbPhongTrongVal, 0, "0/0 phòng");
                lblDashOccupancyInfo.Text = "Chưa có dữ liệu phòng trong hệ thống";
                return;
            }

            double pctLapDay = TinhPhanTram(phong.SoGiuongDangSuDung, phong.TongSoGiuong);
            double pctDaDay = TinhPhanTram(phong.SoPhongDaDay, phong.TongSoPhong);
            double pctConCho = TinhPhanTram(phong.SoPhongConCho, phong.TongSoPhong);
            double pctTrong = TinhPhanTram(phong.SoPhongTrong, phong.TongSoPhong);

            GanProgressBar(pbTyLeLapDay, lblPbLapDayVal, pctLapDay,
                $"{phong.SoGiuongDangSuDung:N0}/{phong.TongSoGiuong:N0} giường");
            GanProgressBar(pbPhongDaDay, lblPbPhongDaDayVal, pctDaDay,
                $"{phong.SoPhongDaDay:N0}/{phong.TongSoPhong:N0} phòng");
            GanProgressBar(pbPhongConCho, lblPbPhongConChoVal, pctConCho,
                $"{phong.SoPhongConCho:N0}/{phong.TongSoPhong:N0} phòng");
            GanProgressBar(pbPhongTrong, lblPbPhongTrongVal, pctTrong,
                $"{phong.SoPhongTrong:N0}/{phong.TongSoPhong:N0} phòng");

            string info = $"Đang sử dụng: {phong.SoGiuongDangSuDung:N0} giường   |   Còn trống: {phong.SoGiuongTrong:N0} giường";
            if (phong.SoPhongBatThuong > 0)
                info += $"   |   Bất thường: {phong.SoPhongBatThuong:N0} phòng";
            lblDashOccupancyInfo.Text = info;
        }

        private static double TinhPhanTram(int tuSo, int mauSo)
        {
            if (mauSo <= 0 || tuSo <= 0) return 0;
            double pct = Math.Round(tuSo * 100.0 / mauSo, 1);
            return Math.Max(0, Math.Min(100, pct));
        }

        private static void GanProgressBar(ProgressBar pb, Label lbl, double pct, string chiTiet)
        {
            pb.Minimum = 0;
            pb.Maximum = 100;
            int val = (int)Math.Round(pct, MidpointRounding.AwayFromZero);
            pb.Value = Math.Max(0, Math.Min(100, val));
            lbl.Text = $"{pct:0.#}% ({chiTiet})";
        }

        // =====================================================================
        // BẢNG THỐNG KÊ DOANH THU THÁNG & QUÝ
        // =====================================================================

        private void NapBangDoanhThuThang(List<DoanhThuKyDTO> ds)
        {
            dgvDashRevMonth.DataSource = null;
            dgvDashRevMonth.Columns.Clear();
            dgvDashRevMonth.AutoGenerateColumns = false;

            dgvDashRevMonth.Columns.Add(TaoCot("TenKy", "Tháng", 80, DataGridViewContentAlignment.MiddleCenter));
            dgvDashRevMonth.Columns.Add(TaoCot("TongThu", "Tổng doanh thu (VNĐ)", 135, DataGridViewContentAlignment.MiddleRight, "N0"));
            dgvDashRevMonth.Columns.Add(TaoCot("SoGiaoDich", "Số giao dịch", 85, DataGridViewContentAlignment.MiddleCenter, "N0"));

            dgvDashRevMonth.DataSource = ds != null
                ? ds.OrderBy(x => x.Ky).ToList()
                : new List<DoanhThuKyDTO>();
        }

        private void NapBangDoanhThuQuy(List<DoanhThuKyDTO> ds)
        {
            dgvDashRevQuarter.DataSource = null;
            dgvDashRevQuarter.Columns.Clear();
            dgvDashRevQuarter.AutoGenerateColumns = false;

            dgvDashRevQuarter.Columns.Add(TaoCot("TenKy", "Quý", 75, DataGridViewContentAlignment.MiddleCenter));
            dgvDashRevQuarter.Columns.Add(TaoCot("Nam", "Năm", 65, DataGridViewContentAlignment.MiddleCenter));
            dgvDashRevQuarter.Columns.Add(TaoCot("TongThu", "Tổng doanh thu (VNĐ)", 135, DataGridViewContentAlignment.MiddleRight, "N0"));
            dgvDashRevQuarter.Columns.Add(TaoCot("SoGiaoDich", "Số giao dịch", 85, DataGridViewContentAlignment.MiddleCenter, "N0"));

            dgvDashRevQuarter.DataSource = ds != null
                ? ds.OrderBy(x => x.Nam).ThenBy(x => x.Ky).ToList()
                : new List<DoanhThuKyDTO>();
        }

        // =====================================================================
        // SỰ KIỆN GIAO DIỆN
        // =====================================================================

        private void btnRefreshAll_Click(object sender, EventArgs e) => RefreshAllData();

        private void cboDashYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapBoLoc) return;
            TaiDashboard();
        }

        // =====================================================================
        // TIỆN ÍCH ĐỊNH DẠNG
        // =====================================================================

        private static DataGridViewTextBoxColumn TaoCot(string prop, string header, int fillWeight,
            DataGridViewContentAlignment align, string format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = "col_" + prop,
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = fillWeight,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            col.DefaultCellStyle.Alignment = align;
            col.HeaderCell.Style.Alignment = align;
            if (!string.IsNullOrEmpty(format)) col.DefaultCellStyle.Format = format;
            return col;
        }

        private static int LayNam(ComboBox cbo)
        {
            if (cbo.SelectedItem != null && int.TryParse(cbo.SelectedItem.ToString(), out int y))
                return y;
            return DateTime.Today.Year;
        }

        private static void HienThiCanhBao(Label lbl, List<string> canhBao)
        {
            if (canhBao == null || canhBao.Count == 0)
            {
                lbl.Visible = false;
                lbl.Text = "";
            }
            else
            {
                lbl.Text = "⚠ " + string.Join("   |   ⚠ ", canhBao);
                lbl.Visible = true;
            }
        }

        private static string DinhDangTienRutGon(decimal v)
        {
            decimal abs = Math.Abs(v);
            if (abs >= 1_000_000_000m) return $"{v / 1_000_000_000m:0.##} tỷ";
            if (abs >= 100_000_000m) return $"{v / 1_000_000m:0.#} tr";
            return $"{v:N0} đ";
        }

        private void pnlTopNav_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
