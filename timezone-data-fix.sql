-- ============================================================================
-- ARENIO — TIMEZONE DATA FIX (Asia/Baku refactor)
-- ============================================================================
-- Bu skript AVTOMATİK İCRA EDİLMİR. Əvvəlcə AUDIT hissəsini işlədib nəticəyə
-- baxın, yalnız sonra FIX hissəsini BİR DƏFƏ icra edin.
--
-- Problem:
--   Refaktordan ƏVVƏL BlockTimeAsync `DateTime.SpecifyKind(value, Utc)` edirdi.
--   Frontend 18:00 Bakı göndərirdi, DB-yə "18:00 UTC" kimi yazılırdı —
--   yəni saxlanmış an həqiqi andan 4 saat GEC-dir (Bakı divar rəqəmləri UTC
--   etiketi ilə saxlanıb).
--
--   Bookings cədvəlində isə köhnə kod Kind=Unspecified dəyəri birbaşa yazmağa
--   çalışırdı və Npgsql exception atırdı ("Cannot write DateTime with
--   Kind=Unspecified...") — ona görə köhnə yol ilə yaranmış booking sətirləri
--   ya yoxdur, ya da hansısa müvəqqəti workaround ilə eyni +4 sürüşmə ilə
--   yazılıb. AUDIT ilə yoxlayın.
--
-- Refaktordan SONRA yazılan bütün yeni sətirlər düzgün UTC-dir və bu skriptə
-- toxunulmamalıdır — ona görə skripti refaktoru deploy etməzdən ƏVVƏL,
-- backend dayandırılmış halda icra etmək lazımdır.
-- ============================================================================

-- ---------------------------------------------------------------------------
-- 1) AUDIT — sürüşmüş görünən sətirləri müəyyən et
-- ---------------------------------------------------------------------------
-- Bloklanmış slotlar: Bakı divar saatı kimi baxanda stadionun iş saatlarına
-- düşməli, UTC kimi baxanda isə adətən gecə saatlarına düşür.
SELECT bs."Id",
       bs."StadiumId",
       bs."StartTime"                              AS stored_utc_instant,
       bs."StartTime" AT TIME ZONE 'Asia/Baku'     AS as_baku_wall_now,
       bs."CreatedAt"
FROM "StadiumBlockedSlots" bs
ORDER BY bs."StartTime";

-- Bookings (əgər varsa):
SELECT b."Id",
       b."StartDateTime"                           AS stored_utc_instant,
       b."StartDateTime" AT TIME ZONE 'Asia/Baku'  AS as_baku_wall_now,
       b."CreatedAt"
FROM "Bookings" b
ORDER BY b."StartDateTime";

-- Qeyd: CreatedAt/UpdatedAt/LastLoginDate/RefreshTokenExpiryDate/BlockedAt/
-- ReviewedAt/ProcessedAt sahələri köhnə kodda da DateTime.UtcNow ilə yazılırdı —
-- onlar DÜZGÜNDÜR, düzəliş TƏLƏB OLUNMUR.

-- ---------------------------------------------------------------------------
-- 2) FIX — yalnız audit təsdiqlədikdən sonra, BİR DƏFƏ, backend dayalı halda
-- ---------------------------------------------------------------------------
-- Məntiq: saxlanmış UTC etiketli dəyərin RƏQƏMLƏRİ əslində Bakı divar saatıdır.
-- (ts AT TIME ZONE 'UTC') → divar rəqəmləri;
-- (... AT TIME ZONE 'Asia/Baku') → həmin rəqəmləri Bakı kimi şərh edib düzgün ana çevirir.
-- Nəticə: 2026-08-21 18:00+00 → 2026-08-21 14:00+00 (=18:00 Bakı).

BEGIN;

UPDATE "StadiumBlockedSlots"
SET "StartTime" = ("StartTime" AT TIME ZONE 'UTC') AT TIME ZONE 'Asia/Baku',
    "EndTime"   = ("EndTime"   AT TIME ZONE 'UTC') AT TIME ZONE 'Asia/Baku';

-- Bookings üçün YALNIZ audit +4 sürüşməni təsdiqləyərsə açın:
-- UPDATE "Bookings"
-- SET "StartDateTime" = ("StartDateTime" AT TIME ZONE 'UTC') AT TIME ZONE 'Asia/Baku',
--     "EndDateTime"   = ("EndDateTime"   AT TIME ZONE 'UTC') AT TIME ZONE 'Asia/Baku';

-- Nəticəni yoxlayın, sonra COMMIT (əks halda ROLLBACK):
-- COMMIT;
ROLLBACK; -- ehtiyat üçün default ROLLBACK-dır; əmin olduqda COMMIT ilə əvəz edin

-- ============================================================================
-- DİQQƏT: Bu skripti iki dəfə işlətmək dəyərləri İKİNCİ dəfə də sürüşdürər.
-- ============================================================================
