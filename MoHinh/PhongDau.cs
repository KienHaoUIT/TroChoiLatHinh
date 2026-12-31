namespace TroChoiLatHinh.MoHinh
{
    // Trạng thái một phòng đấu 1 vs 1 lưu trong bảng public.phong_dau.
    public class PhongDau
    {
        public string MaPhong { get; set; } = string.Empty;
        public int MaLuot { get; set; } = 1;
        public int KichThuocBan { get; set; }
        public int SeedBan { get; set; }
        public string TrangThai { get; set; } = "cho";

        public string TenNguoi1 { get; set; } = string.Empty;
        public int SoCap1 { get; set; }
        public int SoLuot1 { get; set; }
        public int? ThoiGianMs1 { get; set; }
        public bool BoCuoc1 { get; set; }
        public bool MatKetNoi1 { get; set; }
        public bool SanSang1 { get; set; }
        public bool SanSangTaiDau1 { get; set; }

        public string? TenNguoi2 { get; set; }
        public int SoCap2 { get; set; }
        public int SoLuot2 { get; set; }
        public int? ThoiGianMs2 { get; set; }
        public bool BoCuoc2 { get; set; }
        public bool MatKetNoi2 { get; set; }
        public bool SanSang2 { get; set; }
        public bool SanSangTaiDau2 { get; set; }

        public string? NguoiThang { get; set; }
        public string? NguoiThua { get; set; }
        public DateTime NgayTao { get; set; }
        public int ChoBatDauMs { get; set; }

        // Trả về: 1 (người 1 thắng), 2 (người 2 thắng), 0 (hòa), -1 (chưa xong).
        public int XacDinhSlotThang()
        {
            if (TrangThai != "ket_thuc") return -1;
            if (BoCuoc1 && !BoCuoc2) return 2;
            if (BoCuoc2 && !BoCuoc1) return 1;
            if (ThoiGianMs1 is not null && ThoiGianMs2 is null) return 1;
            if (ThoiGianMs2 is not null && ThoiGianMs1 is null) return 2;
            if (ThoiGianMs1 is null || ThoiGianMs2 is null) return 0;
            if (ThoiGianMs1.Value != ThoiGianMs2.Value)
                return ThoiGianMs1.Value < ThoiGianMs2.Value ? 1 : 2;
            if (SoLuot1 != SoLuot2)
                return SoLuot1 < SoLuot2 ? 1 : 2;
            return 0;
        }

        public static string DinhDangThoiGian(int? thoiGianMs, bool boCuoc, bool matKetNoi = false)
        {
            if (matKetNoi) return "Mất kết nối";
            if (boCuoc) return "Bỏ cuộc";
            if (thoiGianMs is null) return "Chưa hoàn thành";
            return $"{thoiGianMs.Value / 1000.0:0.00} giây";
        }
    }
}
