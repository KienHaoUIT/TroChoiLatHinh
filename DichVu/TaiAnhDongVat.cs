using System.Collections.Concurrent;
using System.Windows;

namespace TroChoiLatHinh.DichVu
{
    public static class TaiAnhDongVat
    {
        private static readonly string[] CacDuoi = { ".png", ".jpg", ".jpeg" };
        private static readonly ConcurrentDictionary<string, string> BoNhoDem =
            new(StringComparer.OrdinalIgnoreCase);

        // Tìm và lưu cache đường dẫn ảnh theo tên động vật (.png/.jpg/.jpeg).
        public static string TimDuongDanAnh(string tenDongVat)
        {
            if (string.IsNullOrEmpty(tenDongVat))
            {
                return string.Empty;
            }

            return BoNhoDem.GetOrAdd(tenDongVat, TimDuongDanThucTe);
        }

        private static string TimDuongDanThucTe(string tenDongVat)
        {
            foreach (string duoi in CacDuoi)
            {
                string duongDan =
                    $"pack://application:,,,/TaiNguyen/HinhAnh/{tenDongVat}{duoi}";

                try
                {
                    var taiNguyen = Application.GetResourceStream(new Uri(duongDan, UriKind.Absolute));
                    if (taiNguyen != null)
                    {
                        taiNguyen.Stream.Dispose();
                        return duongDan;
                    }
                }
                catch (System.IO.IOException)
                {
                    // Không tìm thấy đuôi này, thử đuôi tiếp theo.
                }
            }

            return string.Empty;
        }
    }
}
