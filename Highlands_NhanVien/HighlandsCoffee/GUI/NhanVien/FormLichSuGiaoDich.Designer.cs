namespace HighlandsBanHang.Forms
{
    partial class FormLichSuGiaoDich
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
            System.Windows.Forms.DataGridViewCellStyle dgvStyleRight = new System.Windows.Forms.DataGridViewCellStyle();
            dgvStyleRight.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.c1 = new System.Windows.Forms.Label();
            this.c2 = new System.Windows.Forms.Label();
            this.c3 = new System.Windows.Forms.Label();
            this.c4 = new System.Windows.Forms.Label();
            this.c5 = new System.Windows.Forms.Label();
            this.oTim = new HighlandsBanHang.Forms.OBo();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.cboPhuongThuc = new System.Windows.Forms.ComboBox();
            this.cboNguon = new System.Windows.Forms.ComboBox();
            this.chkCuaToi = new System.Windows.Forms.CheckBox();
            this.btnTim = new HighlandsBanHang.Forms.NutBam();
            this.pnlS1 = new System.Windows.Forms.Panel();
            this.pnlS1Cap = new System.Windows.Forms.Label();
            this.lblSoGd = new System.Windows.Forms.Label();
            this.pnlS2 = new System.Windows.Forms.Panel();
            this.pnlS2Cap = new System.Windows.Forms.Label();
            this.lblTongThu = new System.Windows.Forms.Label();
            this.pnlS3 = new System.Windows.Forms.Panel();
            this.pnlS3Cap = new System.Windows.Forms.Label();
            this.lblTienMat = new System.Windows.Forms.Label();
            this.pnlS4 = new System.Windows.Forms.Panel();
            this.pnlS4Cap = new System.Windows.Forms.Label();
            this.lblChuyenKhoan = new System.Windows.Forms.Label();
            this.dgvLs = new System.Windows.Forms.DataGridView();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNguon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.btnXem = new HighlandsBanHang.Forms.NutBam();
            this.btnInLai = new HighlandsBanHang.Forms.NutBam();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLs)).BeginInit();
            this.pnlLoc.SuspendLayout();
            this.oTim.SuspendLayout();
            this.pnlS1.SuspendLayout();
            this.pnlS2.SuspendLayout();
            this.pnlS3.SuspendLayout();
            this.pnlS4.SuspendLayout();
            this.dgvLs.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlLoc
            //
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlLoc.Location = new System.Drawing.Point(24, 16);
            this.pnlLoc.Size = new System.Drawing.Size(1070, 84);
            this.pnlLoc.TabIndex = 0;
            this.pnlLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoc.Controls.Add(this.c1);
            this.pnlLoc.Controls.Add(this.c2);
            this.pnlLoc.Controls.Add(this.c3);
            this.pnlLoc.Controls.Add(this.c4);
            this.pnlLoc.Controls.Add(this.c5);
            this.pnlLoc.Controls.Add(this.oTim);
            this.pnlLoc.Controls.Add(this.dtpTu);
            this.pnlLoc.Controls.Add(this.dtpDen);
            this.pnlLoc.Controls.Add(this.cboPhuongThuc);
            this.pnlLoc.Controls.Add(this.cboNguon);
            this.pnlLoc.Controls.Add(this.chkCuaToi);
            this.pnlLoc.Controls.Add(this.btnTim);
            //
            // c1
            //
            this.c1.Name = "c1";
            this.c1.AutoSize = false;
            this.c1.Location = new System.Drawing.Point(16, 8);
            this.c1.Size = new System.Drawing.Size(180, 16);
            this.c1.TabIndex = 0;
            this.c1.Text = "TÌM MÃ ĐƠN";
            this.c1.BackColor = System.Drawing.Color.Transparent;
            this.c1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c1.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c2
            //
            this.c2.Name = "c2";
            this.c2.AutoSize = false;
            this.c2.Location = new System.Drawing.Point(206, 8);
            this.c2.Size = new System.Drawing.Size(100, 16);
            this.c2.TabIndex = 0;
            this.c2.Text = "TỪ NGÀY";
            this.c2.BackColor = System.Drawing.Color.Transparent;
            this.c2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c2.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c3
            //
            this.c3.Name = "c3";
            this.c3.AutoSize = false;
            this.c3.Location = new System.Drawing.Point(342, 8);
            this.c3.Size = new System.Drawing.Size(100, 16);
            this.c3.TabIndex = 0;
            this.c3.Text = "ĐẾN NGÀY";
            this.c3.BackColor = System.Drawing.Color.Transparent;
            this.c3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c3.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c4
            //
            this.c4.Name = "c4";
            this.c4.AutoSize = false;
            this.c4.Location = new System.Drawing.Point(480, 8);
            this.c4.Size = new System.Drawing.Size(100, 16);
            this.c4.TabIndex = 0;
            this.c4.Text = "THANH TOÁN";
            this.c4.BackColor = System.Drawing.Color.Transparent;
            this.c4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c4.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // c5
            //
            this.c5.Name = "c5";
            this.c5.AutoSize = false;
            this.c5.Location = new System.Drawing.Point(600, 8);
            this.c5.Size = new System.Drawing.Size(100, 16);
            this.c5.TabIndex = 0;
            this.c5.Text = "NGUỒN";
            this.c5.BackColor = System.Drawing.Color.Transparent;
            this.c5.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.c5.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // oTim
            //
            this.oTim.Name = "oTim";
            this.oTim.Location = new System.Drawing.Point(16, 30);
            this.oTim.Size = new System.Drawing.Size(180, 40);
            this.oTim.TabIndex = 0;
            this.oTim.BackColor = System.Drawing.Color.White;
            this.oTim.Controls.Add(this.txtTim);
            //
            // txtTim
            //
            this.txtTim.Name = "txtTim";
            this.txtTim.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTim.Location = new System.Drawing.Point(12, 10);
            this.txtTim.Size = new System.Drawing.Size(156, 20);
            this.txtTim.MaxLength = 100;
            this.txtTim.TabIndex = 0;
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTim.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTim_KeyDown);
            //
            // dtpTu
            //
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.CustomFormat = "dd/MM/yyyy";
            this.dtpTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.Location = new System.Drawing.Point(206, 36);
            this.dtpTu.ShowCheckBox = true;
            this.dtpTu.Size = new System.Drawing.Size(128, 26);
            this.dtpTu.TabIndex = 1;
            //
            // dtpDen
            //
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.CustomFormat = "dd/MM/yyyy";
            this.dtpDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.Location = new System.Drawing.Point(342, 36);
            this.dtpDen.ShowCheckBox = true;
            this.dtpDen.Size = new System.Drawing.Size(128, 26);
            this.dtpDen.TabIndex = 2;
            //
            // cboPhuongThuc
            //
            this.cboPhuongThuc.Name = "cboPhuongThuc";
            this.cboPhuongThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhuongThuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPhuongThuc.Location = new System.Drawing.Point(480, 36);
            this.cboPhuongThuc.Size = new System.Drawing.Size(112, 28);
            this.cboPhuongThuc.TabIndex = 3;
            //
            // cboNguon
            //
            this.cboNguon.Name = "cboNguon";
            this.cboNguon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboNguon.Location = new System.Drawing.Point(600, 36);
            this.cboNguon.Size = new System.Drawing.Size(100, 28);
            this.cboNguon.TabIndex = 4;
            //
            // chkCuaToi
            //
            this.chkCuaToi.Name = "chkCuaToi";
            this.chkCuaToi.AutoSize = true;
            this.chkCuaToi.Location = new System.Drawing.Point(710, 40);
            this.chkCuaToi.Size = new System.Drawing.Size(140, 19);
            this.chkCuaToi.TabIndex = 5;
            this.chkCuaToi.Text = "Chỉ giao dịch của tôi";
            this.chkCuaToi.UseVisualStyleBackColor = true;
            this.chkCuaToi.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            //
            // btnTim
            //
            this.btnTim.Name = "btnTim";
            this.btnTim.Location = new System.Drawing.Point(870, 30);
            this.btnTim.Size = new System.Drawing.Size(90, 40);
            this.btnTim.TabIndex = 6;
            this.btnTim.Text = "Tra cứu";
            this.btnTim.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            //
            // pnlS1
            //
            this.pnlS1.Name = "pnlS1";
            this.pnlS1.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlS1.Location = new System.Drawing.Point(24, 112);
            this.pnlS1.Size = new System.Drawing.Size(228, 76);
            this.pnlS1.TabIndex = 1;
            this.pnlS1.Controls.Add(this.pnlS1Cap);
            this.pnlS1.Controls.Add(this.lblSoGd);
            //
            // pnlS1Cap
            //
            this.pnlS1Cap.Name = "pnlS1Cap";
            this.pnlS1Cap.AutoSize = false;
            this.pnlS1Cap.Location = new System.Drawing.Point(16, 12);
            this.pnlS1Cap.Size = new System.Drawing.Size(196, 16);
            this.pnlS1Cap.TabIndex = 0;
            this.pnlS1Cap.Text = "SỐ GIAO DỊCH";
            this.pnlS1Cap.BackColor = System.Drawing.Color.Transparent;
            this.pnlS1Cap.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.pnlS1Cap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblSoGd
            //
            this.lblSoGd.Name = "lblSoGd";
            this.lblSoGd.AutoSize = false;
            this.lblSoGd.Location = new System.Drawing.Point(16, 32);
            this.lblSoGd.Size = new System.Drawing.Size(200, 34);
            this.lblSoGd.TabIndex = 0;
            this.lblSoGd.Text = "0";
            this.lblSoGd.BackColor = System.Drawing.Color.Transparent;
            this.lblSoGd.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblSoGd.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // pnlS2
            //
            this.pnlS2.Name = "pnlS2";
            this.pnlS2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlS2.Location = new System.Drawing.Point(268, 112);
            this.pnlS2.Size = new System.Drawing.Size(228, 76);
            this.pnlS2.TabIndex = 2;
            this.pnlS2.Controls.Add(this.pnlS2Cap);
            this.pnlS2.Controls.Add(this.lblTongThu);
            //
            // pnlS2Cap
            //
            this.pnlS2Cap.Name = "pnlS2Cap";
            this.pnlS2Cap.AutoSize = false;
            this.pnlS2Cap.Location = new System.Drawing.Point(16, 12);
            this.pnlS2Cap.Size = new System.Drawing.Size(196, 16);
            this.pnlS2Cap.TabIndex = 0;
            this.pnlS2Cap.Text = "TỔNG THU";
            this.pnlS2Cap.BackColor = System.Drawing.Color.Transparent;
            this.pnlS2Cap.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.pnlS2Cap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblTongThu
            //
            this.lblTongThu.Name = "lblTongThu";
            this.lblTongThu.AutoSize = false;
            this.lblTongThu.Location = new System.Drawing.Point(16, 32);
            this.lblTongThu.Size = new System.Drawing.Size(200, 34);
            this.lblTongThu.TabIndex = 0;
            this.lblTongThu.Text = "0";
            this.lblTongThu.BackColor = System.Drawing.Color.Transparent;
            this.lblTongThu.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTongThu.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // pnlS3
            //
            this.pnlS3.Name = "pnlS3";
            this.pnlS3.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlS3.Location = new System.Drawing.Point(512, 112);
            this.pnlS3.Size = new System.Drawing.Size(228, 76);
            this.pnlS3.TabIndex = 3;
            this.pnlS3.Controls.Add(this.pnlS3Cap);
            this.pnlS3.Controls.Add(this.lblTienMat);
            //
            // pnlS3Cap
            //
            this.pnlS3Cap.Name = "pnlS3Cap";
            this.pnlS3Cap.AutoSize = false;
            this.pnlS3Cap.Location = new System.Drawing.Point(16, 12);
            this.pnlS3Cap.Size = new System.Drawing.Size(196, 16);
            this.pnlS3Cap.TabIndex = 0;
            this.pnlS3Cap.Text = "TIỀN MẶT";
            this.pnlS3Cap.BackColor = System.Drawing.Color.Transparent;
            this.pnlS3Cap.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.pnlS3Cap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblTienMat
            //
            this.lblTienMat.Name = "lblTienMat";
            this.lblTienMat.AutoSize = false;
            this.lblTienMat.Location = new System.Drawing.Point(16, 32);
            this.lblTienMat.Size = new System.Drawing.Size(200, 34);
            this.lblTienMat.TabIndex = 0;
            this.lblTienMat.Text = "0";
            this.lblTienMat.BackColor = System.Drawing.Color.Transparent;
            this.lblTienMat.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTienMat.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // pnlS4
            //
            this.pnlS4.Name = "pnlS4";
            this.pnlS4.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlS4.Location = new System.Drawing.Point(756, 112);
            this.pnlS4.Size = new System.Drawing.Size(228, 76);
            this.pnlS4.TabIndex = 4;
            this.pnlS4.Controls.Add(this.pnlS4Cap);
            this.pnlS4.Controls.Add(this.lblChuyenKhoan);
            //
            // pnlS4Cap
            //
            this.pnlS4Cap.Name = "pnlS4Cap";
            this.pnlS4Cap.AutoSize = false;
            this.pnlS4Cap.Location = new System.Drawing.Point(16, 12);
            this.pnlS4Cap.Size = new System.Drawing.Size(196, 16);
            this.pnlS4Cap.TabIndex = 0;
            this.pnlS4Cap.Text = "CHUYỂN KHOẢN";
            this.pnlS4Cap.BackColor = System.Drawing.Color.Transparent;
            this.pnlS4Cap.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.pnlS4Cap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            //
            // lblChuyenKhoan
            //
            this.lblChuyenKhoan.Name = "lblChuyenKhoan";
            this.lblChuyenKhoan.AutoSize = false;
            this.lblChuyenKhoan.Location = new System.Drawing.Point(16, 32);
            this.lblChuyenKhoan.Size = new System.Drawing.Size(200, 34);
            this.lblChuyenKhoan.TabIndex = 0;
            this.lblChuyenKhoan.Text = "0";
            this.lblChuyenKhoan.BackColor = System.Drawing.Color.Transparent;
            this.lblChuyenKhoan.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblChuyenKhoan.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            //
            // dgvLs
            //
            this.dgvLs.Name = "dgvLs";
            this.dgvLs.AllowUserToAddRows = false;
            this.dgvLs.AllowUserToDeleteRows = false;
            this.dgvLs.AllowUserToResizeRows = false;
            this.dgvLs.AllowUserToResizeColumns = false;
            this.dgvLs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLs.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvLs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLs.Location = new System.Drawing.Point(24, 204);
            this.dgvLs.MultiSelect = false;
            this.dgvLs.ReadOnly = true;
            this.dgvLs.RowHeadersVisible = false;
            this.dgvLs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLs.Size = new System.Drawing.Size(1070, 416);
            this.dgvLs.TabIndex = 7;
            this.dgvLs.ShowCellToolTips = false;
            this.dgvLs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colGio,
            this.colNguon,
            this.colPt,
            this.colNv,
            this.colTong,
            this.colKhach,
            this.colThoi,
            this.colGhi});
            this.dgvLs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLs_CellDoubleClick);
            this.dgvLs.SelectionChanged += new System.EventHandler(this.dgvLs_SelectionChanged);
            //
            // colMa
            //
            this.colMa.Name = "colMa";
            this.colMa.HeaderText = "Mã đơn";
            this.colMa.ReadOnly = true;
            this.colMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMa.Width = 80;
            //
            // colGio
            //
            this.colGio.Name = "colGio";
            this.colGio.HeaderText = "Giờ thu";
            this.colGio.ReadOnly = true;
            this.colGio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGio.Width = 134;
            //
            // colNguon
            //
            this.colNguon.Name = "colNguon";
            this.colNguon.HeaderText = "Nguồn";
            this.colNguon.ReadOnly = true;
            this.colNguon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNguon.Width = 90;
            //
            // colPt
            //
            this.colPt.Name = "colPt";
            this.colPt.HeaderText = "Phương thức";
            this.colPt.ReadOnly = true;
            this.colPt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPt.Width = 110;
            //
            // colNv
            //
            this.colNv.Name = "colNv";
            this.colNv.HeaderText = "NV thu";
            this.colNv.ReadOnly = true;
            this.colNv.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNv.Width = 130;
            //
            // colTong
            //
            this.colTong.Name = "colTong";
            this.colTong.HeaderText = "Tổng tiền";
            this.colTong.ReadOnly = true;
            this.colTong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTong.Width = 120;
            this.colTong.DefaultCellStyle = dgvStyleRight;
            //
            // colKhach
            //
            this.colKhach.Name = "colKhach";
            this.colKhach.HeaderText = "Khách đưa";
            this.colKhach.ReadOnly = true;
            this.colKhach.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colKhach.Width = 100;
            this.colKhach.DefaultCellStyle = dgvStyleRight;
            //
            // colThoi
            //
            this.colThoi.Name = "colThoi";
            this.colThoi.HeaderText = "Tiền thừa";
            this.colThoi.ReadOnly = true;
            this.colThoi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colThoi.Width = 90;
            this.colThoi.DefaultCellStyle = dgvStyleRight;
            //
            // colGhi
            //
            this.colGhi.Name = "colGhi";
            this.colGhi.HeaderText = "Khách hàng";
            this.colGhi.ReadOnly = true;
            this.colGhi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGhi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colGhi.MinimumWidth = 100;
            //
            // lblGhiChu
            //
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.AutoSize = false;
            this.lblGhiChu.Location = new System.Drawing.Point(24, 634);
            this.lblGhiChu.Size = new System.Drawing.Size(440, 36);
            this.lblGhiChu.TabIndex = 0;
            this.lblGhiChu.Text = "";
            this.lblGhiChu.BackColor = System.Drawing.Color.Transparent;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // btnXem
            //
            this.btnXem.Name = "btnXem";
            this.btnXem.Location = new System.Drawing.Point(776, 632);
            this.btnXem.Size = new System.Drawing.Size(140, 42);
            this.btnXem.TabIndex = 8;
            this.btnXem.Text = "Xem chi tiết";
            this.btnXem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            //
            // btnInLai
            //
            this.btnInLai.Name = "btnInLai";
            this.btnInLai.Location = new System.Drawing.Point(924, 632);
            this.btnInLai.Size = new System.Drawing.Size(170, 42);
            this.btnInLai.TabIndex = 9;
            this.btnInLai.Text = "In lại hóa đơn";
            this.btnInLai.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnInLai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInLai.Click += new System.EventHandler(this.btnInLai_Click);
            //
            // FormLichSuGiaoDich
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1118, 704);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormLichSuGiaoDich";
            this.Text = "Lịch sử giao dịch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.pnlS1);
            this.Controls.Add(this.pnlS2);
            this.Controls.Add(this.pnlS3);
            this.Controls.Add(this.pnlS4);
            this.Controls.Add(this.dgvLs);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.btnInLai);
            this.Load += new System.EventHandler(this.FormLichSuGiaoDich_Load);
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.oTim.ResumeLayout(false);
            this.oTim.PerformLayout();
            this.pnlS1.ResumeLayout(false);
            this.pnlS1.PerformLayout();
            this.pnlS2.ResumeLayout(false);
            this.pnlS2.PerformLayout();
            this.pnlS3.ResumeLayout(false);
            this.pnlS3.PerformLayout();
            this.pnlS4.ResumeLayout(false);
            this.pnlS4.PerformLayout();
            this.dgvLs.ResumeLayout(false);
            this.dgvLs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label c1;
        private System.Windows.Forms.Label c2;
        private System.Windows.Forms.Label c3;
        private System.Windows.Forms.Label c4;
        private System.Windows.Forms.Label c5;
        private OBo oTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.ComboBox cboPhuongThuc;
        private System.Windows.Forms.ComboBox cboNguon;
        private System.Windows.Forms.CheckBox chkCuaToi;
        private NutBam btnTim;
        private System.Windows.Forms.Panel pnlS1;
        private System.Windows.Forms.Label pnlS1Cap;
        private System.Windows.Forms.Label lblSoGd;
        private System.Windows.Forms.Panel pnlS2;
        private System.Windows.Forms.Label pnlS2Cap;
        private System.Windows.Forms.Label lblTongThu;
        private System.Windows.Forms.Panel pnlS3;
        private System.Windows.Forms.Label pnlS3Cap;
        private System.Windows.Forms.Label lblTienMat;
        private System.Windows.Forms.Panel pnlS4;
        private System.Windows.Forms.Label pnlS4Cap;
        private System.Windows.Forms.Label lblChuyenKhoan;
        private System.Windows.Forms.DataGridView dgvLs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNguon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhi;
        private System.Windows.Forms.Label lblGhiChu;
        private NutBam btnXem;
        private NutBam btnInLai;
    }
}
