using System;
using System.IO;
using System.Text.Json;

namespace TroChoiLatHinh.MoHinh
{
    // Cấu hình riêng theo tài khoản Windows, không thay đổi chuỗi kết nối SQL.
    public class CaiDatTroChoi
    {
        public bool GiaoDienToi { get; set; } = false;
        public bool BatNhacNen { get; set; } = true;
        public double AmLuongNhacNen { get; set; } = 40;
        public bool BatAmThanh { get; set; } = true;
        public double AmLuongHieuUng { get; set; } = 60;
        public bool BatHieuUngChuyenDong { get; set; } = true;
        public bool BatShowSom { get; set; } = true;

        private static string DuongDan => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TroChoiLatHinh", "caidat.json");

        public static CaiDatTroChoi Doc()
        {
            try
            {
                if (!File.Exists(DuongDan)) return new();
                var c = JsonSerializer.Deserialize<CaiDatTroChoi>(File.ReadAllText(DuongDan)) ?? new();
                c.AmLuongNhacNen = ChuanHoa(c.AmLuongNhacNen, 40);
                c.AmLuongHieuUng = ChuanHoa(c.AmLuongHieuUng, 60);
                return c;
            }
            catch (Exception) { return new(); }
        }

        public static double ChuanHoa(double giaTri, double macDinh) =>
            double.IsFinite(giaTri) ? Math.Clamp(giaTri, 0, 100) : macDinh;

        public void Luu()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DuongDan)!);
            string tepTam = DuongDan + ".tmp";
            File.WriteAllText(tepTam, JsonSerializer.Serialize(this,
                new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tepTam, DuongDan, overwrite: true);
        }
    }
}
