namespace TroChoiLatHinh.MoHinh
{
    // Một dòng thống kê tổng hợp cho mỗi kích thước bàn.
    public class ThongKeCheDo
    {
        public int KichThuocBan { get; init; }
        public long SoVanChoi { get; init; }
        public long TongDiem { get; init; }
        public long TongThoiGian { get; init; }
        public int? DiemCaoNhat { get; init; }
        public double ChieuCaoCot { get; set; }
        public string CheDoHienThi => $"{KichThuocBan} × {KichThuocBan}";
        public string DiemTrungBinhHienThi => SoVanChoi == 0 ? "—" : ((decimal)TongDiem / SoVanChoi).ToString("N1");
        public string DiemCaoNhatHienThi => DiemCaoNhat?.ToString("N0") ?? "—";
        public string ThoiGianTrungBinhHienThi => SoVanChoi == 0 ? "—" : ((decimal)TongThoiGian / SoVanChoi).ToString("N1");
    }
}
