using System.Windows;
using System.Windows.Media;

namespace TroChoiLatHinh.GiaoDien
{
    // Quản lý bảng màu Xanh dương - Ngọc (Sáng / Tối) ở tầng giao diện; không thay đổi Style hoặc ControlTemplate.
    public static class QuanLyGiaoDien
    {
        private static readonly (string Khoa, string Sang, string Toi)[] BangMau =
        {
            ("MauNen", "#EDF5FB", "#111B28"),
            ("MauTrang", "#FFFFFF", "#1D2B3A"),
            ("MauNenPhu", "#F2F8FC", "#233547"),
            ("MauVien", "#D6E4F0", "#384E64"),
            ("MauHoverPhu", "#E3EFF9", "#2B4258"),

            ("MauXanh", "#4F91C9", "#7CC0F0"),
            ("MauXanhDam", "#2C5A7E", "#B3DCF9"),
            ("MauXanhNhat", "#DCECF8", "#253F56"),

            ("MauMint", "#D7F0E4", "#1F453B"),
            ("MauVang", "#FFEAB8", "#4D3D20"),
            ("MauHong", "#FADAD8", "#4E2E36"),
            ("MauChuHong", "#B4232C", "#FDA4AF"),
            ("MauTim", "#E7DDF8", "#3E3352"),

            ("MauChu", "#243E52", "#EDF4FA"),
            ("MauChuPhu", "#6B8296", "#A9BDD0"),

            ("MauLaBai", "#5A9BD3", "#34658F"),
            ("MauLaBaiDam", "#3B78AE", "#23496B"),
            ("MauLaBaiVien", "#2D6394", "#4B83B4"),
            ("MauLaBaiMo", "#FFFDF7", "#253646"),
            ("MauLaBaiGhep", "#D3F3E2", "#1E4637"),

            ("MauTamDung", "#E8F1F7", "#1D2B3A"),
            ("MauGoiY", "#FFF1CC", "#4A3B20"),
            ("MauThanhTienDo", "#E1ECF4", "#324659"),
            ("MauTienDo", "#36967B", "#66D4B2"),

            ("MauHangVang", "#FFF0BE", "#4C3C1B"),
            ("MauVienVang", "#E6B437", "#D4A12A"),
            ("MauChuVang", "#9A5D06", "#FCD34D"),
            ("MauHangBac", "#E4EBF2", "#324252"),
            ("MauVienBac", "#9AAAB9", "#6E8296"),
            ("MauHangDong", "#F6DCC6", "#52372A"),
            ("MauVienDong", "#D28B5B", "#B57044"),

            ("MauChuNhan", "#1F5C4E", "#B8F3D8"),
            ("MauTrangTriChu", "#8DA5B6", "#8EA6BC"),
            ("MauVienChon", "#3577AE", "#7CC0F0"),
            ("MauChonDong", "#3875A8", "#356B99"),
            ("MauNenIconThe", "#80FFFFFF", "#26FFFFFF"),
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
