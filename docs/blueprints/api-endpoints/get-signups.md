---
title: GET /api/v1/signups
purpose: 報名查詢（含動態 AND/OR 條件，對齊舊 PredicateBuilder 邏輯）
status: shipped
endpoint: get-signups
http_method: GET
route: /api/v1/signups
legacy_form: SignupForm.cs
legacy_lines: 807-864
related_agents:
  - backend-engineer
related_docs:
  - ../../design/database-design.md
  - ../legacy-coverage/signup-form.md
  - get-believers.md
keywords: [signups, search, predicatebuilder, signupview]
last_updated: 2026-08-31 (**加分頁**〔`page`/`pageSize`，預設 200／max 500／超範圍 clamp；`total` 只在 page=1 為真總數、page>1 為 `null`〕+ **`sortDesc`** 整組反向；`ORDER BY` 補 `SignupID` tiebreaker〔沒有全序的話 OFFSET 會漏列/重複列〕；新增 `SearchAllAsync` 供匯出與依條件列印走無上限路徑。起因：法會期間三台同時搜尋一起卡 8 秒，其中一半是「撈全部再排序」。先前 2026-07-31 (編號由單值 number 改為 numberStart/numberEnd 區間；只給一端＝只查那一筆))
---

## 規格

`GET /api/v1/signups?year=&isScope=&ceremonyCategoryId=&signupType=&numberStart=&numberEnd=&searchKey=&scopeName=&scopeLivingName=&scopeDeadName=&scopePhone=&scopeRemark=&isFixedNumber=&page=&pageSize=&sortDesc=`，需要 JWT。

### Query parameters

| 名稱 | 型別 | 預設 | 行為 |
|---|---|---|---|
| `year` | int? | – | 民國年（>= 100）；空時忽略 |
| `isScope` | bool | false | true → 範圍 (`Year >= year`)；false → 等值 (`Year == year`) |
| `ceremonyCategoryId` | guid? | – | `Guid.Empty` 視為未選 |
| `signupType` | int? | – | 1=一般 2=寺方 3=觀音會 4=普桌 5=郵撥；`-1` 視為全部 |
| `numberStart` | int? | – | 編號區間下界（`Number >= numberStart`）；`0` 視為未填 |
| `numberEnd` | int? | – | 編號區間上界（`Number <= numberEnd`）；`0` 視為未填 |
| `searchKey` | string? | – | 跨欄關鍵字（搭配 scope* 旗標） |
| `scopeName` | bool | false | searchKey LIKE `Name` |
| `scopeLivingName` | bool | false | searchKey LIKE 6 個 `LivingNameOne..Six` (OR) |
| `scopeDeadName` | bool | false | searchKey LIKE 6 個 `DeadNameOne..Six` (OR) |
| `scopePhone` | bool | false | searchKey LIKE `Phone` |
| `scopeRemark` | bool | false | searchKey LIKE `Remark`（新版加入，舊系統無此搜尋欄位） |
| `isFixedNumber` | bool | false | 含「固定編號 = true」OR 條件 |
| `page` | int | 1 | 1-based；`< 1` clamp 成 1 |
| `pageSize` | int | 200 | max 500、`< 1` 回預設；**超範圍 clamp 不回 400**（搜尋不該因分頁參數壞掉而整個失敗） |
| `sortDesc` | bool | false | true → 整組 `ORDER BY` 反向＝「新的在前」。供代入新增的信眾搜尋取前 N 筆 |

**全部參數皆省略 → `WHERE 1=1`，掃整張 `SignupView`**（條件面與舊系統一致），但**回傳仍受 `pageSize` 分頁**（2026-08-31）。這是報名維護「全部」checkbox 的送出形態（前端 `buildQuery()` 在該模式下短路回 `{}`，`POST /signups/export` 同理），見 [signup-management.md](../signup-management.md) §「全部」checkbox。

**OR 群組規則**（沿用舊系統 line 825-830，`scopeRemark` 為新版擴充）：
- 任一 `scope*` 旗標需配合 `searchKey` 非空才生效
- `isFixedNumber=true` 獨立加入 OR 群組
- 若 OR 群組有任何條件 → 整個 OR 群組 AND 進 WHERE；否則略過

### Response DTO

```jsonc
// 200 OK
{
  "items": [
    {
      "id": "guid",
      "year": 115,
      "ceremonyCategoryId": "guid",
      "ceremonyTitle": "梁皇寶懺",
      "signupType": 1,
      "numberTitle": "No",
      "number": 42,
      "fee": 1200,
      "employee": "非員工",
      "name": "...",
      "hallName": "...",
      "phone": "0912345678",
      "isFixedNumber": false,
      "livingNames": ["", "", "", "", "", ""],
      "deadNames":   ["", "", "", "", "", ""],
      "mailCity": "", "mailZone": "", "mailZipcode": "", "mailAddress": "",
      "textCity": "", "textZone": "", "textZipcode": "", "textAddress": "",
      "prepayYear": null,
      "prepayCeremonyCategoryId": null,
      "prepayCeremonyTitle": null,
      "remark": "",
      "adminName": "alice",
      "createDate": "2026-05-27T..."
    }
  ],
  "total": 1,
  "page": 1,
  "pageSize": 200
}
```

**分頁（2026-08-31）**。前端不做分頁列，改成**捲到底自動續載**並把批次累積起來——使用者體感仍是「一次看得到全部」（舊 WinForms 無分頁，現場長年習慣如此），見 [signup-management.md](../signup-management.md)。

三個容易踩到的點：

1. **`total` 只在 `page=1` 為真總數，`page>1` 一律 `null`**。續載時筆數已經定住，每批重算一次 COUNT 是白花的掃描。前端必須忽略後續批次的 `total`，不要拿 `null` 蓋掉畫面上的值。
2. **`ORDER BY` 末尾的 `SignupID` 是必要的 tiebreaker**，不是裝飾。前四欄（Year / CeremonySort / NumberTitle / Number）都可能重複也都可能為 NULL ⇒ 沒有全序，OFFSET 分頁就會**漏列或重複列**，而且是靜默的。
3. **匯出 Excel 與「依搜尋條件批次列印」走 `SearchAllAsync`（刻意無上限）**，不是這一支。那兩條路徑被截斷就是資料錯誤，而使用者看不出來。

### 為什麼是 OFFSET/FETCH 而不是 keyset

這個 `ORDER BY` **沒有任何索引可以支撐**：它排在 7 表 LEFT JOIN 的 `SignupView` 上，排序鍵之一 `CeremonySort` 來自另一張表，而 WHERE 主力是不可 seek 的 `LIKE '%key%'`。keyset 相對 OFFSET 的節省是「不必產生並丟棄前 N 列」的 CPU，**不是**省掉掃描——兩者都得把符合條件的整組掃出來再排一次。代價卻是 5 欄可為 NULL 的複合游標。

真正買到的是 **Top-N Sort**：`FETCH NEXT` 讓 SQL Server 把 Full Sort 換成只維持 N 列的堆積，而不是把兩萬多列 × 40 欄整份排序 + materialize。這個好處 OFFSET 與 keyset 一樣拿得到。

誠實的代價：捲到底 = 一百多次請求，每次重掃一次，總 DB 工作量比一次全撈**更多**。接受它是因為 (a) 使用者實務上會縮條件而不是捲完兩萬列；(b) 單次請求變快且可取消 ⇒ 不會再有一次把三台筆電一起卡住 8 秒（那才是要修的問題）；(c) 真要根治重複掃描的正解是 RCSI + 索引（見 status.md Backlog），不是 keyset。

**升級條件**：等「同一次搜尋的深捲」變成常態、或資料量到 50k+ 時，先做索引/indexed view；**索引到位之後 keyset 才有意義**，屆時游標是 `(Year, CeremonySort, NumberTitle, Number, SignupID)`，需要先把 `CeremonySort` 投影出來（目前刻意不放進 DTO）。

### 錯誤碼

| HTTP | 觸發 |
|---|---|
| 401 | 無 JWT |
| 400 | 異常 query 解析（int parse 失敗，自動由 routing 觸發） |

> ❌ **不像舊系統**那樣強制至少一個搜尋條件 — REST `GET /signups` 預設 list semantics。前端可加 UI guard 對齊舊體感。

## 舊系統對照（forward）

| 舊方法/事件 | 行 | 對應新版 |
|---|---|---|
| `SignupForm.btnSearch_Click` | 71-74 | controller action |
| `SignupForm.LoadSearchSignups` | 807-864 | `SearchSignupsHandler` + `SignupRepository.SearchAsync` |
| `PredicateBuilder.New<SignupView>(true)` AND 鏈 | 815-820 | StringBuilder + `WHERE 1=1 AND ...` (Dapper params) |
| `PredicateBuilder.New<SignupView>(false)` OR 鏈 | 822-828 | 動態 OR group `AND (... OR ... OR ...)` |
| `SignupViewService` (既有 DB View) | 832 | 直接 `FROM dbo.SignupView` |
| `OrderBy(Year).ThenBy(CeremonySort).ThenBy(NumberTitle).ThenBy(Number)` | 837 | 同 SQL `ORDER BY` |

### 業務邏輯區塊

1. **使用既有 DB View `SignupView`**（[database-design.md §7](../../design/database-design.md)）：含已 join Believer + CeremonyCategory + Admin 後的欄位（如 `Employee` 字串、`CeremonyTitle`、`AdminName`）
2. **isScope 切換**（line 817-820）：true → `Year >= @Year`；false → `Year == @Year`
3. **OR 群組 short-circuit**（line 833）：若 isOr 標誌為 true 才加 OR clause
4. **LIKE escape**：與 `get-believers.md` 同一 helper（`%` / `_` / `[`）

### 邊界 case

| 場景 | 舊行為 | 新版 |
|---|---|---|
| 全空查詢 | predicateand 為 true (全表) | 同（前端負責加 UI guard） |
| `signupType = -1` | 不加 WHERE | 同 |
| `number = 0` | 不加 WHERE | `numberStart`/`numberEnd` 皆 0 或空 → 不加 WHERE |
| 只給 `numberStart` **或** 只給 `numberEnd` | 舊系統無此形態 | 另一端補成同值 → 退化為 `Number = 該值`，只查那一筆 |
| `numberStart > numberEnd` | 舊系統無此形態 | 後端不擋（`>=` / `<=` 交集為空）；前端在送出前提示「編號錯誤」 |
| `ceremonyCategoryId = Guid.Empty` | 不加 WHERE | 同 |
| OR 群組全空（scope* 全 false 且 isFixedNumber=false） | 略過 OR | 同 |
| `isFixedNumber=true` + 任何其他 scope* | OR 兩條件並列 | 同 |

## 資料存取

```sql
-- 只在 page = 1 附上這一段。刻意**不用** COUNT(*) OVER()：那個視窗分割是整個結果集，
-- 執行計畫必須先產出並緩衝全部符合條件的列才算得出計數，會把 OFFSET/FETCH 剛買到的
-- Top-N Sort 又還回去。而 COUNT(*) 不排序、不投影那 40 欄，是這裡最便宜的一次掃描。
SELECT COUNT(*) FROM dbo.SignupView WHERE <同一組 WHERE>;

SELECT
  SignupID, Year, CeremonyTitle, CeremonyCategoryID, SignupType, NumberTitle, Number, Fee,
  Employee, Name, HallName, Phone, IsFixedNumber,
  LivingNameOne..Six, DeadNameOne..Six,
  MailCity, MailZone, MailZipcode, MailAddress,
  TextCity, TextZone, TextZipcode, TextAddress,
  PrepayYear, PrepayCeremonyCategoryID, PrepayCeremonyTitle,
  Remark, AdminName, Createdate
FROM dbo.SignupView
WHERE 1=1
  [AND Year = @Year] | [AND Year >= @Year]
  [AND CeremonyCategoryID = @CeremonyCategoryId]
  [AND SignupType = @SignupType]
  [AND Number >= @NumberStart]
  [AND Number <= @NumberEnd]
  [AND ( ... OR ... )]                  -- 動態 OR 群組
ORDER BY Year, CeremonySort, NumberTitle, Number, SignupID   -- SignupID＝必要的 tiebreaker（PK ⇒ 全序）
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
```

`sortDesc=true` 時整組 `ORDER BY` 加 `DESC`（不是只反轉最後一欄）。

兩支 repository 方法，**WHERE 由同一個 builder 產出**（否則會出現「搜尋看到 100 筆、匯出出來 98 筆」這種半年後才被發現的 bug）：

| 方法 | 回傳 | 誰用 |
|---|---|---|
| `SearchAsync(SignupSearchQuery)` | `SignupPage(Items, Total?)` | `GET /signups`。分頁參數**非可空**，API 表面無法表達「無上限」 |
| `SearchAllAsync(SignupSearchQuery)` | `IReadOnlyList<SignupListItem>` | **只有兩個合法呼叫點**：匯出 Excel、依搜尋條件批次列印。**刻意無上限** |

⚠️ 刻意用兩個不同的方法名，而不是「`pageSize` 為 null 代表全部」：可空參數代表無上限正是最容易被日後不小心接上的形狀——有人把 controller 的 `?pageSize=` 一路傳下去、缺參數 model-bind 成 null，就在毫無警訊下變成「回全部」。

## 驗收

- [x] 對應 [signup-form.md](../legacy-coverage/signup-form.md) rows 1, 2, 24 ✅
- [x] AND / OR predicate 邏輯逐條對照舊 line ref
- [x] 含 unit tests（SQL builder 測試）+ integration tests（real SignupView）
- [x] LIKE wildcard escape（與 believers 同 helper 重用）

## 風險與未解

- **SignupView 必須存在於 DB**（既有 schema 一部分）；若 view 失蹤需向客戶確認；目前 (local) DB 已有
- **效能**：50k+ Signups 規模下，`LIKE '%key%'` 仍會 full scan——**分頁沒有解決這一點**，它只把「全量排序 + 傳輸」換成 Top-N Sort。姓名/電話的前置萬用字元永遠用不到索引，那是獨立的一項（見 [performance.md](../../design/performance.md) 與 status.md Backlog 的 RCSI 條）
- **已知落差**：續載期間別人新增/刪除報名會讓 OFFSET 位移 ⇒ 同一列可能出現在兩批。前端以 id 去重（`*cdkVirtualFor` 的 trackBy 遇重複 key 會丟例外炸掉列表），但「剛好跨批被推掉的那一列」仍可能沒被載到。可接受：重查即正確
