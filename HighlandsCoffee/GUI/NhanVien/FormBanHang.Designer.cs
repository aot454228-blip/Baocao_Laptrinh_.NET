namespace HighlandsBanHang.Forms
{
    partial class FormBanHang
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.flpSanPham = new System.Windows.Forms.FlowLayoutPanel();
            this.flpDanhMuc = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTim = new System.Windows.Forms.Panel();
            this.lblDem = new System.Windows.Forms.Label();
            this.btnLamMoi = new HighlandsBanHang.Forms.NutBam();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.pnlOTim = new System.Windows.Forms.Panel();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.colMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlNut = new System.Windows.Forms.Panel();
            this.btnXoaHet = new HighlandsBanHang.Forms.NutBam();
            this.btnXoa = new HighlandsBanHang.Forms.NutBam();
            this.btnSua = new HighlandsBanHang.Forms.NutBam();
            this.pnlTong = new System.Windows.Forms.Panel();
            this.btnThanhToan = new HighlandsBanHang.Forms.NutBam();
            this.btnLuuDon = new HighlandsBanHang.Forms.NutBam();
            this.btnHuySua = new HighlandsBanHang.Forms.NutBam();
            this.tmrMenu = new System.Windows.Forms.Timer(this.components);
            this.lblTong = new System.Windows.Forms.Label();
            this.lblTongNhan = new System.Windows.Forms.Label();
            this.lblGiam = new System.Windows.Forms.Label();
            this.lblGiamNhan = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblTamTinhNhan = new System.Windows.Forms.Label();
            this.lblKmGhiChu = new System.Windows.Forms.Label();
            this.btnApMa = new HighlandsBanHang.Forms.NutBam();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.pnlOMa = new HighlandsBanHang.Forms.OBo();
            this.lblMaNhan = new System.Windows.Forms.Label();
            this.cboKhuyenMai = new System.Windows.Forms.ComboBox();
            this.lblKmNhan = new System.Windows.Forms.Label();
            this.pnlGioTieuDe = new System.Windows.Forms.Panel();
            this.lblGioTieuDe = new System.Windows.Forms.Label();
            this.pnlTrai.SuspendLayout();
            this.pnlTim.SuspendLayout();
            this.pnlPhai.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlNut.SuspendLayout();
            this.pnlTong.SuspendLayout();
            this.pnlGioTieuDe.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTrai
            //
            this.pnlTrai.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.pnlTrai.Controls.Add(this.flpSanPham);
            this.pnlTrai.Controls.Add(this.flpDanhMuc);
            this.pnlTrai.Controls.Add(this.pnlTim);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(0, 0);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Size = new System.Drawing.Size(802, 720);
            this.pnlTrai.TabIndex = 1;
            //
            // flpSanPham
            //
            this.flpSanPham.AutoScroll = true;
            this.flpSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSanPham.Location = new System.Drawing.Point(0, 120);
            this.flpSanPham.Name = "flpSanPham";
            this.flpSanPham.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.flpSanPham.Size = new System.Drawing.Size(802, 600);
            this.flpSanPham.TabIndex = 2;
            //
            // flpDanhMuc
            //
            this.flpDanhMuc.AutoScroll = true;
            this.flpDanhMuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpDanhMuc.Location = new System.Drawing.Point(0, 66);
            this.flpDanhMuc.Name = "flpDanhMuc";
            this.flpDanhMuc.Padding = new System.Windows.Forms.Padding(16, 4, 16, 0);
            this.flpDanhMuc.Size = new System.Drawing.Size(802, 54);
            this.flpDanhMuc.TabIndex = 1;
            this.flpDanhMuc.WrapContents = false;
            //
            // pnlTim
            //
            this.pnlTim.Controls.Add(this.lblDem);
            this.pnlTim.Controls.Add(this.btnLamMoi);
            this.pnlTim.Controls.Add(this.pnlOTim);
            this.pnlTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTim.Location = new System.Drawing.Point(0, 0);
            this.pnlTim.Name = "pnlTim";
            this.pnlTim.Size = new System.Drawing.Size(802, 66);
            this.pnlTim.TabIndex = 0;
            //
            // txtTim
            //
            this.pnlOTim.BackColor = System.Drawing.Color.White;
            this.pnlOTim.Controls.Add(this.txtTim);
            this.pnlOTim.Location = new System.Drawing.Point(16, 14);
            this.pnlOTim.Name = "pnlOTim";
            this.pnlOTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOTim.Size = new System.Drawing.Size(516, 40);
            this.pnlOTim.TabIndex = 0;
            //
            // txtTim
            //
            this.txtTim.BackColor = System.Drawing.Color.White;
            this.txtTim.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTim.Location = new System.Drawing.Point(14, 10);
            this.txtTim.Name = "txtTim";
            this.txtTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTim.Size = new System.Drawing.Size(488, 20);
            this.txtTim.TabIndex = 0;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            //
            // btnLamMoi
            //
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.Location = new System.Drawing.Point(544, 14);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(128, 40);
            this.btnLamMoi.TabIndex = 1;
            this.btnLamMoi.Text = "Làm mới menu";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // lblDem
            //
            this.lblDem.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDem.Location = new System.Drawing.Point(684, 14);
            this.lblDem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDem.Name = "lblDem";
            this.lblDem.Size = new System.Drawing.Size(102, 40);
            this.lblDem.TabIndex = 2;
            this.lblDem.Text = "0 món";
            //
            // pnlPhai
            //
            this.pnlPhai.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.pnlPhai.Padding = new System.Windows.Forms.Padding(12, 14, 16, 16);
            this.pnlPhai.Controls.Add(this.pnlCard);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(802, 0);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(478, 720);
            this.pnlPhai.TabIndex = 2;
            //
            // pnlCard
            //
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.dgvGioHang);
            this.pnlCard.Controls.Add(this.pnlNut);
            this.pnlCard.Controls.Add(this.pnlTong);
            this.pnlCard.Controls.Add(this.pnlGioTieuDe);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(12, 14);
            this.pnlCard.Padding = new System.Windows.Forms.Padding(16, 8, 16, 12);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(450, 690);
            this.pnlCard.TabIndex = 0;
            //
            // pnlGioTieuDe
            //
            this.pnlGioTieuDe.Controls.Add(this.lblGioTieuDe);
            this.pnlGioTieuDe.Controls.Add(this.btnHuySua);
            this.pnlGioTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGioTieuDe.Location = new System.Drawing.Point(16, 8);
            this.pnlGioTieuDe.Name = "pnlGioTieuDe";
            this.pnlGioTieuDe.Size = new System.Drawing.Size(418, 46);
            this.pnlGioTieuDe.TabIndex = 0;
            //
            // lblGioTieuDe
            //
            this.lblGioTieuDe.AutoSize = true;
            this.lblGioTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblGioTieuDe.Location = new System.Drawing.Point(0, 8);
            this.lblGioTieuDe.Name = "lblGioTieuDe";
            this.lblGioTieuDe.Size = new System.Drawing.Size(92, 25);
            this.lblGioTieuDe.TabIndex = 0;
            this.lblGioTieuDe.Text = "Giỏ hàng";
            //
            // dgvGioHang
            //
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.AllowUserToResizeRows = false;
            this.dgvGioHang.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None;
            this.dgvGioHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMon,
            this.colSl,
            this.colTien});
            this.dgvGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGioHang.Location = new System.Drawing.Point(16, 54);
            this.dgvGioHang.MultiSelect = false;
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(418, 284);
            this.dgvGioHang.TabIndex = 1;
            this.dgvGioHang.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGioHang_CellDoubleClick);
            //
            // colMon
            //
            this.colMon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colMon.DefaultCellStyle = dataGridViewCellStyle1;
            this.colMon.HeaderText = "MÓN";
            this.colMon.Name = "colMon";
            this.colMon.ReadOnly = true;
            this.colMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colSl
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            this.colSl.DefaultCellStyle = dataGridViewCellStyle2;
            this.colSl.HeaderText = "SL";
            this.colSl.Name = "colSl";
            this.colSl.ReadOnly = true;
            this.colSl.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSl.Width = 104;
            //
            // colTien
            //
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            this.colTien.DefaultCellStyle = dataGridViewCellStyle3;
            this.colTien.HeaderText = "THÀNH TIỀN";
            this.colTien.Name = "colTien";
            this.colTien.ReadOnly = true;
            this.colTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTien.Width = 104;
            //
            // pnlNut
            //
            this.pnlNut.Controls.Add(this.btnXoaHet);
            this.pnlNut.Controls.Add(this.btnXoa);
            this.pnlNut.Controls.Add(this.btnSua);
            this.pnlNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNut.Location = new System.Drawing.Point(16, 338);
            this.pnlNut.Name = "pnlNut";
            this.pnlNut.Size = new System.Drawing.Size(418, 56);
            this.pnlNut.TabIndex = 2;
            //
            // btnSua
            //
            this.btnSua.Location = new System.Drawing.Point(0, 8);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(134, 36);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.Kieu = HighlandsBanHang.Forms.KieuNut.Nguy;
            this.btnXoa.Location = new System.Drawing.Point(142, 8);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(134, 36);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnXoaHet
            //
            this.btnXoaHet.Kieu = HighlandsBanHang.Forms.KieuNut.Nguy;
            this.btnXoaHet.Location = new System.Drawing.Point(284, 8);
            this.btnXoaHet.Name = "btnXoaHet";
            this.btnXoaHet.Size = new System.Drawing.Size(134, 36);
            this.btnXoaHet.TabIndex = 4;
            this.btnXoaHet.Text = "Xóa hết";
            this.btnXoaHet.Click += new System.EventHandler(this.btnXoaHet_Click);
            //
            // pnlTong
            //
            this.pnlTong.BackColor = System.Drawing.Color.White;
            this.pnlTong.Controls.Add(this.btnLuuDon);
            this.pnlTong.Controls.Add(this.btnThanhToan);
            this.pnlTong.Controls.Add(this.lblTong);
            this.pnlTong.Controls.Add(this.lblTongNhan);
            this.pnlTong.Controls.Add(this.lblGiam);
            this.pnlTong.Controls.Add(this.lblGiamNhan);
            this.pnlTong.Controls.Add(this.lblTamTinh);
            this.pnlTong.Controls.Add(this.lblTamTinhNhan);
            this.pnlTong.Controls.Add(this.lblKmGhiChu);
            this.pnlTong.Controls.Add(this.btnApMa);
            this.pnlTong.Controls.Add(this.pnlOMa);
            this.pnlTong.Controls.Add(this.lblMaNhan);
            this.pnlTong.Controls.Add(this.cboKhuyenMai);
            this.pnlTong.Controls.Add(this.lblKmNhan);
            this.pnlTong.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTong.Location = new System.Drawing.Point(16, 394);
            this.pnlTong.Name = "pnlTong";
            this.pnlTong.Size = new System.Drawing.Size(418, 284);
            this.pnlTong.TabIndex = 3;
            //
            // lblKmNhan
            //
            this.lblKmNhan.AutoSize = true;
            this.lblKmNhan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKmNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblKmNhan.Location = new System.Drawing.Point(0, 12);
            this.lblKmNhan.Name = "lblKmNhan";
            this.lblKmNhan.Size = new System.Drawing.Size(70, 15);
            this.lblKmNhan.TabIndex = 0;
            this.lblKmNhan.Text = "KHUYẾN MÃI";
            //
            // cboKhuyenMai
            //
            this.cboKhuyenMai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhuyenMai.FormattingEnabled = true;
            this.cboKhuyenMai.Location = new System.Drawing.Point(0, 32);
            this.cboKhuyenMai.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboKhuyenMai.BackColor = System.Drawing.Color.White;
            this.cboKhuyenMai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboKhuyenMai.Name = "cboKhuyenMai";
            this.cboKhuyenMai.Size = new System.Drawing.Size(418, 28);
            this.cboKhuyenMai.TabIndex = 1;
            this.cboKhuyenMai.SelectedIndexChanged += new System.EventHandler(this.cboKhuyenMai_SelectedIndexChanged);
            //
            // lblMaNhan
            //
            this.lblMaNhan.AutoSize = true;
            this.lblMaNhan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMaNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblMaNhan.Location = new System.Drawing.Point(0, 72);
            this.lblMaNhan.Name = "lblMaNhan";
            this.lblMaNhan.Size = new System.Drawing.Size(77, 15);
            this.lblMaNhan.TabIndex = 2;
            this.lblMaNhan.Text = "HOẶC NHẬP MÃ";
            //
            // txtMa
            //
            this.pnlOMa.BackColor = System.Drawing.Color.White;
            this.pnlOMa.BanKinh = 8;
            this.pnlOMa.Controls.Add(this.txtMa);
            this.pnlOMa.Location = new System.Drawing.Point(0, 92);
            this.pnlOMa.Name = "pnlOMa";
            this.pnlOMa.Size = new System.Drawing.Size(300, 36);
            this.pnlOMa.TabIndex = 3;
            //
            // txtMa
            //
            this.txtMa.BackColor = System.Drawing.Color.White;
            this.txtMa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMa.Location = new System.Drawing.Point(12, 9);
            this.txtMa.MaxLength = 50;
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(276, 18);
            this.txtMa.TabIndex = 3;
            this.txtMa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMa_KeyDown);
            //
            // btnApMa
            //
            this.btnApMa.Location = new System.Drawing.Point(308, 92);
            this.btnApMa.Name = "btnApMa";
            this.btnApMa.Size = new System.Drawing.Size(110, 36);
            this.btnApMa.TabIndex = 4;
            this.btnApMa.Text = "Áp dụng";
            this.btnApMa.Click += new System.EventHandler(this.btnApMa_Click);
            //
            // lblKmGhiChu
            //
            this.lblKmGhiChu.Location = new System.Drawing.Point(0, 134);
            this.lblKmGhiChu.AutoEllipsis = true;
            this.lblKmGhiChu.Visible = false;
            this.lblKmGhiChu.Name = "lblKmGhiChu";
            this.lblKmGhiChu.Size = new System.Drawing.Size(418, 0);
            this.lblKmGhiChu.TabIndex = 5;
            //
            // lblTamTinhNhan
            //
            this.lblTamTinhNhan.AutoSize = true;
            this.lblTamTinhNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTamTinhNhan.Location = new System.Drawing.Point(0, 148);
            this.lblTamTinhNhan.Name = "lblTamTinhNhan";
            this.lblTamTinhNhan.Size = new System.Drawing.Size(54, 15);
            this.lblTamTinhNhan.TabIndex = 6;
            this.lblTamTinhNhan.Text = "Tạm tính";
            //
            // lblTamTinh
            //
            this.lblTamTinh.Location = new System.Drawing.Point(218, 144);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Size = new System.Drawing.Size(200, 24);
            this.lblTamTinh.TabIndex = 7;
            this.lblTamTinh.Text = "0đ";
            this.lblTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblGiamNhan
            //
            this.lblGiamNhan.AutoSize = true;
            this.lblGiamNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGiamNhan.Location = new System.Drawing.Point(0, 172);
            this.lblGiamNhan.Name = "lblGiamNhan";
            this.lblGiamNhan.Size = new System.Drawing.Size(49, 15);
            this.lblGiamNhan.TabIndex = 8;
            this.lblGiamNhan.Text = "Giảm giá";
            //
            // lblGiam
            //
            this.lblGiam.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblGiam.Location = new System.Drawing.Point(218, 168);
            this.lblGiam.Name = "lblGiam";
            this.lblGiam.Size = new System.Drawing.Size(200, 24);
            this.lblGiam.TabIndex = 9;
            this.lblGiam.Text = "0đ";
            this.lblGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTongNhan
            //
            this.lblTongNhan.AutoSize = true;
            this.lblTongNhan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongNhan.Location = new System.Drawing.Point(0, 203);
            this.lblTongNhan.Name = "lblTongNhan";
            this.lblTongNhan.Size = new System.Drawing.Size(97, 20);
            this.lblTongNhan.TabIndex = 10;
            this.lblTongNhan.Text = "TỔNG CỘNG";
            //
            // lblTong
            //
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblTong.Location = new System.Drawing.Point(150, 194);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(268, 36);
            this.lblTong.TabIndex = 11;
            this.lblTong.Text = "0đ";
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnThanhToan
            //
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnThanhToan.Location = new System.Drawing.Point(0, 238);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(270, 46);
            this.btnThanhToan.TabIndex = 12;
            this.btnThanhToan.Text = "THANH TOÁN  (F9)";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            //
            // btnLuuDon
            //
            this.btnLuuDon.Location = new System.Drawing.Point(278, 238);
            this.btnLuuDon.Name = "btnLuuDon";
            this.btnLuuDon.Size = new System.Drawing.Size(140, 46);
            this.btnLuuDon.TabIndex = 13;
            this.btnLuuDon.Text = "Lưu đơn tạm";
            this.btnLuuDon.Click += new System.EventHandler(this.btnLuuDon_Click);
            //
            // btnHuySua
            //
            this.btnHuySua.Kieu = HighlandsBanHang.Forms.KieuNut.Nguy;
            this.btnHuySua.Location = new System.Drawing.Point(276, 5);
            this.btnHuySua.Name = "btnHuySua";
            this.btnHuySua.Size = new System.Drawing.Size(142, 34);
            this.btnHuySua.TabIndex = 5;
            this.btnHuySua.Text = "Thoát sửa đơn";
            this.btnHuySua.Visible = false;
            this.btnHuySua.Click += new System.EventHandler(this.btnHuySua_Click);
            //
            // tmrMenu
            //
            this.tmrMenu.Interval = 10000;
            this.tmrMenu.Tick += new System.EventHandler(this.tmrMenu_Tick);
            //
            // FormBanHang
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.Name = "FormBanHang";
            this.Text = "Bán hàng";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormBanHang_KeyDown);
            this.Load += new System.EventHandler(this.FormBanHang_Load);
            this.pnlTrai.ResumeLayout(false);
            this.pnlTim.ResumeLayout(false);
            this.pnlPhai.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlNut.ResumeLayout(false);
            this.pnlTong.ResumeLayout(false);
            this.pnlTong.PerformLayout();
            this.pnlGioTieuDe.ResumeLayout(false);
            this.pnlGioTieuDe.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.FlowLayoutPanel flpSanPham;
        private System.Windows.Forms.FlowLayoutPanel flpDanhMuc;
        private System.Windows.Forms.Panel pnlTim;
        private System.Windows.Forms.Label lblDem;
        private NutBam btnLamMoi;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Panel pnlOTim;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTien;
        private System.Windows.Forms.Panel pnlNut;
        private NutBam btnXoaHet;
        private NutBam btnXoa;
        private NutBam btnSua;
        private System.Windows.Forms.Panel pnlTong;
        private NutBam btnThanhToan;
        private NutBam btnLuuDon;
        private NutBam btnHuySua;
        private System.Windows.Forms.Timer tmrMenu;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Label lblTongNhan;
        private System.Windows.Forms.Label lblGiam;
        private System.Windows.Forms.Label lblGiamNhan;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblTamTinhNhan;
        private System.Windows.Forms.Label lblKmGhiChu;
        private NutBam btnApMa;
        private System.Windows.Forms.TextBox txtMa;
        private HighlandsBanHang.Forms.OBo pnlOMa;
        private System.Windows.Forms.Label lblMaNhan;
        private System.Windows.Forms.ComboBox cboKhuyenMai;
        private System.Windows.Forms.Label lblKmNhan;
        private System.Windows.Forms.Panel pnlGioTieuDe;
        private System.Windows.Forms.Label lblGioTieuDe;
    }
}
