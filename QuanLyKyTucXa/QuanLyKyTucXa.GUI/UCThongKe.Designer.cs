using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKyTucXa.GUI
{
    partial class UCThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "UCThongKe";
            this.Size = new Size(1060, 740);
            this.Padding = new Padding(14, 10, 14, 12);

            BuildTopNavBar();
            BuildPageDashboard();

            this.Controls.Add(this.pnlPageDashboard);
            this.Controls.Add(this.pnlTopNav);

            this.Load += new EventHandler(this.UCThongKe_Load);
            this.ResumeLayout(false);
        }

        private void BuildTopNavBar()
        {
            pnlTopNav = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 6)
            };

            lblDashHeader = new Label
            {
                Text = "TỔNG QUAN DASHBOARD THỐNG KÊ",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnRefreshAll = new Button
            {
                Text = "↻ Làm mới dữ liệu",
                Size = new Size(140, 34),
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefreshAll.FlatAppearance.BorderSize = 0;
            btnRefreshAll.Click += btnRefreshAll_Click;

            pnlTopNav.Controls.Add(btnRefreshAll);
            pnlTopNav.Controls.Add(lblDashHeader);
        }

        // =====================================================================
        // DASHBOARD TỔNG QUAN
        // =====================================================================
        private void BuildPageDashboard()
        {
            pnlPageDashboard = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            lblDashWarning = CreateWarningBanner();

            // Khu vực 1: 7 thẻ thông tin tổng quan
            TableLayoutPanel tlpCards = CreateCardGrid(7, 82);
            tlpCards.Controls.Add(CreateKpiCard("SV ĐANG LƯU TRÚ", Color.FromArgb(37, 99, 235), out lblDashSVVal, out lblDashSVSub), 0, 0);
            tlpCards.Controls.Add(CreateKpiCard("TỔNG SỐ PHÒNG", Color.FromArgb(14, 165, 233), out lblDashRoomVal, out lblDashRoomSub), 1, 0);
            tlpCards.Controls.Add(CreateKpiCard("SỐ GIƯỜNG TRỐNG", Color.FromArgb(16, 185, 129), out lblDashEmptyBedVal, out lblDashEmptyBedSub), 2, 0);
            tlpCards.Controls.Add(CreateKpiCard("PHÒNG ĐÃ ĐẦY", Color.FromArgb(139, 92, 246), out lblDashFullRoomVal, out lblDashFullRoomSub), 3, 0);
            tlpCards.Controls.Add(CreateKpiCard("TỔNG DOANH THU", Color.FromArgb(245, 158, 11), out lblDashRevVal, out lblDashRevSub), 4, 0);
            tlpCards.Controls.Add(CreateKpiCard("SV ĐANG NỢ PHÍ", Color.FromArgb(239, 68, 68), out lblDashDebtSVVal, out lblDashDebtSVSub), 5, 0);
            tlpCards.Controls.Add(CreateKpiCard("TỔNG TIỀN CÔNG NỢ", Color.FromArgb(220, 38, 38), out lblDashDebtMoneyVal, out lblDashDebtMoneySub), 6, 0);

            // Khu vực 2 & 3: Tình trạng phòng (ProgressBar) + Doanh thu (DataGridView tháng/quý)
            TableLayoutPanel tlpCharts = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 260,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 6, 0, 6)
            };
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Khu vực 2: ProgressBar tình trạng phòng & tỷ lệ lấp đầy
            Panel pnlDashRoomBox = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 6, 0) };
            Label lblDashRoomTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Text = "TÌNH TRẠNG PHÒNG & LẤP ĐẦY",
                Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(12, 6, 12, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            TableLayoutPanel tlpProgress = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12, 2, 12, 4)
            };
            tlpProgress.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 4; r++)
                tlpProgress.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            tlpProgress.Controls.Add(CreateProgressRow("Tỷ lệ lấp đầy giường", out lblPbLapDayVal, out pbTyLeLapDay), 0, 0);
            tlpProgress.Controls.Add(CreateProgressRow("Phòng đã đầy", out lblPbPhongDaDayVal, out pbPhongDaDay), 0, 1);
            tlpProgress.Controls.Add(CreateProgressRow("Phòng còn chỗ", out lblPbPhongConChoVal, out pbPhongConCho), 0, 2);
            tlpProgress.Controls.Add(CreateProgressRow("Phòng trống", out lblPbPhongTrongVal, out pbPhongTrong), 0, 3);

            lblDashOccupancyInfo = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Tỷ lệ lấp đầy: 0%"
            };

            pnlDashRoomBox.Controls.Add(tlpProgress);
            pnlDashRoomBox.Controls.Add(lblDashOccupancyInfo);
            pnlDashRoomBox.Controls.Add(lblDashRoomTitle);

            // Khu vực 3A: Bảng thống kê doanh thu theo tháng + chọn năm
            Panel pnlDashMonthBox = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(3, 0, 3, 0), Padding = new Padding(8, 6, 8, 8) };
            Panel pnlMonthHeader = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = Color.White };
            Label lblMonthTitle = new Label
            {
                Text = "THỐNG KÊ DOANH THU THEO THÁNG",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleLeft
            };
            cboDashYear = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 78,
                Dock = DockStyle.Right,
                Font = new Font("Segoe UI", 8.5F)
            };
            cboDashYear.SelectedIndexChanged += cboDashYear_SelectedIndexChanged;
            pnlMonthHeader.Controls.Add(cboDashYear);
            pnlMonthHeader.Controls.Add(lblMonthTitle);

            dgvDashRevMonth = new DataGridView { Dock = DockStyle.Fill };
            pnlDashMonthBox.Controls.Add(dgvDashRevMonth);
            pnlDashMonthBox.Controls.Add(pnlMonthHeader);

            // Khu vực 3B: Bảng thống kê doanh thu theo quý
            Panel pnlDashQuarterBox = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(6, 0, 0, 0), Padding = new Padding(8, 6, 8, 8) };
            Panel pnlQuarterHeader = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = Color.White };
            Label lblQuarterTitle = new Label
            {
                Text = "THỐNG KÊ DOANH THU THEO QUÝ",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlQuarterHeader.Controls.Add(lblQuarterTitle);

            dgvDashRevQuarter = new DataGridView { Dock = DockStyle.Fill };
            pnlDashQuarterBox.Controls.Add(dgvDashRevQuarter);
            pnlDashQuarterBox.Controls.Add(pnlQuarterHeader);

            tlpCharts.Controls.Add(pnlDashRoomBox, 0, 0);
            tlpCharts.Controls.Add(pnlDashMonthBox, 1, 0);
            tlpCharts.Controls.Add(pnlDashQuarterBox, 2, 0);

            // Khu vực 4: Bảng công nợ sinh viên (tiêu đề + bộ lọc + DataGridView)
            Panel pnlDashDebtBox = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10, 6, 10, 8) };

            Panel pnlDashDebtHeader = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = Color.White };
            Label lblDashDebtTitle = new Label
            {
                Text = "CÔNG NỢ SINH VIÊN",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblDashDebtSummary = new Label
            {
                Text = "Tổng SV nợ: 0",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 38, 38),
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlDashDebtHeader.Controls.Add(lblDashDebtSummary);
            pnlDashDebtHeader.Controls.Add(lblDashDebtTitle);

            // Thanh tìm kiếm & lọc công nợ ngay trên Dashboard
            Panel pnlDashDebtFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(6, 5, 6, 5)
            };
            FlowLayoutPanel flpDebtFilter = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            txtDebtSearch = new TextBox { Width = 165, Margin = new Padding(4, 2, 12, 0), Font = new Font("Segoe UI", 8.75F) };
            txtDebtSearch.TextChanged += DebtFilter_Changed;

            cboDebtRoom = new ComboBox { Width = 115, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 1, 12, 0), Font = new Font("Segoe UI", 8.75F) };
            cboDebtRoom.SelectedIndexChanged += DebtFilter_Changed;

            cboDebtPayStatus = new ComboBox { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 1, 12, 0), Font = new Font("Segoe UI", 8.75F) };
            cboDebtPayStatus.SelectedIndexChanged += DebtFilter_Changed;

            cboDebtOverdue = new ComboBox { Width = 115, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 1, 12, 0), Font = new Font("Segoe UI", 8.75F) };
            cboDebtOverdue.SelectedIndexChanged += DebtFilter_Changed;

            btnDebtReset = CreateActionButton("Đặt lại", Color.FromArgb(100, 116, 139), 76);
            btnDebtReset.Height = 24;
            btnDebtReset.Margin = new Padding(2, 1, 0, 0);
            btnDebtReset.Click += btnDebtReset_Click;

            flpDebtFilter.Controls.Add(CreateFlowFilterLabel("Tìm SV:"));
            flpDebtFilter.Controls.Add(txtDebtSearch);
            flpDebtFilter.Controls.Add(CreateFlowFilterLabel("Phòng:"));
            flpDebtFilter.Controls.Add(cboDebtRoom);
            flpDebtFilter.Controls.Add(CreateFlowFilterLabel("TT thanh toán:"));
            flpDebtFilter.Controls.Add(cboDebtPayStatus);
            flpDebtFilter.Controls.Add(CreateFlowFilterLabel("Hạn:"));
            flpDebtFilter.Controls.Add(cboDebtOverdue);
            flpDebtFilter.Controls.Add(btnDebtReset);
            pnlDashDebtFilter.Controls.Add(flpDebtFilter);

            dgvDashDebt = new DataGridView { Dock = DockStyle.Fill };
            dgvDashDebt.CellFormatting += dgvDashDebt_CellFormatting;
            dgvDashDebt.ColumnHeaderMouseClick += dgvDashDebt_ColumnHeaderMouseClick;

            pnlDashDebtBox.Controls.Add(dgvDashDebt);
            pnlDashDebtBox.Controls.Add(pnlDashDebtFilter);
            pnlDashDebtBox.Controls.Add(pnlDashDebtHeader);

            pnlPageDashboard.Controls.Add(pnlDashDebtBox);
            pnlPageDashboard.Controls.Add(tlpCharts);
            pnlPageDashboard.Controls.Add(tlpCards);
            pnlPageDashboard.Controls.Add(lblDashWarning);
        }

        // =====================================================================
        // HÀM DỰNG CONTROL CHUẨN MODERN FLAT
        // =====================================================================

        private static Panel CreateProgressRow(string title, out Label lblPercent, out ProgressBar pb)
        {
            Panel row = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 2)
            };

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 18
            };

            Label lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            lblPercent = new Label
            {
                Text = "0%",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            pb = new ProgressBar
            {
                Dock = DockStyle.Bottom,
                Height = 16,
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Style = ProgressBarStyle.Continuous
            };

            header.Controls.Add(lblPercent);
            header.Controls.Add(lblTitle);

            row.Controls.Add(pb);
            row.Controls.Add(header);
            return row;
        }

        private static Label CreateFlowFilterLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8.75F),
                Margin = new Padding(0, 5, 0, 0)
            };
        }

        private static Button CreateActionButton(string text, Color bg, int width)
        {
            Button btn = new Button
            {
                Text = text,
                Width = width,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Label CreateWarningBanner()
        {
            return new Label
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 28,
                BackColor = Color.FromArgb(254, 243, 199),
                ForeColor = Color.FromArgb(146, 64, 14),
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0),
                Visible = false
            };
        }

        private static TableLayoutPanel CreateCardGrid(int columns, int height)
        {
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = height,
                ColumnCount = columns,
                RowCount = 1,
                Padding = new Padding(0, 2, 0, 6)
            };
            float pct = 100F / columns;
            for (int i = 0; i < columns; i++)
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, pct));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            return tlp;
        }

        private static Panel CreateKpiCard(string title, Color accentColor, out Label lblVal, out Label lblSub)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(3, 0, 3, 0)
            };
            Panel accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accentColor
            };
            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(10, 6),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139)
            };
            lblVal = new Label
            {
                Text = "0",
                Location = new Point(10, 23),
                AutoSize = true,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };
            lblSub = new Label
            {
                Text = "",
                Location = new Point(10, 52),
                AutoSize = true,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(100, 116, 139)
            };
            card.Controls.Add(lblSub);
            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            card.Controls.Add(accent);
            return card;
        }

        // Khai báo controls
        private Panel pnlTopNav;
        private Label lblDashHeader;
        private Button btnRefreshAll;

        // Dashboard tổng quan
        private Panel pnlPageDashboard;
        private Label lblDashWarning;
        private Label lblDashSVVal, lblDashSVSub;
        private Label lblDashRoomVal, lblDashRoomSub;
        private Label lblDashEmptyBedVal, lblDashEmptyBedSub;
        private Label lblDashFullRoomVal, lblDashFullRoomSub;
        private Label lblDashRevVal, lblDashRevSub;
        private Label lblDashDebtSVVal, lblDashDebtSVSub;
        private Label lblDashDebtMoneyVal, lblDashDebtMoneySub;
        private Label lblDashOccupancyInfo, lblDashDebtSummary;
        private Label lblPbLapDayVal, lblPbPhongDaDayVal, lblPbPhongConChoVal, lblPbPhongTrongVal;
        private ProgressBar pbTyLeLapDay, pbPhongDaDay, pbPhongConCho, pbPhongTrong;
        private ComboBox cboDashYear;
        private TextBox txtDebtSearch;
        private ComboBox cboDebtRoom, cboDebtPayStatus, cboDebtOverdue;
        private Button btnDebtReset;
        private DataGridView dgvDashRevMonth, dgvDashRevQuarter, dgvDashDebt;
    }
}
