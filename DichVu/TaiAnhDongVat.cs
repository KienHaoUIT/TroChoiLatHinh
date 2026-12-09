using System.Windows;

namespace TroChoiLatHinh.DichVu
{
    public static class TaiAnhDongVat
    {
        // Tìm file ảnh theo tên động vật, thử các đuôi .png/.jpg/.jpeg.
        public static string TimDuongDanAnh(string tenDongVat)
        {
            if (string.IsNullOrEmpty(tenDongVat))
            {
                return string.Empty;
            }

            string[] cacDuoi = { ".png", ".jpg", ".jpeg" };
            foreach (string duoi in cacDuoi)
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
