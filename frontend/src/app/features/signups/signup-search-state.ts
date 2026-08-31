import { Injectable, signal } from '@angular/core';
import type { SignupListItem } from '../../core/api/signups/signup.models';

export interface SignupSearchFormSnapshot {
  /** 「全部」模式：忽略以下所有條件顯示全部報名（條件值仍保留於本快照，取消勾選即還原）。 */
  isAll: boolean;
  year: number | null;
  isScope: boolean;
  ceremonyCategoryId: string;
  signupType: number;
  numberStart: number | null;
  numberEnd: number | null;
  isFixedNumber: boolean;
  searchKey: string;
  scopeName: boolean;
  scopeLivingName: boolean;
  scopeDeadName: boolean;
  scopePhone: boolean;
  scopeRemark: boolean;
}

/**
 * 跨路由的搜尋狀態快取（singleton）。
 * 離開 /signups（不論是 /signups/:id/edit、/signups/:id/logs，或切到其他功能）再回來時，
 * 由本服務還原上次的搜尋條件、檢視設定與結果，避免重打 API 也不用重設條件。
 *
 * 若使用者在 edit 頁完成修改/新增/刪除，會 set markStale()，
 * 列表頁下次 mount 偵測到 stale = true 會自動重查。
 *
 * 只活在記憶體（不落 localStorage）：關掉 App 重開即回到預設。
 */
@Injectable({ providedIn: 'root' })
export class SignupSearchState {
  readonly form = signal<SignupSearchFormSnapshot | null>(null);
  /** 「顯示完整表格」：欄位顯隱屬檢視設定、不在搜尋條件快照內，另存一格。 */
  readonly showAll = signal(false);
  /** **已載入**的批次（累積）。續載模式下這不一定是全部符合條件的列，見 hasMore。 */
  readonly results = signal<SignupListItem[]>([]);
  /** 符合條件的真總數（來自第一批）。與 results.length 的差就是「還沒捲到的」。 */
  readonly total = signal(0);
  /** 下一批要取的頁碼（1-based）。 */
  readonly nextPage = signal(1);
  /** 是否還有沒載入的批次。false 之後捲到底不再發請求。 */
  readonly hasMore = signal(false);
  readonly hasSearched = signal(false);
  readonly selectedIds = signal<ReadonlySet<string>>(new Set());
  readonly stale = signal(false);
  /** 進入「全部」模式前是否已搜尋過 → 取消勾選時決定要重查條件還是回到未搜尋的空狀態。 */
  readonly searchedBeforeAll = signal(false);

  markStale(): void {
    this.stale.set(true);
  }

  clearStale(): void {
    this.stale.set(false);
  }

  reset(): void {
    this.form.set(null);
    this.showAll.set(false);
    this.results.set([]);
    this.total.set(0);
    this.nextPage.set(1);
    this.hasMore.set(false);
    this.hasSearched.set(false);
    this.selectedIds.set(new Set());
    this.stale.set(false);
    this.searchedBeforeAll.set(false);
  }
}
