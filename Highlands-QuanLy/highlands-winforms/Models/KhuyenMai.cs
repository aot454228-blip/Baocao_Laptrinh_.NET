namespace HighlandsWinForms.Models
{
    public class KhuyenMai
    {
        public long Id { get; set; }
        public string Ten { get; set; }
        public double PhanTramGiam { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string HinhAnh { get; set; }
        public string Ma { get; set; }
        public string Loai { get; set; }          // PHAN_TRAM hoặc GIAM_TIEN
        public long? SoTienGiam { get; set; }
        public long? DonToiThieu { get; set; }
    }
}
