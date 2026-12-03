namespace HighlandsBanHang.Forms
{
    partial class FormDonOnline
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dgvStyleRight = new System.Windows.Forms.DataGridViewCellStyle();
            dgvStyleRight.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.btnLocTatCa = new HighlandsBanHang.Forms.NutBam();
            this.btnLocCho = new HighlandsBanHang.Forms.NutBam();
            this.btnLocDaXn = new HighlandsBanHang.Forms.NutBam();
            this.btnLocHoanThanh = new HighlandsBanHang.Forms.NutBam();
            this.btnLocHuy = new HighlandsBanHang.Forms.NutBam();
            this.dgvDon = new System.Windows.Forms.DataGridView();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDem = new System.Windows.Forms.Label();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblMa = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblKhach = new System.Windows.Forms.Label();
            this.dgvDong = new System.Windows.Forms.DataGridView();
            this.colMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTamTinhNhan = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblGiamNhan = new System.Windows.Forms.Label();
            this.lblGiam = new System.Windows.Forms.Label();
            this.lblTongNhan = new System.Windows.Forms.Label();
            this.lblTong = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.btnHuyDon = new HighlandsBanHang.Forms.NutBam();
            this.btnInLai = new HighlandsBanHang.Forms.NutBam();
            this.btnXacNhan = new HighlandsBanHang.Forms.NutBam();
            this.btnHoanThanh = new HighlandsBanHang.Forms.NutBam();
            this.lblTrong = new System.Windows.Forms.Label();
            this.tmrLam = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDong)).BeginInit();
            this.pnlDanhSach.SuspendLayout();
            this.dgvDon.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            this.dgvDong.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlDanhSach
            //
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDanhSach.Location = new System.Drawing.Point(24, 16);
            this.pnlDanhSach.Size = new System.Drawing.Size(530, 672);
            this.pnlDanhSach.TabIndex = 0;
            this.pnlDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlDanhSach.Controls.Add(this.btnLocTatCa);
            this.pnlDanhSach.Controls.Add(this.btnLocCho);
            this.pnlDanhSach.Controls.Add(this.btnLocDaXn);
            this.pnlDanhSach.Controls.Add(this.btnLocHoanThanh);
            this.pnlDanhSach.Controls.Add(this.btnLocHuy);
            this.pnlDanhSach.Controls.Add(this.dgvDon);
            this.pnlDanhSach.Controls.Add(this.lblDem);
            //
            // btnLocTatCa
            //
            this.btnLocTatCa.Name = "btnLocTatCa";
            this.btnLocTatCa.Kieu = HighlandsBanHang.Forms.KieuNut.Pill;
            this.btnLocTatCa.Location = new System.Drawing.Point(16, 14);
            this.btnLocTatCa.Size = new System.Drawing.Size(58, 36);
            this.btnLocTatCa.TabIndex = 0;
            this.btnLocTatCa.Text = "Tất cả";
            this.btnLocTatCa.Click += new System.EventHandler(this.btnLoc_Click);
            //
            // btnLocCho
            //
            this.btnLocCho.Name = "btnLocCho";
            this.btnLocCho.Kieu = HighlandsBanHang.Forms.KieuNut.Pill;
            this.btnLocCho.Location = new System.Drawing.Point(82, 14);
            this.btnLocCho.Size = new System.Drawing.Size(108, 36);
            this.btnLocCho.TabIndex = 1;
            this.btnLocCho.Text = "Chờ xác nhận";
            this.btnLocCho.Click += new System.EventHandler(this.btnLoc_Click);
            //
            // btnLocDaXn
            //
            this.btnLocDaXn.Name = "btnLocDaXn";
            this.btnLocDaXn.Kieu = HighlandsBanHang.Forms.KieuNut.Pill;
            this.btnLocDaXn.Location = new System.Drawing.Point(198, 14);
            this.btnLocDaXn.Size = new System.Drawing.Size(102, 36);
            this.btnLocDaXn.TabIndex = 2;
            this.btnLocDaXn.Text = "Đã xác nhận";
            this.btnLocDaXn.Click += new System.EventHandler(this.btnLoc_Click);
            //
            // btnLocHoanThanh
            //
            this.btnLocHoanThanh.Name = "btnLocHoanThanh";
            this.btnLocHoanThanh.Kieu = HighlandsBanHang.Forms.KieuNut.Pill;
            this.btnLocHoanThanh.Location = new System.Drawing.Point(308, 14);
            this.btnLocHoanThanh.Size = new System.Drawing.Size(98, 36);
            this.btnLocHoanThanh.TabIndex = 3;
            this.btnLocHoanThanh.Text = "Hoàn thành";
            this.btnLocHoanThanh.Click += new System.EventHandler(this.btnLoc_Click);
            //
            // btnLocHuy
            //
            this.btnLocHuy.Name = "btnLocHuy";
            this.btnLocHuy.Kieu = HighlandsBanHang.Forms.KieuNut.Pill;
            this.btnLocHuy.Location = new System.Drawing.Point(414, 14);
            this.btnLocHuy.Size = new System.Drawing.Size(100, 36);
            this.btnLocHuy.TabIndex = 4;
            this.btnLocHuy.Text = "Đã hủy";
            this.btnLocHuy.Click += new System.EventHandler(this.btnLoc_Click);
            //
            // dgvDon
            //
            this.dgvDon.Name = "dgvDon";
            this.dgvDon.AllowUserToAddRows = false;
            this.dgvDon.AllowUserToDeleteRows = false;
            this.dgvDon.AllowUserToResizeRows = false;
            this.dgvDon.AllowUserToResizeColumns = false;
            this.dgvDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDon.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDon.Location = new System.Drawing.Point(16, 62);
            this.dgvDon.MultiSelect = false;
            this.dgvDon.ReadOnly = true;
            this.dgvDon.RowHeadersVisible = false;
            this.dgvDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDon.Size = new System.Drawing.Size(498, 560);
            this.dgvDon.TabIndex = 5;
            this.dgvDon.ShowCellToolTips = false;
            this.dgvDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colThoiGian,
            this.colKhach,
            this.colTong,
            this.colTrangThai});
            this.dgvDon.SelectionChanged += new System.EventHandler(this.dgvDon_SelectionChanged);
            //
            // colMa
            //
            this.colMa.Name = "colMa";
            this.colMa.HeaderText = "Mã";
            this.colMa.ReadOnly = true;
            this.colMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMa.Width = 66;
            //
            // colThoiGian
            //
            this.colThoiGian.Name = "colThoiGian";
            this.colThoiGian.HeaderText = "Giờ đặt";
            this.colThoiGian.ReadOnly = true;
            this.colThoiGian.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colThoiGian.Width = 104;
            //
            // colKhach
            //
            this.colKhach.Name = "colKhach";
            this.colKhach.HeaderText = "Khách hàng";
            this.colKhach.ReadOnly = true;
            this.colKhach.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colKhach.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colKhach.MinimumWidth = 120;
            //
            // colTong
            //
            this.colTong.Name = "colTong";
            this.colTong.HeaderText = "Tổng tiền";
            this.colTong.ReadOnly = true;
            this.colTong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTong.Width = 100;
            this.colTong.DefaultCellStyle = dgvStyleRight;
            //
            // colTrangThai
            //
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTrangThai.Width = 120;
            //
            // lblDem
            //
            this.lblDem.Name = "lblDem";
            this.lblDem.AutoSize = false;
            this.lblDem.Location = new System.Drawing.Point(16, 632);
            this.lblDem.Size = new System.Drawing.Size(498, 24);
            this.lblDem.TabIndex = 0;
            this.lblDem.Text = "";
            this.lblDem.BackColor = System.Drawing.Color.Transparent;
            this.lblDem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDem.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblDem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // pnlChiTiet
            //
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlChiTiet.Location = new System.Drawing.Point(570, 16);
            this.pnlChiTiet.Size = new System.Drawing.Size(524, 672);
            this.pnlChiTiet.TabIndex = 1;
            this.pnlChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlChiTiet.Controls.Add(this.lblTrong);
            this.pnlChiTiet.Controls.Add(this.lblMa);
            this.pnlChiTiet.Controls.Add(this.lblTrangThai);
            this.pnlChiTiet.Controls.Add(this.lblKhach);
            this.pnlChiTiet.Controls.Add(this.dgvDong);
            this.pnlChiTiet.Controls.Add(this.lblTamTinhNhan);
            this.pnlChiTiet.Controls.Add(this.lblTamTinh);
            this.pnlChiTiet.Controls.Add(this.lblGiamNhan);
            this.pnlChiTiet.Controls.Add(this.lblGiam);
            this.pnlChiTiet.Controls.Add(this.lblTongNhan);
            this.pnlChiTiet.Controls.Add(this.lblTong);
            this.pnlChiTiet.Controls.Add(this.lblGhiChu);
            this.pnlChiTiet.Controls.Add(this.btnHuyDon);
            this.pnlChiTiet.Controls.Add(this.btnInLai);
            this.pnlChiTiet.Controls.Add(this.btnXacNhan);
            this.pnlChiTiet.Controls.Add(this.btnHoanThanh);
            //
            // lblMa
            //
            this.lblMa.Name = "lblMa";
            this.lblMa.AutoSize = false;
            this.lblMa.Location = new System.Drawing.Point(20, 16);
            this.lblMa.Size = new System.Drawing.Size(210, 32);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "";
            this.lblMa.BackColor = System.Drawing.Color.Transparent;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // lblTrangThai
            //
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.AutoSize = false;
            this.lblTrangThai.Location = new System.Drawing.Point(334, 20);
            this.lblTrangThai.Size = new System.Drawing.Size(170, 26);
            this.lblTrangThai.TabIndex = 0;
            this.lblTrangThai.Text = "";
            this.lblTrangThai.BackColor = System.Drawing.Color.Transparent;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblKhach
            //
            this.lblKhach.Name = "lblKhach";
            this.lblKhach.AutoSize = false;
            this.lblKhach.Location = new System.Drawing.Point(20, 58);
            this.lblKhach.Size = new System.Drawing.Size(484, 112);
            this.lblKhach.TabIndex = 0;
            this.lblKhach.Text = "";
            this.lblKhach.BackColor = System.Drawing.Color.Transparent;
            this.lblKhach.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKhach.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblKhach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            //
            // dgvDong
            //
            this.dgvDong.Name = "dgvDong";
            this.dgvDong.AllowUserToAddRows = false;
            this.dgvDong.AllowUserToDeleteRows = false;
            this.dgvDong.AllowUserToResizeRows = false;
            this.dgvDong.AllowUserToResizeColumns = false;
            this.dgvDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDong.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvDong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDong.Location = new System.Drawing.Point(20, 176);
            this.dgvDong.MultiSelect = false;
            this.dgvDong.ReadOnly = true;
            this.dgvDong.RowHeadersVisible = false;
            this.dgvDong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDong.Size = new System.Drawing.Size(484, 260);
            this.dgvDong.TabIndex = 1;
            this.dgvDong.ShowCellToolTips = false;
            this.dgvDong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMon,
            this.colSl,
            this.colTien});
            //
            // colMon
            //
            this.colMon.Name = "colMon";
            this.colMon.HeaderText = "Món";
            this.colMon.ReadOnly = true;
            this.colMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMon.MinimumWidth = 200;
            //
            // colSl
            //
            this.colSl.Name = "colSl";
            this.colSl.HeaderText = "SL";
            this.colSl.ReadOnly = true;
            this.colSl.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSl.Width = 44;
            this.colSl.DefaultCellStyle = dgvStyleRight;
            //
            // colTien
            //
            this.colTien.Name = "colTien";
            this.colTien.HeaderText = "Thành tiền";
            this.colTien.ReadOnly = true;
            this.colTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTien.Width = 110;
            this.colTien.DefaultCellStyle = dgvStyleRight;
            //
            // lblTamTinhNhan
            //
            this.lblTamTinhNhan.Name = "lblTamTinhNhan";
            this.lblTamTinhNhan.AutoSize = false;
            this.lblTamTinhNhan.Location = new System.Drawing.Point(280, 448);
            this.lblTamTinhNhan.Size = new System.Drawing.Size(110, 20);
            this.lblTamTinhNhan.TabIndex = 0;
            this.lblTamTinhNhan.Text = "Tạm tính";
            this.lblTamTinhNhan.BackColor = System.Drawing.Color.Transparent;
            this.lblTamTinhNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTamTinhNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTamTinhNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblTamTinh
            //
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.AutoSize = false;
            this.lblTamTinh.Location = new System.Drawing.Point(390, 448);
            this.lblTamTinh.Size = new System.Drawing.Size(114, 20);
            this.lblTamTinh.TabIndex = 0;
            this.lblTamTinh.Text = "0đ";
            this.lblTamTinh.BackColor = System.Drawing.Color.Transparent;
            this.lblTamTinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTamTinh.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTamTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblGiamNhan
            //
            this.lblGiamNhan.Name = "lblGiamNhan";
            this.lblGiamNhan.AutoSize = false;
            this.lblGiamNhan.Location = new System.Drawing.Point(280, 472);
            this.lblGiamNhan.Size = new System.Drawing.Size(110, 20);
            this.lblGiamNhan.TabIndex = 0;
            this.lblGiamNhan.Text = "Giảm giá";
            this.lblGiamNhan.BackColor = System.Drawing.Color.Transparent;
            this.lblGiamNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGiamNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGiamNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblGiam
            //
            this.lblGiam.Name = "lblGiam";
            this.lblGiam.AutoSize = false;
            this.lblGiam.Location = new System.Drawing.Point(390, 472);
            this.lblGiam.Size = new System.Drawing.Size(114, 20);
            this.lblGiam.TabIndex = 0;
            this.lblGiam.Text = "0đ";
            this.lblGiam.BackColor = System.Drawing.Color.Transparent;
            this.lblGiam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGiam.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblGiam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblTongNhan
            //
            this.lblTongNhan.Name = "lblTongNhan";
            this.lblTongNhan.AutoSize = false;
            this.lblTongNhan.Location = new System.Drawing.Point(20, 508);
            this.lblTongNhan.Size = new System.Drawing.Size(138, 30);
            this.lblTongNhan.TabIndex = 0;
            this.lblTongNhan.Text = "TỔNG CỘNG";
            this.lblTongNhan.BackColor = System.Drawing.Color.Transparent;
            this.lblTongNhan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongNhan.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTongNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTongNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // lblTong
            //
            this.lblTong.Name = "lblTong";
            this.lblTong.AutoSize = false;
            this.lblTong.Location = new System.Drawing.Point(260, 504);
            this.lblTong.Size = new System.Drawing.Size(244, 36);
            this.lblTong.TabIndex = 0;
            this.lblTong.Text = "0đ";
            this.lblTong.BackColor = System.Drawing.Color.Transparent;
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblGhiChu
            //
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.AutoSize = false;
            this.lblGhiChu.Location = new System.Drawing.Point(20, 550);
            this.lblGhiChu.Size = new System.Drawing.Size(484, 44);
            this.lblGhiChu.TabIndex = 0;
            this.lblGhiChu.Text = "";
            this.lblGhiChu.BackColor = System.Drawing.Color.Transparent;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            //
            // btnHuyDon
            //
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Location = new System.Drawing.Point(20, 610);
            this.btnHuyDon.Size = new System.Drawing.Size(120, 46);
            this.btnHuyDon.TabIndex = 2;
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.Kieu = HighlandsBanHang.Forms.KieuNut.Nguy;
            this.btnHuyDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuyDon.Click += new System.EventHandler(this.btnHuyDon_Click);
            //
            // btnInLai
            //
            this.btnInLai.Name = "btnInLai";
            this.btnInLai.Location = new System.Drawing.Point(20, 610);
            this.btnInLai.Size = new System.Drawing.Size(160, 46);
            this.btnInLai.TabIndex = 3;
            this.btnInLai.Text = "In lại hóa đơn";
            this.btnInLai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnInLai.Click += new System.EventHandler(this.btnInLai_Click);
            //
            // btnXacNhan
            //
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Location = new System.Drawing.Point(150, 610);
            this.btnXacNhan.Size = new System.Drawing.Size(354, 46);
            this.btnXacNhan.TabIndex = 4;
            this.btnXacNhan.Text = "Xác nhận đơn";
            this.btnXacNhan.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnXacNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            //
            // btnHoanThanh
            //
            this.btnHoanThanh.Name = "btnHoanThanh";
            this.btnHoanThanh.Location = new System.Drawing.Point(150, 610);
            this.btnHoanThanh.Size = new System.Drawing.Size(354, 46);
            this.btnHoanThanh.TabIndex = 5;
            this.btnHoanThanh.Text = "Thu tiền & hoàn thành";
            this.btnHoanThanh.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnHoanThanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHoanThanh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHoanThanh.Click += new System.EventHandler(this.btnHoanThanh_Click);
            //
            // lblTrong
            //
            this.lblTrong.Name = "lblTrong";
            this.lblTrong.AutoSize = false;
            this.lblTrong.Location = new System.Drawing.Point(0, 0);
            this.lblTrong.Size = new System.Drawing.Size(524, 672);
            this.lblTrong.TabIndex = 0;
            this.lblTrong.Text = "Chọn một đơn ở bên trái để xem chi tiết";
            this.lblTrong.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTrong.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTrong.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTrong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrong.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // tmrLam
            //
            this.tmrLam.Interval = 6000;
            this.tmrLam.Tick += new System.EventHandler(this.tmrLam_Tick);
            //
            // FormDonOnline
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1118, 704);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormDonOnline";
            this.Text = "Đơn online";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlChiTiet);
            this.Load += new System.EventHandler(this.FormDonOnline_Load);
            this.VisibleChanged += new System.EventHandler(this.FormDonOnline_VisibleChanged);
            this.pnlDanhSach.ResumeLayout(false);
            this.pnlDanhSach.PerformLayout();
            this.dgvDon.ResumeLayout(false);
            this.dgvDon.PerformLayout();
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            this.dgvDong.ResumeLayout(false);
            this.dgvDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDanhSach;
        private NutBam btnLocTatCa;
        private NutBam btnLocCho;
        private NutBam btnLocDaXn;
        private NutBam btnLocHoanThanh;
        private NutBam btnLocHuy;
        private System.Windows.Forms.DataGridView dgvDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Label lblDem;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblKhach;
        private System.Windows.Forms.DataGridView dgvDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTien;
        private System.Windows.Forms.Label lblTamTinhNhan;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblGiamNhan;
        private System.Windows.Forms.Label lblGiam;
        private System.Windows.Forms.Label lblTongNhan;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Label lblGhiChu;
        private NutBam btnHuyDon;
        private NutBam btnInLai;
        private NutBam btnXacNhan;
        private NutBam btnHoanThanh;
        private System.Windows.Forms.Label lblTrong;
        private System.Windows.Forms.Timer tmrLam;
    }
}
