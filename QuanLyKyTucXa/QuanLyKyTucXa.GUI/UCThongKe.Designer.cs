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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlTopNav = new System.Windows.Forms.Panel();
            this.btnRefreshAll = new System.Windows.Forms.Button();
            this.lblDashHeader = new System.Windows.Forms.Label();
            this.pnlPageDashboard = new System.Windows.Forms.Panel();
            this.pnlDashMonthBox = new System.Windows.Forms.Panel();
            this.dgvDashRevMonth = new System.Windows.Forms.DataGridView();
            this.pnlMonthHeader = new System.Windows.Forms.Panel();
            this.lblMonthTitle = new System.Windows.Forms.Label();
            this.lblMonthYearTotal = new System.Windows.Forms.Label();
            this.lblDashYear = new System.Windows.Forms.Label();
            this.cboDashYear = new System.Windows.Forms.ComboBox();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardSV = new System.Windows.Forms.Panel();
            this.lblDashSVSub = new System.Windows.Forms.Label();
            this.lblDashSVVal = new System.Windows.Forms.Label();
            this.lblDashSVTitle = new System.Windows.Forms.Label();
            this.pnlCardSVAccent = new System.Windows.Forms.Panel();
            this.pnlCardRoom = new System.Windows.Forms.Panel();
            this.lblDashRoomSub = new System.Windows.Forms.Label();
            this.lblDashRoomVal = new System.Windows.Forms.Label();
            this.lblDashRoomCardTitle = new System.Windows.Forms.Label();
            this.pnlCardRoomAccent = new System.Windows.Forms.Panel();
            this.pnlCardEmptyBed = new System.Windows.Forms.Panel();
            this.lblDashEmptyBedSub = new System.Windows.Forms.Label();
            this.lblDashEmptyBedVal = new System.Windows.Forms.Label();
            this.lblDashEmptyBedTitle = new System.Windows.Forms.Label();
            this.pnlCardEmptyBedAccent = new System.Windows.Forms.Panel();
            this.pnlCardFullRoom = new System.Windows.Forms.Panel();
            this.lblDashFullRoomSub = new System.Windows.Forms.Label();
            this.lblDashFullRoomVal = new System.Windows.Forms.Label();
            this.lblDashFullRoomTitle = new System.Windows.Forms.Label();
            this.pnlCardFullRoomAccent = new System.Windows.Forms.Panel();
            this.pnlCardRev = new System.Windows.Forms.Panel();
            this.lblDashRevSub = new System.Windows.Forms.Label();
            this.lblDashRevVal = new System.Windows.Forms.Label();
            this.lblDashRevTitle = new System.Windows.Forms.Label();
            this.pnlCardRevAccent = new System.Windows.Forms.Panel();
            this.pnlTopNav.SuspendLayout();
            this.pnlPageDashboard.SuspendLayout();
            this.pnlDashMonthBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDashRevMonth)).BeginInit();
            this.pnlMonthHeader.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlCardSV.SuspendLayout();
            this.pnlCardRoom.SuspendLayout();
            this.pnlCardEmptyBed.SuspendLayout();
            this.pnlCardFullRoom.SuspendLayout();
            this.pnlCardRev.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopNav
            // 
            this.pnlTopNav.BackColor = System.Drawing.Color.Transparent;
            this.pnlTopNav.Controls.Add(this.btnRefreshAll);
            this.pnlTopNav.Controls.Add(this.lblDashHeader);
            this.pnlTopNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopNav.Location = new System.Drawing.Point(14, 10);
            this.pnlTopNav.Name = "pnlTopNav";
            this.pnlTopNav.Padding = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this.pnlTopNav.Size = new System.Drawing.Size(1032, 44);
            this.pnlTopNav.TabIndex = 1;
            // 
            // btnRefreshAll
            // 
            this.btnRefreshAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnRefreshAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshAll.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRefreshAll.FlatAppearance.BorderSize = 0;
            this.btnRefreshAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshAll.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshAll.ForeColor = System.Drawing.Color.White;
            this.btnRefreshAll.Location = new System.Drawing.Point(892, 2);
            this.btnRefreshAll.Name = "btnRefreshAll";
            this.btnRefreshAll.Size = new System.Drawing.Size(140, 36);
            this.btnRefreshAll.TabIndex = 0;
            this.btnRefreshAll.Text = "↻ Làm mới dữ liệu";
            this.btnRefreshAll.UseVisualStyleBackColor = false;
            this.btnRefreshAll.Click += new System.EventHandler(this.btnRefreshAll_Click);
            // 
            // lblDashHeader
            // 
            this.lblDashHeader.AutoSize = true;
            this.lblDashHeader.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblDashHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblDashHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDashHeader.Location = new System.Drawing.Point(0, 2);
            this.lblDashHeader.Name = "lblDashHeader";
            this.lblDashHeader.Size = new System.Drawing.Size(269, 20);
            this.lblDashHeader.TabIndex = 1;
            this.lblDashHeader.Text = "TỔNG QUAN DASHBOARD THỐNG KÊ";
            this.lblDashHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPageDashboard
            // 
            this.pnlPageDashboard.BackColor = System.Drawing.Color.Transparent;
            this.pnlPageDashboard.Controls.Add(this.pnlDashMonthBox);
            this.pnlPageDashboard.Controls.Add(this.tlpCards);
            this.pnlPageDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPageDashboard.Location = new System.Drawing.Point(14, 54);
            this.pnlPageDashboard.Name = "pnlPageDashboard";
            this.pnlPageDashboard.Size = new System.Drawing.Size(1032, 674);
            this.pnlPageDashboard.TabIndex = 0;
            // 
            // pnlDashMonthBox
            // 
            this.pnlDashMonthBox.BackColor = System.Drawing.Color.White;
            this.pnlDashMonthBox.Controls.Add(this.dgvDashRevMonth);
            this.pnlDashMonthBox.Controls.Add(this.pnlMonthHeader);
            this.pnlDashMonthBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashMonthBox.Location = new System.Drawing.Point(0, 86);
            this.pnlDashMonthBox.Name = "pnlDashMonthBox";
            this.pnlDashMonthBox.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.pnlDashMonthBox.Size = new System.Drawing.Size(1032, 588);
            this.pnlDashMonthBox.TabIndex = 0;
            // 
            // dgvDashRevMonth
            // 
            this.dgvDashRevMonth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDashRevMonth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDashRevMonth.Location = new System.Drawing.Point(12, 44);
            this.dgvDashRevMonth.Name = "dgvDashRevMonth";
            this.dgvDashRevMonth.Size = new System.Drawing.Size(1008, 534);
            this.dgvDashRevMonth.TabIndex = 0;
            // 
            // pnlMonthHeader
            // 
            this.pnlMonthHeader.BackColor = System.Drawing.Color.White;
            this.pnlMonthHeader.Controls.Add(this.lblMonthTitle);
            this.pnlMonthHeader.Controls.Add(this.lblMonthYearTotal);
            this.pnlMonthHeader.Controls.Add(this.lblDashYear);
            this.pnlMonthHeader.Controls.Add(this.cboDashYear);
            this.pnlMonthHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMonthHeader.Location = new System.Drawing.Point(12, 8);
            this.pnlMonthHeader.Name = "pnlMonthHeader";
            this.pnlMonthHeader.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlMonthHeader.Size = new System.Drawing.Size(1008, 36);
            this.pnlMonthHeader.TabIndex = 1;
            // 
            // lblMonthTitle
            // 
            this.lblMonthTitle.AutoSize = true;
            this.lblMonthTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblMonthTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMonthTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblMonthTitle.Location = new System.Drawing.Point(0, 6);
            this.lblMonthTitle.Name = "lblMonthTitle";
            this.lblMonthTitle.Size = new System.Drawing.Size(277, 17);
            this.lblMonthTitle.TabIndex = 0;
            this.lblMonthTitle.Text = "THỐNG KÊ DOANH THU ĐÃ THU THEO THÁNG";
            this.lblMonthTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMonthYearTotal
            // 
            this.lblMonthYearTotal.AutoSize = true;
            this.lblMonthYearTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMonthYearTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblMonthYearTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblMonthYearTotal.Location = new System.Drawing.Point(751, 6);
            this.lblMonthYearTotal.Name = "lblMonthYearTotal";
            this.lblMonthYearTotal.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblMonthYearTotal.Size = new System.Drawing.Size(134, 15);
            this.lblMonthYearTotal.TabIndex = 1;
            this.lblMonthYearTotal.Text = "Tổng đã thu năm: 0 đ";
            this.lblMonthYearTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDashYear
            // 
            this.lblDashYear.AutoSize = true;
            this.lblDashYear.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDashYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDashYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDashYear.Location = new System.Drawing.Point(885, 6);
            this.lblDashYear.Name = "lblDashYear";
            this.lblDashYear.Padding = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblDashYear.Size = new System.Drawing.Size(39, 15);
            this.lblDashYear.TabIndex = 2;
            this.lblDashYear.Text = "Năm:";
            this.lblDashYear.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboDashYear
            // 
            this.cboDashYear.Dock = System.Windows.Forms.DockStyle.Right;
            this.cboDashYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDashYear.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.cboDashYear.FormattingEnabled = true;
            this.cboDashYear.Location = new System.Drawing.Point(924, 6);
            this.cboDashYear.Name = "cboDashYear";
            this.cboDashYear.Size = new System.Drawing.Size(84, 23);
            this.cboDashYear.TabIndex = 3;
            this.cboDashYear.SelectedIndexChanged += new System.EventHandler(this.cboDashYear_SelectedIndexChanged);
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 5;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpCards.Controls.Add(this.pnlCardSV, 0, 0);
            this.tlpCards.Controls.Add(this.pnlCardRoom, 1, 0);
            this.tlpCards.Controls.Add(this.pnlCardEmptyBed, 2, 0);
            this.tlpCards.Controls.Add(this.pnlCardFullRoom, 3, 0);
            this.tlpCards.Controls.Add(this.pnlCardRev, 4, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(0, 0);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.Padding = new System.Windows.Forms.Padding(0, 2, 0, 10);
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(1032, 86);
            this.tlpCards.TabIndex = 1;
            // 
            // pnlCardSV
            // 
            this.pnlCardSV.BackColor = System.Drawing.Color.White;
            this.pnlCardSV.Controls.Add(this.lblDashSVSub);
            this.pnlCardSV.Controls.Add(this.lblDashSVVal);
            this.pnlCardSV.Controls.Add(this.lblDashSVTitle);
            this.pnlCardSV.Controls.Add(this.pnlCardSVAccent);
            this.pnlCardSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSV.Location = new System.Drawing.Point(3, 2);
            this.pnlCardSV.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.pnlCardSV.Name = "pnlCardSV";
            this.pnlCardSV.Size = new System.Drawing.Size(200, 74);
            this.pnlCardSV.TabIndex = 0;
            // 
            // lblDashSVSub
            // 
            this.lblDashSVSub.AutoSize = true;
            this.lblDashSVSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblDashSVSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashSVSub.Location = new System.Drawing.Point(10, 52);
            this.lblDashSVSub.Name = "lblDashSVSub";
            this.lblDashSVSub.Size = new System.Drawing.Size(0, 12);
            this.lblDashSVSub.TabIndex = 0;
            // 
            // lblDashSVVal
            // 
            this.lblDashSVVal.AutoSize = true;
            this.lblDashSVVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblDashSVVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDashSVVal.Location = new System.Drawing.Point(10, 23);
            this.lblDashSVVal.Name = "lblDashSVVal";
            this.lblDashSVVal.Size = new System.Drawing.Size(22, 25);
            this.lblDashSVVal.TabIndex = 1;
            this.lblDashSVVal.Text = "0";
            // 
            // lblDashSVTitle
            // 
            this.lblDashSVTitle.AutoSize = true;
            this.lblDashSVTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F, System.Drawing.FontStyle.Bold);
            this.lblDashSVTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashSVTitle.Location = new System.Drawing.Point(10, 6);
            this.lblDashSVTitle.Name = "lblDashSVTitle";
            this.lblDashSVTitle.Size = new System.Drawing.Size(102, 13);
            this.lblDashSVTitle.TabIndex = 2;
            this.lblDashSVTitle.Text = "SV ĐANG LƯU TRÚ";
            // 
            // pnlCardSVAccent
            // 
            this.pnlCardSVAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.pnlCardSVAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCardSVAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCardSVAccent.Name = "pnlCardSVAccent";
            this.pnlCardSVAccent.Size = new System.Drawing.Size(4, 74);
            this.pnlCardSVAccent.TabIndex = 3;
            // 
            // pnlCardRoom
            // 
            this.pnlCardRoom.BackColor = System.Drawing.Color.White;
            this.pnlCardRoom.Controls.Add(this.lblDashRoomSub);
            this.pnlCardRoom.Controls.Add(this.lblDashRoomVal);
            this.pnlCardRoom.Controls.Add(this.lblDashRoomCardTitle);
            this.pnlCardRoom.Controls.Add(this.pnlCardRoomAccent);
            this.pnlCardRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardRoom.Location = new System.Drawing.Point(209, 2);
            this.pnlCardRoom.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.pnlCardRoom.Name = "pnlCardRoom";
            this.pnlCardRoom.Size = new System.Drawing.Size(200, 74);
            this.pnlCardRoom.TabIndex = 1;
            // 
            // lblDashRoomSub
            // 
            this.lblDashRoomSub.AutoSize = true;
            this.lblDashRoomSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblDashRoomSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashRoomSub.Location = new System.Drawing.Point(10, 52);
            this.lblDashRoomSub.Name = "lblDashRoomSub";
            this.lblDashRoomSub.Size = new System.Drawing.Size(0, 12);
            this.lblDashRoomSub.TabIndex = 0;
            // 
            // lblDashRoomVal
            // 
            this.lblDashRoomVal.AutoSize = true;
            this.lblDashRoomVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblDashRoomVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDashRoomVal.Location = new System.Drawing.Point(10, 23);
            this.lblDashRoomVal.Name = "lblDashRoomVal";
            this.lblDashRoomVal.Size = new System.Drawing.Size(22, 25);
            this.lblDashRoomVal.TabIndex = 1;
            this.lblDashRoomVal.Text = "0";
            // 
            // lblDashRoomCardTitle
            // 
            this.lblDashRoomCardTitle.AutoSize = true;
            this.lblDashRoomCardTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F, System.Drawing.FontStyle.Bold);
            this.lblDashRoomCardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashRoomCardTitle.Location = new System.Drawing.Point(10, 6);
            this.lblDashRoomCardTitle.Name = "lblDashRoomCardTitle";
            this.lblDashRoomCardTitle.Size = new System.Drawing.Size(95, 13);
            this.lblDashRoomCardTitle.TabIndex = 2;
            this.lblDashRoomCardTitle.Text = "TỔNG SỐ PHÒNG";
            // 
            // pnlCardRoomAccent
            // 
            this.pnlCardRoomAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.pnlCardRoomAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCardRoomAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCardRoomAccent.Name = "pnlCardRoomAccent";
            this.pnlCardRoomAccent.Size = new System.Drawing.Size(4, 74);
            this.pnlCardRoomAccent.TabIndex = 3;
            // 
            // pnlCardEmptyBed
            // 
            this.pnlCardEmptyBed.BackColor = System.Drawing.Color.White;
            this.pnlCardEmptyBed.Controls.Add(this.lblDashEmptyBedSub);
            this.pnlCardEmptyBed.Controls.Add(this.lblDashEmptyBedVal);
            this.pnlCardEmptyBed.Controls.Add(this.lblDashEmptyBedTitle);
            this.pnlCardEmptyBed.Controls.Add(this.pnlCardEmptyBedAccent);
            this.pnlCardEmptyBed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardEmptyBed.Location = new System.Drawing.Point(415, 2);
            this.pnlCardEmptyBed.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.pnlCardEmptyBed.Name = "pnlCardEmptyBed";
            this.pnlCardEmptyBed.Size = new System.Drawing.Size(200, 74);
            this.pnlCardEmptyBed.TabIndex = 2;
            // 
            // lblDashEmptyBedSub
            // 
            this.lblDashEmptyBedSub.AutoSize = true;
            this.lblDashEmptyBedSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblDashEmptyBedSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashEmptyBedSub.Location = new System.Drawing.Point(10, 52);
            this.lblDashEmptyBedSub.Name = "lblDashEmptyBedSub";
            this.lblDashEmptyBedSub.Size = new System.Drawing.Size(0, 12);
            this.lblDashEmptyBedSub.TabIndex = 0;
            // 
            // lblDashEmptyBedVal
            // 
            this.lblDashEmptyBedVal.AutoSize = true;
            this.lblDashEmptyBedVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblDashEmptyBedVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDashEmptyBedVal.Location = new System.Drawing.Point(10, 23);
            this.lblDashEmptyBedVal.Name = "lblDashEmptyBedVal";
            this.lblDashEmptyBedVal.Size = new System.Drawing.Size(22, 25);
            this.lblDashEmptyBedVal.TabIndex = 1;
            this.lblDashEmptyBedVal.Text = "0";
            // 
            // lblDashEmptyBedTitle
            // 
            this.lblDashEmptyBedTitle.AutoSize = true;
            this.lblDashEmptyBedTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F, System.Drawing.FontStyle.Bold);
            this.lblDashEmptyBedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashEmptyBedTitle.Location = new System.Drawing.Point(10, 6);
            this.lblDashEmptyBedTitle.Name = "lblDashEmptyBedTitle";
            this.lblDashEmptyBedTitle.Size = new System.Drawing.Size(107, 13);
            this.lblDashEmptyBedTitle.TabIndex = 2;
            this.lblDashEmptyBedTitle.Text = "SỐ GIƯỜNG TRỐNG";
            // 
            // pnlCardEmptyBedAccent
            // 
            this.pnlCardEmptyBedAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.pnlCardEmptyBedAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCardEmptyBedAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCardEmptyBedAccent.Name = "pnlCardEmptyBedAccent";
            this.pnlCardEmptyBedAccent.Size = new System.Drawing.Size(4, 74);
            this.pnlCardEmptyBedAccent.TabIndex = 3;
            // 
            // pnlCardFullRoom
            // 
            this.pnlCardFullRoom.BackColor = System.Drawing.Color.White;
            this.pnlCardFullRoom.Controls.Add(this.lblDashFullRoomSub);
            this.pnlCardFullRoom.Controls.Add(this.lblDashFullRoomVal);
            this.pnlCardFullRoom.Controls.Add(this.lblDashFullRoomTitle);
            this.pnlCardFullRoom.Controls.Add(this.pnlCardFullRoomAccent);
            this.pnlCardFullRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardFullRoom.Location = new System.Drawing.Point(621, 2);
            this.pnlCardFullRoom.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.pnlCardFullRoom.Name = "pnlCardFullRoom";
            this.pnlCardFullRoom.Size = new System.Drawing.Size(200, 74);
            this.pnlCardFullRoom.TabIndex = 3;
            // 
            // lblDashFullRoomSub
            // 
            this.lblDashFullRoomSub.AutoSize = true;
            this.lblDashFullRoomSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblDashFullRoomSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashFullRoomSub.Location = new System.Drawing.Point(10, 52);
            this.lblDashFullRoomSub.Name = "lblDashFullRoomSub";
            this.lblDashFullRoomSub.Size = new System.Drawing.Size(0, 12);
            this.lblDashFullRoomSub.TabIndex = 0;
            // 
            // lblDashFullRoomVal
            // 
            this.lblDashFullRoomVal.AutoSize = true;
            this.lblDashFullRoomVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblDashFullRoomVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDashFullRoomVal.Location = new System.Drawing.Point(10, 23);
            this.lblDashFullRoomVal.Name = "lblDashFullRoomVal";
            this.lblDashFullRoomVal.Size = new System.Drawing.Size(22, 25);
            this.lblDashFullRoomVal.TabIndex = 1;
            this.lblDashFullRoomVal.Text = "0";
            // 
            // lblDashFullRoomTitle
            // 
            this.lblDashFullRoomTitle.AutoSize = true;
            this.lblDashFullRoomTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F, System.Drawing.FontStyle.Bold);
            this.lblDashFullRoomTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashFullRoomTitle.Location = new System.Drawing.Point(10, 6);
            this.lblDashFullRoomTitle.Name = "lblDashFullRoomTitle";
            this.lblDashFullRoomTitle.Size = new System.Drawing.Size(87, 13);
            this.lblDashFullRoomTitle.TabIndex = 2;
            this.lblDashFullRoomTitle.Text = "PHÒNG ĐÃ ĐẦY";
            // 
            // pnlCardFullRoomAccent
            // 
            this.pnlCardFullRoomAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(92)))), ((int)(((byte)(246)))));
            this.pnlCardFullRoomAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCardFullRoomAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCardFullRoomAccent.Name = "pnlCardFullRoomAccent";
            this.pnlCardFullRoomAccent.Size = new System.Drawing.Size(4, 74);
            this.pnlCardFullRoomAccent.TabIndex = 3;
            // 
            // pnlCardRev
            // 
            this.pnlCardRev.BackColor = System.Drawing.Color.White;
            this.pnlCardRev.Controls.Add(this.lblDashRevSub);
            this.pnlCardRev.Controls.Add(this.lblDashRevVal);
            this.pnlCardRev.Controls.Add(this.lblDashRevTitle);
            this.pnlCardRev.Controls.Add(this.pnlCardRevAccent);
            this.pnlCardRev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardRev.Location = new System.Drawing.Point(827, 2);
            this.pnlCardRev.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.pnlCardRev.Name = "pnlCardRev";
            this.pnlCardRev.Size = new System.Drawing.Size(202, 74);
            this.pnlCardRev.TabIndex = 4;
            // 
            // lblDashRevSub
            // 
            this.lblDashRevSub.AutoSize = true;
            this.lblDashRevSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblDashRevSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashRevSub.Location = new System.Drawing.Point(10, 52);
            this.lblDashRevSub.Name = "lblDashRevSub";
            this.lblDashRevSub.Size = new System.Drawing.Size(0, 12);
            this.lblDashRevSub.TabIndex = 0;
            // 
            // lblDashRevVal
            // 
            this.lblDashRevVal.AutoSize = true;
            this.lblDashRevVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblDashRevVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDashRevVal.Location = new System.Drawing.Point(10, 23);
            this.lblDashRevVal.Name = "lblDashRevVal";
            this.lblDashRevVal.Size = new System.Drawing.Size(22, 25);
            this.lblDashRevVal.TabIndex = 1;
            this.lblDashRevVal.Text = "0";
            // 
            // lblDashRevTitle
            // 
            this.lblDashRevTitle.AutoSize = true;
            this.lblDashRevTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7.75F, System.Drawing.FontStyle.Bold);
            this.lblDashRevTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDashRevTitle.Location = new System.Drawing.Point(10, 6);
            this.lblDashRevTitle.Name = "lblDashRevTitle";
            this.lblDashRevTitle.Size = new System.Drawing.Size(104, 13);
            this.lblDashRevTitle.TabIndex = 2;
            this.lblDashRevTitle.Text = "TỔNG DOANH THU";
            // 
            // pnlCardRevAccent
            // 
            this.pnlCardRevAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.pnlCardRevAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCardRevAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCardRevAccent.Name = "pnlCardRevAccent";
            this.pnlCardRevAccent.Size = new System.Drawing.Size(4, 74);
            this.pnlCardRevAccent.TabIndex = 3;
            // 
            // UCThongKe
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.pnlPageDashboard);
            this.Controls.Add(this.pnlTopNav);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UCThongKe";
            this.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.Size = new System.Drawing.Size(1060, 740);
            this.Load += new System.EventHandler(this.UCThongKe_Load);
            this.pnlTopNav.ResumeLayout(false);
            this.pnlTopNav.PerformLayout();
            this.pnlPageDashboard.ResumeLayout(false);
            this.pnlDashMonthBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDashRevMonth)).EndInit();
            this.pnlMonthHeader.ResumeLayout(false);
            this.pnlMonthHeader.PerformLayout();
            this.tlpCards.ResumeLayout(false);
            this.pnlCardSV.ResumeLayout(false);
            this.pnlCardSV.PerformLayout();
            this.pnlCardRoom.ResumeLayout(false);
            this.pnlCardRoom.PerformLayout();
            this.pnlCardEmptyBed.ResumeLayout(false);
            this.pnlCardEmptyBed.PerformLayout();
            this.pnlCardFullRoom.ResumeLayout(false);
            this.pnlCardFullRoom.PerformLayout();
            this.pnlCardRev.ResumeLayout(false);
            this.pnlCardRev.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopNav;
        private System.Windows.Forms.Label lblDashHeader;
        private System.Windows.Forms.Button btnRefreshAll;
        private System.Windows.Forms.Panel pnlPageDashboard;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCardSV;
        private System.Windows.Forms.Panel pnlCardSVAccent;
        private System.Windows.Forms.Label lblDashSVTitle;
        private System.Windows.Forms.Label lblDashSVVal;
        private System.Windows.Forms.Label lblDashSVSub;
        private System.Windows.Forms.Panel pnlCardRoom;
        private System.Windows.Forms.Panel pnlCardRoomAccent;
        private System.Windows.Forms.Label lblDashRoomCardTitle;
        private System.Windows.Forms.Label lblDashRoomVal;
        private System.Windows.Forms.Label lblDashRoomSub;
        private System.Windows.Forms.Panel pnlCardEmptyBed;
        private System.Windows.Forms.Panel pnlCardEmptyBedAccent;
        private System.Windows.Forms.Label lblDashEmptyBedTitle;
        private System.Windows.Forms.Label lblDashEmptyBedVal;
        private System.Windows.Forms.Label lblDashEmptyBedSub;
        private System.Windows.Forms.Panel pnlCardFullRoom;
        private System.Windows.Forms.Panel pnlCardFullRoomAccent;
        private System.Windows.Forms.Label lblDashFullRoomTitle;
        private System.Windows.Forms.Label lblDashFullRoomVal;
        private System.Windows.Forms.Label lblDashFullRoomSub;
        private System.Windows.Forms.Panel pnlCardRev;
        private System.Windows.Forms.Panel pnlCardRevAccent;
        private System.Windows.Forms.Label lblDashRevTitle;
        private System.Windows.Forms.Label lblDashRevVal;
        private System.Windows.Forms.Label lblDashRevSub;
        private System.Windows.Forms.Panel pnlDashMonthBox;
        private System.Windows.Forms.Panel pnlMonthHeader;
        private System.Windows.Forms.Label lblMonthTitle;
        private System.Windows.Forms.Label lblMonthYearTotal;
        private System.Windows.Forms.Label lblDashYear;
        private System.Windows.Forms.ComboBox cboDashYear;
        private System.Windows.Forms.DataGridView dgvDashRevMonth;
    }
}
