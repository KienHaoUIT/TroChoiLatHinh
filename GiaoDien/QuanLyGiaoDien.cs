using System.Windows;
using System.Windows.Media;

namespace TroChoiLatHinh.GiaoDien
{
    // Quản lý bảng màu Xanh rừng (Sáng / Tối) ở tầng giao diện; không thay đổi Style hoặc ControlTemplate.
    public static class QuanLyGiaoDien
    {
        private static readonly (string Khoa, string Sang, string Toi)[] BangMau =
        {
            ("MauNen", "#F3F6F4", "#101715"),
            ("MauTrang", "#FFFFFF", "#18221F"),
            ("MauNenPhu", "#EAF1ED", "#202D28"),
            ("MauVien", "#D7E2DC", "#2B3B35"),
            ("MauHoverPhu", "#DFEAE4", "#283933"),

            ("MauXanh", "#1F7A5A", "#3DB88B"),
            ("MauXanhDam", "#145941", "#7CE0BA"),
            ("MauXanhNhat", "#E0F2EA", "#1C3A2F"),
            ("MauChuNutChinh", "#FFFFFF", "#0A1D16"),

            ("MauMint", "#DFF3EA", "#1B3B2F"),
            ("MauVang", "#FEF3C7", "#3D3118"),
            ("MauHong", "#FDE8E8", "#3E2226"),
            ("MauChuHong", "#B91C1C", "#FCA5A5"),
            ("MauTim", "#EAE8FA", "#2D2944"),

            ("MauChu", "#1A2B24", "#ECF4F0"),
            ("MauChuPhu", "#5A7066", "#91A99F"),

            ("MauLaBai", "#278564", "#246B52"),
            ("MauLaBaiVien", "#1D6B50", "#338A6B"),
            ("MauLaBaiMo", "#FFFDF7", "#23302C"),
            ("MauLaBaiGhep", "#DEF5EA", "#1A3E30"),

            ("MauTamDung", "#EBF2EE", "#18221F"),
            ("MauGoiY", "#FEF3C7", "#3B2F17"),
            ("MauThanhTienDo", "#DFE9E3", "#263530"),
            ("MauTienDo", "#238764", "#3DB88B"),

            ("MauHangBac", "#E8EEF2", "#263138"),
            ("MauHangDong", "#F7E4D4", "#3A2820"),
            ("MauChuNhan", "#145941", "#9DE8C9"),
            ("MauTrangTriChu", "#8CA399", "#6F877D"),
            ("MauVienChon", "#1F7A5A", "#3DB88B"),
            ("MauChonDong", "#1F7A5A", "#2A7D60"),
        };

        // Được gọi trên UI thread từ ViewModel cài đặt.
        public static void ApDung(bool giaoDienToi)
        {
            var taiNguyen = Application.Current?.Resources;
            if (taiNguyen == null) return;
            foreach (var (khoa, sang, toi) in BangMau)
            {
                var mau = giaoDienToi ? toi : sang;
                var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(mau));
                brush.Freeze();
                taiNguyen[khoa] = brush;
            }
        }
    }
}
