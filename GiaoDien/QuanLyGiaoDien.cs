using System.Windows;
using System.Windows.Media;

namespace TroChoiLatHinh.GiaoDien
{
    // Quản lý bảng màu ở tầng giao diện; không thay đổi Style hoặc ControlTemplate.
    public static class QuanLyGiaoDien
    {
        private static readonly (string Khoa, string Sang, string Toi)[] BangMau =
        {
            ("MauNen", "#EDF5FB", "#111B28"),
            ("MauTrang", "#FFFFFF", "#1D2B3A"),
            ("MauVien", "#D8E5EE", "#40576C"),
            ("MauXanh", "#4F91C9", "#8AC4EF"),
            ("MauXanhDam", "#315F83", "#A9D5F5"),
            ("MauXanhNhat", "#DCECF8", "#263F55"),
            ("MauMint", "#D7F0E4", "#21483D"),
            ("MauVang", "#FFE8B5", "#503F24"),
            ("MauHong", "#F8D9D7", "#513139"),
            ("MauTim", "#E7DDF8", "#403454"),
            ("MauChu", "#29465B", "#EDF4FA"),
            ("MauChuPhu", "#71869A", "#BACBDC"),
            ("MauLaBai", "#78A9D2", "#386A93"),
            ("MauLaBaiMo", "#FFF0C9", "#5A4A2C"),
            ("MauLaBaiGhep", "#CDEEDB", "#24503C"),
            ("MauNenPhu", "#F2F8FC", "#233547"),
            ("MauTamDung", "#E8F0F4", "#233547"),
            ("MauGoiY", "#FFF0C9", "#503F24"),
            ("MauThanhTienDo", "#E5EEF3", "#3B4F61"),
            ("MauHangBac", "#E3E9F0", "#364657"),
            ("MauHangDong", "#F4D9C3", "#583D30"),
            ("MauChuNhan", "#245B50", "#C6F3DD"),
            ("MauTrangTriChu", "#91A7B5", "#BACBDC"),
            ("MauVienChon", "#315F83", "#F6CC75"),
            ("MauTienDo", "#39866E", "#75CFAC"),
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
