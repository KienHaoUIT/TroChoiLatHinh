using System.Windows;
using System.Windows.Media;

namespace TroChoiLatHinh.GiaoDien
{
    // Quản lý bảng màu Xanh rừng tươi (Sáng / Tối) ở tầng giao diện; không thay đổi Style hoặc ControlTemplate.
    public static class QuanLyGiaoDien
    {
        private static readonly (string Khoa, string Sang, string Toi)[] BangMau =
        {
            ("MauNen", "#F1F6F3", "#0E1614"),
            ("MauTrang", "#FFFFFF", "#17221E"),
            ("MauNenPhu", "#E8F1EC", "#1F2D28"),
            ("MauVien", "#D3E0D9", "#2B3D36"),
            ("MauHoverPhu", "#DCEAE2", "#273B34"),

            // Chủ đạo Ngọc lục bảo / Xanh rừng tươi
            ("MauXanh", "#16805E", "#3CC492"),
            ("MauXanhDam", "#0F5E45", "#7CE6BE"),
            ("MauXanhNhat", "#DCF4EA", "#183B2E"),
            ("MauChuNutChinh", "#FFFFFF", "#071C15"),

            // Điểm nhấn Cam hổ phách (cho Đấu 1 vs 1, Gợi ý)
            ("MauCamNen", "#FEF0C7", "#3D2E14"),
            ("MauCamVien", "#E59A1A", "#F59E0B"),
            ("MauCamChu", "#9A5B06", "#FDE08D"),

            // Sắc thái dịu cho 4 loại thẻ thống kê / chỉ số
            ("MauMint", "#E4F1FA", "#182E3F"),
            ("MauChuBien", "#1B6399", "#7CC4FA"),
            ("MauVang", "#FEF5D4", "#3B3016"),
            ("MauChuVang", "#A86307", "#FCD34D"),
            ("MauHong", "#FDECEC", "#3D2126"),
            ("MauChuHong", "#BE2A2A", "#FCA5A5"),
            ("MauTim", "#EFEAFD", "#2D2744"),

            // Chữ cơ bản
            ("MauChu", "#172922", "#EDF5F1"),
            ("MauChuPhu", "#566E64", "#92ABA1"),

            // Thẻ bài sinh động, có chiều sâu
            ("MauLaBai", "#21946D", "#22785A"),
            ("MauLaBaiVien", "#187052", "#359E79"),
            ("MauLaBaiMo", "#FFFDF7", "#23312C"),
            ("MauLaBaiGhep", "#D8F6E8", "#184232"),

            // Tiến độ, tạm dừng, gợi ý
            ("MauTamDung", "#E9F2ED", "#17221E"),
            ("MauGoiY", "#FEF2C7", "#3B2F15"),
            ("MauThanhTienDo", "#DCE8E2", "#253630"),
            ("MauTienDo", "#1B946B", "#3CC492"),

            // Huy chương Vàng - Bạc - Đồng (Top 1 / 2 / 3)
            ("MauHangVang", "#FFF2C2", "#423414"),
            ("MauVienVang", "#E5B432", "#D9A326"),
            ("MauHangBac", "#E9EFF4", "#27323B"),
            ("MauVienBac", "#9BAAB8", "#6C7E8F"),
            ("MauHangDong", "#FBE4D0", "#3F291E"),
            ("MauVienDong", "#D48854", "#B86E3E"),

            ("MauChuNhan", "#126248", "#9DE8C9"),
            ("MauTrangTriChu", "#7F9B8F", "#6F8B7F"),
            ("MauVienChon", "#16805E", "#3CC492"),
            ("MauChonDong", "#16805E", "#288062"),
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
