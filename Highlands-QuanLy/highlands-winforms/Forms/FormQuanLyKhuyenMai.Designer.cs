namespace HighlandsWinForms.Forms
{
    partial class FormQuanLyKhuyenMai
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
            System.Windows.Forms.DataGridViewCellStyle sty_dgv_Dau = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_dgv_O = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHd = new System.Windows.Forms.Panel();
            this.lnHd = new System.Windows.Forms.Panel();
            this.lblHdAnh = new System.Windows.Forms.Label();
            this.lblHdTen = new System.Windows.Forms.Label();
            this.lblHdMa = new System.Windows.Forms.Label();
            this.lblHdGiam = new System.Windows.Forms.Label();
            this.lblHdToiThieu = new System.Windows.Forms.Label();
            this.lblHdBatDau = new System.Windows.Forms.Label();
            this.lblHdKetThuc = new System.Windows.Forms.Label();
            this.lblHdTrangThai = new System.Windows.Forms.Label();
            this.lblHdThaoTac = new System.Windows.Forms.Label();
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle styTen = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styGiam = new System.Windows.Forms.DataGridViewCellStyle();
            this.tbThongBao = new HighlandsWinForms.Forms.ThanhThongBao();
            this.cardDau = new System.Windows.Forms.Panel();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.spcA = new System.Windows.Forms.Panel();
            this.cardTim = new System.Windows.Forms.Panel();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.spcB = new System.Windows.Forms.Panel();
            this.cardBang = new System.Windows.Forms.Panel();
            this.lblTrong = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colAnh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colToiThieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tmrTim = new System.Windows.Forms.Timer(this.components);
            this.cardDau.SuspendLayout();
            this.cardTim.SuspendLayout();
            this.cardBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            //
            // tbThongBao
            //
            this.tbThongBao.BackColor = System.Drawing.Color.Transparent;
            this.tbThongBao.Dock = System.Windows.Forms.DockStyle.Top;
            this.tbThongBao.Name = "tbThongBao";
            this.tbThongBao.Size = new System.Drawing.Size(1000, 52);
            this.tbThongBao.TabIndex = 0;
            this.tbThongBao.Visible = false;
            //
            // cardDau
            //
            this.cardDau.Controls.Add(this.btnThem);
            this.cardDau.Controls.Add(this.lblTieuDe);
            this.cardDau.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardDau.BackColor = System.Drawing.Color.White;
            this.cardDau.Name = "cardDau";
            this.cardDau.Size = new System.Drawing.Size(1000, 66);
            this.cardDau.TabIndex = 1;
            //
            // btnThem
            //
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThem.Location = new System.Drawing.Point(810, 14);
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnThem.FlatAppearance.BorderSize = 1;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(170, 38);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "+ Thêm khuyến mãi";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location = new System.Drawing.Point(20, 14);
            this.lblTieuDe.Size = new System.Drawing.Size(770, 38);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý Khuyến mãi";
            //
            // spcA
            //
            this.spcA.BackColor = System.Drawing.Color.Transparent;
            this.spcA.Dock = System.Windows.Forms.DockStyle.Top;
            this.spcA.Name = "spcA";
            this.spcA.Size = new System.Drawing.Size(1000, 14);
            this.spcA.TabIndex = 2;
            //
            // cardTim
            //
            this.cardTim.Controls.Add(this.txtTim);
            this.cardTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardTim.BackColor = System.Drawing.Color.White;
            this.cardTim.Name = "cardTim";
            this.cardTim.Size = new System.Drawing.Size(1000, 58);
            this.cardTim.TabIndex = 3;
            //
            // txtTim
            //
            this.txtTim.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTim.Location = new System.Drawing.Point(12, 14);
            this.txtTim.Name = "txtTim";
            this.txtTim.PlaceholderText = "Tìm kiếm khuyến mãi theo tên...";
            this.txtTim.Size = new System.Drawing.Size(976, 30);
            this.txtTim.TabIndex = 0;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            //
            // spcB
            //
            this.spcB.BackColor = System.Drawing.Color.Transparent;
            this.spcB.Dock = System.Windows.Forms.DockStyle.Top;
            this.spcB.Name = "spcB";
            this.spcB.Size = new System.Drawing.Size(1000, 14);
            this.spcB.TabIndex = 4;
            //
            // cardBang
            //
            this.cardBang.Controls.Add(this.lblTrong);
            this.cardBang.Controls.Add(this.dgv);
            this.cardBang.Controls.Add(this.pnlHd);
            this.cardBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBang.BackColor = System.Drawing.Color.White;
            this.cardBang.Name = "cardBang";
            this.cardBang.Padding = new System.Windows.Forms.Padding(1, 8, 1, 8);
            this.cardBang.TabIndex = 5;
            //
            // lblTrong
            //
            this.lblTrong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrong.BackColor = System.Drawing.Color.White;
            this.lblTrong.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTrong.Location = new System.Drawing.Point(2, 60);
            this.lblTrong.Name = "lblTrong";
            this.lblTrong.Size = new System.Drawing.Size(996, 64);
            this.lblTrong.TabIndex = 1;
            this.lblTrong.Text = "Chưa có khuyến mãi nào";
            this.lblTrong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrong.Visible = false;
            //
            // dgv
            //
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAnh, this.colTen, this.colMa, this.colGiam, this.colToiThieu,
            this.colBatDau, this.colKetThuc, this.colTrangThai, this.colThaoTac});
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Name = "dgv";
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            sty_dgv_Dau.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_dgv_Dau.BackColor = System.Drawing.Color.White;
            sty_dgv_Dau.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            sty_dgv_Dau.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            sty_dgv_Dau.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            sty_dgv_Dau.SelectionBackColor = System.Drawing.Color.White;
            sty_dgv_Dau.SelectionForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.dgv.ColumnHeadersDefaultCellStyle = sty_dgv_Dau;
            this.dgv.ColumnHeadersHeight = 42;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            sty_dgv_O.BackColor = System.Drawing.Color.White;
            sty_dgv_O.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_dgv_O.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_dgv_O.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            sty_dgv_O.SelectionBackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            sty_dgv_O.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgv.DefaultCellStyle = sty_dgv_O;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.GridColor = System.Drawing.Color.FromArgb(236, 238, 241);
            this.dgv.MultiSelect = false;
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.RowTemplate.Height = 64;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.ColumnHeadersVisible = false;
            //
            // pnlHd
            //
            this.pnlHd.BackColor = System.Drawing.Color.White;
            this.pnlHd.Controls.Add(this.lblHdAnh);
            this.pnlHd.Controls.Add(this.lblHdTen);
            this.pnlHd.Controls.Add(this.lblHdMa);
            this.pnlHd.Controls.Add(this.lblHdGiam);
            this.pnlHd.Controls.Add(this.lblHdToiThieu);
            this.pnlHd.Controls.Add(this.lblHdBatDau);
            this.pnlHd.Controls.Add(this.lblHdKetThuc);
            this.pnlHd.Controls.Add(this.lblHdTrangThai);
            this.pnlHd.Controls.Add(this.lblHdThaoTac);
            this.pnlHd.Controls.Add(this.lnHd);
            this.pnlHd.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHd.Name = "pnlHd";
            this.pnlHd.Size = new System.Drawing.Size(998, 42);
            this.pnlHd.TabIndex = 10;
            //
            // lnHd
            //
            this.lnHd.BackColor = System.Drawing.Color.FromArgb(236, 238, 241);
            this.lnHd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lnHd.Name = "lnHd";
            this.lnHd.Size = new System.Drawing.Size(998, 1);
            this.lnHd.TabIndex = 0;
            //
            // lblHdAnh
            //
            this.lblHdAnh.AutoSize = false;
            this.lblHdAnh.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdAnh.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdAnh.Location = new System.Drawing.Point(0, 0);
            this.lblHdAnh.Name = "lblHdAnh";
            this.lblHdAnh.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdAnh.Size = new System.Drawing.Size(84, 41);
            this.lblHdAnh.TabIndex = 0;
            this.lblHdAnh.Tag = "colAnh";
            this.lblHdAnh.Text = "ẢNH";
            this.lblHdAnh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdTen
            //
            this.lblHdTen.AutoSize = false;
            this.lblHdTen.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdTen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdTen.Location = new System.Drawing.Point(84, 0);
            this.lblHdTen.Name = "lblHdTen";
            this.lblHdTen.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdTen.Size = new System.Drawing.Size(189, 41);
            this.lblHdTen.TabIndex = 1;
            this.lblHdTen.Tag = "colTen";
            this.lblHdTen.Text = "TÊN";
            this.lblHdTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdMa
            //
            this.lblHdMa.AutoSize = false;
            this.lblHdMa.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdMa.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdMa.Location = new System.Drawing.Point(273, 0);
            this.lblHdMa.Name = "lblHdMa";
            this.lblHdMa.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdMa.Size = new System.Drawing.Size(89, 41);
            this.lblHdMa.TabIndex = 2;
            this.lblHdMa.Tag = "colMa";
            this.lblHdMa.Text = "MÃ";
            this.lblHdMa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdGiam
            //
            this.lblHdGiam.AutoSize = false;
            this.lblHdGiam.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdGiam.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdGiam.Location = new System.Drawing.Point(362, 0);
            this.lblHdGiam.Name = "lblHdGiam";
            this.lblHdGiam.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdGiam.Size = new System.Drawing.Size(84, 41);
            this.lblHdGiam.TabIndex = 3;
            this.lblHdGiam.Tag = "colGiam";
            this.lblHdGiam.Text = "GIẢM";
            this.lblHdGiam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdToiThieu
            //
            this.lblHdToiThieu.AutoSize = false;
            this.lblHdToiThieu.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdToiThieu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdToiThieu.Location = new System.Drawing.Point(446, 0);
            this.lblHdToiThieu.Name = "lblHdToiThieu";
            this.lblHdToiThieu.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdToiThieu.Size = new System.Drawing.Size(111, 41);
            this.lblHdToiThieu.TabIndex = 4;
            this.lblHdToiThieu.Tag = "colToiThieu";
            this.lblHdToiThieu.Text = "ĐƠN TỐI THIỂU";
            this.lblHdToiThieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdBatDau
            //
            this.lblHdBatDau.AutoSize = false;
            this.lblHdBatDau.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdBatDau.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdBatDau.Location = new System.Drawing.Point(557, 0);
            this.lblHdBatDau.Name = "lblHdBatDau";
            this.lblHdBatDau.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdBatDau.Size = new System.Drawing.Size(100, 41);
            this.lblHdBatDau.TabIndex = 5;
            this.lblHdBatDau.Tag = "colBatDau";
            this.lblHdBatDau.Text = "BẮT ĐẦU";
            this.lblHdBatDau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdKetThuc
            //
            this.lblHdKetThuc.AutoSize = false;
            this.lblHdKetThuc.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdKetThuc.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdKetThuc.Location = new System.Drawing.Point(657, 0);
            this.lblHdKetThuc.Name = "lblHdKetThuc";
            this.lblHdKetThuc.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdKetThuc.Size = new System.Drawing.Size(100, 41);
            this.lblHdKetThuc.TabIndex = 6;
            this.lblHdKetThuc.Tag = "colKetThuc";
            this.lblHdKetThuc.Text = "KẾT THÚC";
            this.lblHdKetThuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdTrangThai
            //
            this.lblHdTrangThai.AutoSize = false;
            this.lblHdTrangThai.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdTrangThai.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdTrangThai.Location = new System.Drawing.Point(757, 0);
            this.lblHdTrangThai.Name = "lblHdTrangThai";
            this.lblHdTrangThai.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdTrangThai.Size = new System.Drawing.Size(130, 41);
            this.lblHdTrangThai.TabIndex = 7;
            this.lblHdTrangThai.Tag = "colTrangThai";
            this.lblHdTrangThai.Text = "TRẠNG THÁI";
            this.lblHdTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblHdThaoTac
            //
            this.lblHdThaoTac.AutoSize = false;
            this.lblHdThaoTac.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdThaoTac.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdThaoTac.Location = new System.Drawing.Point(887, 0);
            this.lblHdThaoTac.Name = "lblHdThaoTac";
            this.lblHdThaoTac.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdThaoTac.Size = new System.Drawing.Size(110, 41);
            this.lblHdThaoTac.TabIndex = 8;
            this.lblHdThaoTac.Tag = "colThaoTac";
            this.lblHdThaoTac.Text = "THAO TÁC";
            this.lblHdThaoTac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dgv.TabIndex = 0;
            this.dgv.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_CellFormatting);
            this.dgv.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_CellMouseClick);
            this.dgv.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_CellMouseMove);
            this.dgv.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgv_CellPainting);
            //
            // colAnh
            //
            this.colAnh.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAnh.DataPropertyName = "hinh_anh";
            this.colAnh.HeaderText = "ẢNH";
            this.colAnh.Name = "colAnh";
            this.colAnh.Width = 84;
            //
            // colTen
            //
            styTen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.colTen.DataPropertyName = "ten";
            this.colTen.DefaultCellStyle = styTen;
            this.colTen.FillWeight = 170F;
            this.colTen.HeaderText = "TÊN";
            this.colTen.MinimumWidth = 140;
            this.colTen.Name = "colTen";
            //
            // colMa
            //
            this.colMa.DataPropertyName = "ma";
            this.colMa.FillWeight = 80F;
            this.colMa.HeaderText = "MÃ";
            this.colMa.Name = "colMa";
            //
            // colGiam
            //
            styGiam.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            styGiam.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.colGiam.DefaultCellStyle = styGiam;
            this.colGiam.FillWeight = 75F;
            this.colGiam.HeaderText = "GIẢM";
            this.colGiam.Name = "colGiam";
            //
            // colToiThieu
            //
            this.colToiThieu.FillWeight = 100F;
            this.colToiThieu.HeaderText = "ĐƠN TỐI THIỂU";
            this.colToiThieu.Name = "colToiThieu";
            //
            // colBatDau
            //
            this.colBatDau.FillWeight = 90F;
            this.colBatDau.HeaderText = "BẮT ĐẦU";
            this.colBatDau.Name = "colBatDau";
            //
            // colKetThuc
            //
            this.colKetThuc.FillWeight = 90F;
            this.colKetThuc.HeaderText = "KẾT THÚC";
            this.colKetThuc.Name = "colKetThuc";
            //
            // colTrangThai
            //
            this.colTrangThai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colTrangThai.HeaderText = "TRẠNG THÁI";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.Width = 130;
            //
            // colThaoTac
            //
            this.colThaoTac.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colThaoTac.HeaderText = "THAO TÁC";
            this.colThaoTac.Name = "colThaoTac";
            this.colThaoTac.Width = 110;
            //
            // tmrTim
            //
            this.tmrTim.Interval = 250;
            this.tmrTim.Tick += new System.EventHandler(this.tmrTim_Tick);
            //
            // FormQuanLyKhuyenMai
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.Controls.Add(this.cardBang);
            this.Controls.Add(this.spcB);
            this.Controls.Add(this.cardTim);
            this.Controls.Add(this.spcA);
            this.Controls.Add(this.cardDau);
            this.Controls.Add(this.tbThongBao);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "FormQuanLyKhuyenMai";
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.Text = "Quản lý khuyến mãi";
            this.Load += new System.EventHandler(this.FormQuanLyKhuyenMai_Load);
            this.cardDau.ResumeLayout(false);
            this.cardDau.PerformLayout();
            this.cardTim.ResumeLayout(false);
            this.cardTim.PerformLayout();
            this.cardBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHd;
        private System.Windows.Forms.Panel lnHd;
        private System.Windows.Forms.Label lblHdAnh;
        private System.Windows.Forms.Label lblHdTen;
        private System.Windows.Forms.Label lblHdMa;
        private System.Windows.Forms.Label lblHdGiam;
        private System.Windows.Forms.Label lblHdToiThieu;
        private System.Windows.Forms.Label lblHdBatDau;
        private System.Windows.Forms.Label lblHdKetThuc;
        private System.Windows.Forms.Label lblHdTrangThai;
        private System.Windows.Forms.Label lblHdThaoTac;
        private ThanhThongBao tbThongBao;
        private System.Windows.Forms.Panel cardDau;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel spcA;
        private System.Windows.Forms.Panel cardTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Panel spcB;
        private System.Windows.Forms.Panel cardBang;
        private System.Windows.Forms.Label lblTrong;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colToiThieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThaoTac;
        private System.Windows.Forms.Timer tmrTim;
    }
}
