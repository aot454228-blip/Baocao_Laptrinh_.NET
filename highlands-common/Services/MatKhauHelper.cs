using System;
using System.Security.Cryptography;

namespace HighlandsBanHang.Services
{
    // Băm mật khẩu bằng PBKDF2-SHA256 + muối ngẫu nhiên riêng từng tài khoản.
    // Định dạng lưu: pbkdf2-sha256$<số vòng lặp>$<muối base64>$<băm base64>. Không bao giờ lưu mật khẩu gốc.
    public static class MatKhauHelper
    {
        private const string TienTo = "pbkdf2-sha256";
        private const int VongLap = 120000;
        private const int DoDaiMuoi = 16;
        private const int DoDaiBam = 32;
        public const int DoDaiToiThieu = 6;

        public static string Bam(string matKhau)
        {
            byte[] muoi = new byte[DoDaiMuoi];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(muoi);
            }
            byte[] bam = Tinh(matKhau, muoi, VongLap);
            return TienTo + "$" + VongLap + "$" + Convert.ToBase64String(muoi) + "$" + Convert.ToBase64String(bam);
        }

        public static bool KiemTra(string matKhau, string daLuu)
        {
            try
            {
                string[] p = (daLuu ?? "").Split('$');
                if (p.Length != 4 || p[0] != TienTo) return false;
                int vong = int.Parse(p[1]);
                byte[] muoi = Convert.FromBase64String(p[2]);
                byte[] mong = Convert.FromBase64String(p[3]);
                byte[] bam = Tinh(matKhau ?? "", muoi, vong);
                return GiongNhau(bam, mong);
            }
            catch
            {
                return false;
            }
        }

        // Thời gian tính xấp xỉ như khi có tài khoản thật, để không lộ tên đăng nhập nào tồn tại
        public static void TinhGiaDeCanBangThoiGian(string matKhau)
        {
            Tinh(matKhau ?? "", new byte[DoDaiMuoi], VongLap);
        }

        // Trả về thông báo lỗi nếu mật khẩu không đạt yêu cầu, null nếu hợp lệ
        public static string KiemTraDoManh(string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < DoDaiToiThieu)
                return "Mật khẩu phải có ít nhất " + DoDaiToiThieu + " ký tự.";
            if (matKhau.Trim().Length == 0)
                return "Mật khẩu không được chỉ gồm khoảng trắng.";
            return null;
        }

        private static byte[] Tinh(string matKhau, byte[] muoi, int vong)
        {
            using (Rfc2898DeriveBytes d = new Rfc2898DeriveBytes(matKhau, muoi, vong, HashAlgorithmName.SHA256))
            {
                return d.GetBytes(DoDaiBam);
            }
        }

        // So sánh thời gian không đổi
        private static bool GiongNhau(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int kq = 0;
            for (int i = 0; i < a.Length; i++) kq |= a[i] ^ b[i];
            return kq == 0;
        }
    }
}
