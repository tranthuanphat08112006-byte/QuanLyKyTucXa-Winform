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
            NapDanhSachNam();
            TaiDashboard();
        }

        private static void DinhDangBangDoanhThu(DataGridView dgv)
        {
            UIHelper.FormatModernDataGridView(dgv);
            dgv.ReadOnly = true;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 32;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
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
                if (cboDashYear.Items.Count == 0)
                {
                    cboDashYear.Items.Add(DateTime.Today.Year);
                    cboDashYear.SelectedIndex = 0;
                }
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

        private void TaiDashboard()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                int nam = LayNam(cboDashYear);
                DashboardThongKeDTO dash = thongKeBLL.GetDashboard(nam);
                ThongKePhongTongQuanDTO phong = dash?.Phong ?? new ThongKePhongTongQuanDTO();

                // 5 thẻ KPI tổng quan
                lblDashSVVal.Text = phong.SoSinhVienDangLuuTru.ToString("N0");
                lblDashSVSub.Text = $"Giường đang dùng: {phong.SoGiuongDangSuDung:N0}/{phong.TongSoGiuong:N0}";

                lblDashRoomVal.Text = phong.TongSoPhong.ToString("N0");
                lblDashRoomSub.Text = $"Trống: {phong.SoPhongTrong} | Còn chỗ: {phong.SoPhongConCho}";

                lblDashEmptyBedVal.Text = phong.SoGiuongTrong.ToString("N0");
                lblDashEmptyBedSub.Text = $"Tỷ lệ lấp đầy: {phong.TyLeLapDay:0.#}%";

                lblDashFullRoomVal.Text = phong.SoPhongDaDay.ToString("N0");
                lblDashFullRoomSub.Text = $"Trên tổng {phong.TongSoPhong} phòng";

                decimal tongNam = dash?.TongDoanhThuNam ?? 0m;
                int tongGD = dash?.TongSoGiaoDich ?? 0;
                lblDashRevVal.Text = DinhDangTienRutGon(tongNam);
                lblDashRevSub.Text = $"Năm {nam} ({tongGD:N0} giao dịch)";

                // Tổng năm trên thanh tiêu đề & bảng doanh thu 12 tháng
                lblMonthYearTotal.Text = $"Tổng đã thu năm {nam}: {tongNam:N0} đ ({tongGD:N0} giao dịch)";
                NapBangDoanhThuThang(dash?.DoanhThuTheoThang);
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

        private void NapBangDoanhThuThang(List<DoanhThuThangDTO> ds)
        {
            dgvDashRevMonth.DataSource = null;
            dgvDashRevMonth.Columns.Clear();
            dgvDashRevMonth.AutoGenerateColumns = false;

            dgvDashRevMonth.Columns.Add(TaoCot("TenThang", "Tháng", 90, DataGridViewContentAlignment.MiddleCenter));
            dgvDashRevMonth.Columns.Add(TaoCot("SoGiaoDich", "Số giao dịch", 90, DataGridViewContentAlignment.MiddleCenter, "N0"));
            dgvDashRevMonth.Columns.Add(TaoCot("TongThu", "Tổng tiền đã thu (VNĐ)", 150, DataGridViewContentAlignment.MiddleRight, "N0"));

            dgvDashRevMonth.DataSource = ds != null
                ? ds.OrderBy(x => x.Thang).ToList()
                : new List<DoanhThuThangDTO>();
        }

        private void btnRefreshAll_Click(object sender, EventArgs e) => RefreshAllData();

        private void cboDashYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapBoLoc) return;
            TaiDashboard();
        }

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

        private static string DinhDangTienRutGon(decimal v)
        {
            decimal abs = Math.Abs(v);
            if (abs >= 1_000_000_000m) return $"{v / 1_000_000_000m:0.##} tỷ";
            if (abs >= 100_000_000m) return $"{v / 1_000_000m:0.#} tr";
            return $"{v:N0} đ";
        }
    }
}
