namespace HighlandsBanHang.Forms
{
    partial class FormChonMon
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
            this.lblTen = new System.Windows.Forms.Label();
            this.lblGiaGoc = new System.Windows.Forms.Label();
            this.pnlTuyChon = new System.Windows.Forms.Panel();
            this.lblSizeTieuDe = new System.Windows.Forms.Label();
            this.flpSize = new System.Windows.Forms.FlowLayoutPanel();
            this.lblToppingTieuDe = new System.Windows.Forms.Label();
            this.clbTopping = new System.Windows.Forms.CheckedListBox();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblThanhTienNhan = new System.Windows.Forms.Label();
            this.lblThanhTien = new System.Windows.Forms.Label();
            this.btnHuy = new HighlandsBanHang.Forms.NutBam();
            this.btnThem = new HighlandsBanHang.Forms.NutBam();
            this.pnlTuyChon.SuspendLayout();
            this.pnlDuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.SuspendLayout();
            //
            // lblTen
            //
            this.lblTen.AutoEllipsis = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTen.Location = new System.Drawing.Point(20, 18);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(420, 28);
            this.lblTen.TabIndex = 0;
            this.lblTen.Text = "Tên món";
            //
            // lblGiaGoc
            //
            this.lblGiaGoc.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGiaGoc.Location = new System.Drawing.Point(20, 44);
            this.lblGiaGoc.Name = "lblGiaGoc";
            this.lblGiaGoc.Size = new System.Drawing.Size(420, 20);
            this.lblGiaGoc.TabIndex = 1;
            this.lblGiaGoc.Text = "Giá gốc";
            //
            // pnlTuyChon
            //
            this.pnlTuyChon.Controls.Add(this.clbTopping);
            this.pnlTuyChon.Controls.Add(this.lblToppingTieuDe);
            this.pnlTuyChon.Controls.Add(this.flpSize);
            this.pnlTuyChon.Controls.Add(this.lblSizeTieuDe);
            this.pnlTuyChon.Location = new System.Drawing.Point(0, 74);
            this.pnlTuyChon.Name = "pnlTuyChon";
            this.pnlTuyChon.Size = new System.Drawing.Size(460, 250);
            this.pnlTuyChon.TabIndex = 2;
            //
            // lblSizeTieuDe
            //
            this.lblSizeTieuDe.AutoSize = true;
            this.lblSizeTieuDe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSizeTieuDe.Location = new System.Drawing.Point(20, 4);
            this.lblSizeTieuDe.Name = "lblSizeTieuDe";
            this.lblSizeTieuDe.Size = new System.Drawing.Size(48, 15);
            this.lblSizeTieuDe.TabIndex = 0;
            this.lblSizeTieuDe.Text = "Kích cỡ";
            //
            // flpSize
            //
            this.flpSize.Location = new System.Drawing.Point(17, 24);
            this.flpSize.Name = "flpSize";
            this.flpSize.Size = new System.Drawing.Size(426, 46);
            this.flpSize.TabIndex = 1;
            //
            // lblToppingTieuDe
            //
            this.lblToppingTieuDe.AutoSize = true;
            this.lblToppingTieuDe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblToppingTieuDe.Location = new System.Drawing.Point(20, 72);
            this.lblToppingTieuDe.Name = "lblToppingTieuDe";
            this.lblToppingTieuDe.Size = new System.Drawing.Size(130, 15);
            this.lblToppingTieuDe.TabIndex = 2;
            this.lblToppingTieuDe.Text = "Topping (chọn nhiều)";
            //
            // clbTopping
            //
            this.clbTopping.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbTopping.CheckOnClick = true;
            this.clbTopping.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.clbTopping.ItemHeight = 30;
            this.clbTopping.FormattingEnabled = true;
            this.clbTopping.IntegralHeight = false;
            this.clbTopping.Location = new System.Drawing.Point(20, 92);
            this.clbTopping.Name = "clbTopping";
            this.clbTopping.Size = new System.Drawing.Size(420, 150);
            this.clbTopping.TabIndex = 3;
            this.clbTopping.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.VeTopping);
            this.clbTopping.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbTopping_ItemCheck);
            //
            // pnlDuoi
            //
            this.pnlDuoi.Controls.Add(this.btnThem);
            this.pnlDuoi.Controls.Add(this.btnHuy);
            this.pnlDuoi.Controls.Add(this.lblThanhTien);
            this.pnlDuoi.Controls.Add(this.lblThanhTienNhan);
            this.pnlDuoi.Controls.Add(this.txtGhiChu);
            this.pnlDuoi.Controls.Add(this.lblGhiChu);
            this.pnlDuoi.Controls.Add(this.nudSoLuong);
            this.pnlDuoi.Controls.Add(this.lblSoLuong);
            this.pnlDuoi.Location = new System.Drawing.Point(0, 330);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(460, 140);
            this.pnlDuoi.TabIndex = 3;
            //
            // lblSoLuong
            //
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(20, 12);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(57, 15);
            this.lblSoLuong.TabIndex = 0;
            this.lblSoLuong.Text = "Số lượng";
            //
            // nudSoLuong
            //
            this.nudSoLuong.Location = new System.Drawing.Point(100, 8);
            this.nudSoLuong.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(70, 23);
            this.nudSoLuong.TabIndex = 1;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.ValueChanged += new System.EventHandler(this.nudSoLuong_ValueChanged);
            //
            // lblGhiChu
            //
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(20, 46);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(46, 15);
            this.lblGhiChu.TabIndex = 2;
            this.lblGhiChu.Text = "Ghi chú";
            //
            // txtGhiChu
            //
            this.txtGhiChu.Location = new System.Drawing.Point(100, 42);
            this.txtGhiChu.MaxLength = 200;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(340, 23);
            this.txtGhiChu.TabIndex = 3;
            //
            // lblThanhTienNhan
            //
            this.lblThanhTienNhan.AutoSize = true;
            this.lblThanhTienNhan.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblThanhTienNhan.Location = new System.Drawing.Point(20, 82);
            this.lblThanhTienNhan.Name = "lblThanhTienNhan";
            this.lblThanhTienNhan.Size = new System.Drawing.Size(60, 15);
            this.lblThanhTienNhan.TabIndex = 4;
            this.lblThanhTienNhan.Text = "Thành tiền";
            //
            // lblThanhTien
            //
            this.lblThanhTien.AutoSize = true;
            this.lblThanhTien.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblThanhTien.ForeColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.lblThanhTien.Location = new System.Drawing.Point(18, 98);
            this.lblThanhTien.Name = "lblThanhTien";
            this.lblThanhTien.Size = new System.Drawing.Size(47, 28);
            this.lblThanhTien.TabIndex = 5;
            this.lblThanhTien.Text = "0đ";
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(244, 92);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(92, 38);
            this.btnHuy.TabIndex = 6;
            this.btnHuy.Text = "Hủy";
            //
            // btnThem
            //
            this.btnThem.Kieu = HighlandsBanHang.Forms.KieuNut.Chinh;
            this.btnThem.Location = new System.Drawing.Point(344, 92);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(96, 38);
            this.btnThem.TabIndex = 7;
            this.btnThem.Text = "Thêm vào giỏ";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // FormChonMon
            //
            this.AcceptButton = this.btnThem;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(460, 474);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.pnlTuyChon);
            this.Controls.Add(this.lblGiaGoc);
            this.Controls.Add(this.lblTen);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormChonMon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chọn món";
            this.pnlTuyChon.ResumeLayout(false);
            this.pnlTuyChon.PerformLayout();
            this.pnlDuoi.ResumeLayout(false);
            this.pnlDuoi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblGiaGoc;
        private System.Windows.Forms.Panel pnlTuyChon;
        private System.Windows.Forms.Label lblSizeTieuDe;
        private System.Windows.Forms.FlowLayoutPanel flpSize;
        private System.Windows.Forms.Label lblToppingTieuDe;
        private System.Windows.Forms.CheckedListBox clbTopping;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblThanhTienNhan;
        private System.Windows.Forms.Label lblThanhTien;
        private NutBam btnHuy;
        private NutBam btnThem;
    }
}
