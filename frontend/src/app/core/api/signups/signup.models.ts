export interface SignupListItem {
  id: string;
  year: number;
  ceremonyCategoryId: string;
  ceremonyTitle: string | null;
  signupType: number;
  numberTitle: string | null;
  number: number | null;
  fee: number | null;
  employee: string | null;
  // per-signup 員工類型數值（2026-07-21）：1=非員工 2=大殿 3=地藏殿；employee 為對應顯示字串
  employeeType: number | null;
  believerId: string | null;
  name: string | null;
  hallName: string | null;
  phone: string | null;
  isFixedNumber: boolean;
  livingNames: (string | null)[];
  deadNames: (string | null)[];
  mailCity: string | null;
  mailZone: string | null;
  mailZipcode: string | null;
  mailAddress: string | null;
  textCity: string | null;
  textZone: string | null;
  textZipcode: string | null;
  textAddress: string | null;
  prepayYear: number | null;
  prepayCeremonyCategoryId: string | null;
  prepayCeremonyTitle: string | null;
  remark: string | null;
  adminName: string | null;
  createDate: string | null;
}

export interface SignupListResponse {
  items: SignupListItem[];
  /**
   * 符合條件的**真總數**，只在 `page === 1` 有值；續載的後續批次為 null（後端刻意不重算）。
   * 所以 `page > 1` 時要忽略這個欄位，不要拿 null 蓋掉畫面上已經定住的筆數。
   */
  total: number | null;
  page: number;
  pageSize: number;
}

export interface SignupSearchQuery {
  year?: number | null;
  isScope?: boolean;
  ceremonyCategoryId?: string | null;
  signupType?: number | null;
  /** 編號區間；只給一端＝該端當起也當迄（只查那一筆編號），兩端皆空＝不過濾。 */
  numberStart?: number | null;
  numberEnd?: number | null;
  searchKey?: string | null;
  scopeName?: boolean;
  scopeLivingName?: boolean;
  scopeDeadName?: boolean;
  scopePhone?: boolean;
  scopeRemark?: boolean;
  isFixedNumber?: boolean;
  /** 1-based。省略＝第一批。 */
  page?: number;
  /** 省略＝後端預設 200；超過 500 由後端 clamp。 */
  pageSize?: number;
  /** 整組排序反向（Year/CeremonySort/NumberTitle/Number/SignupID 全部 DESC）＝「新的在前」。 */
  sortDesc?: boolean;
}

export interface CreateSignupRequest {
  year: number;
  ceremonyCategoryId: string;
  signupType: number;
  believerId: string;
  name: string;
  mailAddress: string;
  keepNumber?: boolean;
  customNumber?: number | null;
  fee?: number | null;
  phone?: string | null;
  // per-signup 覆寫欄（2026-07-21）：報名自持堂號/員工類型/固定編號，後端寫 Signups 自有欄、不回寫 Believer
  /**
   * 堂號。空字串＝**明確清空**（後端存 `''`，SignupView 的 COALESCE 取到空字串→顯示空白）；
   * null/未給＝這筆沒有自己的堂號，顯示時回退信眾主檔。表單一律送前者，見 signup-edit-form。
   */
  hallName?: string | null;
  employeeType?: number | null;
  isFixedNumber?: boolean | null;
  mailZipcodeId?: number | null;
  textZipcodeId?: number | null;
  textAddress?: string | null;
  livingNames?: (string | null)[];
  deadNames?: (string | null)[];
  remark?: string | null;
  prepayYear?: number | null;
  prepayCeremonyCategoryId?: string | null;
}

/** 重複報名警示項：某信眾在同一 (year, ceremonyCategoryId) 既有的報名（忽略 signupType）。 */
export interface SignupDuplicateItem {
  signupId: string;
  signupType: number;
  numberTitle: string | null;
  number: number | null;
  name: string | null;
}

export interface SignupDuplicateListResponse {
  items: SignupDuplicateItem[];
  total: number;
}

export interface SignupLogItem {
  id: string;
  signupId: string;
  year: number;
  ceremonyCategoryTitle: string | null;
  signupType: number;
  numberTitle: string | null;
  number: number | null;
  hallName: string | null;
  name: string | null;
  phone: string | null;
  fee: number | null;
  livingNames: (string | null)[];
  deadNames: (string | null)[];
  mailCity: string | null;
  mailZone: string | null;
  mailAddress: string | null;
  textCity: string | null;
  textZone: string | null;
  textAddress: string | null;
  remark: string | null;
  prepayYear: number | null;
  prepayCeremonyCategoryTitle: string | null;
  admin: string | null;
  createDate: string | null;
}

export interface SignupLogListResponse {
  items: SignupLogItem[];
  total: number;
}
