namespace HighlandsWinForms.Forms
{
    partial class FormThemSuaKhuyenMai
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lblPhanTram = new System.Windows.Forms.Label();
            this.txtPhanTram = new System.Windows.Forms.TextBox();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.lblToiThieu = new System.Windows.Forms.Label();
            this.txtToiThieu = new System.Windows.Forms.TextBox();
            this.lblBatDau = new System.Windows.Forms.Label();
            this.dtpBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblKetThuc = new System.Windows.Forms.Label();
            this.dtpKetThuc = new System.Windows.Forms.DateTimePicker();
            this.lblAnh = new System.Windows.Forms.Label();
            this.txtAnh = new System.Windows.Forms.TextBox();
            this.lblXemTruoc = new System.Windows.Forms.Label();
            this.khungAnh = new HighlandsWinForms.Forms.KhungAnh();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location = new System.Drawing.Point(22, 18);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm khuyến mãi";
            //
            // lblTen
            //
            this.lblTen.AutoSize = true;
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTen.Location = new System.Drawing.Point(22, 64);
            this.lblTen.Name = "lblTen";
            this.lblTen.TabIndex = 1;
            this.lblTen.Text = "Tên khuyến mãi";

            //
            // txtTen
            //
            this.txtTen.Location = new System.Drawing.Point(22, 86);
            this.txtTen.Name = "txtTen";
            this.txtTen.PlaceholderText = "VD: Giảm giá khai trương";
            this.txtTen.Size = new System.Drawing.Size(306, 27);
            this.txtTen.TabIndex = 2;
            this.txtTen.MaxLength = 100;

            //
            // lblMa
            //
            this.lblMa.AutoSize = true;
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblMa.Location = new System.Drawing.Point(352, 64);
            this.lblMa.Name = "lblMa";
            this.lblMa.TabIndex = 3;
            this.lblMa.Text = "Mã khuyến mãi (VD: GIAM10K)";

            //
            // txtMa
            //
            this.txtMa.Location = new System.Drawing.Point(352, 86);
            this.txtMa.Name = "txtMa";
            this.txtMa.PlaceholderText = "Để trống nếu không cần mã";
            this.txtMa.Size = new System.Drawing.Size(306, 27);
            this.txtMa.TabIndex = 4;
            this.txtMa.MaxLength = 50;

            //
            // lblLoai
            //
            this.lblLoai.AutoSize = true;
            this.lblLoai.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblLoai.Location = new System.Drawing.Point(22, 134);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.TabIndex = 5;
            this.lblLoai.Text = "Loại giảm";

            //
            // cboLoai
            //
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.FormattingEnabled = true;
            this.cboLoai.Location = new System.Drawing.Point(22, 156);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(306, 28);
            this.cboLoai.TabIndex = 6;
            this.cboLoai.SelectedIndexChanged += new System.EventHandler(this.cboLoai_SelectedIndexChanged);

            //
            // lblPhanTram
            //
            this.lblPhanTram.AutoSize = true;
            this.lblPhanTram.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPhanTram.Location = new System.Drawing.Point(352, 134);
            this.lblPhanTram.Name = "lblPhanTram";
            this.lblPhanTram.TabIndex = 7;
            this.lblPhanTram.Text = "Phần trăm giảm (1 - 100)";

            //
            // txtPhanTram
            //
            this.txtPhanTram.Location = new System.Drawing.Point(352, 156);
            this.txtPhanTram.Name = "txtPhanTram";
            this.txtPhanTram.PlaceholderText = "VD: 20";
            this.txtPhanTram.Size = new System.Drawing.Size(306, 27);
            this.txtPhanTram.TabIndex = 8;

            //
            // lblSoTien
            //
            this.lblSoTien.AutoSize = true;
            this.lblSoTien.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSoTien.Location = new System.Drawing.Point(352, 134);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.TabIndex = 9;
            this.lblSoTien.Text = "Số tiền giảm (VND)";

            //
            // txtSoTien
            //
            this.txtSoTien.Location = new System.Drawing.Point(352, 156);
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.PlaceholderText = "VD: 10000";
            this.txtSoTien.Size = new System.Drawing.Size(306, 27);
            this.txtSoTien.TabIndex = 10;

            //
            // lblToiThieu
            //
            this.lblToiThieu.AutoSize = true;
            this.lblToiThieu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblToiThieu.Location = new System.Drawing.Point(22, 204);
            this.lblToiThieu.Name = "lblToiThieu";
            this.lblToiThieu.TabIndex = 11;
            this.lblToiThieu.Text = "Đơn tối thiểu (VND)";

            //
            // txtToiThieu
            //
            this.txtToiThieu.Location = new System.Drawing.Point(22, 226);
            this.txtToiThieu.Name = "txtToiThieu";
            this.txtToiThieu.PlaceholderText = "VD: 99000 (để trống = không yêu cầu)";
            this.txtToiThieu.Size = new System.Drawing.Size(306, 27);
            this.txtToiThieu.TabIndex = 12;

            //
            // lblBatDau
            //
            this.lblBatDau.AutoSize = true;
            this.lblBatDau.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblBatDau.Location = new System.Drawing.Point(352, 204);
            this.lblBatDau.Name = "lblBatDau";
            this.lblBatDau.TabIndex = 13;
            this.lblBatDau.Text = "Ngày bắt đầu";

            //
            // dtpBatDau
            //
            this.dtpBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBatDau.Location = new System.Drawing.Point(352, 226);
            this.dtpBatDau.Name = "dtpBatDau";
            this.dtpBatDau.ShowCheckBox = true;
            this.dtpBatDau.Checked = false;
            this.dtpBatDau.Size = new System.Drawing.Size(306, 27);
            this.dtpBatDau.TabIndex = 14;

            //
            // lblKetThuc
            //
            this.lblKetThuc.AutoSize = true;
            this.lblKetThuc.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblKetThuc.Location = new System.Drawing.Point(22, 274);
            this.lblKetThuc.Name = "lblKetThuc";
            this.lblKetThuc.TabIndex = 15;
            this.lblKetThuc.Text = "Ngày kết thúc";

            //
            // dtpKetThuc
            //
            this.dtpKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpKetThuc.Location = new System.Drawing.Point(22, 296);
            this.dtpKetThuc.Name = "dtpKetThuc";
            this.dtpKetThuc.ShowCheckBox = true;
            this.dtpKetThuc.Checked = false;
            this.dtpKetThuc.Size = new System.Drawing.Size(306, 27);
            this.dtpKetThuc.TabIndex = 16;

            //
            // lblAnh
            //
            this.lblAnh.AutoSize = true;
            this.lblAnh.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAnh.Location = new System.Drawing.Point(352, 274);
            this.lblAnh.Name = "lblAnh";
            this.lblAnh.TabIndex = 17;
            this.lblAnh.Text = "Đường dẫn ảnh (VD: /images/km-1.jpg)";

            //
            // txtAnh
            //
            this.txtAnh.Location = new System.Drawing.Point(352, 296);
            this.txtAnh.Name = "txtAnh";
            this.txtAnh.PlaceholderText = "/images/ten-anh.jpg";
            this.txtAnh.Size = new System.Drawing.Size(306, 27);
            this.txtAnh.TabIndex = 18;
            this.txtAnh.TextChanged += new System.EventHandler(this.txtAnh_TextChanged);

            //
            // lblXemTruoc
            //
            this.lblXemTruoc.AutoSize = true;
            this.lblXemTruoc.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblXemTruoc.Location = new System.Drawing.Point(22, 344);
            this.lblXemTruoc.Name = "lblXemTruoc";
            this.lblXemTruoc.TabIndex = 40;
            this.lblXemTruoc.Text = "Xem trước ảnh";
            //
            // khungAnh
            //
            this.khungAnh.Location = new System.Drawing.Point(22, 366);
            this.khungAnh.Name = "khungAnh";
            this.khungAnh.Size = new System.Drawing.Size(52, 52);
            this.khungAnh.TabIndex = 41;
            //
            // lblLoi
            //
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblLoi.Location = new System.Drawing.Point(22, 432);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(330, 38);
            this.lblLoi.TabIndex = 42;
            this.lblLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(426, 432);
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnHuy.FlatAppearance.BorderSize = 1;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(104, 38);
            this.btnHuy.TabIndex = 43;
            this.btnHuy.Text = "Hủy";
            //
            // btnLuu
            //
            this.btnLuu.Location = new System.Drawing.Point(538, 432);
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(179, 0, 0);
            this.btnLuu.FlatAppearance.BorderSize = 1;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(120, 38);
            this.btnLuu.TabIndex = 44;
            this.btnLuu.Text = "Thêm";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // FormThemSuaKhuyenMai
            //
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(680, 490);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.txtMa);
            this.Controls.Add(this.lblLoai);
            this.Controls.Add(this.cboLoai);
            this.Controls.Add(this.lblPhanTram);
            this.Controls.Add(this.txtPhanTram);
            this.Controls.Add(this.lblSoTien);
            this.Controls.Add(this.txtSoTien);
            this.Controls.Add(this.lblToiThieu);
            this.Controls.Add(this.txtToiThieu);
            this.Controls.Add(this.lblBatDau);
            this.Controls.Add(this.dtpBatDau);
            this.Controls.Add(this.lblKetThuc);
            this.Controls.Add(this.dtpKetThuc);
            this.Controls.Add(this.lblAnh);
            this.Controls.Add(this.txtAnh);
            this.Controls.Add(this.lblXemTruoc);
            this.Controls.Add(this.khungAnh);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormThemSuaKhuyenMai";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Khuyến mãi";
            this.Load += new System.EventHandler(this.FormThemSuaKhuyenMai_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.Label lblPhanTram;
        private System.Windows.Forms.Label lblSoTien;
        private System.Windows.Forms.Label lblToiThieu;
        private System.Windows.Forms.Label lblBatDau;
        private System.Windows.Forms.Label lblKetThuc;
        private System.Windows.Forms.Label lblAnh;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.TextBox txtPhanTram;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.TextBox txtToiThieu;
        private System.Windows.Forms.DateTimePicker dtpBatDau;
        private System.Windows.Forms.DateTimePicker dtpKetThuc;
        private System.Windows.Forms.TextBox txtAnh;
        private System.Windows.Forms.Label lblXemTruoc;
        private KhungAnh khungAnh;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
    }
}
