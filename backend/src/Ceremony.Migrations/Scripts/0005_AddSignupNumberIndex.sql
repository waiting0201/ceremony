-- 0005：Signups 加 (Year, CeremonyCategoryID, SignupType, Number) 複合索引。
--
-- 背景（2026-08-29 現場客訴）：法會期間會場三台筆電同用一個 DB，**同一時間查詢會三台一起卡住**
--   （8 秒以上才出結果），而舊系統是「一台卡住時另外兩台還能正常查詢」。有線無線都一樣
--   ⇒ 與網路無關；三台各跑自己的 sidecar，唯一共用的就是這個 DB。
--
-- 根因：本表在 2026-08-29 之前**除主鍵外沒有任何索引**（見 docs/design/database-design.md
--   「舊 schema 僅 PK index」），而所有配號路徑都跑這個形狀的查詢：
--
--       SELECT ISNULL(MAX(Number),0)+1 FROM dbo.Signups WITH (UPDLOCK, HOLDLOCK)
--       WHERE Year = @y AND CeremonyCategoryID = @c AND SignupType = @t
--
--   沒有索引 ⇒ 只能掃**整張表**才算得出 MAX，而 HOLDLOCK 要求把掃過的每一列都上鎖、
--   持有到交易 commit。列數一多觸發鎖升級 ⇒ 實質上鎖住整張 Signups，
--   接著 INSERT 再升成排他鎖 ⇒ **那筆交易結束前，其他機器的查詢全部排隊等它**。
--   法會期間正是新增報名最密集的時候，於是三台一起卡。
--
--   舊系統不會的原因不是它比較好：它的搜尋 SQL 幾乎一樣（同一個 SignupView、同樣
--   LIKE '%key%'、同樣沒分頁），差別在**它的配號沒有這把範圍鎖**，讀完就放。
--   代價是理論上有搶號競態——我們為了修掉那個競態加了鎖，卻在沒有索引的表上
--   把它變成了全表鎖。這支腳本補的正是那個缺掉的前提。
--
-- 這個索引一次打中三件事：
--   1. 配號的 MAX(Number) 從全表掃描變成 seek ⇒ **鎖範圍縮到該群組的那幾列，不再升級成表鎖**（主要目的）
--   2. 報名搜尋的 Year / CeremonyCategoryID / SignupType 條件可走索引
--   3. ORDER BY Year, …, Number 的前段可部分利用
--
-- 欄位順序＝配號查詢的 WHERE 順序，Number 放最後（既是 MAX 的目標，也讓索引對配號 covering，
--   不必回表）。**刻意不加 INCLUDE**：搜尋要選近 40 欄，全帶進來會讓索引大到拖累每一次寫入，
--   而本腳本要解的是鎖範圍不是搜尋回表。
--
-- ⚠️ 建立索引期間會短暫鎖表（未用 ONLINE＝ON——那是 Enterprise 版限定，而本專案的 SQL Server
--   版本未確認，見 docs/design/database-design.md）。50k 列規模約數秒。
--   **migration 在 sidecar 啟動時自動執行 ⇒ 升版動作本身要排在非法會時段。**
--
-- 冪等：已存在就跳過（DbUp 只跑未套用的腳本，但這裡仍防手動重跑）。

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Signups_Year_Ceremony_Type_Number'
      AND object_id = OBJECT_ID('dbo.Signups')
)
    CREATE NONCLUSTERED INDEX IX_Signups_Year_Ceremony_Type_Number
        ON dbo.Signups (Year, CeremonyCategoryID, SignupType, Number);
GO
