using System.IO;
using System.Text.Json;
using Npgsql;

namespace TroChoiLatHinh.DuLieu
{
    public class KetNoiDuLieu
    {
        private static readonly object _khoa = new();
        private static readonly SemaphoreSlim _khoaCauTruc = new(1, 1);
        private static volatile string? _chuoiKetNoi;
        private static volatile bool _daCapNhatCauTruc;

        public NpgsqlConnection TaoKetNoi() => new NpgsqlConnection(LayChuoiKetNoi());

        // Mở kết nối và tự động bổ sung các cột/bảng mới (chạy duy nhất 1 lần mỗi phiên ứng dụng).
        public async Task<NpgsqlConnection> MoKetNoiAsync()
        {
            var ketNoi = TaoKetNoi();
            await ketNoi.OpenAsync();
            if (!_daCapNhatCauTruc)
                await DamBaoCauTrucBangAsync(ketNoi);
            return ketNoi;
        }

        private static async Task DamBaoCauTrucBangAsync(NpgsqlConnection ketNoi)
        {
            await _khoaCauTruc.WaitAsync();
            try
            {
                if (_daCapNhatCauTruc) return;

                const string sql = @"
                    ALTER TABLE public.ket_qua_choi
                        ADD COLUMN IF NOT EXISTS loai_che_do text NOT NULL DEFAULT 'classic';

                    CREATE INDEX IF NOT EXISTS idx_ket_qua_choi_xep_hang_che_do
                        ON public.ket_qua_choi (loai_che_do, kich_thuoc_ban, diem_so DESC, thoi_gian_choi ASC, so_luot_lat ASC, ma_ket_qua ASC);

                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS ma_luot integer NOT NULL DEFAULT 1;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS mat_ket_noi_1 boolean NOT NULL DEFAULT false;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS mat_ket_noi_2 boolean NOT NULL DEFAULT false;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS san_sang_1 boolean NOT NULL DEFAULT false;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS san_sang_2 boolean NOT NULL DEFAULT false;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS bat_dau_luc timestamptz NULL;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS san_sang_tai_dau_1 boolean NOT NULL DEFAULT false;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS san_sang_tai_dau_2 boolean NOT NULL DEFAULT false;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS nhip_tim_1 timestamptz NULL;
                    ALTER TABLE public.phong_dau ADD COLUMN IF NOT EXISTS nhip_tim_2 timestamptz NULL;

                    CREATE TABLE IF NOT EXISTS public.luot_dau_online
                    (
                        ma_phong text NOT NULL REFERENCES public.phong_dau (ma_phong) ON DELETE CASCADE,
                        ma_luot integer NOT NULL CHECK (ma_luot >= 1),
                        kich_thuoc_ban integer NOT NULL CHECK (kich_thuoc_ban BETWEEN 2 AND 6),
                        seed_ban integer NOT NULL,
                        ten_nguoi_1 text NOT NULL,
                        so_cap_1 integer NOT NULL DEFAULT 0,
                        so_luot_1 integer NOT NULL DEFAULT 0,
                        thoi_gian_ms_1 integer NULL,
                        bo_cuoc_1 boolean NOT NULL DEFAULT false,
                        mat_ket_noi_1 boolean NOT NULL DEFAULT false,
                        ten_nguoi_2 text NULL,
                        so_cap_2 integer NOT NULL DEFAULT 0,
                        so_luot_2 integer NOT NULL DEFAULT 0,
                        thoi_gian_ms_2 integer NULL,
                        bo_cuoc_2 boolean NOT NULL DEFAULT false,
                        mat_ket_noi_2 boolean NOT NULL DEFAULT false,
                        nguoi_thang text NULL,
                        nguoi_thua text NULL,
                        ngay_ket_thuc timestamptz NOT NULL DEFAULT now(),
                        PRIMARY KEY (ma_phong, ma_luot)
                    );

                    ALTER TABLE public.luot_dau_online ENABLE ROW LEVEL SECURITY;";

                await using var lenh = new NpgsqlCommand(sql, ketNoi);
                await lenh.ExecuteNonQueryAsync();
                _daCapNhatCauTruc = true;
            }
            finally
            {
                _khoaCauTruc.Release();
            }
        }

        // Đọc cấu hình một lần rồi giữ lại; chỉ lưu khi đọc thành công.
        // appsettings.local.json (không commit) được ưu tiên nếu tồn tại.
        private static string LayChuoiKetNoi()
        {
            string? daLuu = _chuoiKetNoi;
            if (daLuu != null) return daLuu;

            lock (_khoa)
            {
                if (_chuoiKetNoi != null) return _chuoiKetNoi;

                string thuMuc = AppContext.BaseDirectory;
                string? chuoi = DocChuoi(Path.Combine(thuMuc, "appsettings.local.json"))
                    ?? DocChuoi(Path.Combine(thuMuc, "appsettings.json"));
                if (string.IsNullOrWhiteSpace(chuoi))
                    throw new InvalidOperationException("Chưa cấu hình kết nối AnimalMemoryDB.");

                _chuoiKetNoi = chuoi;
                return chuoi;
            }
        }

        private static string? DocChuoi(string duongDan)
        {
            if (!File.Exists(duongDan)) return null;
            using JsonDocument cauHinh = JsonDocument.Parse(File.ReadAllText(duongDan));
            if (cauHinh.RootElement.TryGetProperty("ConnectionStrings", out JsonElement danhSach)
                && danhSach.TryGetProperty("AnimalMemoryDB", out JsonElement giaTri)
                && giaTri.ValueKind == JsonValueKind.String)
            {
                string? chuoi = giaTri.GetString();
                return string.IsNullOrWhiteSpace(chuoi) ? null : chuoi;
            }
            return null;
        }
    }
}
