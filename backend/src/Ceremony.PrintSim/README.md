# Ceremony.PrintSim —— 送印套版模擬

**不必印出來、不必有印表機，就看得到紙上會長什麼樣。**

```bash
dotnet run --project backend/src/Ceremony.PrintSim -- \
  --pdf reference/output/verify-v2.5.0/tablet_5dead_5living_plain.pdf \
  --report tablet --profile laser
```

## 它補的是哪一層

| 層 | 驗什麼 | 用什麼驗 |
|---|---|---|
| PDF 內容 | 欄位有沒有落在預印格子裡（座標表） | 既有的 `?debugOverlay=true` |
| **送印通道** | **選什麼紙／轉不轉向／fit 到哪個基準之後，墨落在哪** | **本工具** |
| 實體 | 真實可列印區、機械進紙誤差 | 只有實體套印（`docs/workflows/pending-verification.md` A1~A10） |

中間那一層正是 B9 壞掉的地方，而它發生在 PDF 產出**之後** ⇒ `debugOverlay` 完全看不見。

## 保證與限制

- ✅ 目標矩形來自**正式送印用的那一份** `PrintScalePolicy`（`ProjectReference` 到 `Ceremony.Domain`）。
  在這裡重寫一份「應該一樣」的幾何，模擬過了也證明不了任何事。
- ⚠️ **不能取代實體套印驗收。** 兩個理由：
  1. `reference/template/` 的掃描件尺寸只準到約 ±0.3~2%（每次執行都會把落差印出來），
     在薦牌上就是 2~5mm。
  2. profile 的可列印區是**合成**的，不是任何一台真實印表機的 `GetDeviceCaps`。
- 它抓的是「一眼看得出來」的粗誤：方向錯、整份縮小、欄位落在完全錯的格子。

真實數字請從 `%APPDATA%\Ceremony\logs\print-*.log` 的 `dpi` / `printablePx` / `physicalPx` /
`offsetPx` 拿，對照 `--profile` 選最接近的一組。

## Profiles

| 名稱 | 代表什麼 |
|---|---|
| `ideal` | 紙張與內容完全相符、無不可列印邊界 ⇒ 縮放應為 100% |
| `laser` | 一般雷射機：紙張正確，四邊 4.2mm 邊界（**正常的現場**） |
| `swapped` | 紙張方向與內容相反 ⇒ **B9 的重現條件** |
| `a4` | 自動選紙失敗退回 A4 ⇒ `not-found` / `not-listed` 的實際後果 |

`--scale actual|fit|fitphysical|stretch`（預設 **actual**，＝ helper 的預設）；
`--cal-dx <mm>` / `--cal-dy <mm>` 模擬每台印表機的校正偏移；
`--legacy` 重現 2026-09-02 之前的行為（fit ＋ rotate 寫死 0），用來做修正前後對照。

## 先決條件

`pdftoppm`（poppler）。macOS：`brew install poppler`。
刻意外掛 CLI 而不是引一個跨平台 PDF 光柵化套件——為了一支診斷工具在產品樹裡多養一份原生相依，代價太大。

## 已知結果（2026-09-02）

| 情境 | 縮放 |
|---|---|
| 薦牌 `--profile swapped --legacy`（修正前） | **41.8%** ＝ B9 現場症狀 |
| 薦牌 `--profile swapped --scale fit`（S1 修正後） | 92.7%，與 `laser` 相同 ⇒ 方向問題解決 |
| 六報表 `--profile laser --scale fit` | **92.7%～96.8%**，不是 100% |
| 六報表 `--profile laser`（＝ `actual`，現行） | **100%** |

**那 3~7% 就是決策 12 換掉 fit 的理由**：倍率是 `min(可列印區/內容)`，而可列印區是每台印表機的
硬體特性 ⇒ 座標不可攜。資料卡在 `--scale actual` 之下，黑字直接落在灰色樣板的同名欄位標題上；
`--scale fit` 之下整組往中心飄（縮小置中的特徵）。見
`docs/blueprints/print-channel-electron.md` 決策 12。

## 量「墨跡離紙緣」（`ReportPageSizes.MinInkInsetMm` 的來源）

```bash
dotnet run --project backend/src/Ceremony.PrintSim -- \
  --pdf <樣本> --report <type> --profile ideal
```

`--profile ideal` 沒有不可列印邊界 ⇒ 輸出的「離紙緣」四個數字就是**純粹的版面設計值**。
取最小的那個填進 `ReportPageSizes.MinInkInsetMm`，`CheckMargin` 會在送印當下拿它比對
這台印表機的實際邊界並警告（`marginRisk`）。

⚠️ **動任何 renderer 的座標常數之後要回來重量一次**——這個值會跟著變，而它守的是
「整欄被靜默吃掉」那個失敗模式（2026-07-17 客訴真的發生過）。

2026-09-02 實測：薦牌 **4.1mm**／普桌 6.2／資料卡・普桌資料卡 7.5／收據 27.3／文牒 30.2。
典型雷射機的不可列印邊界是 4.2mm ⇒ **只有薦牌有實際風險**。

## 不隨產品出貨

跨平台 `net10.0`，不進 `electron-builder` 的 `extraResources`，比照 `Ceremony.PrintProbe`。
