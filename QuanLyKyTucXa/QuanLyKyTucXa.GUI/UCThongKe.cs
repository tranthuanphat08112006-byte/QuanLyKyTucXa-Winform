using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using QuanLyKyTucXa.BLL;
using QuanLyKyTucXa.DTO;

namespace QuanLyKyTucXa.GUI
{
    public partial class UCThongKe : UserControl
    {
        private readonly ThongKeBLL thongKeBLL = new ThongKeBLL();
        private readonly PhongBLL phongBLL = new PhongBLL();

        private BaoCaoDoanhThuDTO duLieuDoanhThuDash;
        private KetQuaCongNoDTO duLieuCongNoDash;
        private List<CongNoSinhVienDTO> dsCongNoHienTai = new List<CongNoSinhVienDTO>();

        private bool dangNapBoLoc = false;
        private string sortColumnName = string.Empty;
        private bool sortAscending = true;

        public UCThongKe()
        {
            InitializeComponent();
        }

        private void UCThongKe_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            BatDoubleBuffer(pnlChartDashMonth);
            BatDoubleBuffer(pnlChartDashQuarter);

            UIHelper.FormatModernDataGridView(dgvDashDebt);

            KhoiTaoBoLoc();
            TaiDashboard();
        }

        private static void BatDoubleBuffer(Control c)
        {
            if (c == null) return;
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(c, true, null);
        }

        public void RefreshAllData()
        {
            NapDanhSachNamVaPhong();
            TaiDashboard();
        }

        private void KhoiTaoBoLoc()
        {
            dangNapBoLoc = true;

            // Trạng thái thanh toán công nợ
            cboDebtPayStatus.Items.Clear();
            cboDebtPayStatus.Items.AddRange(new object[]
            {
                "Tất cả",
                ThongKeBLL.TTTT_CHUA,
                ThongKeBLL.TTTT_MOT_PHAN
            });
            cboDebtPayStatus.SelectedIndex = 0;

            // Tình trạng hạn
            cboDebtOverdue.Items.Clear();
            cboDebtOverdue.Items.AddRange(new object[]
            {
                "Tất cả",
                ThongKeBLL.HAN_QUA_HAN,
                ThongKeBLL.HAN_CHUA_DEN
            });
            cboDebtOverdue.SelectedIndex = 0;

            NapDanhSachNamVaPhong();
            dangNapBoLoc = false;
        }

        private void NapDanhSachNamVaPhong()
        {
            bool prev = dangNapBoLoc;
            dangNapBoLoc = true;
            try
            {
                List<int> dsNam = thongKeBLL.GetDanhSachNam();
                CapNhatComboNam(cboDashYear, dsNam);

                string chonPhongNo = cboDebtRoom.SelectedItem?.ToString();
                cboDebtRoom.Items.Clear();
                cboDebtRoom.Items.Add("Tất cả phòng");
                DataTable dtPhong = phongBLL.GetAllPhong();
                if (dtPhong != null)
                {
                    foreach (DataRow r in dtPhong.Rows)
                    {
                        cboDebtRoom.Items.Add(r["MaPhong"].ToString());
                    }
                }
                int idx = !string.IsNullOrEmpty(chonPhongNo) ? cboDebtRoom.Items.IndexOf(chonPhongNo) : 0;
                cboDebtRoom.SelectedIndex = idx >= 0 ? idx : 0;
            }
            catch
            {
                if (cboDashYear.Items.Count == 0) { cboDashYear.Items.Add(DateTime.Today.Year); cboDashYear.SelectedIndex = 0; }
                if (cboDebtRoom.Items.Count == 0) { cboDebtRoom.Items.Add("Tất cả phòng"); cboDebtRoom.SelectedIndex = 0; }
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
            foreach (int y in dsNam) cbo.Items.Add(y);
            if (cur != null && cbo.Items.Contains(cur)) cbo.SelectedItem = cur;
            else if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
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
                duLieuDoanhThuDash = dash.DoanhThu;
                duLieuCongNoDash = dash.CongNo;

                // 7 thẻ chỉ số tổng quan
                lblDashSVVal.Text = dash.Phong.SoSinhVienDangLuuTru.ToString("N0");
                lblDashSVSub.Text = $"Giường đang dùng: {dash.Phong.SoGiuongDangSuDung:N0}/{dash.Phong.TongSoGiuong:N0}";

                lblDashRoomVal.Text = dash.Phong.TongSoPhong.ToString("N0");
                lblDashRoomSub.Text = $"Trống: {dash.Phong.SoPhongTrong} | Còn chỗ: {dash.Phong.SoPhongConCho}";

                lblDashEmptyBedVal.Text = dash.Phong.SoGiuongTrong.ToString("N0");
                lblDashEmptyBedSub.Text = $"Tỷ lệ lấp đầy: {dash.Phong.TyLeLapDay:0.#}%";

                lblDashFullRoomVal.Text = dash.Phong.SoPhongDaDay.ToString("N0");
                lblDashFullRoomSub.Text = dash.Phong.SoPhongBatThuong > 0
                    ? $"Bất thường: {dash.Phong.SoPhongBatThuong} phòng"
                    : $"Trên tổng {dash.Phong.TongSoPhong} phòng";

                lblDashRevVal.Text = DinhDangTienRutGon(dash.DoanhThu.TongDoanhThu);
                lblDashRevSub.Text = $"Năm {nam} ({dash.DoanhThu.SoGiaoDichThanhCong} giao dịch)";

                lblDashDebtSVVal.Text = dash.CongNo.TongSoSinhVienNo.ToString("N0");
                lblDashDebtSVSub.Text = $"Quá hạn: {dash.CongNo.SoSinhVienQuaHan} sinh viên";

                lblDashDebtMoneyVal.Text = DinhDangTienRutGon(dash.CongNo.TongConNo);
                lblDashDebtMoneySub.Text = $"Quá hạn: {dash.CongNo.TongNoQuaHan:N0} đ";

                // Khu vực 2: ProgressBar tình trạng phòng & tỷ lệ lấp đầy
                CapNhatProgressBarPhong(dash.Phong);

                // Cảnh báo tổng hợp
                List<string> cb = new List<string>();
                cb.AddRange(dash.Phong.CanhBao);
                cb.AddRange(dash.DoanhThu.CanhBao);
                cb.AddRange(dash.CongNo.CanhBao);
                HienThiCanhBao(lblDashWarning, cb);

                // Khu vực 3: Biểu đồ doanh thu
                pnlChartDashMonth.Invalidate();
                pnlChartDashQuarter.Invalidate();

                // Khu vực 4: Bảng công nợ sinh viên
                TaiBangCongNo(!CoBoLocCongNoDangBat());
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
        // CÔNG NỢ SINH VIÊN TRÊN DASHBOARD
        // =====================================================================

        private bool CoBoLocCongNoDangBat()
        {
            return !string.IsNullOrWhiteSpace(txtDebtSearch.Text)
                || cboDebtRoom.SelectedIndex > 0
                || cboDebtPayStatus.SelectedIndex > 0
                || cboDebtOverdue.SelectedIndex > 0;
        }

        private CongNoFilterDTO TaoBoLocCongNo()
        {
            return new CongNoFilterDTO
            {
                TuKhoa = txtDebtSearch.Text.Trim(),
                MaPhong = cboDebtRoom.SelectedIndex > 0 ? cboDebtRoom.SelectedItem.ToString() : null,
                LoaiPhi = -1,
                TrangThaiThanhToan = cboDebtPayStatus.SelectedIndex > 0 ? cboDebtPayStatus.SelectedItem.ToString() : null,
                TinhTrangHan = cboDebtOverdue.SelectedIndex > 0 ? cboDebtOverdue.SelectedItem.ToString() : null
            };
        }

        private void TaiBangCongNo(bool dungDuLieuSanCo = false)
        {
            KetQuaCongNoDTO kq = (dungDuLieuSanCo && duLieuCongNoDash != null)
                ? duLieuCongNoDash
                : thongKeBLL.GetCongNo(TaoBoLocCongNo());

            dsCongNoHienTai = kq.DanhSach != null
                ? kq.DanhSach.ToList()
                : new List<CongNoSinhVienDTO>();

            ApDungSapXepCongNo();
            NapBangCongNo(dgvDashDebt, dsCongNoHienTai);
            CapNhatSortGlyph();

            lblDashDebtSummary.Text =
                $"Hiển thị: {kq.TongSoSinhVienNo:N0} SV   |   " +
                $"Quá hạn: {kq.SoSinhVienQuaHan:N0} SV   |   " +
                $"Tổng còn nợ: {kq.TongConNo:N0} đ";
        }

        private void NapBangCongNo(DataGridView dgv, List<CongNoSinhVienDTO> ds)
        {
            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.AutoGenerateColumns = false;

            dgv.Columns.Add(TaoCot("STT", "STT", 48, DataGridViewContentAlignment.MiddleCenter));
            dgv.Columns.Add(TaoCot("MaSV", "Mã SV", 85, DataGridViewContentAlignment.MiddleCenter));
            dgv.Columns.Add(TaoCot("HoTen", "Họ và tên", 145, DataGridViewContentAlignment.MiddleLeft));
            dgv.Columns.Add(TaoCot("PhongDangO", "Phòng đang lưu trú", 115, DataGridViewContentAlignment.MiddleCenter));
            dgv.Columns.Add(TaoCot("LoaiPhiConNo", "Loại khoản phí còn nợ", 165, DataGridViewContentAlignment.MiddleLeft));
            dgv.Columns.Add(TaoCot("TongPhaiDong", "Phải thanh toán", 115, DataGridViewContentAlignment.MiddleRight, "N0"));
            dgv.Columns.Add(TaoCot("DaThanhToan", "Đã thanh toán", 110, DataGridViewContentAlignment.MiddleRight, "N0"));
            dgv.Columns.Add(TaoCot("ConNo", "Số tiền còn nợ", 115, DataGridViewContentAlignment.MiddleRight, "N0"));
            dgv.Columns.Add(TaoCot("HanThanhToan", "Hạn TT", 95, DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy"));
            dgv.Columns.Add(TaoCot("TrangThai", "Trạng thái thanh toán", 155, DataGridViewContentAlignment.MiddleLeft));

            dgv.DataSource = ds;
        }

        private void ApDungSapXepCongNo()
        {
            if (string.IsNullOrEmpty(sortColumnName) || dsCongNoHienTai == null || dsCongNoHienTai.Count <= 1)
                return;

            IEnumerable<CongNoSinhVienDTO> query;
            switch (sortColumnName)
            {
                case "STT":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.STT) : dsCongNoHienTai.OrderByDescending(x => x.STT);
                    break;
                case "MaSV":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.MaSV) : dsCongNoHienTai.OrderByDescending(x => x.MaSV);
                    break;
                case "HoTen":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.HoTen) : dsCongNoHienTai.OrderByDescending(x => x.HoTen);
                    break;
                case "PhongDangO":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.PhongDangO) : dsCongNoHienTai.OrderByDescending(x => x.PhongDangO);
                    break;
                case "LoaiPhiConNo":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.LoaiPhiConNo) : dsCongNoHienTai.OrderByDescending(x => x.LoaiPhiConNo);
                    break;
                case "TongPhaiDong":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.TongPhaiDong) : dsCongNoHienTai.OrderByDescending(x => x.TongPhaiDong);
                    break;
                case "DaThanhToan":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.DaThanhToan) : dsCongNoHienTai.OrderByDescending(x => x.DaThanhToan);
                    break;
                case "ConNo":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.ConNo) : dsCongNoHienTai.OrderByDescending(x => x.ConNo);
                    break;
                case "HanThanhToan":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.HanThanhToan) : dsCongNoHienTai.OrderByDescending(x => x.HanThanhToan);
                    break;
                case "TrangThai":
                    query = sortAscending ? dsCongNoHienTai.OrderBy(x => x.TrangThai) : dsCongNoHienTai.OrderByDescending(x => x.TrangThai);
                    break;
                default:
                    return;
            }

            dsCongNoHienTai = query.ToList();
        }

        private void CapNhatSortGlyph()
        {
            foreach (DataGridViewColumn col in dgvDashDebt.Columns)
            {
                if (!string.IsNullOrEmpty(sortColumnName) && col.DataPropertyName == sortColumnName)
                {
                    col.HeaderCell.SortGlyphDirection = sortAscending
                        ? SortOrder.Ascending
                        : SortOrder.Descending;
                }
                else
                {
                    col.HeaderCell.SortGlyphDirection = SortOrder.None;
                }
            }
        }

        // =====================================================================
        // VẼ BIỂU ĐỒ CỘT DOANH THU GDI+
        // =====================================================================

        private void pnlChartDashMonth_Paint(object sender, PaintEventArgs e)
        {
            VeBieuDoCotDoanhThu(e.Graphics, pnlChartDashMonth.ClientRectangle,
                duLieuDoanhThuDash?.TheoThang, "DOANH THU 12 THÁNG (VNĐ)", true);
        }

        private void pnlChartDashQuarter_Paint(object sender, PaintEventArgs e)
        {
            VeBieuDoCotDoanhThu(e.Graphics, pnlChartDashQuarter.ClientRectangle,
                duLieuDoanhThuDash?.TheoQuy, "DOANH THU 4 QUÝ", false);
        }

        private static void VeBieuDoCotDoanhThu(Graphics g, Rectangle bounds, List<DoanhThuKyDTO> ds, string title, bool laThang)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            VeTieuDeKhung(g, bounds, title);

            if (ds == null || ds.Count == 0 || ds.All(x => x.TongThu == 0))
            {
                VeTrangThaiTrong(g, bounds, "Chưa có giao dịch thanh toán trong kỳ đã chọn");
                return;
            }

            int padLeft = 56, padRight = 14, padTop = 38, padBottom = 28;
            Rectangle plot = new Rectangle(bounds.X + padLeft, bounds.Y + padTop,
                Math.Max(40, bounds.Width - padLeft - padRight),
                Math.Max(40, bounds.Height - padTop - padBottom));

            decimal maxVal = ds.Max(x => Math.Max(0, x.TongThu));
            if (maxVal <= 0) maxVal = 1;

            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), 1f) { DashStyle = DashStyle.Dot })
            using (Font fAxis = new Font("Segoe UI", 7.5F))
            using (Brush brAxis = new SolidBrush(Color.FromArgb(100, 116, 139)))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int y = plot.Bottom - (int)(plot.Height * (i / 4.0));
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    decimal v = maxVal * i / 4m;
                    string lbl = DinhDangTienTruc(v);
                    SizeF sz = g.MeasureString(lbl, fAxis);
                    g.DrawString(lbl, fAxis, brAxis, plot.Left - sz.Width - 4, y - sz.Height / 2);
                }
            }

            int n = ds.Count;
            float slotW = (float)plot.Width / n;
            float barW = Math.Max(8f, Math.Min(38f, slotW * 0.58f));

            using (Font fLbl = new Font("Segoe UI", 7.5F))
            using (Font fVal = new Font("Segoe UI Semibold", 7.25F, FontStyle.Bold))
            using (Brush brText = new SolidBrush(Color.FromArgb(51, 65, 85)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center })
            {
                for (int i = 0; i < n; i++)
                {
                    decimal val = Math.Max(0, ds[i].TongThu);
                    float h = (float)(val / maxVal) * (plot.Height - 14);
                    float x = plot.Left + i * slotW + (slotW - barW) / 2f;
                    float y = plot.Bottom - h;

                    Color barColor = laThang ? Color.FromArgb(37, 99, 235) : Color.FromArgb(14, 165, 233);
                    if (val > 0)
                    {
                        using (SolidBrush br = new SolidBrush(barColor))
                        {
                            g.FillRectangle(br, x, y, barW, Math.Max(2f, h));
                        }
                        string valText = DinhDangTienTruc(val);
                        g.DrawString(valText, fVal, brText, x + barW / 2f, y - 13, sf);
                    }

                    string xLbl = laThang ? ("T" + ds[i].Ky) : ("Q" + ds[i].Ky);
                    g.DrawString(xLbl, fLbl, brText, x + barW / 2f, plot.Bottom + 4, sf);
                }
            }
        }

        private static void VeTieuDeKhung(Graphics g, Rectangle bounds, string title)
        {
            using (Font f = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold))
            using (Brush br = new SolidBrush(Color.FromArgb(30, 41, 59)))
            {
                g.DrawString(title, f, br, bounds.X + 12, bounds.Y + 8);
            }
            using (Pen border = new Pen(Color.FromArgb(226, 232, 240)))
            {
                g.DrawRectangle(border, 0, 0, bounds.Width - 1, bounds.Height - 1);
            }
        }

        private static void VeTrangThaiTrong(Graphics g, Rectangle bounds, string message)
        {
            using (Font f = new Font("Segoe UI", 9F, FontStyle.Italic))
            using (Brush br = new SolidBrush(Color.FromArgb(148, 163, 184)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(message, f, br, new Rectangle(bounds.X, bounds.Y + 24, bounds.Width, bounds.Height - 24), sf);
            }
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

        private void DebtFilter_Changed(object sender, EventArgs e)
        {
            if (dangNapBoLoc) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                TaiBangCongNo(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lọc dữ liệu công nợ: " + ex.Message,
                    "Lỗi thống kê", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnDebtReset_Click(object sender, EventArgs e)
        {
            dangNapBoLoc = true;
            txtDebtSearch.Text = "";
            if (cboDebtRoom.Items.Count > 0) cboDebtRoom.SelectedIndex = 0;
            if (cboDebtPayStatus.Items.Count > 0) cboDebtPayStatus.SelectedIndex = 0;
            if (cboDebtOverdue.Items.Count > 0) cboDebtOverdue.SelectedIndex = 0;
            dangNapBoLoc = false;
            TaiBangCongNo(true);
        }

        private void dgvDashDebt_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvDashDebt.Columns.Count) return;
            string prop = dgvDashDebt.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(prop)) return;

            if (sortColumnName == prop)
                sortAscending = !sortAscending;
            else
            {
                sortColumnName = prop;
                sortAscending = true;
            }

            ApDungSapXepCongNo();
            NapBangCongNo(dgvDashDebt, dsCongNoHienTai);
            CapNhatSortGlyph();
        }

        private void dgvDashDebt_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string prop = dgv.Columns[e.ColumnIndex].DataPropertyName;
            if (prop == "ConNo")
            {
                e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            else if (prop == "TrangThai" && e.Value != null && e.Value.ToString().Contains(ThongKeBLL.HAN_QUA_HAN))
            {
                e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            }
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
                SortMode = DataGridViewColumnSortMode.Programmatic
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

        private static string DinhDangTienTruc(decimal v)
        {
            decimal abs = Math.Abs(v);
            if (abs >= 1_000_000_000m) return $"{v / 1_000_000_000m:0.#}B";
            if (abs >= 1_000_000m) return $"{v / 1_000_000m:0.#}M";
            if (abs >= 1_000m) return $"{v / 1_000m:0.#}K";
            return $"{v:0}";
        }
    }
}
