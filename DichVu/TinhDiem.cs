namespace TroChoiLatHinh.DichVu
{
    // Công thức giữ nguyên từ bước 9; không phụ thuộc giao diện hoặc SQL.
    public static class TinhDiem
    {
        public static int Tinh(int soLuotLat, int thoiGianGiay, int diemTruGoiY)
            => (int)Math.Max(0L, 1000L - soLuotLat * 10L - thoiGianGiay * 2L - diemTruGoiY);
    }
}
