using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.DichVu
{
    // Thuật toán độc lập với Window, SQL và ViewModel.
    public static class TaoBanChoi
    {
        // Tạo các cặp động vật, xáo trộn rồi đưa vào bàn chơi.
        public static List<LaBai> Tao(int kichThuocBan, Random ngauNhien, bool batHieuUng, Func<string, string> timAnh)
        {
            if (kichThuocBan is < 2 or > 6) throw new ArgumentOutOfRangeException(nameof(kichThuocBan));
            int soCapCanTim = kichThuocBan * kichThuocBan / 2;
            string[] tenDongVat =
            {
                "lion", "tiger", "elephant", "monkey", "panda", "koala",
                "fox", "bear", "frog", "pig", "cow", "chicken",
                "dog", "cat", "horse", "zebra", "giraffe", "dinosaur"
            };

            // Xáo trộn danh sách động vật trước khi chọn cặp để mỗi ván bàn nhỏ không bị lặp cùng một nhóm.
            for (int i = tenDongVat.Length - 1; i > 0; i--)
            {
                int viTriNgauNhien = ngauNhien.Next(i + 1);
                (tenDongVat[i], tenDongVat[viTriNgauNhien]) =
                    (tenDongVat[viTriNgauNhien], tenDongVat[i]);
            }

            List<LaBai> danhSachTam = new List<LaBai>(soCapCanTim * 2);
            int maLaBai = 1;

            // Chỉ lấy số cặp cần thiết theo chế độ đã chọn, tìm đường dẫn ảnh một lần cho mỗi cặp.
            for (int i = 0; i < soCapCanTim; i++)
            {
                string duongDanAnh = timAnh(tenDongVat[i]);
                for (int j = 0; j < 2; j++)
                {
                    danhSachTam.Add(new LaBai
                    {
                        MaLaBai = maLaBai++,
                        MaCap = i + 1,
                        TenDongVat = tenDongVat[i],
                        DuongDanAnh = duongDanAnh,
                        DaLat = false,
                        DaGhep = false,
                        BatHieuUng = batHieuUng,
                        LaTrangTri = false
                    });
                }
            }

            // Thuật toán xáo trộn Fisher-Yates.
            for (int i = danhSachTam.Count - 1; i > 0; i--)
            {
                int viTriNgauNhien = ngauNhien.Next(i + 1);

                (danhSachTam[i], danhSachTam[viTriNgauNhien]) =
                    (danhSachTam[viTriNgauNhien], danhSachTam[i]);
            }

            var ketQua = new List<LaBai>();

            // Bàn lẻ (3x3, 5x5) có một ô trang trí ở chính giữa.
            int tongSoO = kichThuocBan * kichThuocBan;
            int viTriTrangTri = kichThuocBan % 2 == 1 ? tongSoO / 2 : -1;
            int chiSo = 0;

            for (int viTri = 0; viTri < tongSoO; viTri++)
            {
                if (viTri == viTriTrangTri)
                {
                    ketQua.Add(new LaBai
                    {
                        MaLaBai = 0,
                        MaCap = 0,
                        LaTrangTri = true
                    });
                }
                else
                {
                    ketQua.Add(danhSachTam[chiSo++]);
                }
            }

            return ketQua;
        }
    }
}
