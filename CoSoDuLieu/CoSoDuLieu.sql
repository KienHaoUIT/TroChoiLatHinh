-- Chạy script này trong Supabase SQL Editor (PostgreSQL).
CREATE TABLE IF NOT EXISTS public.ket_qua_choi
(
    ma_ket_qua integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ten_nguoi_choi text NOT NULL CHECK (char_length(ten_nguoi_choi) BETWEEN 1 AND 50),
    kich_thuoc_ban integer NOT NULL CHECK (kich_thuoc_ban BETWEEN 2 AND 6),
    so_luot_lat integer NOT NULL,
    thoi_gian_choi integer NOT NULL,
    so_cap_tim_duoc integer NOT NULL,
    diem_so integer NOT NULL,
    ngay_choi timestamptz NOT NULL DEFAULT now()
);

-- Index cho lịch sử (mới nhất trước) và bảng xếp hạng theo từng chế độ.
CREATE INDEX IF NOT EXISTS idx_ket_qua_choi_ngay_choi
    ON public.ket_qua_choi (ngay_choi DESC, ma_ket_qua DESC);

CREATE INDEX IF NOT EXISTS idx_ket_qua_choi_xep_hang
    ON public.ket_qua_choi (kich_thuoc_ban, diem_so DESC, thoi_gian_choi ASC, so_luot_lat ASC, ma_ket_qua ASC);

ALTER TABLE public.ket_qua_choi ENABLE ROW LEVEL SECURITY;

-- Bảng phòng đấu 1 vs 1 online giữa 2 máy.
CREATE TABLE IF NOT EXISTS public.phong_dau
(
    ma_phong text PRIMARY KEY CHECK (char_length(ma_phong) = 6),
    kich_thuoc_ban integer NOT NULL CHECK (kich_thuoc_ban BETWEEN 2 AND 6),
    seed_ban integer NOT NULL,
    trang_thai text NOT NULL DEFAULT 'cho'
        CHECK (trang_thai IN ('cho', 'dang_choi', 'ket_thuc', 'huy')),
    ten_nguoi_1 text NOT NULL CHECK (char_length(ten_nguoi_1) BETWEEN 1 AND 50),
    so_cap_1 integer NOT NULL DEFAULT 0,
    so_luot_1 integer NOT NULL DEFAULT 0,
    thoi_gian_ms_1 integer NULL,
    bo_cuoc_1 boolean NOT NULL DEFAULT false,
    ten_nguoi_2 text NULL CHECK (ten_nguoi_2 IS NULL OR char_length(ten_nguoi_2) BETWEEN 1 AND 50),
    so_cap_2 integer NOT NULL DEFAULT 0,
    so_luot_2 integer NOT NULL DEFAULT 0,
    thoi_gian_ms_2 integer NULL,
    bo_cuoc_2 boolean NOT NULL DEFAULT false,
    nguoi_thang text NULL,
    nguoi_thua text NULL,
    ngay_tao timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS idx_phong_dau_ngay_tao
    ON public.phong_dau (ngay_tao DESC);

-- Bật RLS để chặn truy cập công khai qua REST API; kết nối Npgsql bằng role postgres vẫn hoạt động bình thường.
ALTER TABLE public.phong_dau ENABLE ROW LEVEL SECURITY;

-- Kiểm tra nhanh dữ liệu.
SELECT * FROM public.ket_qua_choi ORDER BY ngay_choi DESC LIMIT 50;
SELECT * FROM public.phong_dau ORDER BY ngay_tao DESC LIMIT 50;
