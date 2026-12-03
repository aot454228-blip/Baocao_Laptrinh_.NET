using HighlandsBanHang.Data;
namespace Highlands.BUS;
public static class KetNoiBUS
{
    public static CauHinhKetNoi CauHinh => Database.CauHinh;
    public static void DatCauHinh(CauHinhKetNoi c) => Database.DatCauHinh(c);
    public static void ThuKetNoi(CauHinhKetNoi c) => Database.ThuKetNoi(c);
    public static void TaoCoSoDuLieu(CauHinhKetNoi c) => Database.TaoCoSoDuLieu(c);
}
