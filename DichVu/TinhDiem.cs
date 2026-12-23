namespace TroChoiLatHinh.DichVu
{
    // Công thức tính điểm không phụ thuộc giao diện hoặc SQL.
    public static class TinhDiem
    {
        public static int TinhThuongCombo(int chuoiCombo)
            => chuoiCombo < 2 ? 0 : Math.Min((chuoiCombo - 1) * 20, 100);

        public static int Tinh(int soLuotLat, int thoiGianGiay, int diemTruGoiY, int diemThuongCombo = 0)
            => (int)Math.Max(0L, 1000L - soLuotLat * 10L - thoiGianGiay * 2L - diemTruGoiY + diemThuongCombo);
    }
}
