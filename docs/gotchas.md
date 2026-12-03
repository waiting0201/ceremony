---
title: Gotchas
purpose: 紀錄已知陷阱、反模式、踩雷紀錄，避免重複犯錯
applicable_when: 開始實作前的 sanity check、遇到奇怪問題時、code review 時
related_agents:
  - qa-test-engineer
  - code-review-optimizer
related_docs:
  - conventions.md
keywords: [gotchas, 陷阱, 踩雷, 反模式, anti-pattern, 對比度, WCAG, a11y, 視窗焦點, z-order, owner, 跳到後面]
last_updated: 2026-12-03 (**新增〈驅動 N 合 1 會把每一頁再縮一次〉**〔v2.7.3 普桌葫蘆縮小的根因：半張版＋4 合 1＝縮兩次；「實體紙尺寸」要問清是進紙尺寸還是裁好的成品〕；先前 2026-09-06 **同一條追記：`paperMm` 也不是實體紙，它是「驅動當下選著的那張表單」**〔普桌資料卡量到 210×144.9，既不是實體卡紙 210×150、也不是當時程式的 210×148。現場答案是「**普桌資料卡尺寸沒改到**」——資料卡那張表單已照實體紙改成 150，普桌資料卡沒跟著改、留在舊值 ⇒ GetDeviceCaps 照實回報舊值。修正「`paperMm` 是唯一地面真相」的適用範圍：它是**驅動側**的地面真相，不是**紙**的；資料卡能反推出 150 是因為那張剛好維護過。可轉移：一批看似同質的量測值，其實各自取決於「那一格有沒有被人維護過」〕。先前 2026-09-04 (**新增〈表單尺寸與程式尺寸不合時，列印照樣是對的——所以「能印」證明不了哪一邊才是錯的〉**〔現場說「無法自動選紙」＋普桌 105×150，但普桌明明印得好好的。機制：尺寸不符 ⇒ 決策 9b 不選它 ⇒ 決策 12 ③ 退回 DMPAPER_USER ＋ 我們自己的尺寸 ⇒ 照樣 1:1 印對。⚠️ **同一天先寫了一版把結論下反**（推論成「105×150 是建錯的」），現場確認實體紙真的是 10.5×15 後改寫本條——教訓因此升級為「列印正常是**雙向**的假訊號，要判斷哪一邊錯只能去量那張實體紙」，並記下兩個當時誤用的佐證：`paperMatch` 在退路生效時只是在確認我們的自我一致；舊系統寫死值在**拉伸式列印**下是設計稿尺寸、與紙無關〕。先前 2026-09-04 (**新增〈尺寸錯的自訂表單不會讓列印變壞——它只會讓自動選紙靜默失效〉**〔現場說「無法自動選紙」並給出普桌 105×150，但同一輪又說普桌只要調字級＝它印得好好的。不矛盾：尺寸不符 → 決策 9b 不選它 → 決策 12 ③ 退回 DMPAPER_USER ＋ 我們自己的 210×296 ⇒ **「能印」正是「沒對上」的結果**。⚠️ 因此「把程式改成配合那張表單」是最危險的修法——一旦對上，錯的紙真的會被選用，1:1 之下沒有 fit 遮掩。判準：現場報來的尺寸要先用 paperMatch/paperMm 與舊系統寫死值交叉佐證再套用；同一輪的資料卡是**相反方向**的同型症狀〕。先前 2026-09-02 (**新增〈分頁載入的列表，捲軸只代表「已載入」的部分〉**〔報名維護客訴「按底部跳不到最底部、滑桿拉不到底」的成因：無限捲動下捲軸長度是「已載入量」的函數，對寫的人自明、對使用者是壞掉的——**捲軸是進度指示器，使用者據此判斷還有多少**。判準：選無限捲動前先問「這份清單有沒有『跳到最後』的動線」，有就得做總高度虛擬化。並改寫 trackBy 重複 key 那條：稀疏視窗改用索引當 key，跨批去重隨之移除〕。先前 2026-09-02 (**新增〈fit 送過一層沒人設計過的安全內縮，換成 1:1 就會消失〉**〔fit 等比縮小置中 ⇒ 墨跡離紙緣憑空增加。薦牌上緣 fit 1.30cm vs 1:1 **0.41cm**，那 0.9cm 是縮放送的、沒有文件記載。後果：座標表的設計值第一次直接面對不可列印邊界——薦牌最靠紙緣 4.1mm vs 典型雷射機 4.2mm，只剩 0.1mm，而「整欄被吃掉」2026-07-17 已真的發生過一次。實測六報表內縮進 `ReportPageSizes.MinInkInsetMm`，`CheckMargin` 在送印當下比對並在 `clipped` 時當場警告。**可轉移：移除一個「錯的」機制前要先問它有沒有順便做對某件事**——判別方法是換掉前後把同一組可量的數字都印出來比一次〕。同日先前 (**再新增兩條列印陷阱**〔① **「旗標與值同進退」的鏡像**：`ForCustomSize` 三個旗標都要設、三個值都要寫，與 `ForFormSelection`（清旗標並把值歸零）絕不可同時生效；且**寫了不代表生效**——驅動會靜默忽略自訂尺寸或夾到最近的內建紙，驗證要看 `GetDeviceCaps` 量到的實體紙而不是回讀 DEVMODE。可轉移：「我們寫了什麼」與「裝置用了什麼」是兩個事實，診斷要各留一格 ② **提示要看裝置實際做了什麼**：自訂寬高退路成功時 `formResult` 仍是 `not-listed`，照舊講就會叫使用者做無用的紙匣指派並回報「還是不行」⇒ `paperMatch` 優先於 `formResult`。可轉移：有「嘗試」與「結果」兩個訊號時，給使用者看的一定是結果〕。同日先前 (**新增兩條列印陷阱**〔① **複製別人的縮放語意時漏掉 autorotate，窄長報表會靜默只剩四成**——B9 薦牌根因：`FPDF_RenderPage` 的 `rotate` 寫死 0，而 Chromium 送印預設 autorotate；1:2.2 的薦牌方向一錯等比 fit 只剩約 42%，而 1:1.42 的資料卡「看起來還好」⇒ 大部分報表沒事正是這類 bug 最危險之處，會讓對照組被草率判成過了。附帶：規則不可寫成 `(destW>destH) != (pageW>pageH)`〈Chromium 兩邊都嚴格不等，正方形永不轉〉；不得用 `dmOrientation` 修方向〈旋轉影像不要旋轉紙〉 ② **fit-to-printable-area 的倍率隨印表機而變 ⇒ 套印座標本質上不可攜**——可列印區是每台印表機的硬體特性，所以「在某一台驗收 ±0.05cm」證明不了別台也對；這是「換一台印表機又跑掉」的結構性根因，也是 renderer 裡那些補償常數的來源。正解是 1:1 錨定實體紙 ＋ 每台一組校正偏移；判準：一個常數若對所有報表一致生效，它屬於校正層不屬於 renderer〕。先前 2026-08-31 (**新增三條分頁陷阱**〔① `COUNT(*) OVER()` 的視窗分割是整個結果集，會逼執行計畫全量 materialize、把 `OFFSET/FETCH` 剛買到的 Top-N Sort 又還回去——可轉移教訓：「一次查詢拿到兩樣東西」不一定便宜，要看那個「順便」逼執行計畫放棄了什麼 ② 分頁的 `ORDER BY` 沒有唯一 tiebreaker ＝**靜默**漏列/重複列，且只有「逐頁走完再比對集合」驗得出來 ③ `*cdkVirtualFor` 的 trackBy 遇到重複 key 會丟例外炸掉整個列表，而多人同時使用下 OFFSET 位移必然造成跨批重複〕。先前 last_updated: 2026-08-29 (**HOLDLOCK 那條追記現場症狀**〔法會期間三台筆電同時卡 8 秒、舊系統不會——與 2026-08-21 的死結是同一個根因〈無索引 ⇒ 掃全表 ⇒ 鎖升級成表鎖〉，只是換一個角色看到的症狀。處置：migration 0005 加複合索引。教訓：`HOLDLOCK` 的鎖範圍由執行計畫決定、不是由 WHERE 決定〕。同日先前 2026-08-29 (**新增〈Electron 裡的原生 `confirm()` ／ `alert()` 會把鍵盤焦點吃掉，之後整個 App 都打不進字〉**〔客訴「載入預繳之後回到報名維護要查詢，能手動輸入的欄位卡住不能輸入，重開系統才恢復」。全站 6 頁的二次確認都走 `ConfirmDialogService`（純 DOM overlay），只有載入預繳一頁用瀏覽器原生 `confirm()`＝掛在視窗上的系統 modal，關掉後鍵盤焦點不保證回到 web contents ⇒ **症狀跨頁**、看起來跟預繳無關。可轉移教訓：全站唯一的例外寫法就是嫌疑犯；「重開軟體才好」＝ 壞掉的東西比這一頁活得久〕。先前 2026-08-21 (**新增〈「設成功訊息 → 重查列表」的順序寫反，訊息會被自己的重查清掉〉**〔報名維護「已刪除 N 筆」自寫下來就沒顯示過；`search()` 開頭會清 successMessage。通則：先重查、後設訊息。可轉移教訓：抄相鄰程式碼會一起抄到 bug、修這類無症狀 bug 一定要先確認測試在未修正版本會紅、姊妹頁不一定同病（admins 的 reload 沒清訊息）〕。同日先前 (**新增〈沒有索引的 `WITH (UPDLOCK, HOLDLOCK)` 是「掃描 + 一路鎖」，取鎖順序反了就死結〉**〔新增「移動插入至…」時踩到：為了先知道鎖哪把 applock 而用 UPDLOCK/HOLDLOCK 讀單列 ⇒ 與既有「先掃群組再動自己的列」反序 ⇒ 不同群組的兩個交易互等，症狀是**併行跑測試時預繳載入偶發 500**、且掛掉的常常不是新測試。可轉移教訓：同一張表的取鎖順序要全專案一致；applock 保護不了跨群組的掃描互蓋；判斷「是不是我弄壞的」要用 stash 基準線跑同樣次數〕。先前 2026-08-18 (**新增〈換一條路徑實作同一個功能時，失敗回饋沒跟著搬＝功能被做成薛丁格的〉**〔現場問「選對話框時也會自動選紙嗎？開著卻不行」：機制有在跑，差別在選不到時舊路徑寫警語進預覽視窗標題、新路徑的 formResult 只進診斷紀錄 ⇒ 同一個結果變成「好像壞了」，而使用者能補救的時機只有對話框開著那幾秒。同輪抓到真 bug：`PRINTER_INFO_2.pDevMode` 允許為 NULL，拿不到就放棄 ⇒ 自動選紙靜默失效且整條路退回要繞開的舊機制。教訓：搬路徑的清單要有三格——做了什麼、什麼時候做、**做不到時誰去告訴使用者**〕。同日先前 (**〈console app 的主執行緒是 MTA…〉條 ✅ 現場確認結案**〔客戶回報「印表機可以了」；該條的推理鏈全靠三個症狀反推、無任何紀錄直接指向 apartment，現場一次通過 ⇒ 根因判定成立，也證實先前把線索押在 PA2000 驅動上是錯方向〕。同日先前 (**新增〈console app 的主執行緒是 MTA，而 `PrintDlgW` 與印表機驅動要 STA〉**〔客訴續報：「按下列印印表機沒反應、**對話框卡住關不掉**、**換其他印表機也一樣**、只能關掉整個程式」。三症狀合起來即診斷——對話框顯示得出來＝進入點對；換印表機一樣＝與驅動無關；卡住＝卡的是我們自己那條執行緒。真因是 top-level statements 的 console app 主執行緒預設 MTA，而 comdlg32 與驅動設定元件是 COM／要求 STA：**建視窗不需要 STA 所以對話框照樣出現，按下確定之後的 COM 呼叫就再也不回來**。正解是 `StaRunner`（print 子命令跑在 STA 執行緒）。CI 驗不到是因為 selftest 走 `PD_RETURNDEFAULT`＝不畫 UI、沒有人按確定，那格 PASS 只證明「進得去」不證明「回得來」。可轉移教訓：**視窗畫得出來 ≠ 這條執行緒有資格跟它後面的 COM 講話**〕。同日先前 (**新增〈`closed` 事件裡碰 `win.webContents` ＝ `Object has been destroyed`〉**〔客訴 v2.5.0「列印還是不行」：關掉預覽視窗後跳主行程錯誤框，根因是 `print.ts` 的 closed handler 第一行讀 `win.webContents.id`——`closed` 當下 webContents 已銷毀。**真正的代價是例外把同一個 handler 後面的清理整條吃掉**〈temp PDF 沒刪、`releaseReportForm()` 沒呼叫 ⇒ 紙張還原 journal 整個 session 不執行〉。正解是建立視窗當下就把 id 抄成區域變數；要問視窗狀態則必須改掛 `close`。可轉移教訓：**`closed` 是訃聞不是遺囑**，只通知你物件沒了、不讓你再讀它；且此路徑因 `import 'electron'` 而零單元測試，同檔純函式都有 spec 剛好補滿「有測試」的錯覺〕。先前 2026-08-17 (**〈手刻的垂直置中只算得到單列高〉條追加：同一個 bug 在文牒又躺了 9 天**〔文牒堂號格與薦牌完全同型〈0.7×1.3825cm、0.6cm 字、橫排 + vMiddle〉，08-08 修薦牌時沒盤點兄弟 renderer，直到 08-17 處理文牒別的客訴才順手發現；客戶那筆正是 4 字堂號「江蘇阜寧」、兩格各 2 字，一直印得比 RDLC 低 0.3cm。**可轉移教訓：修好「公式的隱含假設破了」型的 bug 後，要用該公式的呼叫端清單去盤，不是用出問題的那個畫面去盤**——同型欄位散在別的 renderer 不會自己跳出來，而且通常沒有客訴〈客戶只是還沒注意到〉。補償量刻意沿用薦牌那個客戶實體套印認可過的 0.2cm 而非幾何全補的 0.3cm，並用回歸鎖斷言兩報表補償量相等〕。先前 2026-08-15 (**更正〈舊系統列印不用調設定〉的機制：那不是點陣圖，是 EMF 向量中繼檔**〔`SignupForm.cs:990` 的 `OutputFormat` 是 EMF，`DrawImage(metafile, rect)` 在印表機 Graphics 上是中繼檔重播。原句「結論對、機制錯」，而這個錯誤有代價——規劃「復刻舊系統列印對話框」時據此把「向量變點陣」的入場費註記成「舊系統就是這樣」而低估了它，實際上**光柵化是新方案獨有的新風險**。可轉移教訓：「輸出格式」與「縮放方式」是兩件事，看到 `DrawImage` 不要自動假設來源是點陣〕。同日先前 (**KYOCERA PA2000 判給驅動側**〔現場證據：兩次列印皆 `formResult:skipped-disabled`〈helper 未啟動〉、三次 `app-start` 皆 `formPreselect:false`、全檔無 `form-restore-recovered`、影片顯示 Kyocera 自己的列印喜好設定選了「資料卡」按確定 ⇒ **最後一個寫那份每使用者預設 DEVMODE 的是 Windows 自己**，之後照樣噴 `0x80010105` 且**列印鈕呈灰色**〈＝完全印不出來，先前認知的「會噴但還能印」是錯的〉。排障 ①③④ 全走完仍失敗 ⇒ 依 infrastructure.md 的升級判準判給驅動側。處置方向是把列印工作拿回來自己擁有，見 blueprints/print-channel-electron.md〕。同日先前 (**新增〈越新的 .NET 印表機 API 綁得越死在壞掉的那一層上〉**〔WPF `PrintDialog`／`System.Printing.PrintQueue`／WinRT `Windows.Graphics.Printing` **原生就是 PrintTicket／XPS 世代**，用它們等於直接走進雷區；而 `System.Drawing.Printing` 在 net10 與 net48 **底層完全相同**〈同一組 winspool/gdi32/comdlg32〉，移植只是標記 Windows-only 並搬進 `System.Drawing.Common`，沒有任何行為改良。舊系統的優勢不來自 .NET 版本，來自它最後呼叫到哪一支 Win32 API。**要的不是新，是確定**——所以走具名匯出的 `comdlg32!PrintDlgW`，而不是任何 managed wrapper〕。先前 2026-08-14 (**新增〈使用者可以**選擇拿掉安全防線**——這種「刻意的洞」必須用反向鎖釘住，不能只是刪掉斷言〉**〔薦牌「3~6 位往者不用因為字數再縮小」＝拿掉 3+ 位矩陣的溢出防線，正是 08-06 客訴的症狀。處理原則：先量化代價（6 位×5 字 → 越過「靈」上緣約 1.0cm）再回問，選定後完整執行、不偷留半條防線。防「好心修正」三件套：**反向鎖**（斷言它真的不縮，而非刪掉斷言）、**在共用工具上分岔而非改本體**（`MatrixLayoutNoShrink` vs 4 個呼叫端只改 1 個——「順手統一」是最大風險）、**常數旁寫明刻意並指名同型前例**。同輪第二例：長名門檻 1 位 ≥8／2 位 ≥7 刻意不同，也配一支「就是要它們不一樣」的鎖〕。同日先前 (**新增〈「這張表沒有這個欄位」→ 把欄位從 model 整條移除，日後回加是跨 4 層的改動〉**〔客訴「資料卡列印 右邊的列印沒有印到堂號」：根因不是座標，是 2026-07-03 依樣板量測判定「資料卡沒有堂號欄」而把 `HallName` 從 Model／DTO／Builder／Renderer 轉接四層整條移除，renderer 自然沒有任何一行畫它。**移除比「保留但不畫」貴**——回加要動 5 處還要重新決定版面，而且症狀〈沒印到〉會誤導人先去比對座標、疊圖、量墨跡。正解：判定某欄位這張表不印時，保留欄位、只讓 renderer 不畫並留註解。同型風險：`WorshipCardModel` 目前同樣沒有 `HallName`〕。先前 2026-08-11 (**新增〈grid／flex 子項的 `min-width: auto` ＝ `<input>` 的 190px 固有寬，欄位寬設再窄都沒用〉**〔客訴「批次列印的編號起訖會重疊、含後續年份的 checkbox 也被壓到」：`.field` 是 grid，子項 min-width 預設 auto ⇒ `width:100px` 只縮到 label 的盒子，input 溢出 90px 蓋住隔壁欄位。**與視窗寬無關，1100px 照樣重疊**——「寬度不夠才壞」的回報要先確認寬的時候是不是也壞，否則會往斷點的方向修錯地方。教訓：**溢出不裁切、不報錯、不進 console，只是被後面的元素蓋住 ⇒ 讀 code 看不出來，只能實際量測**；且 jsdom 完全不做版面，測試綠 ≠ 版面對〕。同日先前 (**新增〈出廠種子每次啟動覆寫 config.json ⇒ 種子沒有的欄位每次開機被清掉〉**〔現場診斷紀錄裡連著三行 `form-preselect-toggled {enabled:false}`：使用者關掉的「自動選紙」每次重開又變回開，因為 bootstrap 是整包 assign 只撿回 `jwtKey`。教訓：權威來源與本機偏好混住同一個檔時，覆寫必須 per-key merge〕。同日先前 (**新增〈桌面版走 `file://`，模板裡的絕對路徑 `src="/xxx.png"` 一定破圖〉**〔客訴「登入頁的 logo 圖破了」：打包用 `--base-href ./`，但絕對路徑不吃 base href → `file:///logo.png` ＝ 磁碟根目錄。`ng serve` 的 root 剛好是 `/` 所以本機永遠看不出來；附掃描指令與「`npm run build` 那份 dist 拿去跑桌面版會整片白」的連帶坑〕。先前 2026-08-10 (**新增〈`parent` 只保證子視窗壓在上面，不保證關掉後焦點回到 owner〉**〔客訴「列印完把預覽關掉，系統畫面會自動跳到後面」：Windows 關窗時焦點交給 z-order 的下一個視窗，owner 關係不涵蓋這件事，中間又隔了一個 modal 的 PrintDlgEx 再轉一次焦點。處置是自己接——每個開窗點都掛 `returnFocusOnClose`（漏掉 `did-create-window` 就漏掉報表預覽頁那條），且**搶焦點要有條件**（子視窗關閉當下持有焦點才搶，否則會在使用者刻意切走時把畫面拉回來）；實作上「問焦點」在 `close`、「交還焦點」在 `closed`，寫成同一個 hook 必有一半失效。**可轉移教訓：擁有視窗的人要負責它關掉之後的焦點，平台只保證 z-order 不保證意圖**〕。同日先前 (**新增〈逾時把子行程 `SIGKILL` 掉，會把它正在對談的別人留在壞狀態〉**〔KYOCERA PA2000 第四輪：v2.4.5 之後症狀從噴 `0x80010105` 變成**按下列印鈕整個 app 卡死、只能重啟**。關鍵推理是「9c 是 fail-closed ⇒ 我們早就不寫入了 ⇒ 剩下能怪的只有**接觸本身**」；真因是 `execFile({timeout:3000, killSignal:"SIGKILL"})` 把 COM client 殺在 `PTConvertDevModeToPrintTicket` 中間，之後 PrintDlgEx 問同一個 provider 等不到回應，而它是 modal 的、會 disable owner 視窗〔＝「關不掉預覽」的真面目〕。處置：逾時只停止等待不強制終止＋失敗印表機黑名單＋使用者按得到的止血鍵。**可轉移教訓：fail-closed 的預檢只保證「沒把它寫壞」，不保證「沒把它弄卡」；對外部行程的逾時，預設動作該是停止等待而不是強制終止**〕。先前 2026-08-08 (**新增〈手刻的「垂直置中」只算得到單列高，欄位一換行重心就下沉〉**〔薦牌堂號兩字偏低的根因：vMiddle 用 `top+(height−fontCm)/2` 模擬對齊，fontCm 只是**一列**高，但 0.6cm 全形字塞 0.7cm 欄寬會換行成兩列 → 公式以為在置中 0.6、實際放 1.2，不報錯只是慢慢偏；連帶發現 4 字堂號在此之前零測試覆蓋，而它正是「窄欄靜默丟字」的高風險形狀〕。同時**更新**〈用「字數」當門檻擋不住版面溢出〉：該門檻 08-08 依使用者指定回復了，但**教訓未被推翻**——回復的是它的**美觀**職責，溢出防線 DeadTextBottom 原封不動；判準是「一條規則別同時兼差管美觀與管安全，拆成兩層各有測試，回復一層才不會拖回另一層」。先前 2026-08-08 (**KYOCERA PA2000 復發 → 新增決策 9c 的 gotcha 註記**：v2.4.2 修的旗標一致性是真 bug 也真的修好了，但**不是唯一的失敗方式**——`DevModePaperFields` 只保證「沒違反已知的不變式」，驅動吃不吃始終是猜的〔v4 驅動的使用者預設本體是 PrintTicket〕。處置是 `SetPrinter` 前先呼 `PTConvertDevModeToPrintTicket` 預檢、轉不過就不寫〔fail-closed，兩個新 `formResult`〕。**可轉移教訓：「我沒違反我知道的規則」≠「對方會接受」——能問就不要猜，去呼叫對方真正會執行的那個 API**。同日先前 2026-08-08 (**查證「為何舊系統沒這問題」，補完機制**〔重讀 `SignupForm.cs:1764-1798`〕：除既有的「寫入位置不同」外再找到兩點——(3) **會噴 `0x80010105` 的那個轉換舊系統根本不會走到**〔`PrintDialog.ShowDialog()` 帶著自己那份 hDevMode 進 PrintDlgEx，初值不取每使用者預設；我們的 Chromium 檢視器路徑 hDevMode 為 null，**因為要讀它才被迫寫它**〕、(4) 舊系統**連失敗都是軟的**〔`pss != null ? pss : paperSize`〕。推論：我們要求驅動吞下**手工組的** DEVMODE 並轉 PrintTicket，舊系統從未提出此要求 ⇒ 對 **v4 驅動**這條注入點天生可能失敗，不是再修一個位元能收斂。先前 2026-08-08 (**`0x80010105` 條的「記事本 30 秒判別法」修正**：客訴回報 KYOCERA PA2000 在 v2.4.2 之後仍噴——原句「記事本也噴 ⇒ 純驅動問題、與本程式無關」**方向是錯的**〔我們寫的每使用者預設 DEVMODE 是共用且持久化的，記事本讀同一份，我們寫壞了它一樣噴 ⇒ 該句會把「我們留下的殘留」穩定誤判成驅動問題〕；改為「先關掉自己的寫入（`CEREMONY_PRINTFORM_EXE` 指到不存在路徑）＋復位（列印喜好設定改一次紙＋刪 `print-form-restore.json`）再測」。可轉移教訓：**寫入共用持久化狀態的程式不能用「別的程式也壞」自證清白**。同條追加**未結案的第二個可能**：v4 驅動的使用者預設本體是 PrintTicket 而非 DEVMODE，候選解法是 `SetPrinter` 前先用 `PTConvertDevModeToPrintTicket` 預檢、轉不過就不寫〔待現場 `MajorVersion` 與診斷紀錄確認〕。先前 (「有界 ≠ 安全」條補註：`debugGrid` 的右鍵入口 2026-08-08 移除、改為僅 API——**「量測工具不能 dev-gate」是能不能在客戶機器上跑，不等於要放進客戶的日常 UI**〔能力留 API 層、入口需要時才開〕。先前 2026-08-06 (新增一條 **「從樣板照片量到的邊界」不等於「實印能用的邊界」——有界 ≠ 安全**：客訴「薦牌四位往生者壓到預印的靈位」，但 `MatrixLayout` 保證該路徑有界、下緣最遠 13.1946cm，離量測的「靈」上緣 13.462 還有 0.27cm，回掃 13.144 吻合 → **算出來的餘裕與實印矛盾就不要調座標**，先把刻度尺印在同一張紙上反推基準〔`debugGrid` 接成現場入口；⚠️ 現場量測工具不能 dev-gate〕。**同日結案（拿到客戶實印照片）並新增兩條**：(a)「**畫面上有幾個名字」不等於「資料填了幾格」**——我把照片讀成四位往生者走矩陣、算出「不可能壓字」而繞去懷疑送印端，實際是 **2 位、每格用全形空格塞兩個人名**走 2 位分支；一眼分辨法是**看字級**〔矩陣固定 0.6 起、1/2 位 0.8 起〕，且定標要用**與內容無關的預印特徵**〔窗框內緣寬 2.972cm〕而非字距假設〔後者自我循環，我第一次就量錯 28%〕，反推後還要**用同一組資料跑 renderer 逐像素比對**才算數。(b) **用「字數」當門檻擋不住版面溢出**——07-21 那條「>7 真字 → 0.5cm」在真的溢出時根本沒觸發〔RealCharCount 不算空格、渲染算，客戶那格 6 真字 8 字素〕；溢出只能由「可用高」這唯一防線管，已改為自動縮到剛好。原「同日追加：先用 `debugOverlay` 疊樣板實測四位最壞情況〔右欄上下各 4 字＝鏈剛好頂到方框底〕，回掃文字下緣 13.170／預印「靈」上緣 13.373、**空隙 0.203cm 沒接觸 ⇒ 疊圖重現不出客訴**，更確定問題在紙面之外。但同一輪抓到**量測基準有 0.089cm 系統性偏差**——樣板照片 907×2023@200DPI＝11.519×25.692cm 含紙外留白，紙緣線在 y=7px，而 §3 座標都從照片 y=0 量 ⇒ 所有 template 衍生 Y 大 0.089cm；**這個 bug 一直被疊圖工具自己遮住**〔`FitUnproportionally()` 把 25.692 拉伸進 25.5 頁面，剛好近似抵消，看起來很準是兩個錯誤互抵〕；⚠️ 不可直接平移回去，歷次實體微調已吸收一部分。同一條線索抓到真 bug：往者可用高散成三個獨立常數〔1 位下緣 13.362／2 位 **13.89**〈RDLC 遺留值 6.31，已越界〉／3+ 位 13.1946〕，**同語意散成三個常數，錯一個長期沒人發現**，且既有 smoke 只鎖上界不鎖下緣。同日先前 (「印表機不可列印邊界會整欄吃掉 Left<0.5cm 的欄位」條加註一則同日的**踩破又救回**紀錄：08-06 定案的薦牌 `GlobalShiftX = -0.25` 把編號與陽上矩陣左欄壓到 X=0.25cm〔低於本條的 0.5cm 下界，文件當下已標「只有實體套印能判」〕，同日續調〔使用者指定編號 +0.3／陽上 +0.2〕推回 0.55／0.45 解除。可轉移教訓：**「全域位移」與「單欄下界」是兩套約束，改前者要逐欄複核後者**——全域常數的吸引力正是「只有一個改點」，但約束不會跟著只有一個。同日先前 (新增一條 **復刻舊功能時先問「舊系統寫到哪」**——起點是使用者對 `0x80010105` 的一句話「這問題在舊系統不會出現」，成立且是結構性的：舊系統把 PaperSize 塞進自己那份 `PrintDocument.DefaultPageSettings`〔process-local、關掉就沒了、值是驅動給的現成物件〕，我們寫的是每使用者預設 DEVMODE〔全域、持久化、位元自己組〕，同一個功能失敗代價差一個數量級；成因是 v2.3.9 改走 Chromium 檢視器後沒有 `PrintDocument` 可綁，**「逐位元對齊舊系統的流程」不等於「對齊舊系統的副作用面積」**。可轉移教訓：復刻舊行為要問**寫到哪、活多久、誰看得到**，三者有一項從 process-local 變成全域持久化就該按新功能的標準審。處置是 `PrinterFormPolicy`〔只有 Exact ＋實體印表機才寫入，推翻 2026-08-04「尺寸不符仍選它」〕；同場加映一條「**用代理指標當條件，代理與本體脫鉤的那條路徑就是 bug**」——寫還原 journal 的條件是 `viewerCount === 0` 而非「共用狀態被動過了沒」，於是「第一個視窗 not-found ＋第二個視窗寫入成功」會寫進 DEVMODE 卻不留還原紀錄。先前 2026-08-05 (新增一條 **DEVMODE 旗標與值必須同進退**：客訴「選了印表機卻跳『您的印表機已發生未預期的設定問題 0x80010105』」的根因——決策 9 的 `WritePaperSize` 清掉 `DM_PAPERWIDTH`/`DM_PAPERLENGTH` 旗標卻沒把欄位歸零，留下自相矛盾的 DEVMODE，v4 驅動做 DEVMODE⇄PrintTicket 轉換時丟例外＝`RPC_E_SERVERFAULT`；第二個入口是 `WriteSnapshot` 整包蓋回 `dmFields`，會抹掉使用者在檢視器開著時改的雙面／方向旗標卻留著值。不變式收進平台中立的 `DevModePaperFields`＋`DevModePaperFieldsTests`〔**元教訓：Windows-only 專案裡任何不需要 Win32 handle 的邏輯都該住在 Domain**——決策 9 拆了「比對」卻沒拆「位元運算」，於是這段在 macOS 開發機與 CI 上完全隱形〕；另記下現場止血手段（`CEREMONY_PRINTFORM_EXE` 指向不存在路徑）與「用記事本開印表機內容」的三十秒判別法。先前 2026-08-04 (新增一條**列印亂碼根因**：直書逐字排版用 `char` 走訪，把增補平面造字的 surrogate pair 拆成兩個孤兒碼位——客訴「舊系統造字印得出來、新系統只有收據與資料卡陽上正常」的完整解釋〔那兩處是唯一全橫書、整串交給 QuestPDF 的欄位〕；連帶提醒 SkiaSharp 那條沒有字型 fallback。同日先前：另新增一條**既有破口**：`dotnet publish --self-contained false` 在 SDK 10.0.103 傳不到被參考的 Exe 專案 → publish.sh 第一段就死在 NETSDK1150，改用 `-p:SelfContained=false`；`dotnet build` 綠燈不構成證據，只有真跑 publish.sh 才驗得到。同日：兩條與「舊系統為什麼不用調設定」有關的修正，皆為 2026-08-04 客訴「舊系統送出列印會自動找到印表機的設定，新系統不行」的產物：**「舊系統列印不用調設定」條補上第二個成因**——不只是點陣圖拉滿整張紙，舊系統**每次列印前還會自己去撈同名 form 並設成當次紙張**（SignupForm.cs:1770-1787），v2.3.9 只復刻了「不記送印偏好」漏掉這格〔教訓：把舊系統「什麼都沒做」寫進文件前要先確認它真的什麼都沒做〕；**`print({silent:false})` 條補上「注入點確實存在，只是不在 JS 層」**——SetPrinter Level 9 的每使用者預設 DEVMODE 就是 PrintDlgEx 的初值來源、只需 PRINTER_ACCESS_USE〔教訓：寫死路時邊界要寫成「JS 層沒有注入點」而不是「沒有注入點」〕。另新增一條：System.Drawing 的 PaperSize 是 1/100 吋，跟 mm 比對必須帶容差（步階 0.254mm，本專案 ±0.5mm，附五張舊表單的推導表）。先前 2026-08-02 (三條與列印通道有關的條目補上結局：silent:false 條標記「技術結論成立但我們不再需要帶預設值」〔改走檢視器視窗 + 使用者按原生列印〕、print() callback 條追加「callback 有時不回來會讓 UI 永久卡在列印中」的客訴與教訓〔不要把 UI 可用狀態綁在 spooler callback 上〕、createWriteStream 條的 printPdfBuffer 措辭改為過去式。見 blueprints/print-channel-electron.md。先前 2026-08-01 (追加一條，也是本檔最重要的元教訓：**改列印通道會靜默作廢整份已驗收的座標表**——v2.3.7 把送印從「什麼都不指定」改成 margins:'none'+scaleFactor:100+自訂 pageSize，三種報表位置同時失準；而本檔 2026-07-31「舊系統列印不用調設定」條的「連帶」段**已經預測到**並要求上線前做對照組，對照組沒做就上線 → 寫下風險不等於處理風險，處置是「上線前必須做 X」時 X 必須是可勾選的驗收項；預防三招：量出來的文件檔頭要寫驗收前提並指名哪個檔一改就作廢它、送印基準收斂成純函式並用「key 集合恰好相等」鎖住、「記住設定」類功能改語意時遷移必須做在 read 端。同日：2026-07-31「舊系統列印不用調設定」條的連帶段加註預測已成真)；先前 2026-07-31 (追加四條列印客訴陷阱：`createWriteStream` 不補父目錄→只有乾淨機器才 ENOENT〔列印必失敗的根因，開發機因殘留目錄永遠看不到〕；`responseType:'blob'` 時 `HttpErrorResponse.error` 是 Blob→所有 errorCode 判斷失效、中文訊息永遠出不來；`toMessage` 複製 13 份→新錯誤型別沒有單一改點〔「操作失敗，請稍後再試」吞掉列印通道所有診斷訊息〕；jsdom 的 Blob 沒有 text()/arrayBuffer()。同日先前：有 COALESCE 回退的欄位不能用 null 表示「使用者清空了」〔報名堂號刪不掉的根因；改用空字串哨兵，並記下「隱性 fallback 會讓欄位清不掉」的近親案例〕。同日先前「多個 await 依序覆蓋整張表單」條更新：pickBeliever 的預繳那段 await 已移除〔改取該列自身值，見 business-rules-implicit §19〕，token guard 其餘不變。同日先前追加四條列印通道陷阱：舊系統「不用調設定」是 DrawImage 拉滿 PageBounds 的點陣圖，不是設定得準（連帶：舊寫死 PaperSize 與新 QuestPDF 頁面差最多 17mm，過去被拉伸吃掉）；Electron 沒開 `plugins: true` → PDF 變下載／空白，且 `noopener` 子視窗不繼承 webPreferences，只有 packaged 版才現形；`print({silent:false})` 不會把 pageSize/deviceName 帶進 Windows 原生 PrintDlgEx，且 pageSize 無 vendor_id 無法依名稱選 driver form；印 PDF 時 `did-finish-load` 早於 PDF OOPIF 渲染完成，且 print callback 前關窗會殺掉列印。同日先前：追加兩條 RWD 陷阱：`container-type` 會讓元素變成 fixed 子孫的 containing block（設在 `.page`／`:host` 會害 form-overlay 遮罩縮在內容區）＋`@container` 不影響 specificity；`@media` 量頁面內容寬會量錯一整條側欄（Electron 1280px 視窗實際只有 1028px 可用，側欄收合更是無感）。先前 2026-07-28 (追加四條：背景 Task 不可綁 HttpContext.RequestAborted（回應一送出就被取消）＋CTS Cancel/Dispose 競態；JWT 的 sub 被 MapInboundClaims 映射成 ClaimTypes.NameIdentifier；CORS 沒 WithExposedHeaders 前端讀不到 Content-Disposition/X-Signup-Count（有 fallback 所以靜默失效很久）；CDK Overlay setInput 必須傳新物件否則 OnPush 不更新。同日先前：QuestPDF `Image` 位移為負或容器超出頁面 → **整張圖靜默消失**（不是裁切），且**不能**用「PDF 位元組數變大」證明圖畫出來了（圖片資源不管有沒有渲染都會被嵌進檔案），唯一可靠驗證是 raster 出來量墨跡；正解是把圖裁成合法尺寸／正值位移；同日先前：表單內 `<button type="submit" hidden>` 就是「按 Enter 就送出」的來源，拿掉才是關掉隱含送出；焦點在投影進 form 的按鈕上按 Enter 也會啟動，需 form 層攔 Enter 但放行 textarea；先前 2026-07-27 追加：客訴「距離 X 公分」是**間距**不是「移動 X 公分」——文牒往者 07-21 照字面做成 DeadShiftX=0.5 右移，實際間距變 0.793cm，客戶再度回報；含「跟…距離／離…／對齊…」的句子要先量參考物邊界再回推絕對座標；同日先前：套印「置中」不可用固定位移量——直書字寬≈字級，組寬隨字級/位數變，必須用「中軸−組寬/2」回推且排在字級算完之後（資料卡往者 1/2 位客訴兩輪根因）；同日先前：.field 外的 input 不繼承 body 文字色（UA `color: fieldtext` 純黑），自刻 input 樣式要顯式補 color/background；多個 await 依序覆蓋整張表單的方法必須有 in-flight token guard（pickBeliever 快速改選會混成兩筆合體，同檔搜尋有 guard 而選取沒有最易漏）、patchValue/setValue 不標 dirty（以 form.dirty 當條件的草稿/離開確認要盤點所有程式填值點）；同日先前：NU1903 Microsoft.OpenApi 2.0.0 弱點——升 Microsoft.AspNetCore.OpenApi 無效（上游 nuspec 相依下限仍寫 2.0.0），必須在 Ceremony.Api.csproj 直接 pin Microsoft.OpenApi 2.7.5 覆寫 transitive，並實跑 /openapi/v1.json 驗 runtime 相容；先前 2026-07-21 追加：Ceremony.Migrations（Exe）被 sidecar Api ProjectReference，publish 帶 RID 使其預設 self-contained→NETSDK1151，須顯式 SelfContained=false，且 .csproj XML 註解不可含「--」；原生捲軸右鍵事件攔不到（macOS 0 寬懸浮捲軸 + Chromium 不派送），「捲軸右鍵子選單」必須自繪捲軸；2026-07-18 追加：舊系統「只有 N 位」是 slot-based，count-based 重寫使空洞資料往生者沒印（文牒客訴根因）；同日稍早：input[type=number] 丟棄 IME 組字無回饋→批次列印起迄客訴根因，全站數字欄改 appNumericInput；2026-07-17 追加：必填欄位藏在 checkbox 後→編輯報名按確認必失敗；SignupLogs.Name NOT NULL——載入預繳 500 根因；同日稍早：印表機不可列印邊界會整欄吃掉 Left<0.5cm 的欄位；先前：插入並順移用 set-based UPDATE、薦牌實體對位條結案、色彩對比度要實測))))))))))))))))))))))))))))))))))))
---
## 通用陷阱

### 文件腐化
- **症狀**：doc 寫的設計與實際 code 不符
- **預防**：嚴格遵守 [../CLAUDE.md](../CLAUDE.md) 「文件同步規則」；變更 code 必檢視相關 doc
- **檢測**：定期跑 doc-lint（待開發）；每月抽樣比對

### Agent 錯置
- **症狀**：用 backend-engineer 改前端、用 qa-test-engineer 寫 code
- **預防**：先查 [../CLAUDE.md](../CLAUDE.md) 路由表
- **特例**：qa-test-engineer **絕不**修改 code，只審查；要求其改 code 應改用 code-review-optimizer 或 backend/frontend agent

## 專案層級陷阱

### 驅動的「多頁合併 N 合 1」會把**每一頁**再縮一次——頁面本身已經縮過的報表會被縮兩次（2026-12-03）

- **情境**：現場批次印普桌的習慣是 **A4 紙＋驅動「多頁合併 4 合 1」**，印完裁成四份。v2.7.1 把普桌
  PDF 改成 10.5×15 半張（內容等比縮 0.5）之後，現場回報「印表機設定沒變，**葫蘆卻縮小了**；
  自動選紙開或關都一樣」。
- **根因**：N-up 是驅動做的，它把送進去的**每一個邏輯頁**縮進實體紙的 1/N。頁面是 A4 → 縮 0.5 剛好
  是一份 105×148.5；頁面已是半張 → **再縮一次**，只剩 1/4。自動選紙改變不了這件事：選到小紙，
  邏輯頁就是小紙，4 合 1 把它縮進小紙的 1/4；選到 A4，半張內容 1:1 落在 A4 左上角，4 合 1 之後一樣 1/4。
- **為什麼事前沒抓到**：「實體紙是 105×150」這句話是真的——但那是**裁好的成品**，不是送進印表機的紙。
  確認紙張尺寸時要多問一句：**「這張紙是直接進印表機的，還是大張印完再裁的？用的是什麼列印設定？」**
- **處置**：兩種印法並存，由使用者選（`worshipa4` A4 四合一／`worship` 10.5×15 單張），見
  [get-reports-worshipa4.md](blueprints/api-endpoints/get-reports-worshipa4.md)。⚠️ 不要試圖在送印端偵測 N-up：
  公開 DEVMODE 只有 `dmNup`（系統 or 應用程式做 N-up），**幾合一**藏在各家驅動的 private DEVMODE 裡，讀不到。

### 表單尺寸與程式尺寸不合時，列印**照樣是對的**——所以「能印」證明不了哪一邊才是錯的（2026-09-04）
- **情境**：現場回報「無法自動選紙」，並給出驅動裡的表單尺寸，其中**普桌 105×150mm**，
  而程式裡的普桌是 **210×296mm 的 A4**。追問「105×150 可是為何現在列印沒問題呢」——
  1:1 之下應該有一半內容掉到紙外才對
- **為什麼還是印得出來**：因為那張表單**根本沒被用到**。判斷鏈是
  `PrinterFormMatcher`（名稱命中、尺寸差 > ±0.5mm → `SizeMismatch`）→ `PrinterFormPolicy.Decide`
  （決策 9b：**尺寸不符就不選它**）→ 退路 `ApplyCustomSize`（決策 12 ③：寫 `DMPAPER_USER` ＋
  **我們自己的尺寸**）。驅動於是照我們給的尺寸走紙、1:1 印出 100%
- **要點**：
  - **「現在印得出來」只證明兩邊沒對上，不證明哪一邊是對的。** 這是本條最重要的一句。
    當時據此推論「105×150 是建錯的、改回 21×29.6 就好」——**後來證實是錯的**：實體普桌紋飾紙
    真的是 10.5×15cm，該改的是程式（座標整組等比縮 0.5）。**列印正常是雙向的假訊號**
  - **要判斷哪一邊錯，只有一種辦法：去量那張實體紙。** 診斷紀錄裡的 `paperMatch`／`paperMm`
    看的是「驅動最後用了什麼」，而那在退路生效時**就是我們自己給的值** ⇒ 它會回報 `exact`，
    卻只是在確認我們的自我一致，對「這張紙該多大」零資訊
  - **舊系統寫死值也不是權威。** 當時拿 `SignupForm.cs` 的普桌表單 827×1165（＝210.06×295.91mm）
    當佐證，推論「歷史上普桌本來就是 A4」。但舊系統走 `DrawImage(img, PageBounds)`
    **非等比拉滿整張紙** ⇒ 那個數字是**設計稿的尺寸**，不是紙的尺寸，它本來就不必相等。
    **在拉伸式列印的系統裡，寫死的頁面尺寸與實體紙沒有可推論的關係**
  - ⚠️ 真正的行動風險在反過來那一邊：**一旦兩邊對上，那張紙就會真的被選用**。
    所以「改哪一邊」不是文件整潔問題——改錯邊的代價是從「印得對但要手動選紙」
    變成「自動選紙成功但整份印歪」。動手前先問「我有沒有量過那張紙」
  - **答案一直就在診斷紀錄裡（2026-09-03 那份 log）**：`paperMm` ＝ 對話框關掉後
    `GetDeviceCaps` 量到的**裝置實際採用的紙**，普桌那筆寫著 `105x149.9`。
    連帶還證明「普桌現在列印沒問題」這個前提本身就是假的——同一筆的
    `destRect -100,-100,4960x6992` 畫在 `physicalPx 2480x3542` 的紙上，
    **只有左上角四分之一落在紙上**；那句回饋其實來自前一版 2.5.3 的 fit 模式
    （A4 內容送到半張紙自動縮 50% ⇒ 看起來正常）。
    **可轉移**：現場的一句「這個沒問題」要先問「是哪一版說的」——
    改過送印幾何之後，舊版的觀感結論會**靜默失效**，而它聽起來跟新版的觀察一模一樣
  - ⚠️ 別拿 `destRectPhysical` 判位置：那是 `FitPhysical` 的**診斷值、不送印**（B9 留下的），
    紙比內容小時它會顯示一個「剛好塞得下」的漂亮矩形，跟實際印出來的完全是兩回事
- **2026-09-06 追記 —— `paperMm` 也不是實體紙，它是「驅動當下選著的那張表單」**：
  同一份 log 裡普桌資料卡量到 **210×144.9**，既不是實體卡紙（210×150），也不是當時程式的值（210×148）。
  現場的答案是「**普桌資料卡尺寸沒改到**」——那台機器的資料卡表單已經照實體紙改成 150，
  普桌資料卡那張沒跟著改，留在更早的舊值 ⇒ `GetDeviceCaps` 就照實回報那個舊值
  - **修正上面那句「`paperMm` ＝裝置實際採用的紙，是唯一的地面真相」的適用範圍**：
    它是**驅動側**的地面真相，不是**紙**的地面真相。兩者只有在「使用者當初照著實體紙建那張表單」時才相等
  - **所以資料卡那筆能反推出 150，是運氣好**：那張表單剛好已經照實體紙改過。
    同一份 log 的四筆不是同一種證據等級——**要判實體紙，還是只能去量紙**（同上一條的結論）
  - **可轉移**：一批看似同質的量測值，其實各自取決於「那一格有沒有被人維護過」。
    對不上的那一筆先問「這個值的來源被更新過嗎」，再去猜程式哪裡算錯

### Electron 裡的原生 `confirm()` ／ `alert()` 會把鍵盤焦點吃掉，之後**整個 App** 都打不進字（2026-08-29）
- **症狀**：客訴「**載入預繳**之後回到**報名維護**要查詢資料，能手動輸入的欄位會卡住不能輸入，**重開系統才會恢復**」。
  欄位看起來正常（不是 disabled 的灰底）、點得到、游標也在，就是打不出字
- **原因**：`prepay-page.load()` 的二次確認用了瀏覽器原生 `confirm()`。桌面版跑在 Electron，
  原生 JS 對話框是**掛在 BrowserWindow 上的系統 modal**；關掉之後焦點交還給視窗，但**不保證交還給 web contents**
  ⇒ 之後打的字沒有人收。而焦點壞的是**視窗**不是那一頁，所以換路由、重新查詢都沒用，只有重開軟體（或切到別的程式再切回來）才會好
- **要點**：
  - **全站二次確認一律走 `ConfirmDialogService`**（CDK overlay ＝ 純 DOM，焦點從沒離開網頁）。
    原生 `confirm()` / `alert()` / `prompt()` 在本專案是禁用的，桌面版沒有「反正只是個小提示」這種事
  - **全站唯一的例外寫法就是第一嫌疑犯**：另外 6 頁都注入 `ConfirmDialogService`，只有這頁沒有——
    定位這種「A 功能做完、B 功能才壞」的客訴，先找**只有 A 有、別人都沒有**的那一行
  - **「重開軟體才會好」是訊號**：代表壞掉的狀態比元件、比路由都活得久 ⇒ 往視窗層／全域狀態找，不要在報名維護那頁翻
  - 回歸鎖在 `prepay-page.spec.ts`（`vi.spyOn(window, 'confirm')` 斷言**沒被呼叫過**）；
    照慣例先在未修正版本跑過確認會紅

### `COUNT(*) OVER()` 會把 `OFFSET/FETCH` 剛買到的 Top-N Sort 又還回去（2026-08-31）
- **情境**：報名搜尋加分頁時要同時回「這一批的列」與「符合條件的真總數」。
  直覺寫法是在同一句 SELECT 裡加 `COUNT(*) OVER() AS Total`——一次掃描拿到兩樣東西，看起來明顯比較划算
- **為什麼錯**：`COUNT(*) OVER ()` 的視窗分割是**整個結果集**，執行計畫必須先把**所有**符合條件的列
  產出並緩衝（Window Aggregate / Table Spool）才算得出計數，然後才輪到 `OFFSET/FETCH`。
  ⇒ 每一批都退回 Full Sort + 全量 materialize，**分頁只省了網路傳輸，DB 端的成本原地不動**
- **要點**：
  - 分頁真正買到的是 **Top-N Sort**：`FETCH NEXT N` 讓 SQL Server 用「只維持 N 列的堆積」取代把
    兩萬多列 × 40 欄整份排序。任何強迫全量 materialize 的寫法都會把它抵銷掉
  - 被它換掉的「第二次掃描」其實是最便宜的那一次：獨立的 `SELECT COUNT(*)` **不排序、不投影那 40 欄**，
    只跑一次 WHERE。用 `QueryMultiple` 兩個 statement 一次 round trip 就好
  - 續載（無限捲動）下**只有第一批需要 total**，後續批次直接不算 ⇒ 一次搜尋只多做一次無排序掃描。
    契約上讓 `page > 1` 的 `total` 回 `null`，比每批重算誠實也便宜
  - 可轉移教訓：**「一次查詢拿到兩樣東西」不一定比較便宜——要看那個「順便」逼執行計畫放棄了什麼。**

### 分頁的 `ORDER BY` 沒有唯一 tiebreaker ＝ 靜默漏列／重複列（2026-08-31）
- **情境**：把既有的 `ORDER BY Year, CeremonySort, NumberTitle, Number` 直接接上 `OFFSET/FETCH`
- **為什麼錯**：這四欄都可能重複、也都可能為 NULL ⇒ 排序**不是全序**（no total order）。
  同鍵值那一撮的內部順序在 SQL Server 是「不保證」的，兩次查詢可以不同 ⇒ 逐頁走的時候，
  同一列可能出現在兩頁、也可能兩頁都沒有它。**沒有錯誤訊息、沒有例外，就是少幾筆**
- **要點**：
  - 每個會被分頁的查詢，`ORDER BY` 末尾都要補一個**唯一**欄位（PK）。`Signups` 補 `SignupID`、
    `Believers` 補 `BelieverID`
  - **`Believers` 那邊更危險**：排序鍵只有 `Name`，而同名信眾是常態；`Signups` 至少還有編號
  - 驗這件事只能靠「逐頁走完再比對集合」：用 `pageSize=1` 走 N 頁收集 id，
    斷言與 `pageSize=N` 一次取完的**集合相同且無重複**。抽樣看某一頁是驗不出來的
  - 這條與 `List.Sort` 同源：它也不穩定，跨批合併後在記憶體排序一樣要補 tiebreaker

### `*cdkVirtualFor` 的 `trackBy` 遇到重複 key 會丟例外，把整個列表炸掉（2026-08-31）
- **情境**：分頁載入的結果 append 進同一個列表
- **原因**：另一台筆電同時新增報名 ⇒ 後端的 OFFSET 位移 ⇒ **同一列可能同時出現在第 N 頁與第 N+1 頁**。
  `trackBy` 回傳 `item.id`，Angular 的 differ 撞到重複 key 就丟例外——不是少畫一列，是整個 viewport 掛掉
- **要點**：
  - 要嘛 append 前用已載入 id 的 `Set` 過濾，要嘛**改用索引當 key**。這不是潔癖，是多人同時使用下必然會發生的情況
  - 2026-09-02 報名維護改稀疏視窗後走後者：佔位列根本沒有 id，而位置本來就是虛擬捲動的天然 key；
    代價只是「重複的那一列短暫出現兩次」，換掉「整個列表炸掉」
  - 這類 bug 在單機測試永遠碰不到；回歸鎖要直接餵「第二頁含第一頁的 id」的假回應

### 分頁載入的列表，捲軸只代表「已載入」的部分——使用者第一天就會發現（2026-09-02）
- **情境**：搜尋改成捲到底自動續載（一次 200 筆）之後，捲軸右鍵「底部」與拖曳滑桿都只到已載入的最後一列
- **為什麼會漏掉**：寫的人測的是「往下捲會不會自己接下一批」（會），而現場的動線是
  **「先跳到最後看最新的一筆」**。捲軸長度在無限捲動下是「已載入量」的函數，
  這件事對寫的人是自明的、對使用者是壞掉的——**捲軸是一個進度指示器，使用者會據此判斷「還有多少」**
- **要點**：
  - 選擇無限捲動之前先問：**這份清單有沒有「跳到最後」的動線？** 有的話就得做總高度虛擬化
    （長度＝真總數的稀疏陣列 + 未載入的佔位列 + 捲到哪補哪頁），而不是只能往後接的續載
  - 總高度虛擬化的前提是**任意頁隨機存取是安全的**：`ORDER BY` 末尾要有唯一 tiebreaker（見上一條），
    否則跳到第 87 頁拿到的東西不保證是第 87 頁
  - 隨機存取一定要**把捲動 debounce**（本專案 120ms）：滑桿一次拖到底會掃過中間所有區段，
    不 debounce 就是一次拖曳打出數十個請求
  - 這條在 2026-08-31 當下就被寫進藍圖標為「需現場複驗」，仍然沒有先做——
    **「已知的取捨」不會因為寫下來就變成可接受的取捨**，會被使用者第一時間踩到的就該先解決

### 「設成功訊息 → 重查列表」的順序寫反，訊息會被自己的重查清掉（2026-08-21）
- **症狀**：完全沒有症狀——這正是問題。報名維護的「已刪除 N 筆報名資料」寫下來之後**從未真的顯示過**，
  沒有錯誤、沒有 console、code 讀起來也完全合理，是寫新功能時對照既有寫法才發現的
- **原因**：`signup-list-page.search()` 開頭有 `this.successMessage.set(null)`（重查本來就該清掉上一次的訊息）。
  刪除流程寫成「`successMessage.set(...)` → `await this.search()`」⇒ 訊息在同一個 tick 內被自己觸發的重查清掉
- **要點**：
  - **通則：先重查、後設訊息。** 任何「動了資料 → 重新載入列表 → 想給使用者成功回饋」的動作都適用
  - **抄既有寫法會一起抄到 bug**：這條就是在新增「移動插入至…」時照著 `actionDelete` 抄下來、
    被自己的測試抓到才回頭發現舊的也是錯的。看到相鄰程式碼的模式，先確認那個模式**真的有在運作**
  - **這類 bug 沒有回歸測試就等於不存在**：修完務必先把測試跑在**未修正**的版本上確認它會紅，
    否則你不知道自己鎖住的是什麼
  - 姊妹頁不一定有同樣問題：`admins-page.reload()` 沒有清 `successMessage`，所以同樣的寫法在那邊是好的
    ⇒ **不能只看呼叫端，要看被呼叫的重載函式做了什麼**

### 沒有索引的 `WITH (UPDLOCK, HOLDLOCK)` 是「掃描 + 一路鎖」：取鎖順序反了就死結，而且會擋住所有人的查詢（2026-08-21，2026-08-29 追記）
- **症狀**：新增 `MoveNumberAsync`（報名右鍵「移動插入至…」）後，**整套測試併行跑時預繳載入偶發 500**——
  6 次全套裡 2 次失敗，且失敗的**不是新測試**（一次掛在 `PrepayEndpointsTests`、一次掛在新測試）。
  單獨跑新測試 100% 綠，單獨跑整合測試專案也綠，只有 `dotnet test` 三個測試組件並行時才炸
- **原因**：`dbo.Signups` 在 `(Year, CeremonyCategoryID, SignupType)` 上**沒有索引**（schema 凍結），
  所以各配號路徑那句 `SELECT MAX(Number) ... WITH (UPDLOCK, HOLDLOCK) WHERE Year/Cat/Type` 實際是
  **整表掃描、在掃過的每一列留 U 鎖**、`HOLDLOCK` 讓它們撐到 commit。既有路徑一律「**先掃群組、再動自己的列**」；
  新程式為了先知道要鎖哪把 applock 而**先用 `UPDLOCK/HOLDLOCK` 讀了單列**，變成「先鎖列、再掃描」＝**反序** ⇒ 互等
- **要點**：
  - **同一張表上的鎖，順序要全專案一致**。新增一條會動多列的路徑時，先看既有路徑是照什麼順序取鎖，照抄
  - **`applock` 保護不了這個**：applock 只序列化同 `(year, cat, type)` 群組，死結發生在**不同群組**的兩個交易之間
    （它們的掃描互相蓋到對方的列）
  - **單元測試與單獨跑的整合測試都驗不到**：要並行才會出現。判斷方法是 **stash 掉改動跑同樣次數的基準線**——
    基準 5/5 綠、帶改動 6 次 2 敗，就不是「本來就會飄」
  - 需要「鎖內的當前值」時，把它**併進那次群組掃描**（`MAX(CASE WHEN SignupID=@id THEN Number END)`），
    不要為它多開一次上鎖的單列讀
- **⚠️ 2026-08-29 追記：死結只是這件事的一半，另一半是「擋住別人的查詢」，而且它跑到現場了**
  - **現場症狀**：法會期間會場三台筆電同用一個 DB，**同一時間查詢會三台一起卡住**（8 秒以上），
    有線無線都一樣；舊系統則是「一台卡住時另外兩台還能正常查詢」
  - **同一個根因**：整表掃描 + `HOLDLOCK` 一路留鎖 ⇒ 列數一多觸發**鎖升級**變成表級鎖，
    接著 INSERT 再升成排他鎖 ⇒ **那筆交易 commit 之前，其他機器的查詢全部排隊等它**。
    三台各跑自己的 sidecar、唯一共用的就是 DB，所以「三台一起卡」在架構上只可能是這裡
  - **舊系統不會，不是因為它比較好**：它的搜尋 SQL 幾乎一樣（同一個 `SignupView`、同樣 `LIKE '%key%'`、
    同樣沒分頁），差別在**它的配號沒有這把範圍鎖**。我們為了修掉搶號競態加了鎖，
    卻沒補上讓那把鎖能收斂的索引 ⇒ **一把本來只該鎖幾列的鎖，變成鎖整張表**
  - **處置**：migration `0005_AddSignupNumberIndex.sql` 加
    `(Year, CeremonyCategoryID, SignupType, Number)` 複合索引。配號改走 seek，鎖範圍縮回該群組
  - **可轉移教訓**：**`HOLDLOCK` 的鎖範圍不是由你的 `WHERE` 決定的，是由執行計畫決定的。**
    加範圍鎖時必須同時確認「這個 WHERE 走得到索引」——否則你以為在鎖幾列，實際在鎖整張表。
    這兩件事是**同一個修改的兩半**，只做前半就是把競態換成了阻塞
  - **另一個教訓**：這個陷阱 2026-08-21 就寫下來了，但當時只從「我的測試會不會過」的角度看它（死結），
    沒問「這把鎖在正式環境會擋住誰」。**同一個根因在不同角色眼中是不同的症狀**——
    寫下陷阱時值得多問一句「這件事對現場使用者長什麼樣子」

### grid／flex 子項的 `min-width: auto` ＝ `<input>` 的 190px 固有寬，欄位寬設再窄都沒用（2026-08-11）
- **症狀**：客訴「批次列印的編號起訖會重疊，含後續年份的 checkbox 也被壓到」。看起來像 RWD 沒做好
- **原因**：`.field` 是 `display: grid`，**grid 子項的 `min-width` 預設是 `auto` ＝ 內容的 min-content**。`<input>` 沒設 `size` 時，UA 給它 20 字元的預設寬（Chrome 實測含 padding/border 約 **190px**）。於是 `.field.w-100 { width: 100px }` 只把 **label 的盒子**縮到 100px，裡面的 input **一點都不縮**，直接往右溢出 90px 蓋到隔壁欄位上：「編號起」的輸入框壓在「編號迄」底下、「民國年」的輸入框壓在「含後續年份」的 checkbox 底下
- **要點**：
  - **欄位寬只要小於 190px，就必須顯式寫 `min-width: 0` 在 input/select 上**，否則「設定的欄寬」與「實際佔用寬」不是同一件事
  - **這不是 RWD 問題**：實測 1100px 寬照樣重疊，只是使用者在窄視窗才注意到。看到「寬度不夠才壞」的回報，先確認寬的時候是不是也壞——否則會往斷點的方向修錯地方
  - **溢出不會被裁掉、不會報錯、不會進 console**，只是被 DOM 後面的元素蓋住 ⇒ 讀 code 與 code review 都看不出來。驗證要靠**實際量測**：掃一串寬度，檢查子元素矩形有沒有交疊、`document.scrollWidth` 有沒有超過 viewport（本次用 Playwright，repo 內已有 `playwright` 依賴）
  - jsdom **完全不做版面**（所有 `getBoundingClientRect()` 都是 0），這類 bug 的單元測試只鎖得住結構（欄位有沒有被包在同一組），鎖不住重疊本身——別以為測試綠了就代表版面對
  - **不要圖方便改全域 `.field`**：其他頁的欄位正是靠 input 的固有寬撐出合理大小，全域解除最小寬度會讓它們塌掉。這是「窄欄位」的區域規則
- 修正見 [design/frontend-design.md](design/frontend-design.md)〈窄欄位（`.field` + 固定寬）必須解除 input 的最小寬度〉

### 桌面版走 `file://`，模板裡的絕對路徑 `src="/xxx.png"` 一定破圖（2026-08-11）
- **症狀**：客訴「登入頁的 logo 圖破了」。`ng serve` 完全正常，只有安裝版壞
- **原因**：桌面版是 `mainWindow.loadFile(dist/frontend/browser/index.html)`，protocol 是 `file:`。打包用的 `npm run build:renderer` 帶 `--base-href ./`，**相對路徑**才會落在 `dist/frontend/browser/` 底下；`/logo.png` 是絕對路徑，**不吃 base href**，直接解成 `file:///logo.png` ＝ 磁碟根目錄 → 404 破圖。dev server 的 root 剛好是 `/`，所以本機永遠看不出來
- **要點**：
  - **模板／SCSS 內的靜態資源一律寫相對路徑**（`src="logo.png"`、`url(logo.png)`），不要以 `/` 開頭。相對路徑在 dev（base `/`）與桌面版（base `./`）都對
  - 路由不受影響是因為用了 `withHashLocation()`——這條只管**資源**，別因為「路由沒事」就以為資源也沒事
  - 掃描指令：`grep -rn 'src="/' src --include="*.html"` 與 `grep -rn "url(/" src --include="*.scss"`
  - ⚠️ 同一個坑的另一面：`npm run build`（無 `--base-href`）產出的 `dist/` base 是 `/`，**拿那份去跑桌面版整個白畫面**。要驗桌面版一定要用 `build:renderer`

### `parent` 只保證子視窗壓在上面，**不保證關掉後焦點回到 owner**（2026-08-10）
- **症狀**：客訴「同時開著其他應用程式時，列印完把預覽關掉，系統畫面會自動跳到後面（變成其他應用程式在前面）」——使用者要自己從工作列點回來
- **原因**：Windows 關閉一個視窗時，焦點交給 **z-order 的下一個視窗**。`BrowserWindow` 的 `parent` 是 owner 關係，它管的是「子視窗永遠壓在 owner 上面」與「owner 可被 modal disable」，**沒有任何一條說關掉之後焦點會回到 owner**。列印路徑上還多隔了一個 modal 的 PrintDlgEx（開啟時 disable owner、關閉時自己再轉一次焦點），焦點鏈斷在別的程式上的機會更高
- **要點**：
  - **凡是自己開的視窗，關閉後的焦點就要自己接**（`electron/window-focus.ts` 的 `returnFocusOnClose`）。app 有幾個開窗點就要掛幾個——本專案是 `print.ts` 的檢視器視窗 **與** `main.ts` 的 `did-create-window`（renderer 自己 `window.open` 的預覽視窗不會經過 `print.ts`，只補一個會漏掉另一個）
  - **「搶回焦點」要有條件，否則修出更煩的 bug**：只在子視窗**關閉當下自己持有焦點**時才搶（使用者若已切到 Word、再從工作列關掉預覽，那是刻意離開），且主視窗已 destroy／最小化時不碰
  - **問焦點與交還焦點不在同一個事件**：`close` 才問得到 `isFocused()`（`closed` 時原生視窗已銷毀），但要等 `closed` 才 `focus()`（早了會被視窗銷毀時系統自己的焦點轉移蓋掉）。寫成同一個 hook 一定有一半失效
  - 這類「視窗與焦點」的條件邏輯在 macOS 開發機上驗不到（mac 的焦點是 app 層而非視窗層），所以判斷要抽成不吃 electron runtime 的純條件函式（`import type` + 假視窗）才測得到——與 `DevModePaperFields` 同一個元教訓

### 直書逐字排版用 `char` 走訪 → 增補平面「造字」被拆成兩個孤兒 surrogate（2026-08-04）
- **症狀**：客訴「舊系統的造字印得出來，新系統只有收據、資料卡陽上正常，其他都亂碼」。實際是罕用字（`𡍼`/`𤆬`/`𣸸`/`𥰁`…）在薦牌／文牒／普桌／超薦卡／資料卡往者欄印成兩格豆腐（QuestPDF 路徑）或整字消失（SkiaSharp 垂直地址）
- **原因**：這些字是 **Unicode 增補平面（CJK Ext-B，U+20000+）**，在 `nvarchar` 裡佔 **兩個 UTF-16 code unit**。`VerticalText.Stack` 的 `foreach (var ch in text)` 會在兩個 surrogate 之間插入 `\n` → 高低位各自變成無效碼位。`GroupFontPt` / `MatrixLayout` 的 `name.Length`、`SkiaImageHelpers` 的 `text[i]` / `text.Length` 同一個病
- **為什麼「只有收據跟資料卡陽上」是對的**：那兩處是**唯一全部走橫書 `DrawText(整串)`** 的欄位——整串交給 QuestPDF 就不會被拆，缺字時 Skia 還會自動 fallback 到有該字的系統字型（實測收據 PDF 內 `家歷` 用 BiauKai、`𡍼` 用 PingFangTC）。**報表沒有「壞掉的」與「好的」之分，只有「逐字拆」與「不拆」之分**
- **要點**：
  - 直書＝逐字排版，凡是逐字排版就**不能用 `char`**，要用字素（`StringInfo` / `EnumerateRunes`）。列數同時是**字級的輸入**，數錯不只亂碼，還會連帶縮錯字級、動到已驗收座標
  - **`SKTypeface.FromFile` 那條路完全沒有 fallback**（見下方「部署機字型 bundling」條）：QuestPDF 缺字會 fallback，Skia 缺字直接畫不出來 → 修好 surrogate 後，垂直地址仍要自己接一條 fallback typeface
  - 驗證只能靠 `pdftotext` 看有沒有 U+FFFD，畫面與「PDF 有產出來」都不構成證據
- **偵測既有資料**：`WHERE 欄位 COLLATE Latin1_General_BIN2 LIKE N'%['+NCHAR(0xD800)+N'-'+NCHAR(0xDFFF)+N']%' COLLATE Latin1_General_BIN2`（dev DB 實測 `Signups.Name` 7 筆、`Believers.DeadNameOne` 7 筆；PUA U+E000–U+F8FF 則 0 筆——**不是** Big5 造字區）
- **✅ 已修（2026-08-04）**：`VerticalText.Elements/ElementCount` 為字素 SSoT，`Stack`／`GroupFontPt`／`MatrixLayout`／`SkiaImageHelpers.VerticalAddress`／`AddressColumns`／`ReceiptRenderer.CoverAddressLineCount` 全數改用；Skia 另補 `SKFontManager.MatchCharacter` 缺字 fallback（版面 metrics 仍取標楷體，只換字形）。回歸鎖見 `RendererSmokeTests` 造字段。**連帶：含造字的姓名列數變少 → 字級變大、下排起點變 → 實體樣張需重新複驗**（見 [blueprints/printing-reports.md](blueprints/printing-reports.md) 造字段）

### 有 `COALESCE` 回退的欄位，`null` 不能拿來表示「使用者清空了」（2026-07-31）
- **症狀**：報名表單把堂號刪掉存檔，畫面上又長回原本的堂號——刪不掉。
- **真因**：`SignupView.HallName` 是 `COALESCE(S.HallName, B.HallName)`。這個 `COALESCE` 是為了
  向後相容（並行期舊系統寫入的列 `S.HallName` 為 `NULL` → 回退信眾主檔）而存在，於是 `NULL`
  已經被賦予「這筆沒有自己的值」的意思。清空也存 `NULL` → 兩種語意撞在一起 → 被回退。
- **修法**：讓「明確清空」有自己的表示法。這裡用**空字串**當哨兵（`''` 不是 null，COALESCE 取到它
  就停）：`null`＝未提供（回退）、`''`＝清空（顯示空白）、其餘＝覆寫值。正規化集中在一處
  （`SignupHallName.Normalize`），前端清空一律送 `""`。view 不用改，舊系統也不受影響。
- **通則**：只要某欄位同時要表達「沒設定（用預設/父層值）」與「設定為空」，就需要兩個不同的值。
  改 view 拿掉 COALESCE 看似更乾淨，但會讓舊系統寫入的列失去回退——並行期不能這樣做。
- **同一次修的近親**：隱性 fallback 也會讓欄位清不掉——舊系統「文牒地址留空就抄寄件地址」
  （`NewSignupForm.cs:244-251`）讓「取消文牒地址」永遠取消不掉。便利性 fallback 要做成
  **使用者按得到的動作**（「同寄件地址」checkbox 實際填值），不要做成寫入時的隱性規則。

### `container-type` 會讓元素變成 **fixed 子孫的 containing block**（2026-07-31）
- **症狀**：某頁改用容器查詢做 RWD 後，該頁的 `app-form-overlay` 遮罩不再蓋滿視窗，只蓋住內容區（左側選單露在外面），panel 也可能被擠位
- **根因**：`container-type: inline-size` 會套 `contain: layout`，使該元素成為**絕對／固定定位子孫的 containing block**。`.overlay-backdrop` 是 `position: fixed; inset: 0`，而 overlay 是 inline 渲染在頁面 `.page` 內的（不是 CDK portal 掛到 body），所以只要 container 設在 overlay 的祖先上就中招
- **正解**：container 設在「不含 fixed 子孫」的最小範圍。報名維護是把 `.toolbar` 自己當 container——要查詢的 `.search-pane` / `.print-grid` / `.action-stack` 全是它的子孫，而 overlay 是它的**兄弟**，剛好不需要額外包 wrapper
- **順帶**：`@container` **不影響 specificity**，容器查詢內的選擇器要與外面的 base 規則同權重才蓋得掉（`.toolbar .search-pane` 在外、`@container { .search-pane }` 在內 → 蓋不掉，靜默失效）

### 用 `@media` 量頁面內容寬會量錯一整條側欄（2026-07-31）
- **症狀**：報名維護 toolbar 的 `@media (max-width: 1100px)` 在 Electron 預設 1280px 視窗下不觸發，但三個 pane 早就排不下——搜尋鈕壓在「備註」勾選框上
- **根因**：可用寬 = 視窗 − 側欄（220px，可收合成 64px）− `.content` padding；1280px 視窗實際只有 **1028px**。反過來把側欄收合多出 156px，`@media` 也完全無感（視窗寬沒變）
- **正解**：內容排版的斷點用 `@container`（見上一條的設置限制）；斷點閾值要**實測**內容 min-content 寬，不要照抄常見的 1200/1100/768

### `Signups` 的郵遞區號有**兩欄**，寫 FK 不等於寫好（2026-07-29）
- **症狀**：新系統新增的報名，郵遞區號一律空白——API 回的 `mailZipcode`/`textZipcode` 是 `null`、
  收據郵寄封面印不出號碼、舊系統打開該筆的 `txtMailZipcode` 也是空的。但**表單裡看得到號碼**
  （前端是從區域下拉自己算的），所以在畫面上完全看不出問題。
- **真因**：`dbo.Signups` 同時有 `MailZipcodeID`（FK → `Zipcodes`）與 `MailZipcode`
  （`nvarchar(10)` 文字快照），`TextZipcodeID`/`TextZipcode` 同理。**`SignupView` 曝出去的
  `MailZipcode` 讀的是文字欄**，不是 join `Zipcodes` 得來的——view 只用 FK join 取
  `City`/`Area`。新版寫入端一直只寫 FK。
  舊系統兩欄都寫（`NewSignupForm.cs:248-250`、`EditSignupForm.cs:264-266`）。
- **修法**：寫入時由 FK 現查文字，**不要**讓 client 傳：
  `MailZipcode=(SELECT Zipcode FROM dbo.Zipcodes WHERE ZipcodeID=@MailZipcodeId)`。
  三個寫入點都要（`SignupRepository` insert / update、`PrepayRepository` 載入預繳的 insert）。
  UPDATE 漏掉更毒——改了區域但文字欄留舊值，會印出**錯的**號碼而不是空白。
- **預防**：改動 `Signups`/`Believers` 的欄位前先看 `SignupView` 定義（`0003_AlterSignupView.sql`），
  確認每個對外欄位真正的來源；「FK 有值」不代表「view 讀得到」。同類的冗餘快照欄還有
  `Believers.MailZipcode`（新舊系統皆未寫，目前無人讀，暫不處理）。

### 背景 `Task` 絕不能綁 `HttpContext.RequestAborted`（2026-07-28）
- **症狀**：把工作丟到 `Task.Run` 背景執行、用 `RequestAborted` 當取消 token，結果工作一啟動就死。
- **真因**：`RequestAborted` 在**回應送出時**就被 cancel。「立刻回 202、背景繼續做」的模式下，
  這個 token 的生命週期比背景工作短得多。
- **修法**：job 自己持有 `CancellationTokenSource`；要跟著 App 關閉一起停，就讓管理者實作
  `IDisposable`（DI 釋放 singleton 時取消全部）或注入 `IHostApplicationLifetime.ApplicationStopping`。
  見 `BatchPrintJobService`。
- **附帶**：`CancellationTokenSource.Cancel()` 在已 `Dispose()` 後會丟 `ObjectDisposedException`，
  「取消」與「工作剛好跑完」是天然競態 → 取消路徑要 catch 掉。

### JWT 的 `sub` 會被映射成 `ClaimTypes.NameIdentifier`（2026-07-28）
- **症狀**：`User.FindFirstValue("sub")` 拿到 `null`，即使 token 裡明明有 `sub`。
- **真因**：`AddJwtBearer` 預設 `MapInboundClaims = true`，會把 JWT 標準 claim 依
  `ClaimTypeMapping` 改名（`sub` → `ClaimTypes.NameIdentifier`）。本專案 `Program.cs` 沒關掉它。
- **修法**：`User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)`。
  不要為了「看起來乾淨」去改 `MapInboundClaims=false`——那會一次影響所有既有 claim 讀取點。

### 沒有 `WithExposedHeaders`，前端就讀不到自訂 response header（2026-07-28）
- **症狀**：後端明明有送 `Content-Disposition` 與 `X-Signup-Count`，
  `ReportApi.extractFileName()` 卻永遠回 `null`、`signupCount` 永遠 `undefined`——但因為有 fallback
  檔名，**功能看起來一直是好的**，沒人發現。
- **真因**：CORS 預設只讓 JS 讀 safelist header（`Cache-Control`/`Content-Type`/`Expires`/
  `Last-Modified`/`Pragma`）。`AllowAnyHeader()` 管的是**請求** header，不是回應。
  dev（`:4200`→`:5050`）與 prod（Electron `file://`，Origin ＝ `null`）**都算跨源**，所以正式環境也中招。
- **修法**：`.WithExposedHeaders("Content-Disposition", "X-Signup-Count")`。
- **預防**：任何「靠 response header 傳資料」的設計都要先確認 expose；有 fallback 的欄位尤其容易
  靜默失效，測試要斷言 header 讀得到，不能只斷言結果非空。

### CDK Overlay 的 `setInput` 必須傳**新物件**，OnPush 才吃得到（2026-07-28）
- **症狀**：進度條數字不動，但 log 顯示資料有更新。
- **真因**：`ref.setInput('config', obj)` 若 `obj` 是同一個 reference（就地 mutate），
  OnPush 的變更偵測不會觸發。
- **修法**：`current = {...current, ...patch}; ref.setInput('config', current);`
  見 `ProgressOverlayService.update()`。

### 套印「置中」不能用固定位移量，一定要用字級回推（2026-07-27）
- **症狀**：客戶說資料卡「往者 1 位／2 位沒有在框中置中」，照原話整組左移 0.3cm 後**再度回報還是沒置中**
- **真因**：直書 CJK 的字寬≈字級，所以「一組名字的總寬」隨字級與位數而變（1 位＝`fontCm`、2 位＝`2×fontCm+欄距`），而字級本身是動態的（`ParaFontSize` tier 0.8/0.5cm，再經 `VerticalText.MatrixLayout` 於方框內等比縮）。**一個固定 cm 位移量不可能同時對到兩種組寬**——實測 0.3cm 讓 1 位偏左 0.19cm、2 位偏右 0.18cm，方向相反
- **修法**：欄位 X 一律用「中軸 − 該組總寬/2」回推，且**必須排在字級算完之後**（`DataCardRenderer.DeadColumnsX(deadNames, fontCm)`；薦牌 `TabletRenderer` 的 `DeadCenterX − fontCm/2` 是同一套做法）
- **預防**：收到「往左/往右幾公分」的客訴先分辨是**整體偏移**（樣板對位問題，用常數位移正確）還是**沒置中**（版面問題，要回推）。少人數用多人數矩陣的固定欄位就是典型的「沒置中」來源。驗收用 200 DPI 回掃量墨跡中心對中軸，不要只看疊圖目視

### 客訴的「距離 X 公分」是**間距**，不是「移動 X 公分」（2026-07-27）
- **症狀**：客戶說文牒「往者要跟左邊本來的文字距離 0.5 公分」。2026-07-21 照字面實作成 `DeadShiftX = 0.5`（整組**右移** 0.5cm），客戶隔週再度回報同一件事
- **真因**：兩者都是「0.5cm」但語意完全不同。RDLC 原座標下往者最左欄離預印字已有 0.293cm，再右移 0.5cm → 實際間距變成 **0.793cm**（是要求值的 1.6 倍）。位移量是相對值、間距是絕對值，**只有在「原本剛好貼齊 0」時兩者才等價**
- **修法**：改成絕對錨點——量出參考物邊界（`reference/template/文牒.jpg` 逐欄墨跡掃描：左側預印字欄右緣 11.207cm），`DeadLeftX = 11.207 + 0.5`；各變體都以「自己的最左欄」對齊此錨點，欄間相對距離維持 RDLC 原值。回歸鎖 `Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText`
- **預防**：收到帶數字的版面客訴，先問自己「這個數字是**位移量**還是**目標間距/座標**」。**含『跟…距離』『離…』『對齊…』的句子幾乎都是絕對值**，要先量參考物邊界再回推座標，不能直接當 shift 常數加上去。與上一條同源：常數位移是最容易寫、也最容易寫錯的做法

### `.field` 外的 `<input>` 不會繼承 body 文字色 → 看起來「比較黑」（2026-07-27）
- **症狀**：客訴「往生/陽上名單 input 的字比寄件地址黑」。字級明明已對齊（2026-07-21 客訴修過），顏色卻不同
- **真因**：全域只有 `.field input, select, textarea` 設 `color: var(--c-text-primary)`（#2C2A26 暖色深灰）。`.name-grid input` 不在 `.field` 內 → 落回**瀏覽器 UA 樣式表的 `input { color: fieldtext }`＝純黑 #000**。`fieldtext` 是**直接設在元素上**的宣告，不是繼承，所以「body 有設 color 就會繼承下去」的直覺在 form control 上不成立（`background: field`、focus ring 同理）
- **修法**：自訂的 form control 樣式區塊要**顯式**補 `color: var(--c-text-primary)` + `background: var(--c-surface)`；報名表單與信眾表單的 `.names .name-grid input` 皆已補
- **預防**：凡是在 `.field` 之外自刻 input/select/textarea 樣式，就要自行對齊全域 `.field` 的整組宣告（height/padding/border/radius/font/**color/background**），只補字級不夠


### 「多個 await 依序覆蓋整張表單」的方法一定要有 in-flight guard（2026-07-27）
- **症狀**：新增報名的信眾搜尋結果快速改點兩列時，欄位可能混成兩筆的合體（最明顯是地址：區域下拉選項與已選 zipcodeId 對不起來 → 看起來像空白或殘留），或直接顯示先點那筆
- **真因**：`pickBeliever` 內有 3 段 `await`（信眾主檔 / 城市→區域清單 / 預繳歷史；**預繳那段 2026-07-31 已移除**，改取該列自身值，見 [business-rules-implicit §19](business-rules-implicit.md)，其餘不變），每段回來都往同一份 form + signal 寫。使用者不會等回應，舊呼叫的慢回應會在新呼叫之後才落地。同檔的 `triggerBelieverSearch` 早就有 `believerSearchToken` guard，`pickBeliever` 卻沒有——**同一支元件裡有 guard 的與沒 guard 的並存最容易漏掉**
- **修法**：`pickToken` + `isStale()`，每個 await 後判斷；被共用的 helper（`applyAddress`，當時另有已刪除的 `prefillPrepayHistory`）加**選用** `isStale` 參數，讓其他呼叫端不受影響；`resetBelow()` 也 `pickToken++` 讓在途回應作廢
- **預防**：凡「非同步 + 會覆蓋共用狀態 + 使用者可重複觸發」三者齊備就要 token guard。測法：不要 flush 第一個請求就發第二個，後 flush 第一個，斷言畫面是第二筆（本案 `signup-edit-form.draft.spec.ts` 該 case 已用「暫時移除 guard → 轉紅」驗證過有效）

### `patchValue` / `setValue` 不會把表單標成 dirty（2026-07-27）
- **症狀**：新增報名「只選了信眾、一個字都沒改」就切到別頁，回來是空白——但有手打過任何欄位就正常
- **真因**：草稿的儲存條件是 `form.dirty`，而 `pickBeliever` 是用 `patchValue` 填值；Angular 只有**使用者透過 control 互動**才標髒，程式寫值一律不標
- **修法**：凡「程式填值但語意上是使用者的實質輸入」的路徑，自行 `markAsDirty()`（本案並補 `dirtyChange.emit(true)` 讓 host 狀態一致）
- **預防**：任何以 `form.dirty` 當條件的功能（草稿、離開確認、送出啟用），都要回頭盤點所有 `patchValue`/`setValue` 呼叫點

### 舊系統「只有 N 位」是 slot-based 逐槽判定，count-based 重寫會讓空洞資料整組消失（2026-07-18）
- **症狀**：客訴「文牒往生者的部分沒有印出來」。常見資料（名字從第 1 格連續填）完全正常，開發自測不會踩到
- **真因**：舊 SignupForm 模板選擇的「只有 2 位」實際是 `slot2 有值 && slot3~6 全空`（**不看 slot1、不數總數**）。新版 `PrintTemplateSelector` 曾「合理化」成 `Count(IsPresent)==2`——語意只在**無空洞**資料等價。名字只填第 3、4 格時 count=2 誤選 Two 變體，而 Two 變體只綁 slot 1/2 → 往生者整組沒印（薦牌同款邏輯一併中招，已同步修）
- **修法**：`SlotTier` 逐槽判定復刻舊三段 if/else；回歸鎖 `PrintTemplateSelectorTests` slot-based 區塊
- **預防**：復刻 legacy 條件時**逐字對照原 if 條件**，不可改寫成「等價的」聚合式（count/any/max）——等價性只對你想到的資料形狀成立。凡陣列欄位（名單 6 格）都要用「空洞資料」（只填中後段格）當測試 case

### `input[type=number]` 會把中文輸入法組字整段丟棄且無回饋 → 「沒辦法手動輸入」客訴（2026-07-18）
- **症狀**：客訴報名維護批次列印起/迄「沒辦法手動輸入」。本機 Playwright 實測打字/貼上/全形/窄視窗全部正常、無法重現
- **真因（高度確信）**：Chromium 的 `<input type=number>` **不支援 IME 組字**——Windows 中文輸入法在中文模式下打數字（注音大千鍵盤數字鍵即ㄅㄉˇˋ…會進組字；全形模式數字也走組字）時，組字內容被整段丟棄且**畫面毫無回饋**，使用者感受就是「打了沒反應」。英數模式直接打則正常——這解釋了為何開發/測試從來重現不了
- **修法**：全站純數字欄改 `type="text" inputmode="numeric"` + `appNumericInput` directive（shared/directives/numeric-input.directive.ts，自帶 CVA：組字過程可見、compositionend 後全形→半形＋濾非數字、control 值維持 `number | null`）
- **預防**：新數字欄**禁用 `type="number"`**，一律套 `appNumericInput`（已寫入 [frontend-coding-style.md](design/frontend-coding-style.md)）。「打不進去/沒反應」類客訴要先問**輸入法狀態（中/英、全形/半形）**，開發機重現不了 ≠ 前端沒 bug

### 原生捲軸的右鍵事件攔不到，想做「捲軸右鍵子選單」必須自繪捲軸（2026-07-21）
- **症狀**：實作報名維護清單「垂直捲軸右鍵子選單」後，使用者（macOS 開發機）「沒看到這功能」
- **真因**：瀏覽器/Electron **不會把右鍵點在原生捲軸上的 `contextmenu` 事件派送給網頁 JS**——Windows Chromium 會顯示它自己的原生捲軸選單（項目剛好很像，但攔不到也改不了），macOS 又是 0 寬懸浮捲軸（`offsetWidth - clientWidth === 0`），靠 `contextmenu` on viewport + 捲軸命中判定的初版永遠不會觸發
- **修法**：隱藏原生垂直捲軸（`::-webkit-scrollbar { width:0 }`，注意這會連帶停用該元素**兩軸**的原生捲軸，水平 thumb/track 需自行上色）＋**自繪** `.vscroll`/`.vscroll-thumb`（左鍵拖曳/點軌道翻頁/滾輪/右鍵開選單全自控），thumb 尺寸位置用 signal computed、量測用 `ResizeObserver`。見 [frontend-design.md](design/frontend-design.md) Grid 段
- **預防**：任何「捲軸上的自訂互動（右鍵、hover tooltip、雙擊…）」都不能依賴原生捲軸事件，一律自繪捲軸

### 被 sidecar 參考的 `Ceremony.Migrations`（Exe）會因 RID 傳遞變 self-contained → NETSDK1151 build 失敗（2026-07-21）
- **症狀**：CI（Windows runner）跑 `backend/publish.ps1` 失敗：`NETSDK1151: The referenced project 'Ceremony.Migrations.csproj' is a self-contained executable. A self-contained executable cannot be referenced by a non self-contained executable.`。連帶 `Get-ChildItem ... publish\ ... does not exist`——那只是 build 失敗、`publish/` 沒產出後 pdb 清理步驟的 fallout，非獨立問題
- **真因**：`Ceremony.Api` 以 sidecar 方案 `ProjectReference` 了 `Ceremony.Migrations`（啟動自動跑 DbUp）。publish.ps1 用 `-r win-x64 -p:SelfContained=false`（framework-dependent 單檔）發佈，**RID 會沿 ProjectReference 傳遞**到 Migrations；而 Migrations 有 `<OutputType>Exe</OutputType>`——**Exe＋RID 預設 SelfContained=true**，於是被 non-self-contained 的 Api 參考就爆 NETSDK1151。本機不帶 `-r` 的 `dotnet build`/`dotnet test` 不會踩到（無 RID→不觸發），只有帶 RID 的 publish 會炸，故 CI 才現形
- **修法**：`Ceremony.Migrations.csproj` 明確加 `<SelfContained>false</SelfContained>`，與 Api 對齊為 framework-dependent（獨立執行也走 shared runtime，無妨）
- **預防**：任何被「帶 RID 發佈的 framework-dependent 專案」參考的 **Exe 子專案**都要顯式 `<SelfContained>false</SelfContained>`；復現這類問題必須帶 `-r <rid> -p:SelfContained=false` build，純 `dotnet build` 測不出來。另註：`.csproj` 的 XML 註解不可含 `--`（會 MSB4025），寫 `SelfContained=false` 別寫 `--self-contained`

### `NU1903 Microsoft.OpenApi 2.0.0` 弱點：升 `Microsoft.AspNetCore.OpenApi` 沒用，必須直接 pin transitive 版本（2026-07-27）

- **症狀**：每次 `dotnet build` / `dotnet test` / `dotnet list package` 都噴 `warning NU1903: 套件 'Microsoft.OpenApi' 2.0.0 具有已知的 高 嚴重性弱點`（[GHSA-v5pm-xwqc-g5wc](https://github.com/advisories/GHSA-v5pm-xwqc-g5wc)，circular schema references 可中止 OpenAPI 解析），`Ceremony.Api` 與 `Ceremony.Api.IntegrationTests` 各一行
- **真因**：`Microsoft.OpenApi` 是 **transitive**（由 `Microsoft.AspNetCore.OpenApi` 帶進來）。直覺會去升 `Microsoft.AspNetCore.OpenApi`——**沒用**：連最新的 `10.0.10` 的 nuspec 依然寫 `<dependency id="Microsoft.OpenApi" version="2.0.0" />`，NuGet 取相依下限就解析回 2.0.0
- **修法**：在 `Ceremony.Api.csproj` 直接加 `<PackageReference Include="Microsoft.OpenApi" Version="2.7.5" />` 覆寫 transitive（直接參考優先於 transitive）。2.7.5 是該 advisory 在 **2.x 線**的 first patched version；**不要跳 3.x**（另一條版本線，advisory 的 3.x patched 版是 3.5.4，且 AspNetCore.OpenApi 10.0.x 是對著 2.x 編的）。取最低修補版而非最新 2.11.0，是為了壓低與 10.0.x 的相容風險
- **驗證方式**：`dotnet list package --vulnerable --include-transitive` 要回「未提供任何易受攻擊套件」；並且**實跑一次** `/openapi/v1.json`（`AddOpenApi()`＋`MapOpenApi()` 僅 Development 開）確認沒有型別綁定失敗——單純 build 綠證明不了 runtime 相容
- **預防**：transitive 弱點一律先看「上游套件的 nuspec 相依下限」再決定升誰；上游沒動下限就只能自己 pin。macOS 上要驗 API 記得 `dotnet run` 會吃 `launchSettings.json` 的 5050 埠（本機常已被佔用），加 `--no-launch-profile --urls http://127.0.0.1:<port>` 才會照你給的走

### 前端把後端「必填」欄位藏在 checkbox 後 → 按確認永遠失敗（2026-07-17）
- **症狀**：報名維護編輯 overlay「按確認沒反應」——overlay 不關、資料沒存。實測其實有發 `PUT /signups/:id` 但必回 400「請輸入編號」（紅條在 overlay 最上方，易被忽略成「沒反應」）
- **真因**：`PUT /signups/:id` 編號**必填**（編輯必過排除自己的重複檢查），但前端編號欄藏在「指定編號（不由系統自動分配）」checkbox 後——該 checkbox 語意只屬新增模式的自動配號，編輯模式沿用同一 template，未勾就送 `customNumber: null` → **所有編輯儲存必失敗**（不只預繳載入的）
- **另一半**：`submit()` 開頭 `if (form.invalid) return;` 純靜默——任一必填欄位無效時按確認真的「什麼都不發生」，比 400 更難察覺
- **修法**：編輯模式編號欄恆顯示＋預填（對齊 legacy `txtNumber`）、checkbox 僅非編輯模式顯示；form invalid 改 markAllAsTouched + 顯示「必填欄位未完成」
- **預防**：(1) 前端送出 payload 的欄位條件（`x ? v : null`）必須跟後端該欄位的必填規則逐一對過，特別是同一表單元件被 create/edit/insert 多模式共用時；(2) `submit()` 不可有靜默 early-return——任何「按了沒反應」都是 UX bug；(3) 表單類功能的 Playwright 驗收要包含「按確認到儲存成功」的完整回路，不能停在 overlay 開啟/預填正確

### SignupLogs.Name 是 NOT NULL，「對齊舊系統留 null」不能套到 log 快照（2026-07-17）
- **症狀**：載入預繳按下去一律「未預期的伺服器錯誤」（500）。SqlException 515：`Cannot insert the value NULL into column 'Name', table 'Ceremony.dbo.SignupLogs'`
- **真因**：7/4 對齊稽核把 Name/Phone 改 null 時**連 SignupLog 快照一起改**。但兩張表 nullability 不同——`Signups.Name` nullable、`SignupLogs.Name` **NOT NULL**；且 SignupLog 本來就是新版補強（舊系統載入預繳不寫 log），沒有「對齊」問題。單一 transaction → 整批 rollback → 一筆都載不進去
- **當時 326 測試全綠為何沒抓到**：unit tests 用 mock repo（DB 約束不存在）；整合測試唯一的「成功」案例用不存在的年份（0 筆來源）→ **從未真正走到 insert**。「整合測試有過」≠「insert 路徑被測過」，成功路徑必須真的寫入資料才算覆蓋
- **修法**：SignupLog.Name 改寫 `Believers.Name` 快照（source 查詢本來就 join Believers；比照 POST /signups 的 log 語意）；Signup.Name 維持 null。整合測試補 `POST_load_withRealSource_inserts_signup_and_log_then_rerun_skips`（專用年份 880/881，真實 insert + 冪等 re-run）
- **預防**：宣稱「對齊舊系統」的欄位變更，先確認該欄在**所有會寫入的表**的 NOT NULL 約束；新增「寫入路徑」時整合測試至少要有一筆真實資料走完 insert

### 印表機不可列印邊界會「整欄吃掉」Left < 0.5cm 的欄位（2026-07-17）
- **症狀**：薦牌 5 位陽上實印只出現 3 位（`reference/薦牌.jpg` 郵27）；編號「郵」字左半被裁。PDF 本身完全正常——只有實體列印才看得出來
- **真因**：RDLC 沿襲的座標把最左欄放在 Left=0.1cm、編號放在 0.1cm，落在使用者印表機的不可列印邊界（估 ≥0.4-0.5cm）內；QuestPDF/PDF 檢視器不會警告
- **預防**：**滿版（Margin 0）報表的任何欄位離紙緣至少 0.5cm**；驗收不能只看 PDF，要實機列印。薦牌已把陽上矩陣左界改 0.5、編號 Left 改 0.5（見 [printing-reports-positions.md](blueprints/printing-reports-positions.md) §3 2026-07-17 條）
- **殘留風險**：薦牌 2 位陽上變體（OneTwo/TwoTwo/UnderscoreTwo）l[1] Left=0.30611 也在風險區，尚未接獲客訴、未改；若再有「少印一欄」回報先查這裡
- **⚠️ 2026-08-06 更新（這條下界被「整體左移」短暫踩破過，同日又救回來）**：08-06 定案的 `GlobalShiftX = -0.25` 把編號與陽上矩陣左欄壓回 X=0.25cm，**低於本條寫的 0.5cm 下界**（文件當下就標了「只有實體套印能判」）；同日續調（使用者指定編號 +0.3／陽上 +0.2）把它們推回 **0.55／0.45**，風險解除。教訓：**「全域位移」與「單欄下界」是兩套約束，改前者時要逐欄複核後者**——全域常數的吸引力正在於「只有一個改點」，但約束不會跟著只有一個。l[1] 現行 0.75611（含位移），也一併離開了風險區

### 「從樣板照片量到的邊界」不等於「實印能用的邊界」——有界 ≠ 安全（2026-08-06）
- **症狀**：客訴「薦牌四位往生者的字壓到預印的『靈位』」。但依現行座標算，四位走的 3+ 位 2×3 矩陣**在數學上是有界的**——`VerticalText.MatrixLayout` 保證「上排＋1 格間距＋下排」不超過 5.4cm 方框，文字下緣最遠只到 13.1946cm，離 200DPI 樣板照片量到的「靈」字上緣 13.462cm 還有 0.27cm；回掃 `tablet_base_long_dead_name.pdf` 實測墨跡止於 13.144，完全吻合
- **真因（尚未定案，但方向確定）**：**算得出來的餘裕與實印結果矛盾 → 問題不在座標值，而在座標的參考基準**。可能是 (a) 實體牌位座插入後的**可見視窗**比雕花窗框更窄，那從樣板照片永遠量不到；(b) 整份 PDF 被送印端垂直縮放／位移（驅動自訂表單尺寸 ≠ 11.5×25.5cm），那是本檔「改列印通道會靜默作廢整份座標表」那條的再現
- **預防／做法**：碰到「算起來明明還有餘裕卻仍超出」時，**不要調座標**——先把刻度尺印在同一張紙上反推基準。作法是把既有的 `debugGrid`（1cm 桃紅格線）接成現場入口（`GET /reports/tablet?signupId=...&debugGrid=true`；⚠️ 2026-08-08 起右鍵選單那項已移除，改為僅 API——**「量測工具不能 dev-gate」講的是能不能在客戶機器上跑，不等於要放進客戶的日常 UI**，能力留 API 層、入口需要時才開），現場回報三項：相鄰刻度在實體紙上是否真的 1.00cm（先排除縮放）、預印字上緣落在第幾條線、牌位座視窗下緣落在第幾條線。⚠️ **這類現場量測工具不能 dev-gate**——`debugOverlay` 只給開發機用沒問題，`debugGrid` 擋在 Development 等於工具不存在
- **⚠️ 量測基準本身就有 0.089cm 系統性偏差（2026-08-06 用疊圖抓到）**：`reference/template/薦牌.jpg` 是 907×2023px @200DPI ＝ 11.519×25.692cm，**比實體紙 11.5×25.5cm 高 0.192cm**——照片含紙張外的留白，紙緣線在 y=7px（0.089cm，該列 880/907 暗像素），左緣 x≈3px（0.038cm）；四個邊互推吻合。但 §3 全部座標都是從**照片 y=0** 量的 ⇒ 所有 template 衍生的 Y 都比真實紙張座標大 0.089cm（X 大 0.038cm）。**掃描圖要先找紙緣、不能假設 y=0 就是紙的上緣。**
  - **這個 bug 被疊圖工具自己遮住了**：`debugOverlay` 用 `FitUnproportionally()` 把 25.692cm 的照片拉伸填進 25.5cm 的頁面，剛好近似抵掉這個偏差（疊圖上量到「靈」上緣 13.373 ≈ 13.462−0.089）——**看起來對得很準，是因為兩個錯誤互相抵消**
  - **不可以直接把全部座標平移回去**：歷次實體客訴微調是在有偏差的前提下憑實印調出來的，已吸收掉一部分，兩邊各減一次會過頭
- **✅ 真根因（同日拿到客戶實印照片後確認）**：往者三種排法的「可用高」是**三個各自獨立的常數**：1 位 `DeadGapHeight−0.1`（下緣 13.362）、2 位 **`6.31`**（RDLC 遺留值，下緣 **13.89** ← 已越過 13.462）、3+ 位方框 `5.4`（下緣 13.1946）。**客訴走的就是 2 位那條**：客戶用全形空格把兩個人名塞在同一格（8 個字素），`8 × (6.31/8)` 剛好吃滿錯誤的可用高 → 壓進「靈位」0.43cm。**同一個語意散成三個常數，只要有一個錯就長期沒人發現**（既有 17 支 Tablet smoke 只鎖上界與字級、不鎖下緣）。處置：收斂成單一 `DeadTextBottom`。三層教訓：同語意的邊界要收斂成單一常數往下推導；回歸測試鎖「不超出」時**上下界都要鎖**；**用字數當門檻擋不住溢出**（見下一條）

### 「畫面上有幾個名字」不等於「資料填了幾格」——從照片反推資料要先用字級判分支（2026-08-06）
- **症狀**：客戶實印照片上有四個往生者姓名，我據此判定走 3+ 位 2×3 矩陣，算出「數學上有界、不可能壓字」，繞了一大圈去懷疑送印端縮放
- **真相**：那是 **2 位往生者，每一格用全形空格把兩個人名排成上下兩段**（「施　棟　施郭秀鑾」／「施裕源　施林鳳」）——是這個領域的實際用法，使用者一開始就說了「上下名字加空格」。走的是 2 位分支，不是矩陣
- **怎麼一眼分辨**：**看字級**。3+ 位矩陣固定 0.6cm 起、1/2 位 0.8cm 起，量出來差很多（本例 0.79cm，一眼排除矩陣）。用**窗框內緣寬度 2.972cm** 定標比用字距假設可靠——後者要先假設字級，會自我循環（我第一次就是這樣量出 76.7 px/cm 的錯誤比例，跟框寬給的 60 px/cm 差 28%）
- **預防**：拿到實印照片先做兩件事——(1) 用**與內容無關的預印特徵**（窗框、預印字間距）定標，不要用待驗證的內容本身；(2) 反推出資料後，**用同一組資料跑一次 renderer 逐像素比對**再下結論。本案就是靠這一步才發現真正的分支

### 用「字數」當門檻擋不住版面溢出（2026-08-06）
- **症狀**：薦牌有一條 2026-07-21 加的規則「往者 1、2 位且 >7 真字 → 字級降到 0.5cm」，看起來就是為了防溢出。實際客訴溢出時它**根本沒觸發**
- **真因**：`RealCharCount` 刻意不算空格（那是使用者的排版間隙），但**渲染是算的**——客戶那格「施　棟　施郭秀鑾」只有 6 個真字、8 個字素，門檻看 6 就放行，渲染排 8 列直接撞牆。字數門檻與真正決定溢出的量（列數 × 字級 vs 可用高）之間隔了一層，永遠會有對不上的縫
- **預防**：**溢出只能由「可用高」這個唯一防線管**，字級起點交給業務語意（美觀）決定就好。近親案例：任何「用 A 的代理指標去防 B」的規則，A 與 B 脫鉤的那條路徑就是 bug（同見本檔「用代理指標當條件」條）
- **後續（2026-08-08）**：字數門檻依使用者指定**回復**了（≥8 字素 → 起點 0.6cm，＝舊系統原始規則），但**上面這條教訓沒有被推翻**——回復的是它的**美觀**職責（長名字不要比 3+ 位往者還大），溢出防線 `DeadTextBottom` 原封不動。**判準**：一條規則同時被要求「管美觀」和「管安全」時，別讓它兼差；拆成兩層、各自有自己的測試，回復其中一層才不會把另一層一起拖回來。順帶：回復時把計數基準從「真字」改成「字素、含空格」——既然它不再假裝在防溢出，就該對齊使用者眼睛看到的列數

### 使用者可以**選擇拿掉安全防線**——這種「刻意的洞」必須用反向鎖釘住，不能只是刪掉斷言（2026-08-14）
- **症狀（不是 bug，是決策）**：使用者要求「薦牌往生 3、4、5、6 位時字體大小都跟 4 位一樣大，不用因為字數再縮小」。實作上這等於**拿掉 3+ 位矩陣的溢出防線**——超長名字（6 位 × 5 字起）會越過方框壓到預印的「靈位」，正是 2026-08-06 那次客訴的症狀
- **處理**：先量化代價再回問，不要默默照做也不要默默加保險。本次列了「保留最後防線（只有真的會溢出才縮）」與「完全不縮」兩個選項＋具體超出量（6 位 × 5 字 → 越過「靈」上緣約 1.0cm），使用者選了後者。**選定之後就完整執行**，不要偷偷留半條防線——那會變成「使用者以為關了、其實在某些字數又會縮」的更難查的狀態
- **預防（本條的重點）**：刻意的洞和真的 bug 在 code 裡長得一模一樣。三件事一起做才擋得住未來的「好心修正」：
  1. **反向鎖**：把原本的斷言改成**斷言它真的不縮**（`Tablet_1and2Dead_NeverCrossDeadTextBottom_MatrixDeliberatelyExempt`），而不是把斷言刪掉。刪掉＝哪天有人把它接回 `MatrixLayout`，沒有任何測試會叫
  2. **在共用工具上分岔而非改本體**：`MatrixLayout` 有 4 個呼叫端，只有 1 個要改行為 → 新增 `MatrixLayoutNoShrink` 並在 XML doc 寫明「只給薦牌往者用」，其餘 3 個（陽上／資料卡／文牒）一行不動。**「順手統一」是這類需求最大的風險**
  3. **在常數旁寫明「這是刻意的、不要修正」**，並指名同型前例（`DeadTextBottom` 只約束 1/2 位、陽上 1/2 位下界刻意不與矩陣收斂）
- **同輪的第二個同型案例**：長名門檻 1 位 ≥8 / 2 位 ≥7 **刻意不同**（使用者只點名改 2 位並確認 1 位不動）。同樣加了 `Tablet_1vs2Dead_Thresholds_AreDeliberatelyDifferent` 這支「就是要它們不一樣」的鎖。**看到兩個相鄰常數不相等時，先找有沒有這種鎖，再決定要不要「修」**

### 手刻的「垂直置中」只算得到單列高，欄位一換行重心就下沉（2026-08-08）
- **症狀**：客訴「堂號一邊有兩個字時位置太低」。座標、字級、`VerticalAlign=Middle` 語意全都照樣板量測值實作，單字堂號也確實置中——只有兩字的那格偏低
- **真因**：`TabletRenderer.DrawText` 用 `y = top + (height − fontCm) / 2` 模擬 `VerticalAlign=Middle`。`fontCm` 是**一列**的高度，但堂號是橫排欄位、0.6cm 全形字塞 0.7cm 欄寬，第二個字被 QuestPDF 換行 → 實際渲染兩列 1.2cm。公式以為在置中 0.6cm 的東西，實際放的是 1.2cm，於是整塊往下溢出半個字高
- **預防**：任何「用位移模擬對齊」的公式都隱含一個假設——**內容的實際渲染尺寸等於你拿來算的那個值**。內容可能換行時這個假設就破了，而且**不會報錯，只是慢慢偏**。要嘛量實際行數、要嘛（像本次）在明確的觸發條件上補位移並鎖測試；同一支 `DrawText` 的編號欄也走 vMiddle，改公式會波及它，所以本次刻意只動 Top
- **連帶發現**：這個組合（全形字寬 ≈ 欄寬）正是本檔第一條「QuestPDF 窄欄靜默丟字」的高風險區，而 4 字堂號**在此之前完全沒有測試覆蓋**（既有堂號測試一律只用單字「甲」「堂」）。**看到一個 bug 只在「某個資料形狀」下出現時，先問這個形狀有沒有被測過**——通常沒有，而且旁邊還躺著別的雷
- **⚠️ 2026-08-17：同一個 bug 在文牒又躺了 9 天。** 文牒的堂號格與薦牌**完全同型**（0.7×1.3825cm、0.6cm 字、橫排 + vMiddle），08-08 修薦牌時沒盤點兄弟 renderer，直到這天處理別的文牒客訴才順手發現（客戶那筆正是 4 字堂號「江蘇阜寧」，兩格各 2 字，**一直印得比 RDLC 低 0.3cm**）。**可轉移教訓：修好一個「公式的隱含假設破了」型的 bug 之後，要用該公式的呼叫端清單去盤，而不是用出問題的那個畫面去盤**——同型欄位散在別的 renderer 裡不會自己跳出來，而且它們通常沒有客訴（客戶只是還沒注意到）。文牒補償量刻意沿用薦牌那個**客戶實體套印認可過的 0.2cm**，不是幾何全補的 0.3cm：格子同型時，別人眼睛看過的值比自己新算一個安全，也讓兩張報表行為一致（回歸鎖直接斷言兩者補償量相等）

### fit 送過一層「沒人設計過的安全內縮」，換成 1:1 就會消失（2026-09-02）
- **背景**：把送印基準從 fit-to-printable-area 換成 1:1 是對的（fit 的倍率是每台印表機可列印區的函數 ⇒ 座標不可攜），但它有一個**沒有人預期的副作用**
- **副作用**：fit 會把內容**等比縮小並置中**，於是墨跡離紙緣的距離憑空增加。實測（`Ceremony.PrintSim --profile laser`）薦牌上緣：fit **1.30cm** vs 1:1 **0.41cm**——那 0.9cm 是縮放送的，**不是任何人設計的，也沒有任何文件記載**
- **後果**：座標表裡真正的設計值第一次直接面對印表機的不可列印邊界。薦牌墨跡最靠紙緣 **4.1mm**，而典型雷射機的不可列印邊界就是 **4.2mm** ⇒ 只剩 0.1mm，換一台 5mm 邊界的機器就會**整欄被吃掉**（這件事 2026-07-17 已經真的發生過一次：「薦牌 5 位陽上只印出 3 位」）
- **實測內縮**（`--profile ideal`，值進了 `ReportPageSizes.MinInkInsetMm`）：薦牌 4.1mm ／ 普桌 6.2 ／ 資料卡・普桌資料卡 7.5 ／ 收據 27.3 ／ 文牒 30.2。**只有薦牌有實際風險，普桌在 6mm 邊界的機器上會踩到**
- **處置**：`ReportPageSizes.CheckMargin` 在送印當下比對，結果寫進 `marginRisk`（`ok`/`tight`/`clipped`）並在 `clipped` 時當場警告——把靜默失敗變成印之前看得到的一行字
- **可轉移教訓**：**移除一個「錯的」機制時，要先問它有沒有在順便做對某件事。** fit 是錯的縮放基準，但它同時在提供一層安全邊界；只看它錯的那一面就換掉，會把另一面一起拿走，而且拿走的東西沒有人記得曾經存在。判別方法：換掉前後把**同一組可量的數字**（這裡是「墨跡離紙緣」）都印出來比一次

### 「旗標與值同進退」的鏡像：走自訂紙張寬高時三個都要設（2026-09-02）
- **背景**：`DevModePaperFields.ForFormSelection` 清掉 `DM_PAPERWIDTH`/`DM_PAPERLENGTH` 並把值寫 0（殘留寬高會與 `dmPaperSize` 打架，實務上寬高常會贏）。新增的 `ForCustomSize` 是它的**鏡像**：三個旗標都設、三個值都寫
- **陷阱**：兩者絕不可同時生效，也不可只做一半。只設旗標不寫值、或只寫值不設旗標，都是一份自相矛盾的 DEVMODE ⇒ v4 驅動做 DEVMODE→PrintTicket 轉換時可能丟例外，使用者看到 `0x80010105`
- **⚠️ 寫了不代表生效**：不少驅動會**靜默忽略**自訂尺寸，或夾到最近的內建紙。所以驗證不能只回讀 DEVMODE——真正的證據是對話框回來之後用 `GetDeviceCaps` 量到的**實體紙**（`paperMatch` / `paperMm`），那是裝置實際採用的尺寸。1:1 送印之下這種錯是整份跑掉，沒有 fit 幫忙縮進紙裡遮掩
- **可轉移教訓**：「我們寫了什麼」與「裝置用了什麼」是兩個不同的事實，診斷紀錄要各留一格。合成同一格的話，靜默拒絕就查不出來

### 使用者可見的提示要看「裝置實際做了什麼」，不是「我們試著做了什麼」（2026-09-02）
- **症狀（會發生但還沒發生的）**：自訂寬高退路成功、紙其實已經對了，但 `formResult` 仍是 `not-listed` ⇒ 舊的 `printFormNoticeForDialog` 會繼續叫使用者「自己去列印視窗選紙」
- **為什麼糟**：那是**錯的指示**（不必選了），而且會讓一個已經修好的問題看起來還在 ⇒ 現場會去做無用的紙匣指派，並回報「還是不行」
- **修法**：`paperMatch`（裝置實際採用的紙）**優先於** `formResult`（我們寫了什麼）。`exact`/`rotated` 一律不提示；`mismatch` 才警告，而且要講重——1:1 之下紙錯了就是整份印在錯的位置
- **可轉移教訓**：一個功能有「嘗試」與「結果」兩個訊號時，**給使用者看的一定是結果**。把嘗試當結果講，會在功能修好之後繼續製造假警報，而假警報比沒有提示更貴

### 複製別人的縮放語意時漏掉 autorotate，窄長報表會靜默只剩四成（2026-09-02）
- **症狀**：B9 六報表對照組，對話框路徑印薦牌**整個版面縮小、位置不對，原本設直印的印表機要改成橫印才正確**；資料卡／文牒／收據「比較沒關係」
- **真因**：`DialogPrinter.RenderOne` 呼叫 `FPDF_RenderPage` 時 `rotate` 寫死 `0`，`PrintScalePolicy.Compute` 也完全不看方向。而 Chromium 送印 PDF **預設 autorotate**（`PDFiumEngineExports` → `CalculatePosition()`）⇒ `ScaleMode.Fit` 只複製了它的一半。薦牌 11.5×25.5（1:2.2，六張裡最窄長）落在橫向可列印區上，不轉的話等比 fit 只剩 `min(25.5/11.5, 11.5/25.5) ≈ 0.42`
- **為什麼方正的報表看不出來**：資料卡 21×14.8（1:1.42）方向錯的代價遠小於 1:2.2，加上它不是套印在預印紙上，容忍度高 ⇒ **「大部分報表看起來還好」正是這類 bug 最危險的地方**，它會讓對照組被草率判成「過了」
- **預防**：(1) **autorotate 是縮放語意的一部分，不是額外功能**——宣稱「複製 X 的行為」時要把 X 的完整規則抄下來，不是抄看得懂的那一半；(2) 對照組要用**長寬比最極端**的那一張當第一道 gate，不要用容忍度最高的那張掩護；(3) 這類「靜默縮放」必須有一個可自動判讀的數字（本次補了 `scalePct`），否則在紀錄上與「印對了」長得一樣
- **⚠️ 規則不可以偷懶寫成 `(destW > destH) != (pageW > pageH)`**：Chromium 用的是 `(destW > destH && pageW < pageH) || (destW < destH && pageW > pageH)`，**兩邊都嚴格不等**，所以正方形頁面**或**正方形目標區域都不轉。用 `!=` 會在「正方形目標區域 ＋ 橫向頁面」多轉一次，把內容轉成側躺
- **⚠️ 不要用 `dmOrientation` 修方向**（最誘人的錯誤修法）：Chromium 不改它（改了就不是在複製它）、它會連帶影響驅動送紙／紙匣、且使用者在對話框裡還會再改一次 ⇒ 幾何變成兩個人在決定。**旋轉影像，不要旋轉紙**；也永遠不要回 180°／270°（需要知道預印紙的上緣在哪，猜錯比縮小更糟）

### fit-to-printable-area 的倍率隨印表機而變 ⇒ 套印座標本質上不可攜（2026-09-02）
- **現象**：同一份 PDF 在不同印表機上印出來大小不同，而且沒有任何錯誤訊息
- **真因**：`fit` 的倍率是 `min(可列印區 / 內容)`，而**可列印區是每台印表機的硬體特性**（機種不同，四邊不可列印邊界從 4mm 到 8mm 都有）。所以「在某一台上驗收 ±0.05cm」這件事**證明不了在別台上也對**——這是「換一台印表機位置又跑掉」的結構性根因，也是 renderer 裡那些靠現場回報疊出來的補償常數（`TabletRenderer.GlobalShiftX`、`DataCardRenderer.FrameShiftX`、幾處「扣掉 margin 補償」）的來源
- **預防**：做精密套印的正確基準是 **1:1 實際大小、錨定實體紙左上角**（業界做發票／支票／標籤都是這樣），機械進紙誤差走**每台印表機一組校正偏移**，而不是把偏差硬編進版面常數。**判準**：一個常數如果對所有報表一致地生效，它就屬於校正層，不屬於 renderer
- **⚠️ 不要因此把縮放／偏移做成每次列印的選項**——那是 v2.3.7／v2.3.8 的復活。校正是 per-printer 的一次性物理校正，語意完全不同

### 「舊系統列印不用調設定」是因為它把版面**非等比拉滿整張紙**，不是設定得準（2026-07-31）
- **症狀**：客訴「舊系統按列印資料卡不用手動調列印設定，新系統有的印表機可以、有的要手動調、有的卻讀不到印表機」
- **真因**：舊系統 `SignupForm.cs:1737-1762` 把 RDLC render 出來的頁面 `DrawImage(pageImage, new Rectangle(0,0, ev.PageBounds.Width, ev.PageBounds.Height))` —— 非等比拉伸到**整張紙**（`PageBounds` 不是可列印區）。驅動裡載入什麼紙都無所謂，內容一律貼合，所以永遠「不用調」
- **⚠️ 2026-08-15 更正：那不是「點陣圖」，是 EMF 向量中繼檔。** 本條原句寫「render 成點陣圖」——**結論對、機制錯**。`SignupForm.cs:990` 的 `DeviceInfo` 在 Preview 分支是 `<OutputFormat>EMF</OutputFormat>`，`PrintPage` 的 `Image.FromStream` 拿到的是 **`Metafile`**，`Graphics.DrawImage(metafile, rect)` 在印表機 `Graphics` 上是**中繼檔重播（向量）**，不是點陣拉伸。**為什麼這個錯誤有代價**：規劃「復刻舊系統列印對話框」時，[blueprints/print-channel-electron.md](blueprints/print-channel-electron.md) 依本條把「向量變點陣」的入場費註記成「舊系統就是這樣」而低估了它——實際上**光柵化是新方案獨有的新風險**，舊系統從頭到尾是向量，所以驗收必須額外包含造字／細筆畫的樣張比對。**可轉移教訓：把舊系統的行為寫進文件時，「輸出格式」與「縮放方式」是兩件事，看到 `DrawImage` 不要自動假設來源是點陣。**
- **推論**：任何「舊系統的列印尺寸是多少」的問題都不能只看程式碼寫死的 `PaperSize`。舊 fallback 值與新 QuestPDF 頁面差很多（資料卡 201.7×142.2 vs 210×148mm、文牒 348×251.5 vs 365×262mm），過去被拉伸吃掉；改 1:1 送印後這些差異會變成**真實裁切／位移**
- **連帶**：歷次對位客訴都是在「檢視器預設縮放」下驗收的，切到 100% 有機會讓已驗收座標再次跑掉 → 上線前必須做「同一份 PDF × 三種縮放各印一張疊起來比」的對照組。**⚠️ 2026-08-01 更新：這個預測成真了，而且對照組沒做就上線**，見本檔「改列印通道會靜默作廢整份已驗收的座標表」條
- **另外**：舊系統會用**紙張名稱**（`ps.PaperName == "資料卡"`）去驅動裡撈自訂 form，所以現場電腦可能留有舊尺寸的同名 form，**對新系統是錯的，要重建**。見 [design/infrastructure.md](design/infrastructure.md)「現場印表機自訂紙張設定」
- **⚠️ 2026-08-04：「不用調」其實有兩個成因，這條只寫了一個。** 拉滿整張紙是其一；另一個是上面那句「另外」——舊系統**每次列印前都自己去撈同名 form 並設成當次紙張**（`SignupForm.cs:1770-1787`）。v2.3.9 只復刻了「不記送印偏好」，把撈 form 那格也一起拿掉，結果是**一台印表機只有一個預設紙張、六種報表最多一種會對**，使用者每次都得手動選紙 → 客訴「舊系統會自動找到印表機的設定，新系統不行」。**教訓：把舊系統「什麼都沒做」寫進文件之前，要先確認它真的什麼都沒做——這裡的「不記偏好」與「每次主動指定紙張」看起來像同一件事，其實相反。** 修法見 [blueprints/print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9

### 改列印通道會靜默作廢整份已驗收的座標表——這件事上一版已預測到，仍然發生了（2026-08-01）
- **症狀**：客訴「可以選印表機，但無法進去印表機裡面的設定；直接列印格式也不對，**跟之前我們調好的位置都跑掉了**」。資料卡、薦牌、文牒**全部**都不對，而客戶原本已經確認得差不多了
- **真因**：v2.3.7 把送印從「什麼都不指定」改成 `margins:'none'` + `scaleFactor:100` + 強制自訂 `pageSize`，**一次改了三件事**。而 [blueprints/printing-reports-positions.md](blueprints/printing-reports-positions.md) 那套 ±0.05cm 的座標，全部是在改版前的基準（PDF 檢視器按列印 → 原生對話框 → 驅動當前紙張 + fit-to-printable-area）下實機驗收的。**座標表沒有記錄它的驗收前提**，送印路徑一換整份就作廢。其中 `margins:'none'` 把版面推到實體紙緣，而印表機有 0.3–0.5cm 不可列印邊界——與本檔上面那條「不可列印邊界整欄吃掉 Left<0.5cm 的欄位」是同一個機制、同一個量級
- **最痛的地方**：本檔下面那條 2026-07-31 的紀錄**已經預測到了**（「歷次對位客訴都是在檢視器預設縮放下驗收的，切到 100% 有機會讓已驗收座標再次跑掉 → 上線前必須做對照組」）。對照組沒做就上線。**寫下風險不等於處理風險**——如果一條 gotcha 的處置是「上線前必須做 X」，那 X 就必須是可勾選的驗收項，不能只是散文
- **預防**：
  1. 任何「所有數值都是量出來的」文件，檔頭必須寫明**驗收時的環境前提**，並指名哪個檔案一改就作廢它（已補在 positions 檔頭）
  2. 送印基準收斂成單一純函式 `electron/print-options.ts`，測試斷言 **key 集合恰好相等**（不是 `toMatchObject`），任何人加一個格式選項都得先改測試、也就得先讀為什麼
  3. 「記住設定」預設勾選的功能改語意時，**遷移必須做在 read 端**：現場設定檔早已落地舊值，只改程式預設值等於沒改（見 print-config.ts）
- **連帶**：使用者「進不去印表機設定」不是漏做，是決策 1 白紙黑字寫下的代價。補回的方式是把 PDF 開在可見的檢視器視窗讓使用者自己按工具列列印鈕——那條路會落到原生 PrintDlgEx，有「內容」按鈕，而且**就是改版前的路徑**，順便當現場對照組的基準線
- **未定**：Electron 33 的 `.d.ts` 為 `landscape`(false) 與 `color`(true) 標了明文預設值，暗示它們是**無條件寫入**的（省略 ≠ 不送）。若成立，即使不傳 `landscape`，文牒（36.5×26.2 橫向）仍可能被強制直向。只能實機對照判定

### 換一條路徑實作同一個功能時，**失敗回饋沒跟著搬 ＝ 功能被做成薛丁格的**（2026-08-18）
- **症狀**：使用者問「選『對話框』的時候也會自動選紙嗎？自動選紙開著，但測試是不行」
- **實情**：機制**有**在跑，兩條路徑都會去比對驅動的自訂表單。差別在**選不到的時候**——舊路徑會把警語寫進預覽視窗標題（`viewerTitle`：「印表機沒有『資料卡』紙張設定，請在列印對話框手動選紙」），新路徑的 `formResult` **只寫進診斷紀錄**。於是同一個結果，舊路徑是「看得懂的提示」，新路徑是「好像壞了」
- **加乘**：使用者能補救的時機（自己在對話框裡選紙）就只有對話框開著那幾秒，訊息晚一步講就等於沒講
- **同輪抓到的真 bug**：`PRINTER_INFO_2.pDevMode` **允許是 NULL**（文件明說），原本拿不到就直接放棄 ⇒ 自動選紙靜默失效，而且整條路**退回「對話框自己去讀每使用者預設」**——正是新路徑要繞開的那一條。fallback 到 `DocumentProperties` 那一份並把來源寫進紀錄
- **可轉移教訓**：搬路徑時清單上要有三格——**做了什麼、什麼時候做、做不到時誰去告訴使用者**。第三格最常被漏，因為它在 happy path 上完全看不出來；而漏掉它的症狀不是「功能沒了」，是「功能時好時壞」，比壞掉更難查

### console app 的主執行緒是 **MTA**，而 `PrintDlgW` 與印表機驅動要 **STA** —— 對話框開得出來、按下「列印」就再也不回來（2026-08-18，**✅ 同日現場確認結案**）
- **症狀**（客訴，決策 11 路徑）：「按下列印後印表機沒有反應，**而且對話框卡住關不掉**，**換其他印表機也一樣**，最後只能關掉整個程式。」
- **三個症狀合起來就是診斷**：對話框顯示得出來 ⇒ 進入點與 struct 版面都對；**換印表機也一樣** ⇒ 不是某一台驅動；**卡住關不掉** ⇒ 卡的是我們自己那條執行緒（對話框沒被銷毀、owner 一直是 `EnableWindow(FALSE)`）
- **真因**：`comdlg32` 的對話框與印表機驅動的設定元件是 **COM，要求 STA**（WinForms 的 `PrintDialog.ShowDialog` 因此規定 `Main` 標 `[STAThread]`，舊系統走的正是那條）。而 **top-level statements 的 console app 主執行緒預設是 MTA**——建立對話框視窗不需要 STA，所以**對話框照樣顯示**；但使用者按下確定之後 comdlg32 要去問驅動（v4 驅動的 DEVMODE⇄PrintTicket 轉換整條都是 COM），跨 apartment 呼叫要靠訊息幫浦轉手，MTA 執行緒沒有 ⇒ **停在那裡不回來**
- **正解**：`print` 子命令丟到一條 `SetApartmentState(ApartmentState.STA)` 的執行緒上跑（`StaRunner`）。`apply` / `restore` 不動——它們走 `DocumentProperties` / `SetPrinter`，現場已有大量成功紀錄
- **為什麼 CI 綠燈驗不到**：selftest 走 `PD_RETURNDEFAULT`——同一個進入點、同一個結構，但**不畫 UI、也沒有人按確定**，完全走不到驅動的 COM 那一段。那格 PASS 只證明「進得去」，不證明「回得來」。已補一格 apartment 回歸鎖
- **✅ 現場確認（2026-08-18，v2.5.1）**：客戶回報「印表機可以了」。這條的推理鏈全靠三個症狀反推（沒有任何一行紀錄直接指向 apartment），**現場一次就通過 ⇒ 根因判定成立**——連帶也證實先前把整條線索押在 PA2000 驅動上是錯的方向，`0x80010105` 那條與本條無關
- **可轉移教訓**：**「視窗畫得出來」不代表「這條執行緒有資格跟它後面的 COM 講話」。** 凡是把原本住在 WinForms／WPF（天生 `[STAThread]`）的 Win32 UI／驅動呼叫搬進 console helper，第一件事就是把 apartment 補回去——這類 bug 一律是「前半段完全正常、後半段永遠不回來」，最難從症狀往回猜

### `closed` 事件裡碰 `win.webContents` ＝ `Object has been destroyed`，而且它會**吃掉同一個 handler 後面的清理**（2026-08-18）
- **症狀**（客訴 v2.5.0）：列印按下去、預覽視窗關掉之後，跳出 Electron 的白底錯誤框「A JavaScript error occurred in the main process — TypeError: Object has been destroyed at BrowserWindow.<anonymous> (…/print.js:149:32)」。使用者的描述是「列印還是不行」——錯誤框在關窗**之後**才出現，看起來像列印失敗，實際上 PDF 已經送出去了
- **真因**：`win.on('closed')` 觸發時原生視窗與它的 `webContents` **都已經銷毀**，此時讀 `win.webContents`（連 `.id` 都還沒取到）就丟 TypeError。`print.ts` 的 closed handler 第一行正是 `viewers.delete(win.webContents.id)`
- **代價不只是那個對話框**：例外從 handler 拋出去 ⇒ **同一個 handler 後面三行全部沒跑**——temp PDF 沒刪、`releaseReportForm()` 沒呼叫（＝紙張還原 journal 整個 session 都不會執行，`viewerCount` 只增不減），要等下次開機的 `recoverPendingFormRestore()` 才收得回來。**一個「只是跳個錯誤框」的 bug，實際上把清理鏈整條斷掉**
- **正解**：任何 `closed` 之後還要用到的東西，**在建立視窗當下就抄成區域變數**（`const wcId = win.webContents.id`），handler 裡只碰抄本。需要問視窗狀態（焦點／位置／大小）則必須改掛 `close`（見 [design/frontend-design.md](design/frontend-design.md) 與 `window-focus.ts`：它就是因為這條而把「問焦點」放 `close`、「交還焦點」放 `closed`）
- **為什麼沒被測到**：`print.ts` 直接 `import { BrowserWindow } from 'electron'`，karma 的 unit-test builder 載不動 ⇒ 這條路徑**零單元測試**，只有 Windows 實機按一次才看得到。同檔的純函式（`print-form-core` / `print-dialog-core` / `viewer-page`）都有 spec，剛好把「有測試」的錯覺補滿
- **可轉移教訓**：`closed` 是**訃聞不是遺囑**——它只通知你物件沒了，不讓你再讀它。同型風險是任何「在生命週期結束事件裡回頭讀來源物件」的 handler（`did-destroy`、`session` 結束、`process.on('exit')` 讀已關閉的 handle）

### Electron 沒開 `plugins: true` → PDF 變成下載，使用者以為「讀不到印表機」（2026-07-31）
- **症狀**：同一個 packaged app，有的機器按列印會開 PDF 預覽、有的直接跳「另存新檔」、有的開出空白視窗；報表預覽頁的 iframe 也是空白
- **真因**：Chromium 內建 PDF viewer 必須 `webPreferences.plugins = true` 才會啟用（**Electron 預設 false**）。沒開的話 `window.open('blob:...pdf')` 與 `<iframe src="blob:...pdf">` 都不會渲染。Playwright / `ng serve`（真瀏覽器）測不出來——這個 bug 只在 packaged Electron 才會現形
- **加乘**：`window.open(url, '_blank', 'noopener')` 開出的子視窗**不繼承** parent 的 `webPreferences`，只在主視窗加 `plugins: true` 救不了它 → 必須用 `setWindowOpenHandler` 的 `overrideBrowserWindowOptions` 補上。而 `Menu.setApplicationMenu(null)` 是 application 級，子視窗連選單版的列印都沒有
- **預防**：凡是「packaged Electron 才會走到」的路徑（`file://` 載入、子視窗、原生對話框），瀏覽器測試綠燈**不構成證據**，要在 packaged 版實測

### Electron `print({silent:false})` 不會把你傳的設定帶進系統列印對話框（2026-07-31）
- **症狀**：想做「跳系統列印對話框但紙張／印表機預設值已帶好」，傳了 `pageSize` / `deviceName` 卻完全沒作用
- **真因**：`silent:false` 在 Windows 走 `PrintingContextWin::AskUserForSettings` → 原生 `PrintDlgEx`，建立 `PRINTDLGEX` 時 `hDevMode`/`hDevNames` 為 null → 初值來自**系統預設印表機 + 驅動預設 DEVMODE**；使用者按確定後回傳的 DEVMODE 還會**覆寫**先前設定。JS 傳入的選項在這條路徑上沒有注入點。Electron build 也不含 Chrome 的 print preview WebUI（`enable_print_preview = false`），沒有第三條路
- **佐證**：官方型別註解只對 `silent:true` 保證「Electron will pick … the default settings for printing」，對 `silent:false` 隻字未提
- **當時的解法**：自己畫對話框（選印表機／份數／縮放）再用 `silent:true` 送出
- **⚠️ 2026-08-02 已整條放棄**：自建對話框沒有「印表機內容」按鈕，使用者進不去驅動的紙匣／自訂紙張設定，而我們也無法在 macOS 上證明自己組的送印選項等價於改版前 → 改成「把 PDF 開在 Chromium 檢視器視窗，使用者按工具列列印鈕」，那條路一樣落到原生 `PrintDlgEx`，但**是使用者按的**，所以有完整的原生 UI（內容、頁面範圍）。**本條的技術結論仍然成立（`silent:false` 帶不進預設值），只是我們不再需要帶預設值了。** 見 [blueprints/print-channel-electron.md](blueprints/print-channel-electron.md)
- **另一個做不到的**：`pageSize` 只有 `{width, height}`、**沒有 `vendor_id`** → 無法依名稱指定驅動裡的自訂 form，只能靠尺寸命中。雷射機多半吃 `dmPaperWidth/Length`，點陣／標籤機常忽略 → 現場仍需建自訂紙張
- **⚠️ 2026-08-04 補上：注入點確實存在，只是不在 JS 層。** 本條的技術結論全部不變（`silent:false` 帶不進設定、`pageSize` 沒有 `vendor_id`），但「初值來自系統預設印表機 + 驅動預設 DEVMODE」這句話本身就指出了唯一的注入點——**去改那份 DEVMODE**。`SetPrinter` Level 9 寫的每使用者預設 DEVMODE 就是 `PrintDlgEx` 的初值來源（＝「列印喜好設定」那個 UI 寫的位置），而且只需 `PRINTER_ACCESS_USE`（Level 8 的全域預設才要系統管理員）。這條路沒有「無法依名稱指定 form」的問題：`PrinterSettings.PaperSizes` 直接給得到驅動的 `RawKind`。**教訓：「A 這條路做不到」不等於「這件事做不到」——寫死路時要把邊界寫清楚是「JS 層沒有注入點」而不是「沒有注入點」，否則下一個人會據此放棄整個需求（本專案就是，代價是 2026-08-04 那則客訴）。** 見 [blueprints/print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9

### `dotnet publish --self-contained false` 在 SDK 10.0.103 傳不到被參考的 Exe 專案（2026-08-04）
- **症狀**：`bash backend/publish.sh` 第一段就死在 `error NETSDK1150: 參照的專案 'Ceremony.Migrations.csproj' 是非獨立式可執行檔。獨立式可執行檔無法參照非獨立式可執行檔`。而 `dotnet build Ceremony.slnx` 完全正常，只有 publish 會炸
- **真因**：`Ceremony.Api` 帶 `-r win-x64` publish 時預設 `SelfContained=true`；**CLI 的 `--self-contained false` 沒有在評估 ProjectReference（`Ceremony.Migrations`，`<SelfContained>false</SelfContained>`）時生效**，於是 SDK 認定「self-contained 的 Api 參考了 non-self-contained 的 Migrations」。這是 [gotchas 既有的 NETSDK1151 條](#) 的鏡像錯誤——當初為 Migrations 加 `SelfContained=false` 解掉 1151，現在換 Api 這頭被判成 self-contained
- **正解**：publish 腳本一律改用 **`-p:SelfContained=false`**（MSBuild property 形式），不要用 `--self-contained false`。property 會正常流到 ProjectReference 的評估
- **注意**：這是**既有**的破口（不是 2026-08-04 那次列印修改造成的，把改動 stash 掉照樣重現），而且 `dotnet build` 綠燈不構成證據——**只有真的跑一次 `publish.sh` 才驗得到**。CI 走 `publish.ps1`，同一行也已改

### `System.Drawing` 的 `PaperSize` 是 1/100 吋，拿去跟 mm 比對必須帶容差（2026-08-04）
- **症狀**：拿驅動回報的自訂表單尺寸跟 `ReportPageSizes` 的公分值直接比 `==`，正確建立的表單也會判定「不符」
- **真因**：`PaperSize.Width/Height` 的單位是 **1/100 吋**（System.Drawing 從 `DC_PAPERSIZE` 的 0.1mm 換算過來），量化步階 0.254mm。使用者在「列印伺服器內容 → 表單」用公分建的 210×148mm，驅動回報 827×583 → 換回 210.06×148.08mm，本來就對不上
- **正解**：本專案取 **±0.5mm**（單邊，寬高各自判定，`PrinterFormMatcher.ToleranceMm`）。下界 ≈ 2 個量化步階（正確表單不誤判）；上界必須 <1.0mm，否則抓不到舊系統留下的薦牌表單（254.0 vs 255mm）。這個值把 5 張舊表單恰好切成 runbook 要求的兩組：

  | 報表 | 舊值(1/100吋) | 換算 mm | 現值 | 差 | 判定 |
  |---|---|---|---|---|---|
  | 資料卡 | 794×560 | 201.68×142.24 | 210×148 | −8.32 / −5.76 | 不符（重建） |
  | 收據 | 827×1170 | 210.06×297.18 | 210×297 | +0.06 / +0.18 | 相符 |
  | 薦牌 | 453×1000 | 115.06×254.00 | 115×255 | +0.06 / −1.00 | 不符（重建） |
  | 文牒 | 1370×990 | 347.98×251.46 | 365×262 | −17.02 / −10.54 | 不符（重建） |
  | 普桌 | 827×1165 | 210.06×295.91 | 210×296 | +0.06 / −0.09 | 相符 |

- **預防**：這五筆已經是 `PrinterFormMatcherTests` 的 fixture——任何人動容差都會打破它，也就必須先讀懂為什麼是 0.5mm

### DEVMODE 的旗標與值必須同進退——只清 `dmFields` 旗標會讓列印對話框噴 `0x80010105`（2026-08-05）
- **症狀**：客訴「選了印表機，卻出現**您的印表機已發生未預期的設定問題．0x80010105**」。v2.4.x（決策 9 上線）之後才出現；列印對話框開得起來，一碰印表機／進「內容」就噴
- **這句話不是我們印的**：`0x80010105 = RPC_E_SERVERFAULT`（COM/RPC 伺服端丟例外）。Windows 的列印 UI 在「讀取每使用者預設 DEVMODE → 轉成 PrintTicket → 開驅動設定頁」失敗時顯示它。全 repo 搜不到這串，很容易誤判成「與我們無關的驅動問題」——但**我們正是寫那份 DEVMODE 的人**
- **真因**：`PrinterFormApplier.WritePaperSize` 為了不讓殘留的自訂寬高蓋過 `dmPaperSize`，把 `DM_PAPERWIDTH`/`DM_PAPERLENGTH` **旗標**清掉了，卻沒動 `dmPaperWidth`/`dmPaperLength` 這兩個**欄位**。DEVMODE 因此處於「宣稱不帶自訂寬高、結構裡卻還躺著上一張紙的數字」的自相矛盾狀態，而 v4 驅動的 PrintConfig 在 DEVMODE ⇄ PrintTicket 轉換時會被它絆倒
- **第二個入口在還原路徑**：`WriteSnapshot` 把快照的 `dmFields` **整包 32 位元**蓋回去。使用者在檢視器開著時按「內容」改過雙面／方向（那個 UI 寫的是同一份 DEVMODE），還原就會清掉 `DM_DUPLEX` 旗標卻留著值 → 還原這個動作自己又生出一份壞掉的 DEVMODE
- **正解**：不變式寫死成一個平台中立的型別 `Ceremony.Domain.Reports.DevModePaperFields`——`ForFormSelection`（清旗標，呼叫端同時把值寫 0）、`ForRestore`（**只換三個紙張位元，其餘保留現況**）、`AlreadySelected`（順帶補上「`DM_PAPERSIZE` 有設」這個條件：旗標沒設時 `dmPaperSize` 只是被驅動忽略的殘值，比對相等會誤判成「不必寫入」）。另在 `DocumentProperties` merge 之後補一道 `NormalizeUnusedPaperFields`——驅動的正規化結果也要守同一條規則
- **為什麼逃過所有測試**：`Ceremony.PrintForm` 是 `net10.0-windows` 的 exe，macOS 開發機**連跑都跑不了**，CI 也不印東西。教訓與決策 9 拆出 `PrinterFormMatcher` 的理由完全一致，只是當時只拆了「比對」沒拆「位元運算」——**Windows-only 專案裡任何一段不需要 Win32 handle 的邏輯都應該住在 Domain**。回歸鎖 `DevModePaperFieldsTests`（含一條「`ForFormSelection` 的輸出必然被 `AlreadySelected` 判為 true」的雙向不變式）
- **現場止血**（不必出新版）：環境變數 `CEREMONY_PRINTFORM_EXE` 指到不存在的路徑 → `helper-missing` → 整段紙張預選跳過，列印照常（只是回到手動選紙）。已壞掉的機器到「列印喜好設定」改一次紙張按確定即可覆寫；app 崩潰過的另刪 `%APPDATA%\Ceremony\print-form-restore.json`
- **判別法**（現場 30 秒，決定往哪修）：用**記事本**開同一台印表機的「內容」。只有本程式噴 → 是我們寫的 DEVMODE。
  - ⚠️ **2026-08-08 修正：「記事本也噴 ⇒ 與本程式無關」這個方向是錯的，不可以用。** 我們寫的是**共用且持久化**的每使用者預設 DEVMODE，記事本讀的是同一份——我們寫壞了它一樣噴。照原句判，會把「我們自己留下的殘留」穩定地誤判成驅動問題（KYOCERA PA2000 那則回報就是踩在這裡）。
  - **正確的判別法是關掉變因再測**：① `CEREMONY_PRINTFORM_EXE` 指到不存在路徑（本程式不再寫入）→ ② 到「列印喜好設定」改一次紙張按確定（覆寫掉可能已經壞掉的那份）＋刪 `print-form-restore.json` → ③ 再測。仍噴才是純驅動問題。
  - **可轉移的教訓**：**寫入共用持久化狀態的程式，不能用「別的程式也壞」來自證清白**——那正是它會壞的原因。分流實驗必須先把自己的寫入關掉、並把被寫過的狀態復位，否則測的是「殘留」不是「歸屬」。
- **⚠️ 這條的修法擋不住全部（2026-08-08，KYOCERA PA2000 復發）**：v2.4.2 修的旗標一致性是真 bug、也真的修好了，但**不是唯一的失敗方式**。`DevModePaperFields` 只能保證「我們沒違反**已知的**那條不變式」，驅動吃不吃我們手工組的 DEVMODE 始終是**猜的**——而 v4 驅動的使用者預設**本體是 PrintTicket**，DEVMODE 只是一層要即時轉換的相容介面，轉換由驅動廠商實作。
  - **處置（決策 9c）**：`SetPrinter` 前自己呼一次 `prntvpt.dll` 的 `PTConvertDevModeToPrintTicket`（**＝列印 UI 開設定頁時走的同一條轉換，也就是會吐 `RPC_E_SERVERFAULT` 的那一支**），過了才寫。判定在 `Ceremony.Domain.Reports.PrintTicketPreflight`，新增 `skipped-printticket-reject` / `skipped-printticket-unavailable` 兩個 `formResult`，**刻意 fail-closed**（檢查跑不起來也不寫）。
  - **可轉移的教訓**：**「我沒違反我知道的規則」不等於「對方會接受」。** 當一個寫入的失敗代價是留下壞掉的共用狀態，就不要用不變式去*推論*它安全——**去呼叫對方真正會執行的那個 API 問一次**。能問而選擇用猜的，是本條前後兩次客訴的共同形狀。
  - ⚠️ **Windows 實機待複驗**：這支 API 在 macOS 上連呼都呼不到；`PTOpenProvider` 對 v3 驅動是否一律成功，只有現場診斷紀錄答得出來（大量 `skipped-printticket-unavailable` ＝ 要查，不是要放寬）

### 逾時把子行程 `SIGKILL` 掉，會把它正在對談的**別人**留在壞狀態（2026-08-10，PA2000 從噴錯變卡死）
- **症狀**：KYOCERA PA2000 在 v2.4.5（決策 9c 的 PrintTicket 預檢）之後，`0x80010105` 不噴了，改成
  **按下檢視器的列印鈕之後整個 app 卡死**——選不了其他印表機、關不掉預覽視窗，只能重啟法會系統
- **關鍵推理**：9c 是 **fail-closed** 的，所以那台機器上我們**早就不寫入**了。「寫壞」這條路已經封死，
  剩下能怪的只有**接觸本身**——而 9c 剛好新增了一條接觸面：`PTOpenProvider` /
  `PTConvertDevModeToPrintTicket` 是 **COM 呼叫**，會叫醒 v4 驅動的設定模組（多半在 `PrintIsolationHost.exe`）
- **真因**：Electron 端給 helper 的是 `execFile({ timeout: 3000, killSignal: 'SIGKILL' })`。
  驅動慢一點 → **我們把 COM client 殺在呼叫中間**。伺服端（驅動的設定模組）留在什麼狀態不由我們決定；
  之後 `PrintDlgEx` 去問同一個 provider 就可能永遠等不到回應。而 PrintDlgEx 是 **modal** 的，
  它會 disable owner 視窗 → 使用者看到的正是「預覽關不掉、也不能選別台印表機」。
  **一個「沒反應的視窗」不一定是當機，可能只是被 modal 對話框 disable 了**
- **正解（決策 9d，三件）**：
  1. **逾時 ≠ 立刻殺**。拿掉 `timeout`/`killSignal`，逾時只代表「我們不等了」，讓它自己跑完。
     配套是 helper 自己守住「呼叫端不等了就不寫入」（`--budget-ms`，在 `SetPrinter` 前檢查），
     外加 `onLate`：萬一它卡在檢查與寫入之間真的寫成功了，補一份還原 journal
  2. **失敗要記帳**。同一台驅動出過一次事就進黑名單（`print-form-printers.json`），
     之後在**任何驅動呼叫之前**就結束——`每次列印都重問一次` 是把單次機率乘上列印次數
  3. **止血鍵要讓使用者按得到**。原本唯一的關閉手段是環境變數，寺方按不到 ＝ 每次都要遠端協助
- **可轉移的教訓**：**fail-closed 的預檢只保證「我們沒把它寫壞」，不保證「我們沒把它弄卡」。**
  一個會叫醒第三方行程的檢查，本身就是一次**接觸**；而只要有接觸，就有「在半路被中止」這個新的失敗模式。
  對外部行程的逾時，預設動作應該是**停止等待**而不是**強制終止**——後者是在替對方決定它的生命週期
- ⚠️ **Windows 實機待複驗**：黑名單（第二次列印起完全不啟動 helper）與「不 kill 之後不再卡死」
  都只有現場答得出來。仍卡死 ⇒ 指向殘留的每使用者預設 DEVMODE（排障 ④）或純驅動問題

### 復刻舊功能時，先問「舊系統寫到哪」——寫入位置換了，失敗代價就跟著換（2026-08-06）
- **起點**：使用者對 `0x80010105` 的一句話——「**這問題在舊系統不會出現**」。成立，而且不是運氣
- **機制**：舊系統把比對到的 `PaperSize` 塞進**自己那份** `PrintDocument.DefaultPageSettings`（`SignupForm.cs:1770-1787`）——process-local、程式關掉就沒了、值還是驅動給的現成物件。我們寫的是**每使用者預設 DEVMODE**（`SetPrinter` Level 9）——全域、持久化、位元自己組。同一個「自動選對紙」的功能，失敗代價差一個數量級：舊系統最壞是這次印不對，我們最壞是寫壞一份共用狀態、外溢到 Word/Excel、還原沒跑到就一直錯
- **⚠️ 2026-08-08 補上第三、第四個差異（重讀 `SignupForm.cs:1764-1798` 查證，PA2000 客訴復發時做的）**：
  - **會噴 `0x80010105` 的那個轉換，舊系統根本不會走到。** 那句錯誤來自「讀**每使用者預設** DEVMODE → 轉 PrintTicket → 開驅動設定頁」。舊系統的 `PrintDialog.ShowDialog()` 是**帶著自己那份 hDevMode**（WinForms 由 `PrinterSettings.GetHdevmode()` 取）進 `PrintDlgEx` 的，初值不從每使用者預設拿 → 那份設定壞掉也不礙它的事。我們的 Chromium 檢視器路徑 `hDevMode` 是 **null**，初值只能來自每使用者預設——**正是因為要讀它，才被迫去寫它**。這兩件事是同一個決策的一體兩面。
  - **舊系統連失敗都是軟的**：`pss != null ? pss : paperSize`（:1783/:1787）——驅動裡找不到同名表單就退回自己 `new` 的 `PaperSize`，最壞是這次紙不對。我們的失敗模式是**在使用者機器上留下壞掉的共用狀態**。
  - **推論**：把上述串起來 ＝ 我們要求驅動吞下一份**手工組的** DEVMODE 並轉成 PrintTicket，而舊系統從未對它提出這個要求。對 **v4 驅動**（使用者預設本體是 PrintTicket、DEVMODE 只是要即時轉換的相容介面，轉換品質由驅動廠商決定）這條注入點**天生就可能失敗**，不是「再修一個位元」能收斂的。
- **為什麼會走到這步**：v2.3.9 把送印改成「Chromium PDF 檢視器 → 原生 PrintDlgEx」之後，手上**沒有 `PrintDocument` 可以綁**，唯一的注入點就只剩那份共用 DEVMODE。**這是那次決策的連帶代價，當時沒被算進去**——「逐位元對齊舊系統的流程」不等於「對齊舊系統的副作用面積」
- **可轉移的教訓**：復刻舊行為時，「做同一件事」不夠，要問**寫到哪、活多久、誰看得到**。三者只要有一項從 process-local 變成全域持久化，那就不是同一個功能，而是一個新的、風險更高的功能，該按新功能的標準審
- **處置**：既然代價不對稱，門檻就要不對稱——判斷抽成 `PrinterFormPolicy.Decide`，**只有「找到同名表單且尺寸相符」＋實體印表機才寫入**，尺寸不符／虛擬印表機／找不到一律不碰（推翻 2026-08-04「尺寸不符仍選它」：不寫 ≠ 停在 A4，而是停在使用者目前的紙＋標題請他手動選，最壞只是多按幾下）。回歸鎖 `PrinterFormPolicyTests` 有一條「掃過所有組合、會寫入的恰好只有一格」
- **同場加映（還原洩漏）**：寫還原 journal 的條件原本是 `viewerCount === 0`，於是「第一個視窗 `not-found`（沒寫入）＋第二個視窗寫入成功」會**寫進 DEVMODE 卻不留還原紀錄**。判準應該是「**共用狀態被動過了沒**」（＝journal 在不在），不是「開了幾個視窗」——**用代理指標當條件，代理與本體脫鉤的那條路徑就是 bug**

### 印 PDF 時 `did-finish-load` 不代表 PDF 已經渲染好（2026-07-31）
- **症狀**：`loadFile('x.pdf')` → `did-finish-load` → `print()`，間歇性印出白紙
- **真因**：Electron 的 PDF viewer 是 OOPIF，PDF 內容在**另一個 frame** 非同步渲染；主 frame 的 `did-finish-load` 早於它。另外隱藏視窗（`show: false`）會被 Chromium background throttling 影響
- **正解**：`did-finish-load` → 輪詢 `webContents.mainFrame.framesInSubtree.length > 1`（上限 5s）→ 再 `delay(250)` 才 `print()`；`webPreferences.backgroundThrottling: false`。若仍印白紙，退路是畫面外顯示（`setPosition(-20000,-20000)` + `showInactive()`）而非隱藏
- **還有一個**：一定要等 `print()` 的 callback 才關窗／刪 temp 檔——callback 代表 job 已交給 spooler，**提早關窗會殺掉列印**
- **⚠️ 這個 callback 有時候不會回來（2026-08-02 客訴）**：紙已印出（job 進了 spooler）但 callback 沒觸發 → 呼叫端的 `await` 一直掛著。若 UI 用一個 `printing` signal 擋重複列印，畫面就會**永久卡在「列印中」**，要換頁重建元件才恢復；10 分鐘保險絲到期後還會誤報「列印逾時（印表機無回應）」。**教訓：不要把 UI 的可用狀態綁在 spooler 的 callback 上。** 本專案已改走「開檢視器視窗」（`loadFile` 完成就 resolve），問題由架構消失
- **本專案現況**：`webContents.print` 已完全不再使用；本條保留給日後若重新引入程式送印時參考

### `createWriteStream` 不會補父目錄——只有乾淨機器才炸，開發機永遠看不到（2026-07-31）
- **症狀**：客訴「列印一定跳操作失敗，請稍後再試」。開發機重現不了；packaged 版每台新電腦都必現
- **真因**：`electron/api-stream.ts` 的 `streamApiToFile` 直接 `fs.createWriteStream(destPath)`，而列印通道的 destPath 是 `os.tmpdir()/ceremony-print/<uuid>.pdf` —— **這個目錄是本程式自己造的**，Windows 不會預先存在 → ENOENT。當時 `printPdfBuffer` 那條路徑有 `fs.mkdir(recursive:true)`，單筆／批次那條沒有，兩條路徑的前置條件不一致
- **為什麼長期隱形**：`download.ts` 也用同一個函式，但它的 destPath 來自 SaveDialog（目錄必定存在）；開發機上只要有任何一次走過會 mkdir 的路徑，目錄就被建起來，之後永遠正常
- **預防**：寫檔到「程式自造的目錄」時，`mkdir(recursive:true)` 要收在**寫檔函式自己**裡，不要當成呼叫端要記得的隱性約束。凡是「第一次執行才會走到」的路徑，開發機綠燈不構成證據——測試要指向一個保證不存在的目錄

### `responseType:'blob'` 時錯誤 body 是 Blob，所有 errorCode 判斷全部失效（2026-07-31）
- **症狀**：`GET /reports/{type}` 查無報名時，UI 顯示英文 `Http failure response for …: 404 Not Found`，而後端明明回了 `{ errorCode:'SIGNUP_NOT_FOUND', message:'找不到報名' }`
- **真因**：`HttpErrorResponse.error` 的型別跟著 request 的 `responseType` 走。JSON 請求拿到的是解析好的物件，**blob 請求拿到的是 `Blob`** → `ApiError.fromHttp` 的 `body.errorCode` 恆為 undefined → 落到通用分支用 `err.message`（Angular 產生的英文字串）
- **正解**：`Blob → text() → JSON.parse` 是非同步的，所以另開 `ApiError.fromHttpAsync`，interceptor 只在 `err.error instanceof Blob` 時走非同步分支（其餘維持同步，否則既有測試的時序假設全鬆動）。解析失敗（HTML 錯誤頁、body 真的是 PDF）要落回同步規則
- **近親**：同一份請求的 header 也有類似陷阱——跨源時沒 `WithExposedHeaders` 就讀不到（見本檔 CORS 條）

### `toMessage` 複製 13 份 → 新錯誤型別要透出時沒有單一改點（2026-07-31）
- **症狀**：列印任何失敗都顯示「操作失敗，請稍後再試」，主行程回的「列印逾時（印表機無回應）」「尚未連線」「找不到報名」全部看不到，等於把唯一的診斷線索丟掉
- **真因**：`function toMessage(err) { return err instanceof ApiError ? err.message : '操作失敗，請稍後再試' }` 這三行在 13 個 feature 各複製一份。列印通道丟的是原生 `Error`（不是 `ApiError`）→ 全數被蓋掉。因為是複製的，也不存在「改一個地方就好」的選項
- **正解**：收斂到 `core/errors/to-message.ts`，並加 `UserFacingError` marker class 標記「這個 message 本來就是寫給使用者看的」。**不要**改成無條件透出 `Error.message`——TypeError / ChunkLoadError 丟到 UI 只會製造客訴；也**不要**偽造 `new ApiError(0,'PRINT_FAILED',…)`，status/errorCode 是假的會汙染日後依 errorCode 分支的程式
- **預防**：跨 feature 重複三次以上的「錯誤 → 顯示文字」邏輯一律進 `core/`。判斷法：如果新增一種錯誤型別要改 N 個檔，那 N 就是壞味道

### jsdom 的 Blob 沒有 `text()` / `arrayBuffer()`（2026-07-31）
- **症狀**：`blob.arrayBuffer is not a function`；或 blob 錯誤解析的測試永遠落到 fallback 分支，看起來像產品程式壞了
- **真因**：本專案 vitest 環境的 jsdom Blob 只有 `size`/`type`/`slice`，沒有 `text()`/`arrayBuffer()`（真實 Chromium 兩者都有）
- **正解**：`src/app/testing/blob-polyfill.ts` 的 `installBlobPolyfill()`（用 `FileReader` 實作），在需要的 spec 的 `beforeEach` 呼叫。**不要**為了配合測試把產品程式改成 `FileReader`——那是讓測試環境的缺陷汙染正式程式

### 表單裡那顆 `<button type="submit" hidden>` 就是「按 Enter 就送出」的來源（2026-07-28）
- **症狀**：使用者客訴「打字打到一半按 Enter 就直接送出報名了」，但畫面上的「確認」按鈕明明是 `type="button"` + `(click)`，看起來跟 Enter 無關
- **真因**：HTML 的**隱含送出（implicit submission）**——只要表單內存在 submit 按鈕，任一單行輸入框按 Enter 就會觸發 `submit` → Angular 的 `(ngSubmit)`。本專案的 edit-form 都刻意放了一顆 `<button type="submit" hidden>`，為的正是讓 Enter 可送出；要拿掉這個行為就是拿掉那顆按鈕（`(ngSubmit)` 一併移除，否則留著一個永遠不會觸發的 handler）
- **注意**：表單內**沒有** submit 按鈕但只有單一輸入框時，瀏覽器仍會隱含送出（規範如此）；且按鈕列若投影在 `<form>` 內，焦點停在「確認」上按 Enter 也會啟動它（原生 button 的 Enter＝keydown 的預設動作）。要徹底擋掉就在 form 上加 `(keydown)` 攔 Enter 並 `preventDefault()`，**但要放行 `textarea`**（備註要能換行），也不用特別排除有自己 Enter handler 的輸入框（它們在 target 階段就處理完了）
- **現況**：只有「新增/編輯報名」表單依使用者指定拿掉 Enter 送出（signup-edit-form）；admins / believers / categories 三個 edit-form 仍保留隱含送出，**不要無差別跟進**

### 「文字顏色不清楚」抱怨要先算對比度，不要憑感覺調色（2026-07-04）
- **症狀**：使用者反映「文字太小、顏色不清楚」，2026-07-02 已單純把全部字級 +1px 處理過一次，這次同樣抱怨又出現
- **真因**：問題不是（只是）字級，是 `--c-text-secondary`(#7A7466) 對主背景/grid 偶數列的 WCAG 對比度只有 4.41:1/4.38:1，未達一般文字門檻 4.5:1；`.btn-primary` 白字在 `--c-primary`(#CC785C) 底色上更只有 3.28:1。純數字算過才知道，光看螢幕不見得能看出差 0.1-1.2 的落差
- **預防**：色彩 token 一改動或有「看不清楚」類抱怨，先用 WCAG 對比公式（`(L1+0.05)/(L2+0.05)`）實測所有「文字色 on 背景色」「白字 on 按鈕底色」組合，門檻：一般文字 4.5:1、大字/UI 元件 3:1；不要只憑肉眼或加深一階就假設夠了
- **後續**：修法見 [visual-design.md](design/visual-design.md) 色彩表；`--c-border` 對比僅 1.51:1（遠低於非文字元件建議 3:1）本次故意不修（修到位需大幅加深、視覺重量改變太大），留待下次視覺設計討論再評估

### 文件承諾的功能沒做，會被誤認成「還沒修好」（2026-07-04）
- **症狀**：[visual-design.md](design/visual-design.md) 「響應式（DPI / 縮放）」段寫「提供 100% / 125% / 150% 切換」，但 grep 全 repo 找不到任何相關實作
- **原因**：文件在早期規劃階段就寫了這個承諾，但一直沒排進實作，也沒有人回頭把文件改成「待做」狀態，讓文件長期宣稱一個不存在的功能
- **預防**：doc 裡寫「提供 XXX」等於對外承諾存在的功能；如果還沒做，要嘛盡快做，要嘛把敘述改成「規劃中/backlog」，不要讓「已規劃」跟「已實作」在文件裡長得一樣
- **檢測**：使用者反映功能「沒作用」或「找不到」時，先 grep 程式碼確認文件描述是否真的有對應實作，不要預設文件是對的

### CSS Grid `1fr` 被 iframe / nowrap 子元素撐爆（2026-05-28）
- **症狀**：兩欄 grid（`320px 1fr`）中 1fr 那欄包 `<iframe>` 或 `white-space: nowrap` 元素，欄位寬度超過 grid cell、視覺上**覆蓋到隔壁欄**
- **原因**：CSS Grid 中 `1fr` 隱含為 `minmax(auto, 1fr)`，`auto` 下限是子元素 `min-content`；iframe 的 min-content 不為 0 → 1fr 被撐成大於 `(parent - 320px)`
- **修正**：把 `1fr` 寫成 `minmax(0, 1fr)`，並在子元素加 `min-width: 0`；必要時補 `max-width: 100%`
- **延伸**：flex 也有同類問題（flex item 預設 `min-width: auto`）；遇到「元素超出容器」先想 min-width: 0
- **真實案例**：[reports-preview-page.scss](../frontend/src/app/features/reports/reports-preview-page.scss) — 第一版兩欄並排碰到，後改為垂直堆疊一次解決（[visual-design 列印預覽段](design/visual-design.md#列印預覽頁面reportspreview2026-05-28-重新設計)）
- **真實案例 2（2026-05-29）**：新增報名表單地址列 `grid-template-columns: 1fr 1fr 96px`，兩個「郵遞區號」`<input>` 超出 overlay。`<input>` 的 min-content 不為 0，加上全域 `.field input` **未設 `box-sizing`/`width`**（content-box + border/padding）更易溢出。修正：tracks 改 `minmax(0, 1fr)`、`.grid > * { min-width: 0 }`、表單內 `input/select/textarea { width:100%; max-width:100%; box-sizing:border-box }`（[signup-edit-form.component.scss](../frontend/src/app/features/signups/signup-edit-form.component.scss)）
- **通則**：表單控件放進 grid/flex 前，先確保 `box-sizing: border-box` + `width: 100%` + 容器 `min-width: 0`，否則 input 固有寬會撐爆版面

### position: sticky + 100vh 高度 → 視覺「覆蓋」感（2026-05-28）
- **症狀**：右欄 `position: sticky; height: 100vh` 想做「跟著捲動的預覽」，但捲動時感覺它「壓過」左欄內容
- **原因**：sticky 元素高度接近 viewport 時，使用者捲動到下半時，原本應該並列的內容已捲出視野，剩下 sticky 元素獨自佔據畫面，造成「覆蓋」的視覺感
- **修正**：sticky 適合「短工具列／aside」，不適合「滿版預覽」；後者改用垂直堆疊 + iframe 自己給固定高
- **適用判斷**：sticky 元素應該比 viewport **明顯短**才會自然

### 按鈕 variant hover 文字不見（`.btn-danger` / `.btn-primary`）（2026-05-28.b）
- **症狀**：`<button class="btn btn-danger">確認刪除</button>` 一 hover，文字消失（變成淺米色背景上的白字）
- **原因**：基底 `.btn:hover { background: var(--c-bg-darker) }` 與 variant `.btn-danger:hover { filter: brightness(0.92) }` 兩個規則 **specificity 相同（都是 class+hover+not，共 30）**。CSS 同優先級下後者只設 `filter`，**沒有 override `background`**，結果 background 取自更晚出現的 `.btn:hover`（淺米色）而 text color 留下 `.btn-danger { color: #fff }`（白）。底色淺 + 字白 → 失明。
- **修正**：variant `:hover` 規則 **必須顯式重設 `background` + `border-color` + `color`**，不能只設 filter / brightness 等視覺效果。`.btn-primary:hover` 也比照辦理（即使現況沒撞到，未來 `.btn:hover` 改色就會中招）。
- **要點**：以後新增 `.btn-*` variant（success / warning ...）一律遵守此規則：
  ```scss
  .btn-warning {
    background: var(--c-warning);
    border-color: var(--c-warning);
    color: #fff;

    &:hover:not(:disabled) {
      // ⚠ 三件套必填
      background: var(--c-warning);
      border-color: var(--c-warning);
      color: #fff;
      // filter / box-shadow / transform 是視覺增強，可選
      filter: brightness(0.92);
    }
  }
  ```
- **延伸**：同樣道理也適用於 `<a class="btn btn-*">`；上一輪已修 `a:not(.btn):hover` 排除按鈕類的 anchor，但 `:hover` 三件套（bg/border/color）才是治本
- **檢查清單**（新增任何 colorful button variant 時 code review 必看）：
  - [ ] base 有 `background / border-color / color`
  - [ ] `:hover:not(:disabled)` 有 `background / border-color / color`（即使值與 base 相同也要寫，因為 `.btn:hover` 會搶 background）
  - [ ] `:disabled` 有 `background / border-color / color`


### QuestPDF `.Height()` + 預設 line-height 會「靜默裁掉」文字（2026-05-29）
- **症狀**：5 個報表 renderer（DataCard / Receipt / Tablet / Text / Worship）用 QuestPDF `.Height()` 把每個 text box 限制成 RDLC 的精確高度後，輸出 PDF **缺字**——Number、所有 label（亡者:/陽上:/地址:/電話:）、phone、prepay、簽名 label 等都沒印出來（pdftotext 驗證修正前只有 ~17 欄位中的 4 個有渲染）
- **原因**：QuestPDF 預設 line-height ≈ 1.2–1.5× 字級，**超過** RDLC 那些貼緊的 box 高度；QuestPDF 遇到放不下的文字會**靜默裁切 / 丟棄**，不報錯
- **修正**：(a) 停止用 `.Height()` 來夾文字；要做 VerticalAlign=Middle/Bottom 改用 translate Y offset 模擬 (b) 每個 text span 設 `.LineHeight(1f)`。修正後 5 個 renderer 全部欄位正確渲染（pdftotext + pdftoppm 影像驗證）
- **要點**：QuestPDF 對位用「絕對座標 + translate」而非「box 高度夾擠」；任何要精確套印的 text 一律 `LineHeight(1f)`，高度由 translate 控制
- **真實案例**：這就是「列印資料還沒套入」的根因（[blueprints/printing-reports.md](blueprints/printing-reports.md)）

### QuestPDF 2026 收回 SkiaSharp Canvas → 垂直地址 / 虛線改自繪 PNG（2026-05-29）
- **症狀**：文牒垂直地址、資料卡虛線（Line2）無法用 QuestPDF 直接畫（2026 版收回了公開 SkiaSharp `Canvas` API）
- **修正**：新增 `SkiaImageHelpers`（`Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs`）用 SkiaSharp 3.119.4 直接產 PNG：
  - `VerticalAddress` — 1:1 移植舊 [Commons/Library.cs:34-124](../../reference/old/Ceremony/Commons/Library.cs#L34-L124)（System.Drawing → SkiaSharp）：中文直排、`[a-zA-Z0-9\-\(\)]` 旋轉 90°；輸出 25×605px 嵌入 RDLC 座標
  - `DashedLine` — 真虛線 PNG（取代先前 solid 替代）；實線簽名線（Line1）不變
- **要點**：QuestPDF 只負責版面組合，像素級自繪（旋轉文字、虛線）走 SkiaSharp 產 PNG 再 embed

### QuestPDF `FontFamily("BiauKai")` 即使字型已安裝仍 silently fallback（2026-05-29）
- **症狀**：薦牌「尺寸/文字尺寸/位置/字體都不對」。實測 `pdffonts` → PDF 嵌的是 **PingFangTC**（macOS CJK fallback），不是標楷體
- **原因**：renderer 用 `FontFamily("BiauKai")`，但 macOS BiauKai.ttc 的**內部家族名是「標楷體-繁 / BiauKaiTC」**，不叫 "BiauKai" → SkiaSharp 比對不到家族名 → silently fallback。**字型有裝也沒用**，因為查的是「家族名」不是「檔名」。fallback 字寬不同 → 直書換行/尺寸/位置全跑掉（**不是座標錯**）
- **修正**：啟動時 `FontManager.RegisterFontWithCustomName("BiauKai", stream)` 把 OS 字型檔註冊成我們指定的家族名（見 [ReportFonts.cs](../backend/src/Ceremony.Infrastructure/Reporting/ReportFonts.cs)）；找不到字型檔就印警告不 fallback
- **要點**：QuestPDF/Skia 靠「家族名」解析；要嘛用字型內部真名，要嘛自己註冊自訂名。**永遠用 `pdffonts` 驗證實際嵌入字型**，別只看畫面

### SkiaSharp `IsAntialias=true` 在窄小點陣圖上看起來偏灰、不是純黑（2026-07-02）
- **症狀**：客戶拿舊系統實際列印的文牒樣張（`reference/文牒問題.pdf`）手寫回饋「地址要再黑一點」
- **原因**：`SkiaImageHelpers.VerticalAddress` 產的垂直地址只有 25×605px，字級 25px 在這麼小的點陣尺寸下，抗鋸齒邊緣的半透明灰階像素占整個字形的比例偏高，肉眼觀感明顯偏灰
- **修正**：改 `SKFont.Edging=SKFontEdging.Alias` + `SKPaint.IsAntialias=false`，讓每個有畫到的像素非黑即透明（同檔案 `DashedLine` 本來就用 `IsAntialias=false`，只是先前 `VerticalAddress` 沒套用同樣的選擇）
- **要點**：小尺寸點陣圖（窄欄、低解析度）畫黑白文字/線條時，**關掉抗鋸齒**通常比開著更接近「印出來是純黑」的視覺預期；抗鋸齒是為了「螢幕上曲線更平滑」，不是為了「印表機上更黑」，兩者目標會衝突
- **真實案例**：[printing-reports.md](blueprints/printing-reports.md)「文牒兩項客戶回饋修正」段；回歸測試 `Skia_VerticalAddress_NoAntiAliasedGrayEdges`

### 往生字級被拖累：「跨組取交集對齊」聽起來公平，實際上是犧牲沒問題的那組（2026-07-02）
- **症狀**：文牒往生（DeadName）與陽上（LivingName）姓名字級各自獨立呼叫 `VerticalText.GroupFontPt` 縮字（各自算「自己那組不重疊」的安全上限）。客戶反映紙本上兩組字級看起來不一樣大，要求「往生跟陽上一樣大」
- **踩過的坑**：第一次修正直覺想「兩組各自算完安全上限後取較小值（`Math.Min`）套用到兩組」，覺得這樣「兩組一樣大」又「兩組都不重疊」可以兼顧。上線前用一筆 dev DB 真實資料（5 位往生、其中 2 位名字開頭帶全形空格排版間隙）產出 PDF 檢視，才發現：往生因為次要格擁擠被迫縮到 ~0.516cm，取交集後**陽上（黃清霞，本來可以維持 0.8cm）也被拖小到 0.516cm**——但陽上自己完全沒有擁擠問題，是被往生「連坐」縮小的，客戶明確表示不要這樣（要放大往生，不是縮小陽上）
- **why 這是硬限制、不是程式錯誤**：往生次要格可用高度＝列距（如 2.06375cm），名字行數（含刻意保留的開頭全形空格，一格算一行）撐到 4 行時，字級上限就是「列距 ÷ 行數」，物理上無法再放大而不疊到下一格。姓名字數不多時兩組本來就會自然一樣大（同一 0.8cm 基準各自獨立算，沒縮就都是 0.8cm）；只有姓名擁擠時往生才會比陽上小，這種情況下**縮小陽上去「配合」擁擠的往生並不能解決問題，只是把好端端的一組也弄糟**
- **正解**：兩組完全獨立計算，不要跨組取交集。姓名不多時自然一致（滿足「一樣大」的常見情境）；姓名擁擠時只讓需要縮的那組自己縮，不牽連另一組
- **要點**：遇到「兩個獨立算安全值的分組，客戶要求視覺一致」時，先用真實的、會讓其中一組被迫收斂的資料實際產出檢視，不要只用理想化的短資料驗證就假設「取交集」是安全的萬用解——那看似公平的作法在真實資料上可能是犧牲了原本沒問題的一方
- **真實案例**：[printing-reports.md](blueprints/printing-reports.md)「文牒兩項客戶回饋修正」段（含撤回 `Harmonize` 的完整過程）；回歸測試 `Text_DeadAndLivingFontSizes_MatchWhenNeitherNeedsShrinking` + `Text_DeadNameShrinks_WithoutDraggingDownLivingName`

### 「這張表沒有這個欄位」→ 把欄位從 model 整條移除，日後回加是跨 4 層的改動（2026-08-14）
- **症狀**：客訴「資料卡列印 右邊的列印沒有印到堂號」。第一直覺是座標跑掉或被別的欄位蓋住——實際上**整條管線根本沒有這個欄位**：`DataCardModel`／`DataCardData`／`ReportModelBuilders.DataCard`／`QuestPdfReportRenderer.RenderDataCard` 四層都沒有 `HallName`，renderer 自然沒有任何一行畫它
- **根因**：2026-07-03 用 `debugOverlay` 疊樣板照片量測，判定「資料卡實際印刷紙張沒有堂號欄」，於是**把欄位從 model 整條移除**（當時還特別在註解與 doc 強調「不是保留欄位只是不畫」）。這個判定在 2026-08-14 被使用者推翻
- **為什麼「移除」比「保留但不畫」貴**：移除當下省下的是幾行資料傳遞；回加時要動 Application model + Infra DTO + builder + renderer 轉接 + 繪製共 5 處，還要重新決定版面。**更糟的是症狀會誤導人**——「沒印到」看起來是渲染問題，查的人會先去比對座標、疊圖、量墨跡，繞一大圈才發現資料根本沒進來
- **正解**：依樣板量測判定某欄位「這張表不印」時，**保留欄位在 model 裡、只是 renderer 不畫**，並在 renderer 留一行註解說明為何不畫。資料傳遞的成本近乎零，換到的是「日後改主意只要動 renderer 一處」以及「查問題時一眼看得出資料有進來」
- **同型風險**：`WorshipCardModel`（普桌資料卡）目前同樣沒有 `HallName`。若日後客訴「普桌資料卡沒印堂號」，根因會是同一個
- **真實案例**：[printing-reports.md](blueprints/printing-reports.md)「資料卡補印堂號」；回歸鎖 `DataCardHallNameTests`（鎖 builder 真的帶得到）+ `DataCard_HallName_*`（鎖版面）

### 薦牌實體對位：座標跟 RDLC 1:1 吻合、PDF 本身無重疊，客戶仍反映列印歪（**✅ 已結案，2026-07-04 使用者確認 OK**）
- **症狀**：客戶提供 `reference/薦牌問題.pdf`（手寫註記照片）反映薦牌實際列印紙條插入蓮花瓶牌位座後，文字位置對不準——跑到視窗外、蓋到雕花邊框；跟 [[往生字級被拖累]] 那條（`reference/文牒問題.pdf`）同一個蔡家測試資料，但薦牌（[TabletRenderer](../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)）跟文牒（TextRenderer）是不同 renderer、不同物理列印品
- **已排除的可能性**：
  1. **座標搬移手誤**：逐行比對 `TabletRenderer.cs` vs 原始 `tmpTablet.rdlc` XML，所有 Top/Left 值 1:1 吻合（含 Rectangle 巢狀換算）
  2. **PDF 內部排版錯誤**：用同一場景（2 亡 3 陽，`tmpTabletTwo` 變體）實際跑 `TabletRenderer` 轉圖檢視，文字不重疊、不超出 11.5×25.4cm 頁面邊界
  3. **薦牌那輪「開頭全形空格漏算列數」的疊字 bug**（見上方「姓名中間空格」條）：`VerticalText.GroupFontPt` 是薦牌/文牒共用的 helper，該修正已經套用，薦牌不會重蹈覆轍
- **推論**：問題出在「RDLC 當年校準的牌位座實體尺寸」與「客戶現有牌位座」不一致（供應商換過牌位座樣式、或原始校準本來就有落差），屬於**紙條 vs 牌位座視窗的實體對位問題**，不是排版邏輯錯誤——這種問題**無法只靠看 PDF 校正**，原本判斷需要拿實體牌位座量測
- **✅ 已做的診斷工具**：`TabletRenderer.Render(data, debugGrid: true)` 疊一層桃紅色 1cm 刻度格線（`DrawCalibrationGrid`，不進生產列印路徑，預設 `false`）。回歸鎖：`Tablet_DebugGrid_ForRealComplaintScenario_DumpsCalibrationPdf`
- **✅ 2026-07-03 用樣板照片量測、修正了其中一個確定的 bug**：新增的 `debugOverlay` 開發用檢視工具（見 [printing-reports.md](blueprints/printing-reports.md)）疊上 `reference/template/薦牌.jpg`（200 DPI 實體樣板掃描照）後，用像素分析精確量出雕花窗框內緣座標（Y: 6.2294cm ~ 16.0782cm）。發現 Base/UnderscoreOne/UnderscoreTwo 變體主欄（One，無第 6 位搭配時）原本的可用高度 `deadFull=11.0331cm`（RDLC 抽出值，從 top=7.5825 算到 18.6156cm）比窗框內緣底部**多出約 2.5cm**——14 字以上長名字觸發縮字後仍會被印到窗框外，這是可以直接從量測值反推、不需要實體猜測的**真實 porting 落差**（不是「牌位座供應商換款式」那種無法從資料反推的物理問題）。已改為量測值 `deadFull=8.4957`（`TabletRenderer.DrawDeadNames` default 分支），回歸鎖 `Tablet_Base_LongDeadName_StaysWithinMeasuredWindow`
- **✅ 2026-07-05 亡者欄位改用「故／靈位」字符中心線動態置中，取代固定座標微調**：使用者反映「薦牌亡者的列印沒有很正」。第一輪用 `debugOverlay` 疊圖逐一實測發現 Two 變體（`DeadNameTwo Left=4.2`）跟 Base 變體（`DeadNameThree/Five Left=4.0`）都壓到窗框邊緣（Base 更嚴重，直接印到邊框外），先用固定值 `Left=4.34`／`4.25` 修正。使用者接著給出更完整、有原則的規則：**以樣板紙預印的「故」「靈位」兩組靜態字的字符中心線為排版基準**——1 位亡者完全置中在中心線、2 位分居中心線左右、3+ 位沿用 2×3 矩陣但中間欄置中在中心線。量出中心線 `X=5.685cm`（「故」bounding box 中心 5.6769cm 與「靈位」中心 5.696cm 幾乎重合，且跟窗框幾何中心 5.677cm 互相印證），並把這條線疊回**無渲染文字的原始樣板照片**核對，精確貫穿兩組字的視覺中心。**關鍵改法**：位置改成「先算 `GroupFontPt` 共用字級，再用字級動態算置中座標」，取代「不管字級縮多小、位置都是編譯期固定常數」的舊做法——這樣縮字後置中點不會偏移，字級縮小時欄位間距也自動變寬，一併解決了 Base 變體先前「只能剛好清邊框」的取捨疑慮。回歸見 `Tablet_OneDeadName_DumpsCenteredOverlay`、`Tablet_DebugGrid_ForRealComplaintScenario_DumpsCalibrationPdf`、`Tablet_Base_ThreeDeadNames_DumpsThreeColumnOverlay`
- **⚠️ 2026-07-05 猜錯「置中」的方向，多繞了一輪**：使用者驗收後指出「只有一位時，亡者位置沒在故靈位正中間」，第一次改法猜成「Y 座標也要置中」——把文字區塊整體垂直置中在「故」下緣～「靈」上緣的空隙裡（`Top = 故下緣 + (空隙高度 − 文字高度) / 2`）。使用者立刻糾正：**「還是不對，要在故的正下方」**——原意其實是「水平方向在故／靈位共用的中心線上」，垂直方向應該**緊接在故正下方**，不是漂浮在故跟靈位中間的空白處。改回 `Top = 故下緣量測值 7.5946`（等於保留原本貼著故下緣起排的邏輯，只補上水平置中；跟改版前的舊值 `7.5825` 幾乎相同）。`GroupFontPt` 的 avail 收緊到「故～靈位空隙 5.8674cm − 0.1 安全邊界」這項改動沒有被推翻，繼續保留（避免長名字縮字上限超出「靈」字上緣）。
- **要點**：使用者說「在 A／B 中間」時，不要預設是「A、B 之間空隙的正中央」（2D 完全置中）——很可能是「跟 A／B 共用的某條軸線對齊」（這裡是水平中心線），另一個維度另有更明確的錨點（這裡是「緊接在 A 正下方」）。不確定哪種意思時，與其自行猜一個「聽起來更完整」的版本（2D 置中聽起來比「靠一邊」更像「置中」），不如先用疊圖產出目前的理解、請使用者一次確認，省掉來回猜測的成本。
- **✅ 結案（2026-07-04）**：使用者確認薦牌目前列印結果 OK——「樣板照片是否 100% 對應客戶實際牌位座」的最後疑慮由實際驗收解除。`debugGrid` / `debugOverlay` 工具保留，日後換牌位座樣式或再有對位客訴時沿用同一套「疊圖量測 → 修正 → 實體驗收」流程
- **要點**：牌位座 / 印章位 / 任何「紙本插入實體外殼」的列印品，座標正確 ≠ 對位正確；PDF 頁面邊界只保證「我們畫的東西彼此不重疊、不超出紙張」，保證不了「紙張放進外殼後，畫的東西落在外殼開窗範圍內」——**有實體樣板照片可量測時，可以先修正「量測後仍明顯超出邊界」這種高把握的落差，但最終仍要有一次實機測試收斂**，不能只憑照片就宣告解決（本案最終即由使用者實際驗收才結案）

### QuestPDF `page.Content()` 內的座標會被 `page.Margin(...)` 硬裁切，`page.Background()` 才是「整張紙」座標系（2026-07-05）
- **症狀**：`debugOverlay` 開發工具在 `TabletTemplate.OneOne`（上下各 2cm Page Margin 的特例變體）疊圖時，樣板照片只填滿內容區（21.5cm），上下各留一截明顯空白——使用者反映「template 變比較小，上下也跟右有留白」，兩次都不滿意「已經改用量測值/這是 QuestPDF 限制」的解釋，要求「參考三位亡者（無 margin 變體）的疊圖方式再確認」
- **踩過的坑**：想把疊圖用負值 `TranslateY(-2cm)` 往上位移、蓋滿整張紙（含 margin 區域），但這是在 `page.Content().Layers(...)` 底下操作——**QuestPDF 的 `page.Content()` 座標系統會被 `page.Margin(...)` 硬裁切，超出內容區邊界的內容（即使用負值位移試圖畫到 margin 區域）會整層直接消失**，不是縮小或警告，是完全不渲染。用「疊圖版 PDF 位元組數 vs 不疊圖版」比對可以抓到這種「整層被裁掉」的靜默失敗（兩者位元組數完全相同）
- **正解**：QuestPDF 另外提供 `page.Background(...)`，是畫在「整張實體紙」的座標系統，**不受 `page.Content()` 的 Margin 影響**。把疊圖從 `page.Content()` 內的 `Layer` 移到 `page.Background().Image(...).FitUnproportionally()`，`Margin` 區域也能正常顯示。副作用：`page.Content()` 裡原本的 `layers.PrimaryLayer().Background("#FFFFFF")` 白底會蓋掉 `page.Background()` 疊的圖，`debugOverlay=true` 時要改用 `Colors.Transparent`（仍要保留 `PrimaryLayer()` 呼叫本身，用來維持 `Layers` 容器的尺寸）
- **要點**：遇到「這是第三方套件的技術限制、改不了」這種結論時要小心——很可能只是「我試的這條路走不通」，不代表沒有其他路徑。這次的訊號是「同一個套件裡，沒有 Margin 的變體疊圖完全正常」——如果真的是套件的硬限制，理論上不管有沒有 Margin 都會遇到同樣問題；只有「有 Margin 的那個變體」出問題，代表問題出在 Margin 這個變因本身，值得針對這個變因再查一次 API，而不是直接放棄
- **後續追加（同日）：QuestPDF 的 Margin 裁切行為依「元素類型」而定，不是統一規則**：疊圖修好後，使用者馬上發現 OneOne 變體的 Number／陽上／亡者三處文字 Y 軸位置都不對——因為這三處分別跟「沒有 Margin」的其他變體（TwoOne/UnderscoreOne/OneTwo/One）共用同一個座標常數，只有 OneOne 有 2cm Margin，導致印出來的實體位置比其他變體多低 2cm。這個錯位其實從一開始就存在，只是被舊版疊圖工具（只顯示裁切後的內容區）巧合遮住，蓋滿整張紙後才第一次真正被看見。修法：三處都改成 `content-Y = 原始值 - (OneOne ? 2.0 : 0.0)`。**原本擔心負值 Y 會像先前的 Image 疊圖一樣被整層裁掉，但實測文字（`Text` fluent API）完全不會被裁**——同一個 `page.Content()` 座標系統，`Image` 疊圖踩到裁切、`Text` 卻沒事。**要點**：不要把「A 元素在 page.Content() 裡超出 Margin 會被裁」這個觀察，直接類推到「所有元素都會被裁」；不同 fluent API（`Image` vs `Text`）對超出邊界內容的處理可能不一樣，換元素類型時要重新實測，不能只憑同一頁學到的規則。

### QuestPDF `Image`：位移為負、或容器超出頁面 → **整張圖靜默消失**（不是裁切）（2026-07-28）
- **症狀**：收據郵寄封面新增樣板疊圖（客戶實印信封回掃），PDF 位元組數明顯變大（38KB → 211KB）、測試也過，但 200DPI 回掃頁面上**完全沒有樣板**，只有文字墨跡
- **兩個各自都足以讓整張圖消失的條件**（本次同時踩到）：
  1. `TranslateY(-0.10cm)`（回掃圖原點算出來在頁面上緣外 0.1cm）→ 不是只裁掉那 0.1cm，是**整張不畫**
  2. `.Width(21.18cm)` 超出 A4 頁寬 21cm（回掃圖比頁面寬）→ 同樣**整張不畫**
- **判斷陷阱**：**不能**用「疊圖版 PDF 位元組數 > 不疊圖版」當作「圖畫出來了」的證據——圖片資源無論最後有沒有被渲染都會被嵌進 PDF。07-05 那條用位元組數比對抓「整層被裁」是因為當時整層都沒進檔案，這次不成立。**唯一可靠的驗證是把頁面 raster 出來量墨跡**（`pdftoppm -r 150` + 像素掃描）
- **正解**：把問題解在**資產端**而不是位移端——先把圖裁成「原點正好落在頁面 (0,0)、寬度不超過頁寬」的尺寸（本次裁上緣 7px＝0.10cm、右緣裁到 20.93cm），程式一律用正值位移與合法尺寸
- **要點**：QuestPDF 對 `Image` 的非法擺放（負位移／超出頁面）一律是**無警告、無例外、整張不渲染**；文字（`Text`）不會，見上一條。疊圖類工具改完座標一定要回掃確認圖真的在

### 全形 CJK 在「窄欄自動換行」會被 QuestPDF 靜默丟字（2026-05-29）
- **症狀**：薦牌直書姓名整欄消失（換成真標楷體後才出現；fallback PingFang 較窄時剛好沒事）
- **原因**：直書靠「欄寬≈字級 + 自動換行」達成一字一列；但全形標楷體字寬≈1em≈欄寬，QuestPDF 遇「單字（單一 CJK glyph）放不下可用寬度」會**靜默丟棄整段**（同 `.Height()` 裁字那條的水平版）
- **修正**：直書改**顯式每字一行**（`\n` 分隔）且**不要 `.Width()` 約束**；位置仍用 translate。共用工具 [`VerticalText`](../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs)（薦牌 + 文牒共用，普桌待補）
- **但完全移除高度約束 → 換成「姓名互相重疊」**：RDLC 次要姓名格 `CanGrow=true`，3 字名直書會溢出到下一格、與下一個姓名重疊
- **縮字策略：整組統一字級（`VerticalText.GroupFontPt`），不要逐格各縮**：
  - 第一版逐格 `FitFontPt`（每格各算各的）→ 同一張牌位**字有大有小**（主欄大、次要欄小），使用者不接受（舊系統是「同大小」）
  - 舊系統字級邏輯是**固定/統一**（薦牌 ParaFontSize：主名>7字→0.6 否則 0.8、3+亡固定0.6；陽上依變體；文牒固定 0.8），同類所有名字同大小
  - 正解：以舊字級為起點，算「每格能容字級 = 可用高/字數」，取**整組最小值**當統一字級套到全組 → **全組同大小**、最擠的也塞得下、不重疊；不需要時完全等於舊字級
- **每格「可用高」用 `VerticalText.Avail`**：次要格只在「正下方有名字」時才以**列距**為界（薦牌往生 1.8639 / 陽上 1.43785；文牒往生 2.06375 / 陽上 1.98436cm），下方空 → 整欄高（不限）。主欄一律整欄高
- **要點**：直書五件事 — (1) 不約束寬度（免水平丟字）(2) 顯式換行（穩定一字一列）(3) **整組統一字級**（不逐格縮，免大小不一）(4) 縮字級不壓行高（5) 可用高用列距且下方空則不限
- **遺留**：Worship（普桌）陽上姓名尚未套用此修正 → 目前不顯示（見 [printing-reports.md](blueprints/printing-reports.md) remaining）；薦牌/文牒 Base 版面僅 5 亡+5 陽格（第 6 名不印，與舊系統一致）

### 姓名中間空格：兩個 helper 語意刻意相反，勿「統一」（2026-06-02）
- **背景**：使用者會在姓名中間刻意輸入空格作**排版間隙**（如「王 大明」），要求列印時保留。`Trim()` 只去頭尾，中間空格進 DB（names 不經全形→半形轉換，半形/全形空格皆留存）
- **兩個 helper 對中間空格的處理刻意相反，各有正確理由，不可合併**：
  - `PrintTemplateSelector.RealCharCount`（**字級門檻**）→ **排除**空格（`char.IsWhiteSpace`）。理由：「> 7 字 → 0.6cm」是衡量**真實姓名長度**，間隙不該讓字級誤縮。**刻意偏離 legacy**（舊 `SignupForm.cs:1179/1203` 用 `Trim().Length` 會計入中間空格）
  - `VerticalText.GroupFontPt` / `Stack`（**直書渲染**）→ **計入**空格。理由：`Stack` 把每個空格渲染成**一整列空白**，`GroupFontPt` 的列數必須與之一致；若少算列數 → 字級沒縮 → Stack 多渲染的列溢出、**蓋到下一格（疊字）**
- **⚠️ 子雷：`GroupFontPt` 算列數必須用 `name.Length`，不可用 `Trim().Length`（2026-06-02 修正）**
  - `Stack` 逐字一列、**完全不 trim**（開頭/結尾/中間空格都渲染成列）；`GroupFontPt` 一度用 `name.Trim().Length`，對**開頭/結尾全形空格**（U+3000，常用來「把名字往下推」作排版縮排）會少算一列 → 字級沒縮 → 溢出蓋下一格
  - **真實案例**：signup `543EA33D-3DFB-472B-8DCF-C8663792F12D` 的 `DeadNameTwo="　蔡炎城"`（開頭 U+3000）渲染 4 列、但 `Trim().Length=3` → 0.6cm 沒縮 → 2.4cm > 列距 1.8639cm → 蓋到下方「蔡貴仁」。改 `name.Length` 後縮到 0.466cm、剛好塞進列距、不蓋
  - **render 路徑不 trim**：`SignupReportContext.Extract` 直接回傳 `s.DeadNames`（不 trim），故 DB 裡的開頭空格會原樣進渲染 → `GroupFontPt` 也必須照原樣算列
- **⚠️ 寫入端也不可 trim 姓名開頭/結尾（2026-06-02 決策，前後端共 5 處）**
  - 原本各層都 `s.Trim()` 會把「開頭全形空格」這種**刻意排版**剝掉 → 舊資料經新系統編輯儲存後，下推排版就遺失
  - 改為**不 trim**、僅純空白（`IsNullOrWhiteSpace` / `s.trim()` falsy）→ null（與 `IsPresent` 一致；長度上限改用實際儲存值驗證）。**這也是刻意偏離 legacy**（舊 `SignupForm.cs:218-232` save 前 `.Trim()`）
  - **已改 5 處**：後端 `CreateSignupHandler` / `UpdateSignupHandler` 的 `NormalizeNames`、`BelieverWriteValidator.NormalizeNames`；前端 `signup-edit-form.component.ts` / `believer-edit-form.component.ts` 的 `livingNames/deadNames .map`
  - **教訓**：「不 trim」必須**前後端一起改**——任一層先 trim 就救不回。新增任何「姓名輸入→儲存」路徑時都要套同一條（純空白才 null，否則原樣）
- **陷阱**：有人日後「順手把兩處統一成同一個字數函式」就會重新引入 bug —— 統一用「排除空格」→ 疊字；統一用「計入空格做門檻」→ 字級誤縮。已用測試鎖住三種語意（`PrintTemplateSelectorTests` 空格 case + `RendererSmokeTests.GroupFontPt_counts_middle_space_as_a_row` / `GroupFontPt_counts_leading_fullwidth_space_as_a_row` / `StackVertical "陳 明"`）
- **要點**：「字數」在本系統有兩個語意 —— **真實姓名長度**（門檻用，排除空格）vs **渲染列數**（排版用，含所有空格、不 trim、須等於 `Stack` 列數）；勿混用

### 移植 GDI+ 文字排版到 SkiaSharp：行高公式不可照搬（2026-05-29）
- **症狀**：文牒垂直地址「字黏在一起」（移植自舊 `Library.cs` 的逐字往下堆疊）
- **原因**：舊 GDI+ 用 `MeasureString(c).Height − 9` 當每字步進；GDI+ MeasureString.Height **膨脹**（含 line gap/padding，≈1.4–1.5× 字級），減 9 後仍 > 字面。SkiaSharp 的 `Descent−Ascent` 已是**緊湊行高**（25px 字 → 25.6px），照搬「−9」變 16.6px < 字面 23px → 重疊
- **修正**：步進改用**字型行高本身**（`Descent−Ascent`，不再 −9/−10）
- **要點**：跨繪圖引擎移植排版時，magic number（如 −9）通常綁定原引擎的度量定義，不能直接搬；改用語意等價的度量（行高、advance）重算

### 部署機字型 bundling（標楷體 / TW-Kai / DFKai-SB）（2026-05-29）
- **症狀**：QuestPDF **與** SkiaSharp **都**需要標楷體（BiauKai）；部署機（Windows / Electron sidecar）若沒裝，文字與垂直地址會 fallback 成錯誤字型
- **修正**：部署機必須 bundle TW-Kai 或 DFKai-SB（或標楷體）；`ReportFonts` 啟動解析字型檔路徑並註冊進 QuestPDF，候選含 Windows `kaiu.ttf` / macOS BiauKai.ttc / Linux TW-Kai，可用環境變數 `CEREMONY_KAI_FONT` 覆寫
- **⚠️ QuestPDF 與 SkiaSharp 是兩條獨立的字型解析路徑**：`ReportFonts` 把字型註冊進 QuestPDF 的 `FontManager`，**救不到** SkiaSharp 的 `SKTypeface.FromFamilyName("BiauKai")`（後者查 OS 家族名，macOS 叫「標楷體-繁」找不到 → `SKTypeface.Default` 無中文 → 文牒垂直地址整排 **tofu 方框**）。SkiaSharp 路徑必須改用 `SKTypeface.FromFile(ReportFonts.ResolvedPath)` 載**同一個字型檔**（見 `SkiaImageHelpers.LoadKaiTypeface`）
- **要點**：兩條繪圖路徑都吃字型，但**各自解析**；打包時確認字型檔存在，且兩邊都用「檔案路徑」載入而非靠 OS 家族名

### worship2.png 以 EmbeddedResource 內嵌（2026-05-29）
- **要點**：普桌背景 `worship2.png` copy 到 `Ceremony.Infrastructure/Reporting/Assets/worship2.png` 設為 `EmbeddedResource`，runtime 載一次當底層繪製（Top 0.26141 Left 0.42 W 20.04729 H 28.88438 cm，FitProportional）；不要依賴外部檔路徑，避免部署遺漏

### DB 備份路徑屬「SQL Server 主機」而非 API 執行機（2026-05-29）
- **症狀**：呼叫備份回 500 `Cannot open backup device 'D:\Backup\/2026….bak'. Operating system error 5 (Access is denied)`，路徑出現混用分隔符 `\/`。
- **根因 1（分隔符）**：`Path.Combine(directory, fileName)` 用的是「API 執行機」的分隔符。API 跑在 macOS/Linux、但 `Backup:Directory` 是 Windows 風格（`D:\Backup\`）時，Path.Combine 會接出 `D:\Backup\/file`。
  - **修正**：改用 `SqlBackupService.JoinForSqlServer()` — 目錄含 `\` → 用 `\`（Windows），否則用 `/`（Unix）；以 **SQL Server 主機**的風格組路徑。
- **根因 2（目錄建立）**：舊 code `Directory.CreateDirectory("D:\\Backup\\")` 在 macOS 會建出一個**名稱含反斜線的垃圾資料夾** `src/Ceremony.Api/D:\Backup\`，而該反斜線目錄名會讓 MSBuild 的 `**/*.resx` glob 列舉失敗 → 整個 Api 專案 build 噴 `MSB3552 Resource file "**/*.resx" cannot be found`（`dotnet build slnx` 有時用快取看不出來）。
  - **修正**：`Directory.CreateDirectory` 改 best-effort（try/catch）。sidecar 架構下 SQL Server 與 API 常不同機（DB 在容器 / 遠端），備份目錄屬於 DB 主機檔案系統，由 DBA 預建並授權 SQL Server 服務帳號，API 端不該硬建。
  - **善後**：若已誤建，刪除 `find src -type d -name 'D:*' -exec rm -rf {} +`。
- **dev 設定**：dev DB 是 `(local)` Docker Linux MSSQL → 無 `D:\`；`appsettings.Development.json` 的 `Backup:Directory` 設為容器可寫的 `/var/opt/mssql/data/`。prod Windows 才用 `D:\Backup\` 或 UNC。
- **size 回報**：`.bak` 落在 DB 主機，API 不同機時 `File.Exists` 看不到 → `sizeBytes` 改 fallback 查 `msdb.dbo.backupset.backup_size`（File 可見時仍以實檔大小優先）。

### 清交易紀錄檔必須依 recovery model（2026-05-29）
- **重點**：`clearLog=true` 清交易紀錄檔不能「只 `DBCC SHRINKFILE`」。在 **FULL / BULK_LOGGED** recovery model 下，log 未截斷前 shrink 不會釋放空間 → 必須先 `BACKUP LOG`（正確截斷、保留 `.trn`）再 shrink。**SIMPLE** 才可只 `CHECKPOINT` + shrink。
- **不可**用 `BACKUP LOG ... TO DISK = N'NUL'` 丟棄式截斷：會**破壞還原鏈**（等同舊 `TRUNCATE_ONLY`，DBA 反模式）。本實作在完整備份成功後才清，且 FULL 保留 `.trn` 以續鏈。
- 由 `SqlBackupService.BuildClearLog(recoveryModel, logName, dbName, dir, now)` 純函式產 SQL（已單元測試 SIMPLE/FULL/BULK_LOGGED + 分隔符 + 跳脫）。清 log 失敗以 try/catch 吞掉、回 `logCleared=false`+`logClearError`，**不讓已成功的備份連帶失敗**。

### 報表「編號欄」字串格式各報表不同（2026-06-02 交叉稽核修正）
- **踩雷**：新版 `SignupReportContext.Extract` 一律組成 `{NumberTitle}-{號}`（連字號）給 5 種報表共用。但舊 `SignupForm.btnPrint_Click`（SignupForm.cs:488-637）每種報表格式**都不一樣**：
  - **資料卡 datacard**：`NumberTitle + "." + 號`（點分隔，例 `光明燈.123`）
  - **收據 receipt**：**只印號碼、無 NumberTitle**（例 `123`）← 新版錯加了 title
  - **薦牌 tablet / 文牒 text**：`SignupType==2（寺方）→ 只印 NumberTitle`，否則 `NumberTitle+號`（無分隔，例 `寺` 或 `光明燈123`）← 新版漏掉 type==2 特例
  - **普桌 worship**：`NumberTitle + 號`（無分隔，例 `普123`）
- **連字號全錯**：沒有任何一種報表用 `-`。**修正**：`SignupReportContext` 改 per-type 方法（`DataCardNumber`/`ReceiptNumber`/`TabletTextNumber`/`WorshipNumber`），`ReportModelBuilders` 各自取用；新增 `ReportNumberFormatTests` 9 case 鎖住。
- **教訓**：「編號」這種看似單純的欄位，舊系統在不同列印路徑有**刻意的格式差異**（尤其寺方只印 title），抽共用 helper 時不可一刀切。

### SignupLog 預設排序是 DESC（最新在前），不是 ASC（2026-06-02）
- **踩雷**：`SignupLogRepository` 用 `ORDER BY Createdate ASC`（最舊在前），但舊 `SignupLogForm.LoadSignupLog`（:41）是 `OrderByDescending(Createdate)`（最新在前）→ 操作員看到的歷程順序跟舊系統**完全相反**。前端 `signup-logs-page` 不 re-sort，直接照收到順序顯示，差異直接呈現給使用者。
- **修正**：改 `ORDER BY Createdate DESC`。doc（get-signup-logs.md / signup-log-form.md）同步。

### 地址 city→area 連動下拉要每個表單都接（2026-06-02）
- **踩雷**：報名表單（signup-edit-form）做了城市→區域 cascade，但**信眾表單（believer-edit-form）漏接**，仍是「郵遞區號 ID」數字輸入框 → 操作員得知道 FK 整數才能填。交叉稽核才發現。
- **修正**：把 signup 表單的 `onCityChange`/`applyAddress`/`refreshZipcode`/`onSameMailAddressChange` 移植到 believer 表單；form 內 zipcodeId 以**字串**持有、submit 轉 number（`BelieverUpsertRequest` 契約不變）。
- **教訓**：同類 UI 模式（地址、名單、避4 顯示）在多個 CRUD 表單要逐一確認都接上，別假設「報名做了信眾就有」。

### Electron 包裝 / Sidecar（2026-06-02）

- **`get-port` v7+ 是 ESM-only，CJS Electron main `require` 會炸**：改用 node `net` 自寫 `findFreePort()`（[sidecar.ts](../frontend/electron/sidecar.ts)）。一般凡是 sindresorhus 系列新版多半轉純 ESM，CJS main 引用前先確認。
- **`environment.apiBaseUrl` 必須在 `bootstrapApplication` 之前覆寫**：各 `*.api.ts` 用 `private readonly base = ${environment.apiBaseUrl}/...` 在 **DI 建構時**讀取 → 只要在 bootstrap 前 mutate 那個 mutable const 就生效；bootstrap 後才改則已建構的 service 抓不到。sidecar 動態 port 經 `?apiBase=` query 傳入（[src/main.ts](../frontend/src/main.ts)）。
- **Angular `ng build` 預設 `<base href="/">`，file:// 載入會 404**：Electron 打包用 `ng build --base-href ./`（package.json `build:renderer`），否則 `index.html` 的絕對路徑資源在 `file://` 下找不到。搭配既有 `withHashLocation()` 路由。
- **CanActivate guard 內 `await` 後不能再 `inject()`**：injection context 在第一個 await 後失效 → 必須先 `const router = inject(Router)` 再 await（[electron-ready.guard.ts](../frontend/src/app/core/platform/electron-ready.guard.ts)）。
- **sidecar renderer 從 `file://` 載入 → fetch 的 Origin header 多為字串 `"null"`**：後端 CORS 要明確 allow `null` 與 `file://`（Electron 啟動時注入 `Cors__AllowedOrigins__0=null` / `__1=file://`），否則 API 全被 CORS 擋。
- **framework-dependent .NET 10 sidecar 需 client 裝 .NET 10 ASP.NET Core Runtime**：不是 self-contained，缺 runtime spawn 會 ENOENT/啟動失敗 → 開機 prereq 偵測（`dotnet --list-runtimes` 找 `Microsoft.AspNetCore.App 10.*`）先擋；SkiaSharp 列印另需 VC++ Redistributable（registry 偵測）。
- **備份 `.bak` 在「DB 主機」檔案系統，client API process 不一定讀得到**：下載 endpoint 需 `Backup:Directory` 對 API process 可讀；prod sidecar 走 **UNC 共用**，dev docker 容器內路徑讀不到 → 404（已知限制，非 bug）。
- **大 `.bak`（~100MB+）下載別在 renderer 抓 blob**：Electron 走 main `net` 串流寫檔（[download.ts](../frontend/electron/download.ts)）；只有瀏覽器 fallback 才用 blob + `<a download>`。
- **`backend/global.json` 把 SDK pin 在 `10.0.103`，但打包機常只有 `10.0.102`**：`dotnet publish` 會先印 `A compatible .NET SDK was not found / Requested SDK version: 10.0.103` 警告，靠 rollForward 仍能完成（易誤判為失敗）。修法：把 version 降到實際安裝版本，或加 `"rollForward": "latestFeature"` 明確允許。
- **Windows 打包別直接跑 `npm run dist`**：該 script 是 bash 寫法（`bash ../backend/publish.sh`、`CEREMONY_RENDERER_URL=...` 前綴），Windows 原生殼會炸。改分步：`npm install` → `pwsh backend/publish.ps1` → `npm run electron:build` → `npx electron-builder --win`。產物在 `frontend/release/`。
- **`EnableCompressionInSingleFile` 不能配 framework-dependent**：publish.ps1/.sh 是 `--self-contained false`（framework-dependent）+ `PublishSingleFile=true`。新 SDK（10.0.300）對 `EnableCompressionInSingleFile=true` 直接報 `NETSDK1176: Compression in a single file bundle is only supported when publishing a self-contained application`（舊 SDK 只警告）。修法：移除該旗標（壓縮本來就只對 self-contained 有效）。**CI 跑得到的 SDK 比本機新時最易踩**。
- **CI `npm ci` EUSAGE（lock 不同步）**：`package-lock.json` 與 `package.json` 對不上（如 `@emnapi/*` transitive 版本漂移）→ `npm ci` 直接 fail（比 `npm install` 嚴格）。修法：本機 `npm install --package-lock-only` 重新同步後 commit。手動編輯/部分整理 lock 容易留不一致。
- **NSIS 安裝資料夾名 = `productName`（中文）**：要固定英文資料夾又不改 productName，用 `nsis.include` 指向自訂 `.nsh`，在 `!macro preInit` 用 `WriteRegExpandStr ... InstallLocation "$PROGRAMFILES64\Ceremony"`（HKLM+HKCU、SetRegView 64+32 都寫）。改 productName 會連帶改 app/捷徑/開始功能表名，通常不是你要的。
- **出廠連線種子 `frontend/build/default-config.json` 沒放就沒效**：首次啟動會退回 `/setup`（非錯誤，是 fallback）。打包前要先從 `default-config.example.json` 複製並填真實連線；它已 gitignore（含 sa 密碼，**絕不入 repo**），所以 clone 出來的 repo 一定缺，需手動建。種子只放連線，`jwtKey` 由 `writeConfig` 每機自動產生（別寫進種子）。
- **安裝檔內含明文 sa 密碼**：出廠預寫連線後，`resources/default-config.json` 在 installer 內可被解出 → 安裝檔限內部交付勿外流（取捨見 [security.md](design/security.md)）。
- **🔴 出廠種子每次啟動覆寫 config.json ⇒ 種子沒有的欄位＝每次開機被清掉（2026-08-11）**：`bootstrap()` 舊寫法是 `writeConfig({ ...seed, jwtKey: config?.jwtKey })`——**整包換掉、只手動撿回 `jwtKey`**。種子只有連線五欄，於是 `printFormPreselect`（自動選紙）與 `apiPort` 這種**只存在於本機**的欄位，每次重開程式都回到預設值。現場症狀是「關掉的開關自己變回開」：同一天的診斷紀錄裡連著三行 `form-preselect-toggled {"enabled":false}`，中間夾著 `skipped-disabled` 的列印——關掉當次確實有效，重開就沒了，使用者只好再關一次。**教訓：只要一個檔案有「權威來源覆寫」與「使用者本機偏好」兩種欄位混住，覆寫就必須是 per-key merge，不能整包 assign。** 修法：[frontend/electron/config-merge.ts](../frontend/electron/config-merge.ts) `mergeConfig(prev, incoming)`——`undefined` ＝這份來源沒有意見 → 保留既有值；種子有寫的照樣覆蓋（保住「改種子立即生效」）。`/setup` 的 `saveConfigAndConnect` 走同一條。回歸鎖 `electron-config-merge.spec.ts`。診斷招：這類「設定自己跑掉」先問**是不是重開之後**——所以同時補了 `app-start` 一行 log（紀錄本來看不出重開）。
- **🔴 spawn single-file sidecar 一定要設 `cwd`，否則 appsettings.json 不載入**：ASP.NET Core single-file exe 的 ContentRoot 取自**工作目錄**（不是 exe 路徑）。`sidecar.ts` 若 `spawn(exe, …)` 不帶 `cwd`，ContentRoot 會變成 Electron 的 cwd（如 repo root / 安裝目錄）→ 找不到同層 `appsettings.json` → `Backup:Directory`、`Cors`、`Jwt:Issuer/Audience` 等全為 null。實際後果：**「資料備份」回 500 `BACKUP_NOT_CONFIGURED: Backup:Directory 未設定`**（連 backdoor 登入仍可，因 `SuperAdminEnabled` 有 code 預設值，故易被誤判成只有備份壞）。修法：`spawn` 帶 `cwd = path.dirname(exe)`（packaged = `resources/api`）。診斷招：看 API 啟動 log 的 `Content root path:` 是否指向 exe 所在資料夾。
- **「立即備份」直接寫 `Backup:Directory`（D:\Backup），不跳選資料夾**：寺方為同機部署（程式裝在 DB 主機上），.bak 由 SQL Server 寫本機 D:\Backup 即可，使用者不需選位置（2026-06-02 決策，撤回先前「先選位置再備份」）。`D:\Backup` 須存在且 SQL Server 服務帳號（`NT Service\MSSQLSERVER`）可寫，否則 BACKUP DATABASE 即時失敗（`Cannot open backup device … Operating system error 3/5`）。dev 機可 `icacls "D:\Backup" /grant "NT Service\MSSQLSERVER:(OI)(CI)M"`。`electron/download.ts` 的下載另存仍保留為備用能力（UI 未掛）。
- **安裝包是 x64-only，裝到 32 位元 Windows 會報「不是正確的 Win32 應用程式」**：`electron-builder.yml` `win.target.arch` 只有 `[x64]`，後端 sidecar 也只 publish `win-x64`；32 位元 OS 的載入器連 PE header 都解不了，這訊息是 Windows 對「執行檔架構不合」的通用錯誤，**與檔案有沒有正確複製、有沒有跑正式 NSIS 安裝檔無關**。**2026-07-01 決策**：暫不建 x86（32 位元）版安裝包（工程量不小：後端要多一條 `win-x86` publish、electron-builder 要加 `ia32` target、還要另外準備 32 位元版 ASP.NET Core Runtime / VC++ Redistributable 安裝檔，且 SkiaSharp/QuestPDF 原生庫是否有 win-x86 版尚未確認）；先擱置，改建議該 client 換 64 位元機器（32 位元 Windows 已停產多年，.NET 10 對 x86 支援也弱）。

- **預繳配號的計數器一律 `nextNo = 固定號 + 1`（含往回設）— 刻意對齊舊系統的邊界 bug**：舊 `LoadPrepayForm` 每處理一個固定編號後一律把計數器設為 `固定號 + 1`（[LoadPrepayForm.cs:132/136](../reference/old/Ceremony/LoadPrepayForm.cs#L132)）。當固定號**小於**當前計數器（僅在「目標年/法會已有既存資料 `MAX(Number)>0`、且該固定信眾的固定號落在既存範圍內」才發生）時，舊系統會把計數器「往回設」，理論上可能把既存編號重新當成 gap 配給非固定信眾 → 產生重號。這是舊系統的 latent bug，但**正常年初對空法會載入（`MAX=0`）不會觸發**，且新舊輸出在該常見情境完全一致。`PrepayNumberAllocator` **刻意保留 `nextNo = n + 1`（不用 `Math.Max`）** 以完全對齊舊輸出（回歸鎖 `PrepayNumberAllocatorTests.LegacyBackwardSet_*`）。若未來要「修掉」這個 latent bug，需與業務確認能否偏離舊行為，屆時改回 `Math.Max` 並更新該測試。
- **「插入並順移」順移既有列可用單句 set-based UPDATE，因為 `(Year,Cat,Type,Number)` 無 unique index**：`SignupRepository.InsertWithShiftAsync` 用 `UPDATE dbo.Signups SET Number = Number + 1 WHERE ... AND Number >= @N` 一句把插入點其後全部往上推。因為 DB 層**沒有** `(Year,CeremonyCategoryID,SignupType,Number)` 唯一索引（見 [database-design.md](design/database-design.md)），set-based UPDATE 不會撞唯一約束、不需「由大到小逐列移」。**但**若未來替該組合加了 unique index，這句會在更新中途撞唯一鍵——屆時要改成由大到小逐列 UPDATE 或 `SET Number = -Number` 兩階段。並發安全靠同交易的 `sp_getapplock`（resource `signup-number:{year}:{cat}:{type}`，**與預繳載入共用命名空間**）+ `UPDLOCK/HOLDLOCK`。插入模式**刻意不做編號重複檢查**（插入位置本就佔用，那正是要順移的對象）。
- **預繳載入的並行安全靠 UPDLOCK/HOLDLOCK + `sp_getapplock`，不是靠 idempotency**：idempotency（比對已存在 BelieverID）只擋「同信眾重複建立」，擋不了「兩個並發載入配到同一個 Number」。真正防重號的是把「讀 `MAX(Number) WITH (UPDLOCK, HOLDLOCK)` → 配號 → insert」收在**單一 transaction**（範圍鎖持有到 commit，連一般報名的並發插入也擋），外加 `sp_getapplock` 序列化同組載入。若把讀 MAX 移出交易或拿掉鎖 hint，並發下就會重號——[PrepayRepository.InsertPrepayBatchAsync](../backend/src/Ceremony.Infrastructure/Repositories/PrepayRepository.cs) 早期版本曾犯此錯（讀 MAX 在交易外、與 insert 分離），已修正。

## 反模式速查

| 反模式 | 為什麼不好 | 替代做法 |
|---|---|---|
| 在 doc 內寫「請呼叫 X agent」 | agent 改名要改一堆 | 只在 frontmatter `related_agents` 維護 |
| `get-port` 進 CJS Electron main | ESM-only，require 會炸 | 用 node `net` 自寫 findFreePort |
| bootstrap 後才改 apiBaseUrl | api service 已建構抓不到 | bootstrap 前 mutate environment |
| Electron 打包忘了 `--base-href ./` | file:// 絕對路徑資源 404 | build:renderer 帶 `--base-href ./` |
| CLAUDE.md 塞滿細節 | 吃 context 預算 | 細節分散到 docs/，本檔只放索引 |
| blueprint 一寫完就放著 | 文件腐化 | 變更時更新 `last_updated` 與 `status` |
| 改 code 不更新 doc | 設計與實作脫節 | 依「文件同步規則」對照影響面 |
| variant button `:hover` 只設 filter | `.btn:hover` 搶走 background → 失明 | `:hover` 三件套：bg / border / color 全寫，filter 是輔助 |
