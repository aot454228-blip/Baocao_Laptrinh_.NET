using Highlands.BUS;
using System;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Forms;
namespace HighlandsKhachHang;

internal static class Ui
{
    public static Button Button(string text, Action action, bool primary = true)
    {
        using var measureFont = new Font("Segoe UI",10,FontStyle.Bold);
        var b = new NutBam { Text = text, Kieu = primary ? KieuNut.Chinh : KieuNut.Thuong,
            AutoSize = false, Size = new Size(Math.Max(96, TextRenderer.MeasureText(text, measureFont).Width + 30), 42),
            Margin = new Padding(4), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        b.Click += (s,e) => Run(action);
        return b;
    }
    public static void Run(Action a) { try { a(); } catch (Exception ex) { MessageBox.Show(ex.Message,"Highlands Coffee",MessageBoxButtons.OK,MessageBoxIcon.Warning);
             } }
    public static Label Label(string s,int size=10,bool bold=false) => new() { Text=s, AutoSize=true, Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular), ForeColor=Theme.Chu, Margin=new Padding(4,8,4,4) };
    
    public static Label Muted(string s,int size=10) { var l=Label(s,size); l.ForeColor=Theme.Muted;
         return l; }
    public static TextBox Text(string s="",int max=100,bool secret=false) => new() { Text=s,MaxLength=max,UseSystemPasswordChar=secret,Width=300,Font=new Font("Segoe UI",11),Margin=new Padding(4),BorderStyle=BorderStyle.FixedSingle };
    
    public static OBo Input(TextBox t,int width=360,int height=44)
    {
        var p=new OBo { Width=width,Height=height,Margin=new Padding(4,2,4,10),BanKinh=8 };
        t.BorderStyle=BorderStyle.None; t.BackColor=Color.White;
        p.Controls.Add(t);
        void LayoutInput(){t.SetBounds(12,t.Multiline?9:Math.Max(5,(p.Height-t.PreferredHeight)/2),Math.Max(20,p.Width-24),t.Multiline?Math.Max(20,p.Height-18):t.PreferredHeight);
            }
        p.Resize+=(s,e)=>LayoutInput(); t.MultilineChanged+=(s,e)=>LayoutInput(); LayoutInput();
        
        return p;
    }
    public static FlowLayoutPanel Bar()=>new(){Dock=DockStyle.Top,Height=64,Padding=new Padding(10,7,10,7),BackColor=Color.White,WrapContents=false,AutoScroll=true};
    
    public static DataGridView Grid()
    {
        var g=new DataGridView{Dock=DockStyle.Fill,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,MultiSelect=false,RowHeadersVisible=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect};
        
        UiHelper.KieuBang(g); g.AutoGenerateColumns=true; g.RowTemplate.Height=46;g.ColumnHeadersHeight=42;
        
        g.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.True;
        g.DefaultCellStyle.Padding=new Padding(5,2,5,2);
        g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(249,250,251);
        g.DataBindingComplete+=(s,e)=>{
            foreach(DataGridViewColumn c in g.Columns){
                if(c.HeaderText.Contains("tiền",StringComparison.OrdinalIgnoreCase)||c.HeaderText=="Đơn giá") {c.DefaultCellStyle.Format="N0";
                    c.DefaultCellStyle.FormatProvider=Theme.Vi;c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;
                    }
                if(c.HeaderText=="Ngày đặt") c.DefaultCellStyle.Format="dd/MM/yyyy HH:mm";
            }
        };
        g.CellFormatting+=(s,e)=>{if(e.ColumnIndex>=0 && g.Columns[e.ColumnIndex].HeaderText=="Trạng thái") e.CellStyle.ForeColor=Convert.ToString(e.Value) switch {"Hoàn thành"=>Theme.Ok,"Chờ xác nhận"=>Color.FromArgb(180,83,9),"Đã xác nhận"=>Color.FromArgb(37,99,235),_=>Theme.Muted};
            };
        return g;
    }
    public static object Selected(DataGridView g,int column=0){if(g.CurrentRow==null)throw new InvalidOperationException("Hãy chọn một dòng.");
        return g.CurrentRow.Cells[column].Value;}
    public static void Info(string s)=>MessageBox.Show(s,"Highlands Coffee",MessageBoxButtons.OK,MessageBoxIcon.Information);
    
    public static bool Ask(string s)=>MessageBox.Show(s,"Highlands Coffee",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
    
}

internal sealed class Fields : Form
{
    readonly FlowLayoutPanel stack=new(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(24,12,24,12),BackColor=Color.White};
    
    readonly FlowLayoutPanel footer=new(){Dock=DockStyle.Bottom,Height=76,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(16,12,16,8),BackColor=Theme.Nen};
    
    public Fields(string title,int height=480,Control summary=null)
    {
        Text=title; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(560,Math.Min(height+95,Math.Max(330,Screen.FromPoint(System.Windows.Forms.Cursor.Position).WorkingArea.Height-100)));
         MinimumSize=new Size(440,340); Font=new Font("Segoe UI",10); BackColor=Color.White; AutoScaleMode=AutoScaleMode.Dpi;
         ShowInTaskbar=false;
        var header=new Panel{Dock=DockStyle.Top,Height=90,BackColor=Theme.Brand,Padding=new Padding(24,12,20,8)};
        
        var eyebrow=Ui.Label("HIGHLANDS COFFEE  /  KHÁCH HÀNG",9,true);eyebrow.ForeColor=Color.White;
        eyebrow.Location=new Point(24,12);header.Controls.Add(eyebrow);
        var h=Ui.Label(title,20,true);h.ForeColor=Color.White;h.Location=new Point(22,34);h.AutoSize=false;
        h.Size=new Size(510,42);h.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;h.AutoEllipsis=true;
        header.Controls.Add(h);
        if(summary==null)Controls.Add(stack);
        else
        {
            var area=Screen.FromPoint(System.Windows.Forms.Cursor.Position).WorkingArea;
            MinimumSize=new Size(440,Math.Min(540,Math.Max(340,area.Height-40)));
            ClientSize=new Size(Math.Min(1040,Math.Max(440,area.Width-70)),ClientSize.Height);
            var split=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,BackColor=Theme.Nen,Padding=new Padding(8),GrowStyle=TableLayoutPanelGrowStyle.FixedSize};
            
            stack.Margin=new Padding(4);summary.Margin=new Padding(4);
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            split.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            split.Controls.Add(stack,0,0);split.Controls.Add(summary,1,0);Controls.Add(split);
            bool? vertical=false;
            void FitSplit()
            {
                bool narrow=split.ClientSize.Width<LayoutHelper.Px(split,800);
                if(vertical==narrow)return;vertical=narrow;
                split.SuspendLayout();
                try
                {
                    split.Controls.Remove(stack);split.Controls.Remove(summary);split.ColumnStyles.Clear();
                    split.RowStyles.Clear();
                    split.ColumnCount=narrow?1:2;split.RowCount=narrow?2:1;
                    split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,narrow?100:50));
                    split.RowStyles.Add(new RowStyle(SizeType.Percent,narrow?58:100));
                    if(narrow)split.RowStyles.Add(new RowStyle(SizeType.Percent,42));else split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
                    
                    split.Controls.Add(stack,0,0);split.Controls.Add(summary,narrow?0:1,narrow?1:0);
                    
                }
                finally{split.ResumeLayout();}
            }
            split.SizeChanged+=(s,e)=>FitSplit();FitSplit();
        }
        Controls.Add(footer);Controls.Add(header);
        LayoutHelper.CenterStack(stack, 520, 12);
    }
    public TextBox Field(string label,string value="",int max=100,bool secret=false)
    {stack.Controls.Add(Ui.Label(label,10,true));var t=Ui.Text(value,max,secret);var box=Ui.Input(t,390);
        stack.Controls.Add(box);t.MultilineChanged+=(s,e)=>{if(t.Multiline)box.Height=110;};return t;
        }
    public void Add(Control c){stack.Controls.Add(c);}
    public void Finish(string caption,Action action)
    {var b=Ui.Button(caption,()=>{action();DialogResult=DialogResult.OK;Close();});footer.Controls.Add(b);
        var cancel=Ui.Button("Quay lại",()=>{DialogResult=DialogResult.Cancel;Close();},false);footer.Controls.Add(cancel);
        AcceptButton=b;CancelButton=cancel;}
}

internal sealed class LoginForm:Form
{
    public long UserId{get;private set;}
    public LoginForm()
    {
        Icon=LogoHelper.BieuTuong;Text="Highlands Coffee | Khách hàng";StartPosition=FormStartPosition.CenterScreen;
        ClientSize=new Size(920,620);MinimumSize=new Size(720,480);FormBorderStyle=FormBorderStyle.Sizable;
        MaximizeBox=true;BackColor=Color.White;AutoScaleMode=AutoScaleMode.Dpi;Font=new Font("Segoe UI",10);
        
        var left=new Panel{Dock=DockStyle.Left,Width=360,BackColor=Theme.Brand};
        left.Paint+=(s,e)=>{var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen=new Pen(Color.FromArgb(30,255,255,255),2);for(int i=0;i<5;i++)g.DrawEllipse(pen,left.Width-200+i*18,left.Height-180+i*18,330-i*36,330-i*36);
            LogoHelper.Ve(g,new Rectangle(24,28,Math.Max(1,left.Width-48),145),true);};
        void BrandText(string text,int y,int height,int size,bool bold,Color color){var l=Ui.Label(text,size,bold);
            l.AutoSize=false;l.SetBounds(34,y,292,height);l.ForeColor=color;l.BackColor=Color.Transparent;
            l.TextAlign=ContentAlignment.MiddleCenter;l.AutoEllipsis=true;left.Controls.Add(l);}
        BrandText("KHÔNG GIAN KHÁCH HÀNG",185,30,10,true,Color.White);
        BrandText("Hương vị quen thuộc.\nTrải nghiệm mới.",220,102,23,true,Color.White);
        BrandText("Khám phá thực đơn, đặt món yêu thích và theo dõi đơn hàng của bạn.",336,88,11,false,Color.FromArgb(255,225,225));
        

        var right=new Panel{Dock=DockStyle.Fill,BackColor=Color.White};
        var p=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(48,26,24,18)};
        
        right.Controls.Add(p);Controls.Add(right);Controls.Add(left);
        void FitBrand(){left.Width=Math.Max(LayoutHelper.Px(this,250),ClientSize.Width*40/100);foreach(Control c in left.Controls){int gap=LayoutHelper.Px(left,24);
                c.Left=gap;c.Width=Math.Max(1,left.ClientSize.Width-2*gap);c.Visible=c.Bottom<left.ClientSize.Height-gap;
                }left.Invalidate();}
        Resize+=(s,e)=>FitBrand();
        var tag=Ui.Label("CHÀO MỪNG TRỞ LẠI",10,true);tag.ForeColor=Theme.Brand;p.Controls.Add(tag);
        
        p.Controls.Add(Ui.Label("Đăng nhập",27,true));var intro=Ui.Muted("Đăng nhập để thưởng thức Highlands theo cách của bạn.");
        intro.MaximumSize=new Size(360,0);p.Controls.Add(intro);
        var u=Ui.Text("",50);var pw=Ui.Text("",128,true);UiHelper.GoiY(u,"Nhập tên đăng nhập");UiHelper.GoiY(pw,"Nhập mật khẩu");
        
        p.Controls.Add(Ui.Label("Tên đăng nhập",10,true));p.Controls.Add(Ui.Input(u));p.Controls.Add(Ui.Label("Mật khẩu",10,true));
        p.Controls.Add(Ui.Input(pw));
        var show=new CheckBox{Text="Hiện mật khẩu",AutoSize=true,Margin=new Padding(5,0,4,2),ForeColor=Theme.Muted};
        show.CheckedChanged+=(s,e)=>pw.UseSystemPasswordChar=!show.Checked;p.Controls.Add(show);
        
        var error=Ui.Label("",9);error.AutoSize=false;error.Size=new Size(360,42);error.ForeColor=Theme.Err;
        p.Controls.Add(error);
        var b=Ui.Button("ĐĂNG NHẬP",()=>{error.Text="";if(string.IsNullOrWhiteSpace(u.Text)||string.IsNullOrEmpty(pw.Text)){error.Text="Vui lòng nhập tên đăng nhập và mật khẩu.";return;}try{Cursor=Cursors.WaitCursor;UserId=KhachBUS.Login(u.Text,pw.Text);pw.Clear();DialogResult=DialogResult.OK;Close();}catch(Exception ex){error.Text=ex.Message;}finally{Cursor=Cursors.Default;}});
        b.Size=new Size(360,48);p.Controls.Add(b);AcceptButton=b;
        var register=Ui.Button("Chưa có tài khoản?  Đăng ký ngay",()=>{
            var login=CustomerModule.Register(this);if(login!=null){u.Text=login;pw.Clear();pw.Focus();error.Text="";}
        },false);register.Size=new Size(360,42);p.Controls.Add(register);LayoutHelper.CenterStack(p,400,24);
        FitBrand();Shown+=(s,e)=>{var area=Screen.FromControl(this).WorkingArea;Size=new Size(Math.Min(Width,area.Width),Math.Min(Height,area.Height));
            CenterToScreen();u.Focus();};
    }
}
