---
title: GET /api/v1/reports/worshipa4
purpose: 產出 A4 全尺寸的普桌 PDF，給「A4 紙＋驅動 4 合 1、印完裁四份」的批次印法用；與 10.5×15 單張的 /reports/worship 並存
status: shipped
endpoint: get-reports-worshipa4
http_method: GET
route: /api/v1/reports/worshipa4
legacy_form: SignupForm
legacy_lines: 1554-1696
related_agents:
  - backend-engineer
  - frontend-architect
  - qa-test-engineer
related_docs:
  - ../../design/api-design.md
  - ../printing-reports.md
  - ../printing-reports-positions.md
  - ../print-channel-electron.md
  - post-reports-batch-jobs.md
  - ../legacy-coverage/signup-form.md
keywords: [普桌, worship, worshipa4, A4, 4合1, 四合一, N-up, 多頁合併, 葫蘆縮小, 10.5×15, v2.7.3]
last_updated: 2026-12-03
---

## 為什麼有這支 endpoint

**v2.7.3（2026-12-03）現場回報**：「印表機設定沒有改變，批次一樣用 A4 紙＋多頁合併 4 合 1 列印，
這次葫蘆卻縮小了；自動選紙開或關印出來都一樣不對。」

根因是兩個「縮一半」疊在一起：

1. **v2.7.1（2026-09-04）** 普桌 PDF 從 A4 改成 10.5×15cm 半張紙，內容整組等比縮 0.5
   （使用者當時確認實體紋飾紙是 105×150）。
2. 驅動的 **N-up（4 合 1）** 把**每一頁**縮進 A4 的 1/4。送進去的頁面若是 A4 → 縮 0.5 剛好等於
   105×148.5 的一份；送進去的若已是半張 → **再縮一次**，葫蘆只剩原本的 **1/4**。

自動選紙開或關結果一樣，是因為兩條路都是 1:1 送印：選到 10.5×15 時驅動的邏輯頁就是那張小紙，
4 合 1 會把它再縮進小紙的 1/4；選到 A4 時半張內容 1:1 落在 A4 左上角，4 合 1 之後同樣是 1/4 大。
**問題不在送印設定，在 PDF 頁面本身**——所以修在報表，不在印表機。

現場兩種印法都有（批次 A4 4 合 1；另有印表機少量單張印在小紙上），而 1:1 送印之下
一份 PDF 只能對得上其中一種 ⇒ **兩種並存、由使用者在列印時選**。
（使用者一度選「全部改回 A4」，隨即改為「兩種都支援」。）

## 規格

### Route + Method

`GET` `/api/v1/reports/worshipa4?signupId=<guid>`

批次走既有的 `POST /api/v1/reports/batch/jobs`，`reportType: "worshipa4"`（見 [post-reports-batch-jobs.md](post-reports-batch-jobs.md)）。

### Response

`200` `application/pdf`

| Header | 值 |
|---|---|
| `Content-Disposition` | `worshipa4-{year}-{numberTitle}-{number}.pdf` |
| `X-Report-Page-Size` | `210000x297000`（A4 直，微米） |

### 錯誤碼

| HTTP | code | 情境 |
|---|---|---|
| 404 | `SIGNUP_NOT_FOUND` | 找不到報名（與 `/reports/worship` 相同） |

不限 SignupType（同 `/reports/worship`，2026-07-18 對齊舊系統「選什麼印什麼」）。

## 版面

- **與 `/reports/worship` 同一份排版**：`WorshipRenderer.Render(data, WorshipSheet.A4)`，座標全是
  positions §14–§19 的 RDLC A4 設計值，只差最後一步映射（`WorshipRenderer.GeometryOf`）：

  | 紙 | reportType | 頁面 | Scale | 垂直位移 | 驅動表單 |
  |---|---|---|---|---|---|
  | 10.5×15 單張 | `worship` | 10.5×15.0cm | 0.5 | +0.1cm（置中） | `普桌`（現場自建） |
  | A4 四合一 | `worshipa4` | 21.0×29.7cm | 1.0 | 0 | `A4`（**驅動內建**） |

- A4 版 ＝ v2.7.0 以前的普桌落點（那時頁面 21×29.6、Scale 1、1:1 錨定左上角）。高度改 29.7 是為了
  讓自動選紙命中驅動**內建**的 A4 ⇒ 現場不必為它多建表單、也不佔紙匣指派名額（決策 9f）。
- 墨跡最靠紙緣（PrintSim `--profile ideal` 六變體實測）：左 0.99／上 0.62／右 2.02／下 0.97cm
  ⇒ `MinInkInsetMm = 6.2`。4 合 1 之後每份的內縮是一半（≈3.1mm），那是驅動在裁切線附近的事，
  不是我們能從 PDF 端管的。

## ⚠️ 使用規則（給現場）

- **A4 四合一**：印表機照舊設「多頁合併 4 合 1」，紙選 A4。
- **10.5×15 單張**：印表機**不可**開 4 合 1，紙選「普桌」（10.5×15）。
- 選錯的症狀：半張版配 4 合 1 ⇒ 葫蘆只剩 1/4 大；A4 版印在 10.5×15 小紙上 ⇒ 只印出左上角那 1/4。

## 測試

- `RendererSmokeTests.WorshipA4_IsTheUnscaledDesign_ForDriverFourUp`：A4 頁面、Scale 1、
  「A4 × 0.5 ＝ 半張版（扣掉置中位移）」、六變體 MediaBox 都是 A4、預設仍是半張版
- `ReportPageSizeConsistencyTests`：`worshipa4` 與 `WorshipRenderer.A4PageWidthCm/HeightCm` 一致
- `PrinterFormMatcherTests.只有明列的組合可以共用表單名`：`A4` ＝ {calibration, worshipa4}
- 實體驗收：[pending-verification.md](../../workflows/pending-verification.md) A16
