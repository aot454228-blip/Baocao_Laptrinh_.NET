namespace HighlandsWinForms.Forms
{
    partial class FormQuanLySanPham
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
            this.lblHdDanhMuc = new System.Windows.Forms.Label();
            this.lblHdGia = new System.Windows.Forms.Label();
            this.lblHdHot = new System.Windows.Forms.Label();
            this.lblHdThaoTac = new System.Windows.Forms.Label();
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle styTen = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styGia = new System.Windows.Forms.DataGridViewCellStyle();
            this.tbThongBao = new HighlandsWinForms.Forms.ThanhThongBao();
            this.pnlTab = new System.Windows.Forms.Panel();
            this.btnTabTp = new System.Windows.Forms.Button();
            this.btnTabDm = new System.Windows.Forms.Button();
            this.btnTabSp = new System.Windows.Forms.Button();
            this.cardDau = new System.Windows.Forms.Panel();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.spcA = new System.Windows.Forms.Panel();
            this.cardTim = new System.Windows.Forms.Panel();
            this.cboLoc = new System.Windows.Forms.ComboBox();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.spcB = new System.Windows.Forms.Panel();
            this.cardBang = new System.Windows.Forms.Panel();
            this.lblTrong = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colAnh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDanhMuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlPager = new System.Windows.Forms.Panel();
            this.pnlPagerTrong = new System.Windows.Forms.Panel();
            this.btnSau = new System.Windows.Forms.Button();
            this.lblTrang = new System.Windows.Forms.Label();
            this.btnTruoc = new System.Windows.Forms.Button();
            this.tmrTim = new System.Windows.Forms.Timer(this.components);
            this.pnlTab.SuspendLayout();
            this.cardDau.SuspendLayout();
            this.cardTim.SuspendLayout();
            this.cardBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnlPager.SuspendLayout();
            this.pnlPagerTrong.SuspendLayout();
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
            // pnlTab
            //
            this.pnlTab.BackColor = System.Drawing.Color.Transparent;
            this.pnlTab.Controls.Add(this.btnTabTp);
            this.pnlTab.Controls.Add(this.btnTabDm);
            this.pnlTab.Controls.Add(this.btnTabSp);
            this.pnlTab.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTab.Name = "pnlTab";
            this.pnlTab.Size = new System.Drawing.Size(1000, 48);
            this.pnlTab.TabIndex = 1;
            //
            // btnTabSp
            //
            this.btnTabSp.Location = new System.Drawing.Point(0, 0);
            this.btnTabSp.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnTabSp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabSp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnTabSp.FlatAppearance.BorderSize = 1;
            this.btnTabSp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabSp.ForeColor = System.Drawing.Color.White;
            this.btnTabSp.UseVisualStyleBackColor = false;
            this.btnTabSp.Name = "btnTabSp";
            this.btnTabSp.Size = new System.Drawing.Size(108, 34);
            this.btnTabSp.TabIndex = 0;
            this.btnTabSp.Text = "Sản phẩm";
            this.btnTabSp.Click += new System.EventHandler(this.btnTabSp_Click);
            //
            // btnTabDm
            //
            this.btnTabDm.Location = new System.Drawing.Point(116, 0);
            this.btnTabDm.BackColor = System.Drawing.Color.White;
            this.btnTabDm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabDm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnTabDm.FlatAppearance.BorderSize = 1;
            this.btnTabDm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabDm.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnTabDm.UseVisualStyleBackColor = false;
            this.btnTabDm.Name = "btnTabDm";
            this.btnTabDm.Size = new System.Drawing.Size(108, 34);
            this.btnTabDm.TabIndex = 1;
            this.btnTabDm.Text = "Danh mục";
            this.btnTabDm.Click += new System.EventHandler(this.btnTabDm_Click);
            //
            // btnTabTp
            //
            this.btnTabTp.Location = new System.Drawing.Point(232, 0);
            this.btnTabTp.BackColor = System.Drawing.Color.White;
            this.btnTabTp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabTp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnTabTp.FlatAppearance.BorderSize = 1;
            this.btnTabTp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabTp.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnTabTp.UseVisualStyleBackColor = false;
            this.btnTabTp.Name = "btnTabTp";
            this.btnTabTp.Size = new System.Drawing.Size(108, 34);
            this.btnTabTp.TabIndex = 2;
            this.btnTabTp.Text = "Topping";
            this.btnTabTp.Click += new System.EventHandler(this.btnTabTp_Click);
            //
            // cardDau
            //
            this.cardDau.Controls.Add(this.btnThem);
            this.cardDau.Controls.Add(this.lblTieuDe);
            this.cardDau.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardDau.BackColor = System.Drawing.Color.White;
            this.cardDau.Name = "cardDau";
            this.cardDau.Size = new System.Drawing.Size(1000, 66);
            this.cardDau.TabIndex = 2;
            //
            // btnThem
            //
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThem.Location = new System.Drawing.Point(780, 14);
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnThem.FlatAppearance.BorderSize = 1;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(200, 38);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "+ Thêm Sản phẩm mới";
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
            this.lblTieuDe.Size = new System.Drawing.Size(740, 38);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý sản phẩm";
            //
            // spcA
            //
            this.spcA.BackColor = System.Drawing.Color.Transparent;
            this.spcA.Dock = System.Windows.Forms.DockStyle.Top;
            this.spcA.Name = "spcA";
            this.spcA.Size = new System.Drawing.Size(1000, 14);
            this.spcA.TabIndex = 3;
            //
            // cardTim
            //
            this.cardTim.Controls.Add(this.cboLoc);
            this.cardTim.Controls.Add(this.txtTim);
            this.cardTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardTim.BackColor = System.Drawing.Color.White;
            this.cardTim.Name = "cardTim";
            this.cardTim.Size = new System.Drawing.Size(1000, 58);
            this.cardTim.TabIndex = 4;
            //
            // cboLoc
            //
            this.cboLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLoc.FormattingEnabled = true;
            this.cboLoc.Location = new System.Drawing.Point(768, 14);
            this.cboLoc.Name = "cboLoc";
            this.cboLoc.Size = new System.Drawing.Size(220, 30);
            this.cboLoc.TabIndex = 1;
            this.cboLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            //
            // txtTim
            //
            this.txtTim.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTim.Location = new System.Drawing.Point(12, 14);
            this.txtTim.Name = "txtTim";
            this.txtTim.PlaceholderText = "Tìm kiếm sản phẩm...";
            this.txtTim.Size = new System.Drawing.Size(746, 30);
            this.txtTim.TabIndex = 0;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            //
            // spcB
            //
            this.spcB.BackColor = System.Drawing.Color.Transparent;
            this.spcB.Dock = System.Windows.Forms.DockStyle.Top;
            this.spcB.Name = "spcB";
            this.spcB.Size = new System.Drawing.Size(1000, 14);
            this.spcB.TabIndex = 5;
            //
            // cardBang
            //
            this.cardBang.Controls.Add(this.lblTrong);
            this.cardBang.Controls.Add(this.dgv);
            this.cardBang.Controls.Add(this.pnlHd);
            this.cardBang.Controls.Add(this.pnlPager);
            this.cardBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBang.BackColor = System.Drawing.Color.White;
            this.cardBang.Name = "cardBang";
            this.cardBang.Padding = new System.Windows.Forms.Padding(1, 8, 1, 8);
            this.cardBang.TabIndex = 6;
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
            this.lblTrong.TabIndex = 2;
            this.lblTrong.Text = "Chưa có sản phẩm nào";
            this.lblTrong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrong.Visible = false;
            //
            // dgv
            //
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAnh, this.colTen, this.colDanhMuc, this.colGia, this.colHot, this.colThaoTac});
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
            this.pnlHd.Controls.Add(this.lblHdDanhMuc);
            this.pnlHd.Controls.Add(this.lblHdGia);
            this.pnlHd.Controls.Add(this.lblHdHot);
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
            this.lblHdTen.Size = new System.Drawing.Size(329, 41);
            this.lblHdTen.TabIndex = 1;
            this.lblHdTen.Tag = "colTen";
            this.lblHdTen.Text = "TÊN MÓN";
            this.lblHdTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdDanhMuc
            //
            this.lblHdDanhMuc.AutoSize = false;
            this.lblHdDanhMuc.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdDanhMuc.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdDanhMuc.Location = new System.Drawing.Point(413, 0);
            this.lblHdDanhMuc.Name = "lblHdDanhMuc";
            this.lblHdDanhMuc.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdDanhMuc.Size = new System.Drawing.Size(201, 41);
            this.lblHdDanhMuc.TabIndex = 2;
            this.lblHdDanhMuc.Tag = "colDanhMuc";
            this.lblHdDanhMuc.Text = "DANH MỤC";
            this.lblHdDanhMuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdGia
            //
            this.lblHdGia.AutoSize = false;
            this.lblHdGia.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdGia.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdGia.Location = new System.Drawing.Point(614, 0);
            this.lblHdGia.Name = "lblHdGia";
            this.lblHdGia.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdGia.Size = new System.Drawing.Size(164, 41);
            this.lblHdGia.TabIndex = 3;
            this.lblHdGia.Tag = "colGia";
            this.lblHdGia.Text = "GIÁ";
            this.lblHdGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdHot
            //
            this.lblHdHot.AutoSize = false;
            this.lblHdHot.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdHot.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdHot.Location = new System.Drawing.Point(778, 0);
            this.lblHdHot.Name = "lblHdHot";
            this.lblHdHot.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdHot.Size = new System.Drawing.Size(110, 41);
            this.lblHdHot.TabIndex = 4;
            this.lblHdHot.Tag = "colHot";
            this.lblHdHot.Text = "BÁN CHẠY";
            this.lblHdHot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblHdThaoTac
            //
            this.lblHdThaoTac.AutoSize = false;
            this.lblHdThaoTac.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdThaoTac.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdThaoTac.Location = new System.Drawing.Point(888, 0);
            this.lblHdThaoTac.Name = "lblHdThaoTac";
            this.lblHdThaoTac.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdThaoTac.Size = new System.Drawing.Size(110, 41);
            this.lblHdThaoTac.TabIndex = 5;
            this.lblHdThaoTac.Tag = "colThaoTac";
            this.lblHdThaoTac.Text = "THAO TÁC";
            this.lblHdThaoTac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dgv.TabIndex = 1;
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
            this.colTen.FillWeight = 180F;
            this.colTen.HeaderText = "TÊN MÓN";
            this.colTen.MinimumWidth = 140;
            this.colTen.Name = "colTen";
            //
            // colDanhMuc
            //
            this.colDanhMuc.DataPropertyName = "danh_muc";
            this.colDanhMuc.FillWeight = 110F;
            this.colDanhMuc.HeaderText = "DANH MỤC";
            this.colDanhMuc.Name = "colDanhMuc";
            //
            // colGia
            //
            styGia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            styGia.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.colGia.DataPropertyName = "gia";
            this.colGia.DefaultCellStyle = styGia;
            this.colGia.FillWeight = 90F;
            this.colGia.HeaderText = "GIÁ";
            this.colGia.Name = "colGia";
            //
            // colHot
            //
            this.colHot.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colHot.HeaderText = "BÁN CHẠY";
            this.colHot.Name = "colHot";
            this.colHot.Width = 110;
            //
            // colThaoTac
            //
            this.colThaoTac.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colThaoTac.HeaderText = "THAO TÁC";
            this.colThaoTac.Name = "colThaoTac";
            this.colThaoTac.Width = 110;
            //
            // pnlPager
            //
            this.pnlPager.BackColor = System.Drawing.Color.White;
            this.pnlPager.Controls.Add(this.pnlPagerTrong);
            this.pnlPager.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPager.Name = "pnlPager";
            this.pnlPager.Size = new System.Drawing.Size(996, 48);
            this.pnlPager.TabIndex = 0;
            this.pnlPager.Visible = false;
            this.pnlPager.Resize += new System.EventHandler(this.pnlPager_Resize);
            //
            // pnlPagerTrong
            //
            this.pnlPagerTrong.Controls.Add(this.btnSau);
            this.pnlPagerTrong.Controls.Add(this.lblTrang);
            this.pnlPagerTrong.Controls.Add(this.btnTruoc);
            this.pnlPagerTrong.Location = new System.Drawing.Point(358, 4);
            this.pnlPagerTrong.Name = "pnlPagerTrong";
            this.pnlPagerTrong.Size = new System.Drawing.Size(280, 40);
            this.pnlPagerTrong.TabIndex = 0;
            //
            // btnTruoc
            //
            this.btnTruoc.Location = new System.Drawing.Point(0, 3);
            this.btnTruoc.BackColor = System.Drawing.Color.White;
            this.btnTruoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTruoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnTruoc.FlatAppearance.BorderSize = 1;
            this.btnTruoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTruoc.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnTruoc.UseVisualStyleBackColor = false;
            this.btnTruoc.Name = "btnTruoc";
            this.btnTruoc.Size = new System.Drawing.Size(86, 34);
            this.btnTruoc.TabIndex = 0;
            this.btnTruoc.Text = "‹ Trước";
            this.btnTruoc.Click += new System.EventHandler(this.btnTruoc_Click);
            //
            // lblTrang
            //
            this.lblTrang.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTrang.Location = new System.Drawing.Point(90, 0);
            this.lblTrang.Name = "lblTrang";
            this.lblTrang.Size = new System.Drawing.Size(100, 40);
            this.lblTrang.TabIndex = 1;
            this.lblTrang.Text = "Trang 1 / 1";
            this.lblTrang.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnSau
            //
            this.btnSau.Location = new System.Drawing.Point(194, 3);
            this.btnSau.BackColor = System.Drawing.Color.White;
            this.btnSau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnSau.FlatAppearance.BorderSize = 1;
            this.btnSau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSau.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnSau.UseVisualStyleBackColor = false;
            this.btnSau.Name = "btnSau";
            this.btnSau.Size = new System.Drawing.Size(86, 34);
            this.btnSau.TabIndex = 2;
            this.btnSau.Text = "Sau ›";
            this.btnSau.Click += new System.EventHandler(this.btnSau_Click);
            //
            // tmrTim
            //
            this.tmrTim.Interval = 250;
            this.tmrTim.Tick += new System.EventHandler(this.tmrTim_Tick);
            //
            // FormQuanLySanPham
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.Controls.Add(this.cardBang);
            this.Controls.Add(this.spcB);
            this.Controls.Add(this.cardTim);
            this.Controls.Add(this.spcA);
            this.Controls.Add(this.cardDau);
            this.Controls.Add(this.pnlTab);
            this.Controls.Add(this.tbThongBao);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "FormQuanLySanPham";
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.Text = "Quản lý sản phẩm";
            this.Load += new System.EventHandler(this.FormQuanLySanPham_Load);
            this.pnlTab.ResumeLayout(false);
            this.cardDau.ResumeLayout(false);
            this.cardDau.PerformLayout();
            this.cardTim.ResumeLayout(false);
            this.cardTim.PerformLayout();
            this.cardBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnlPager.ResumeLayout(false);
            this.pnlPagerTrong.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHd;
        private System.Windows.Forms.Panel lnHd;
        private System.Windows.Forms.Label lblHdAnh;
        private System.Windows.Forms.Label lblHdTen;
        private System.Windows.Forms.Label lblHdDanhMuc;
        private System.Windows.Forms.Label lblHdGia;
        private System.Windows.Forms.Label lblHdHot;
        private System.Windows.Forms.Label lblHdThaoTac;
        private ThanhThongBao tbThongBao;
        private System.Windows.Forms.Panel pnlTab;
        private System.Windows.Forms.Button btnTabTp;
        private System.Windows.Forms.Button btnTabDm;
        private System.Windows.Forms.Button btnTabSp;
        private System.Windows.Forms.Panel cardDau;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel spcA;
        private System.Windows.Forms.Panel cardTim;
        private System.Windows.Forms.ComboBox cboLoc;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Panel spcB;
        private System.Windows.Forms.Panel cardBang;
        private System.Windows.Forms.Label lblTrong;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDanhMuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHot;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThaoTac;
        private System.Windows.Forms.Panel pnlPager;
        private System.Windows.Forms.Panel pnlPagerTrong;
        private System.Windows.Forms.Button btnSau;
        private System.Windows.Forms.Label lblTrang;
        private System.Windows.Forms.Button btnTruoc;
        private System.Windows.Forms.Timer tmrTim;
    }
}
