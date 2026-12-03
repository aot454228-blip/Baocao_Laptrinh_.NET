namespace HighlandsWinForms.Forms
{
    partial class FormThongKe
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
            System.Windows.Forms.DataGridViewCellStyle sty_dgvDoanhThu_Dau = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_dgvDoanhThu_O = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_dgvBanChay_Dau = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_dgvBanChay_O = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styDam = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styGia = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHdDt = new System.Windows.Forms.Panel();
            this.lnHdDt = new System.Windows.Forms.Panel();
            this.lblHdNgay = new System.Windows.Forms.Label();
            this.lblHdTien = new System.Windows.Forms.Label();
            this.pnlHdBc = new System.Windows.Forms.Panel();
            this.lnHdBc = new System.Windows.Forms.Panel();
            this.lblHdStt = new System.Windows.Forms.Label();
            this.lblHdTenSp = new System.Windows.Forms.Label();
            this.lblHdSoLuong = new System.Windows.Forms.Label();
            this.lblHdDoanhThu = new System.Windows.Forms.Label();
            this.tbThongBao = new HighlandsWinForms.Forms.ThanhThongBao();
            this.tlp = new System.Windows.Forms.TableLayoutPanel();
            this.cardRange = new System.Windows.Forms.Panel();
            this.btnXem = new System.Windows.Forms.Button();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblTu = new System.Windows.Forms.Label();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.cardKpiDoanhThu = new System.Windows.Forms.Panel();
            this.lblDoanhThu = new System.Windows.Forms.Label();
            this.lblNhanDoanhThu = new System.Windows.Forms.Label();
            this.tlpCols = new System.Windows.Forms.TableLayoutPanel();
            this.cardDt = new System.Windows.Forms.Panel();
            this.lblTrongDt = new System.Windows.Forms.Label();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.colNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTieuDt = new System.Windows.Forms.Label();
            this.cardBc = new System.Windows.Forms.Panel();
            this.lblTrongBc = new System.Windows.Forms.Label();
            this.dgvBanChay = new System.Windows.Forms.DataGridView();
            this.colStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoanhThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTieuBc = new System.Windows.Forms.Label();
            this.tlp.SuspendLayout();
            this.cardRange.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.cardKpiDoanhThu.SuspendLayout();
            this.tlpCols.SuspendLayout();
            this.cardDt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.cardBc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanChay)).BeginInit();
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
            // tlp
            //
            this.tlp.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.tlp.ColumnCount = 1;
            this.tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp.Controls.Add(this.cardRange, 0, 0);
            this.tlp.Controls.Add(this.tlpKpi, 0, 1);
            this.tlp.Controls.Add(this.tlpCols, 0, 2);
            this.tlp.Controls.Add(this.cardBc, 0, 3);
            this.tlp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp.Name = "tlp";
            this.tlp.RowCount = 4;
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlp.TabIndex = 1;
            //
            // cardRange
            //
            this.cardRange.Controls.Add(this.btnXem);
            this.cardRange.Controls.Add(this.dtpDen);
            this.cardRange.Controls.Add(this.lblDen);
            this.cardRange.Controls.Add(this.dtpTu);
            this.cardRange.Controls.Add(this.lblTu);
            this.cardRange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRange.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.cardRange.BackColor = System.Drawing.Color.White;
            this.cardRange.Name = "cardRange";
            this.cardRange.TabIndex = 0;
            //
            // lblTu
            //
            this.lblTu.AutoSize = true;
            this.lblTu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTu.Location = new System.Drawing.Point(20, 8);
            this.lblTu.Name = "lblTu";
            this.lblTu.TabIndex = 0;
            this.lblTu.Text = "Từ ngày";
            //
            // dtpTu
            //
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTu.Location = new System.Drawing.Point(20, 28);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.Size = new System.Drawing.Size(160, 27);
            this.dtpTu.TabIndex = 1;
            //
            // lblDen
            //
            this.lblDen.AutoSize = true;
            this.lblDen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDen.Location = new System.Drawing.Point(200, 8);
            this.lblDen.Name = "lblDen";
            this.lblDen.TabIndex = 2;
            this.lblDen.Text = "Đến ngày";
            //
            // dtpDen
            //
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDen.Location = new System.Drawing.Point(200, 28);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.Size = new System.Drawing.Size(160, 27);
            this.dtpDen.TabIndex = 3;
            //
            // btnXem
            //
            this.btnXem.Location = new System.Drawing.Point(380, 26);
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnXem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnXem.FlatAppearance.BorderSize = 1;
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(140, 30);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            //
            // tlpKpi
            //
            this.tlpKpi.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.tlpKpi.ColumnCount = 1;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Controls.Add(this.cardKpiDoanhThu, 0, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKpi.Margin = new System.Windows.Forms.Padding(0);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.TabIndex = 1;
            //
            // cardKpiDoanhThu
            //
            this.cardKpiDoanhThu.Controls.Add(this.lblDoanhThu);
            this.cardKpiDoanhThu.Controls.Add(this.lblNhanDoanhThu);
            this.cardKpiDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpiDoanhThu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.cardKpiDoanhThu.BackColor = System.Drawing.Color.White;
            this.cardKpiDoanhThu.Name = "cardKpiDoanhThu";
            this.cardKpiDoanhThu.TabIndex = 0;
            //
            // lblNhanDoanhThu
            //
            this.lblNhanDoanhThu.AutoSize = true;
            this.lblNhanDoanhThu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNhanDoanhThu.Location = new System.Drawing.Point(18, 14);
            this.lblNhanDoanhThu.Name = "lblNhanDoanhThu";
            this.lblNhanDoanhThu.TabIndex = 1;
            this.lblNhanDoanhThu.Text = "Tổng doanh thu";
            //
            // lblDoanhThu
            //
            this.lblDoanhThu.AutoSize = true;
            this.lblDoanhThu.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThu.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblDoanhThu.Location = new System.Drawing.Point(18, 36);
            this.lblDoanhThu.Name = "lblDoanhThu";
            this.lblDoanhThu.TabIndex = 0;
            this.lblDoanhThu.Text = "0";
            //
            // tlpCols
            //
            this.tlpCols.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.tlpCols.ColumnCount = 1;
            this.tlpCols.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCols.Controls.Add(this.cardDt, 0, 0);
            this.tlpCols.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCols.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCols.Name = "tlpCols";
            this.tlpCols.RowCount = 1;
            this.tlpCols.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCols.TabIndex = 2;
            //
            // cardDt
            //
            this.cardDt.Controls.Add(this.lblTrongDt);
            this.cardDt.Controls.Add(this.dgvDoanhThu);
            this.cardDt.Controls.Add(this.pnlHdDt);
            this.cardDt.Controls.Add(this.lblTieuDt);
            this.cardDt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDt.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.cardDt.BackColor = System.Drawing.Color.White;
            this.cardDt.Name = "cardDt";
            this.cardDt.Padding = new System.Windows.Forms.Padding(1, 46, 1, 8);
            this.cardDt.TabIndex = 0;
            //
            // lblTieuDt
            //
            this.lblTieuDt.AutoSize = true;
            this.lblTieuDt.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblTieuDt.Location = new System.Drawing.Point(20, 12);
            this.lblTieuDt.Name = "lblTieuDt";
            this.lblTieuDt.TabIndex = 2;
            this.lblTieuDt.Text = "Báo cáo doanh thu";
            //
            // lblTrongDt
            //
            this.lblTrongDt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrongDt.BackColor = System.Drawing.Color.White;
            this.lblTrongDt.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTrongDt.Location = new System.Drawing.Point(2, 92);
            this.lblTrongDt.Name = "lblTrongDt";
            this.lblTrongDt.Size = new System.Drawing.Size(300, 50);
            this.lblTrongDt.TabIndex = 1;
            this.lblTrongDt.Text = "Không có dữ liệu";
            this.lblTrongDt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrongDt.Visible = false;
            //
            // dgvDoanhThu
            //
            this.dgvDoanhThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNgay, this.colTien});
            this.dgvDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AllowUserToResizeRows = false;
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThu.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDoanhThu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDoanhThu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            sty_dgvDoanhThu_Dau.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_dgvDoanhThu_Dau.BackColor = System.Drawing.Color.White;
            sty_dgvDoanhThu_Dau.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            sty_dgvDoanhThu_Dau.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            sty_dgvDoanhThu_Dau.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            sty_dgvDoanhThu_Dau.SelectionBackColor = System.Drawing.Color.White;
            sty_dgvDoanhThu_Dau.SelectionForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.dgvDoanhThu.ColumnHeadersDefaultCellStyle = sty_dgvDoanhThu_Dau;
            this.dgvDoanhThu.ColumnHeadersHeight = 42;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            sty_dgvDoanhThu_O.BackColor = System.Drawing.Color.White;
            sty_dgvDoanhThu_O.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_dgvDoanhThu_O.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_dgvDoanhThu_O.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            sty_dgvDoanhThu_O.SelectionBackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            sty_dgvDoanhThu_O.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvDoanhThu.DefaultCellStyle = sty_dgvDoanhThu_O;
            this.dgvDoanhThu.EnableHeadersVisualStyles = false;
            this.dgvDoanhThu.GridColor = System.Drawing.Color.FromArgb(236, 238, 241);
            this.dgvDoanhThu.MultiSelect = false;
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersVisible = false;
            this.dgvDoanhThu.RowTemplate.Height = 42;
            this.dgvDoanhThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoanhThu.ColumnHeadersVisible = false;
            //
            // pnlHdDt
            //
            this.pnlHdDt.BackColor = System.Drawing.Color.White;
            this.pnlHdDt.Controls.Add(this.lblHdNgay);
            this.pnlHdDt.Controls.Add(this.lblHdTien);
            this.pnlHdDt.Controls.Add(this.lnHdDt);
            this.pnlHdDt.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHdDt.Name = "pnlHdDt";
            this.pnlHdDt.Size = new System.Drawing.Size(484, 42);
            this.pnlHdDt.TabIndex = 10;
            //
            // lnHdDt
            //
            this.lnHdDt.BackColor = System.Drawing.Color.FromArgb(236, 238, 241);
            this.lnHdDt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lnHdDt.Name = "lnHdDt";
            this.lnHdDt.Size = new System.Drawing.Size(484, 1);
            this.lnHdDt.TabIndex = 0;
            //
            // lblHdNgay
            //
            this.lblHdNgay.AutoSize = false;
            this.lblHdNgay.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdNgay.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdNgay.Location = new System.Drawing.Point(0, 0);
            this.lblHdNgay.Name = "lblHdNgay";
            this.lblHdNgay.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdNgay.Size = new System.Drawing.Size(242, 41);
            this.lblHdNgay.TabIndex = 0;
            this.lblHdNgay.Tag = "colNgay";
            this.lblHdNgay.Text = "NGÀY";
            this.lblHdNgay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdTien
            //
            this.lblHdTien.AutoSize = false;
            this.lblHdTien.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdTien.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdTien.Location = new System.Drawing.Point(242, 0);
            this.lblHdTien.Name = "lblHdTien";
            this.lblHdTien.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdTien.Size = new System.Drawing.Size(242, 41);
            this.lblHdTien.TabIndex = 1;
            this.lblHdTien.Tag = "colTien";
            this.lblHdTien.Text = "DOANH THU (VND)";
            this.lblHdTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dgvDoanhThu.TabIndex = 0;
            this.dgvDoanhThu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvBang_CellFormatting);
            //
            // colNgay
            //
            this.colNgay.DataPropertyName = "ngay";
            this.colNgay.HeaderText = "NGÀY";
            this.colNgay.Name = "colNgay";
            //
            // colTien
            //
            this.colTien.DataPropertyName = "tien";
            this.colTien.HeaderText = "DOANH THU (VND)";
            this.colTien.Name = "colTien";
            //
            // cardBc
            //
            this.cardBc.Controls.Add(this.lblTrongBc);
            this.cardBc.Controls.Add(this.dgvBanChay);
            this.cardBc.Controls.Add(this.pnlHdBc);
            this.cardBc.Controls.Add(this.lblTieuBc);
            this.cardBc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.cardBc.BackColor = System.Drawing.Color.White;
            this.cardBc.Name = "cardBc";
            this.cardBc.Padding = new System.Windows.Forms.Padding(1, 46, 1, 8);
            this.cardBc.TabIndex = 3;
            //
            // lblTieuBc
            //
            this.lblTieuBc.AutoSize = true;
            this.lblTieuBc.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblTieuBc.Location = new System.Drawing.Point(20, 12);
            this.lblTieuBc.Name = "lblTieuBc";
            this.lblTieuBc.TabIndex = 2;
            this.lblTieuBc.Text = "Sản phẩm bán chạy";
            //
            // lblTrongBc
            //
            this.lblTrongBc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrongBc.BackColor = System.Drawing.Color.White;
            this.lblTrongBc.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTrongBc.Location = new System.Drawing.Point(2, 92);
            this.lblTrongBc.Name = "lblTrongBc";
            this.lblTrongBc.Size = new System.Drawing.Size(300, 50);
            this.lblTrongBc.TabIndex = 1;
            this.lblTrongBc.Text = "Không có dữ liệu";
            this.lblTrongBc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrongBc.Visible = false;
            //
            // dgvBanChay
            //
            this.dgvBanChay.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStt, this.colTenSp, this.colSoLuong, this.colDoanhThu, this.colThanh});
            this.dgvBanChay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBanChay.Name = "dgvBanChay";
            this.dgvBanChay.AllowUserToAddRows = false;
            this.dgvBanChay.AllowUserToDeleteRows = false;
            this.dgvBanChay.AllowUserToResizeRows = false;
            this.dgvBanChay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBanChay.BackgroundColor = System.Drawing.Color.White;
            this.dgvBanChay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBanChay.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBanChay.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            sty_dgvBanChay_Dau.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_dgvBanChay_Dau.BackColor = System.Drawing.Color.White;
            sty_dgvBanChay_Dau.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            sty_dgvBanChay_Dau.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            sty_dgvBanChay_Dau.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            sty_dgvBanChay_Dau.SelectionBackColor = System.Drawing.Color.White;
            sty_dgvBanChay_Dau.SelectionForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.dgvBanChay.ColumnHeadersDefaultCellStyle = sty_dgvBanChay_Dau;
            this.dgvBanChay.ColumnHeadersHeight = 42;
            this.dgvBanChay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            sty_dgvBanChay_O.BackColor = System.Drawing.Color.White;
            sty_dgvBanChay_O.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_dgvBanChay_O.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_dgvBanChay_O.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            sty_dgvBanChay_O.SelectionBackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            sty_dgvBanChay_O.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvBanChay.DefaultCellStyle = sty_dgvBanChay_O;
            this.dgvBanChay.EnableHeadersVisualStyles = false;
            this.dgvBanChay.GridColor = System.Drawing.Color.FromArgb(236, 238, 241);
            this.dgvBanChay.MultiSelect = false;
            this.dgvBanChay.ReadOnly = true;
            this.dgvBanChay.RowHeadersVisible = false;
            this.dgvBanChay.RowTemplate.Height = 48;
            this.dgvBanChay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBanChay.ColumnHeadersVisible = false;
            //
            // pnlHdBc
            //
            this.pnlHdBc.BackColor = System.Drawing.Color.White;
            this.pnlHdBc.Controls.Add(this.lblHdStt);
            this.pnlHdBc.Controls.Add(this.lblHdTenSp);
            this.pnlHdBc.Controls.Add(this.lblHdSoLuong);
            this.pnlHdBc.Controls.Add(this.lblHdDoanhThu);
            this.pnlHdBc.Controls.Add(this.lnHdBc);
            this.pnlHdBc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHdBc.Name = "pnlHdBc";
            this.pnlHdBc.Size = new System.Drawing.Size(998, 42);
            this.pnlHdBc.TabIndex = 10;
            //
            // lnHdBc
            //
            this.lnHdBc.BackColor = System.Drawing.Color.FromArgb(236, 238, 241);
            this.lnHdBc.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lnHdBc.Name = "lnHdBc";
            this.lnHdBc.Size = new System.Drawing.Size(998, 1);
            this.lnHdBc.TabIndex = 0;
            //
            // lblHdStt
            //
            this.lblHdStt.AutoSize = false;
            this.lblHdStt.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdStt.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdStt.Location = new System.Drawing.Point(0, 0);
            this.lblHdStt.Name = "lblHdStt";
            this.lblHdStt.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdStt.Size = new System.Drawing.Size(60, 41);
            this.lblHdStt.TabIndex = 0;
            this.lblHdStt.Tag = "colStt";
            this.lblHdStt.Text = "#";
            this.lblHdStt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdTenSp
            //
            this.lblHdTenSp.AutoSize = false;
            this.lblHdTenSp.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdTenSp.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdTenSp.Location = new System.Drawing.Point(60, 0);
            this.lblHdTenSp.Name = "lblHdTenSp";
            this.lblHdTenSp.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdTenSp.Size = new System.Drawing.Size(320, 41);
            this.lblHdTenSp.TabIndex = 1;
            this.lblHdTenSp.Tag = "colTenSp";
            this.lblHdTenSp.Text = "SẢN PHẨM";
            this.lblHdTenSp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHdSoLuong
            //
            this.lblHdSoLuong.AutoSize = false;
            this.lblHdSoLuong.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdSoLuong.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdSoLuong.Location = new System.Drawing.Point(380, 0);
            this.lblHdSoLuong.Name = "lblHdSoLuong";
            this.lblHdSoLuong.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdSoLuong.Size = new System.Drawing.Size(183, 41);
            this.lblHdSoLuong.TabIndex = 2;
            this.lblHdSoLuong.Tag = "colSoLuong";
            this.lblHdSoLuong.Text = "SỐ LƯỢNG BÁN";
            this.lblHdSoLuong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblHdDoanhThu
            //
            this.lblHdDoanhThu.AutoSize = false;
            this.lblHdDoanhThu.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHdDoanhThu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblHdDoanhThu.Location = new System.Drawing.Point(563, 0);
            this.lblHdDoanhThu.Name = "lblHdDoanhThu";
            this.lblHdDoanhThu.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblHdDoanhThu.Size = new System.Drawing.Size(229, 41);
            this.lblHdDoanhThu.TabIndex = 3;
            this.lblHdDoanhThu.Tag = "colDoanhThu";
            this.lblHdDoanhThu.Text = "DOANH THU (VND)";
            this.lblHdDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dgvBanChay.TabIndex = 0;
            this.dgvBanChay.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvBanChay_CellFormatting);
            this.dgvBanChay.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvBanChay_CellPainting);
            //
            // colStt
            //
            this.colStt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colStt.HeaderText = "#";
            this.colStt.Name = "colStt";
            this.colStt.Width = 60;
            //
            // colTenSp
            //
            styDam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.colTenSp.DataPropertyName = "ten";
            this.colTenSp.DefaultCellStyle = styDam;
            this.colTenSp.FillWeight = 140F;
            this.colTenSp.HeaderText = "SẢN PHẨM";
            this.colTenSp.Name = "colTenSp";
            //
            // colSoLuong
            //
            this.colSoLuong.DataPropertyName = "so_luong";
            this.colSoLuong.FillWeight = 80F;
            this.colSoLuong.HeaderText = "SỐ LƯỢNG BÁN";
            this.colSoLuong.Name = "colSoLuong";
            //
            // colDoanhThu
            //
            styGia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            styGia.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.colDoanhThu.DataPropertyName = "doanh_thu";
            this.colDoanhThu.DefaultCellStyle = styGia;
            this.colDoanhThu.FillWeight = 100F;
            this.colDoanhThu.HeaderText = "DOANH THU (VND)";
            this.colDoanhThu.Name = "colDoanhThu";
            //
            // colThanh
            //
            this.colThanh.FillWeight = 90F;
            this.colThanh.HeaderText = "";
            this.colThanh.Name = "colThanh";
            //
            // FormThongKe
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.Controls.Add(this.tlp);
            this.Controls.Add(this.tbThongBao);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "FormThongKe";
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.Text = "Thống kê";
            this.Load += new System.EventHandler(this.FormThongKe_Load);
            this.tlp.ResumeLayout(false);
            this.cardRange.ResumeLayout(false);
            this.cardRange.PerformLayout();
            this.tlpKpi.ResumeLayout(false);
            this.cardKpiDoanhThu.ResumeLayout(false);
            this.cardKpiDoanhThu.PerformLayout();
            this.tlpCols.ResumeLayout(false);
            this.cardDt.ResumeLayout(false);
            this.cardDt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.cardBc.ResumeLayout(false);
            this.cardBc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanChay)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHdDt;
        private System.Windows.Forms.Panel lnHdDt;
        private System.Windows.Forms.Label lblHdNgay;
        private System.Windows.Forms.Label lblHdTien;
        private System.Windows.Forms.Panel pnlHdBc;
        private System.Windows.Forms.Panel lnHdBc;
        private System.Windows.Forms.Label lblHdStt;
        private System.Windows.Forms.Label lblHdTenSp;
        private System.Windows.Forms.Label lblHdSoLuong;
        private System.Windows.Forms.Label lblHdDoanhThu;
        private ThanhThongBao tbThongBao;
        private System.Windows.Forms.TableLayoutPanel tlp;
        private System.Windows.Forms.Panel cardRange;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private System.Windows.Forms.Panel cardKpiDoanhThu;
        private System.Windows.Forms.Label lblDoanhThu;
        private System.Windows.Forms.Label lblNhanDoanhThu;
        private System.Windows.Forms.TableLayoutPanel tlpCols;
        private System.Windows.Forms.Panel cardDt;
        private System.Windows.Forms.Label lblTrongDt;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTien;
        private System.Windows.Forms.Label lblTieuDt;
        private System.Windows.Forms.Panel cardBc;
        private System.Windows.Forms.Label lblTrongBc;
        private System.Windows.Forms.DataGridView dgvBanChay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoanhThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanh;
        private System.Windows.Forms.Label lblTieuBc;
    }
}
