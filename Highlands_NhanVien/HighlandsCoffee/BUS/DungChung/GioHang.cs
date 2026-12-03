using System;
using System.Collections.Generic;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Services
{
    public class GioHang
    {
        public const int ToiDaMoiDong = DongGioHang.ToiDaMoiDong;

        private readonly List<DongGioHang> dong = new List<DongGioHang>();

        public IList<DongGioHang> Dong
        {
            get { return dong; }
        }

        public bool Rong
        {
            get { return dong.Count == 0; }
        }

        public int TongSoLy
        {
            get
            {
                int n = 0;
                foreach (DongGioHang d in dong) n += d.SoLuong;
                return n;
            }
        }

        public long TamTinh
        {
            get
            {
                long t = 0;
                foreach (DongGioHang d in dong) t += d.ThanhTien;
                return t;
            }
        }

        public void Them(DongGioHang moi)
        {
            string khoa = moi.Khoa();
            foreach (DongGioHang d in dong)
            {
                if (d.Khoa() == khoa)
                {
                    d.SoLuong = Math.Min(ToiDaMoiDong, d.SoLuong + moi.SoLuong);
                    return;
                }
            }
            moi.SoLuong = Math.Max(1, Math.Min(ToiDaMoiDong, moi.SoLuong));
            dong.Add(moi);
        }

        // Thay dòng cũ bằng dòng đã sửa (nếu trùng dòng khác thì gộp vào dòng đó)
        public void Thay(DongGioHang cu, DongGioHang moi)
        {
            int i = dong.IndexOf(cu);
            if (i < 0) { Them(moi); return; }
            dong.RemoveAt(i);
            string khoa = moi.Khoa();
            foreach (DongGioHang d in dong)
            {
                if (d.Khoa() == khoa)
                {
                    d.SoLuong = Math.Min(ToiDaMoiDong, d.SoLuong + moi.SoLuong);
                    return;
                }
            }
            dong.Insert(Math.Min(i, dong.Count), moi);
        }

        // Đổi số lượng; về 0 thì bỏ dòng
        public void DoiSoLuong(DongGioHang d, int delta)
        {
            int n = d.SoLuong + delta;
            if (n <= 0) dong.Remove(d);
            else d.SoLuong = Math.Min(ToiDaMoiDong, n);
        }

        public void Xoa(DongGioHang d)
        {
            dong.Remove(d);
        }

        public void XoaHet()
        {
            dong.Clear();
        }
    }
}
