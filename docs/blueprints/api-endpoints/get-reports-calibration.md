---
title: GET /api/v1/reports/calibration
purpose: 產出「列印位置校正頁」PDF（A4 直，兩個已知座標的十字 ＋ 1cm 方格），供現場量出每台印表機的機械進紙偏差
status: shipped
endpoint: get-reports-calibration
http_method: GET
route: /api/v1/reports/calibration
legacy_form: N/A
legacy_lines: N/A
related_agents:
  - backend-engineer
  - qa-test-engineer
related_docs:
  - ../../design/api-design.md
  - ../print-channel-electron.md
  - ../printing-reports.md
keywords: [列印校正, calibration, 校正頁, 十字, 進紙誤差, 1:1, ActualSize, print-calibration.json]
last_updated: 2026-09-02
---

## 為什麼有這支 endpoint（沒有 legacy 對應）

**`legacy_form: N/A` 是正確的，不是漏查。** 舊系統（`reference/old/Ceremony/SignupForm.cs`）沒有校正頁，
因為它根本不需要——它把版面 `DrawImage(pageImage, ev.PageBounds)` **非等比拉滿整張紙**，
驅動裡是什麼紙、可列印區多大都無所謂，內容一律貼合。新系統走 PDF ＋ 1:1 送印，
把「縮放」這個變數消掉之後，剩下的偏差只有一種來源——**機械進紙的個體差異**（±1~2mm，物理事實）。

那是做精密套印（發票／支票／標籤）的軟體一律要處理的東西，處理方式也一律相同：
**印一張帶已知座標的校正頁 → 現場量 → 每台印表機記一組偏移**。
沒有這一層，偏差就只能被硬編進版面常數（本專案的 `TabletRenderer.GlobalShiftX = -0.25`、
`DataCardRenderer.FrameShiftX = 0.8` 就是這樣長出來的），而那等於把座標綁死在某一台機器上。

## 規格

### Route + Method

`GET` `/api/v1/reports/calibration`

### Request

無參數。這張紙**不含任何報名資料**——它是工具不是報表。

### Response

`200` `application/pdf`

| Header | 值 |
|---|---|
| `Content-Disposition` | `print-calibration.pdf` |
| `X-Report-Page-Size` | `210000x297000`（A4 直，微米） |

### 錯誤碼

無專屬錯誤碼。需要 `[Authorize]`（與其他 reports endpoint 相同），未登入回 401。

## 紙面設計（每一項都有理由）

| 元素 | 座標 | 為什麼 |
|---|---|---|
| 十字 A | 離紙張左上角各 **5.00cm** | 量位移。選 5cm 而不是靠角落：太靠邊會落進不可列印區，量不到 |
| 十字 B | **(16.0, 24.0)cm**，與 A 相距 11.00×19.00cm | **量縮放**。一個十字只能量出位移；兩個十字之間的距離才驗得出縮放 |
| 十字臂 | 單邊 2cm，每 5mm 一刻度 | 讀得到 0.5mm |
| 1cm 方格 ＋ 邊緣刻度 | 全頁，淺灰 | 沒有直尺時也能粗估 |
| 說明文字 | 頁面中段 | 現場不必配一份紙本說明 |

**兩個十字是這張紙最重要的設計。** 現場最容易誤判的就是「位移」與「縮放」——
位移可以用校正值修好，縮放**修不好**（那代表紙選錯了，或送印路徑又長出了縮放軸），
而兩者在紙上看起來都只是「印歪了」。把判別方法做進紙面，現場一句話就答得出是哪一種。

## 紙張為什麼是 A4

`ReportPageSizes["calibration"] = (21.0, 29.7, "A4")`。**A4 是每台驅動都內建的表單**
⇒ 自動選紙一定 `exact` ⇒ 校正頁本身不會因為選錯紙而測到假的偏差。
（校正頁若印在錯的紙上，量到的偏差是「紙錯了」不是「進紙誤差」，那會把現場帶去錯的方向。）

⚠️ 它進 `ReportPageSizes` 是刻意的：它走**與報表完全相同**的送印通道，
所以一樣需要紙張尺寸與表單名。少了就會印在驅動的預設紙上。
`ReportPageSizeConsistencyTests.Table_covers_exactly_the_known_page_types` 鎖住這一格。

## 與 `debugOverlay` / `debugGrid` 的分工

| 工具 | 環境 | 驗什麼 |
|---|---|---|
| `?debugOverlay=true` | **僅 Development** | PDF 內容 vs 樣板掃描件（座標表） |
| `?debugGrid=true`（薦牌） | 全環境 | 實體牌位座的可用區 |
| **`/reports/calibration`** | **全環境** | **這台印表機的機械進紙偏差** |
| `Ceremony.PrintSim` | 開發機 | 送印通道的幾何（選紙／旋轉／縮放） |

## 校正值存在哪

`%APPDATA%/Ceremony/print-calibration.json`，格式 `{ "<印表機雜湊>": { "dxMm": 1.2, "dyMm": -0.5 } }`。

- **key 是雜湊不是印表機名稱**：現場的名稱常是 `\\PC-王小明\HP LaserJet 1020`，
  寫進檔案等於同時洩漏使用者姓名與內網主機名，而這類檔案會被整份傳回來給我們看（design/security.md）。
- **讀是 helper 做的**（它才知道使用者在對話框裡真正選了哪一台），**寫是「列印校正」那一頁**。
  兩邊各有一份實作：`Ceremony.Domain.Reports.PrintCalibrationStore`（C#）與
  `electron/print-calibration-core.ts`（TS），規則逐條相同、各自有測試鎖住。
- 單軸夾在 **±10mm**：需要超過 10mm 才對得準代表問題不在校正層，放行只會讓真正的病因更晚被發現。

## 不做什麼

1. **不做每份報表一組校正。** 一個常數若對所有報表一致地生效，它才屬於校正層；
   只對單一報表生效的偏差是版面問題，要回 renderer 修。
2. **不做縮放校正。** 縮放由 `PrintScalePolicy.ScaleMode.ActualSize` 固定成 1:1。
   開放縮放就是 v2.3.7／v2.3.8 那三個軸的復活，代價是整份座標表作廢。
3. **不把校正做成「這次列印要不要套用」的選項。** 它是 per-printer 的一次性物理校正，
   入口在「列印校正」那一頁，不是列印對話框旁邊的旋鈕。
