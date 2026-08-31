export interface BelieverListItem {
  id: string;
  employeeType: number;
  employeeTypeTitle: string;
  hallName: string | null;
  name: string;
  phone: string | null;
  isFixedNumber: boolean;
  mailZipcodeId: number | null;
  mailCity: string | null;
  mailArea: string | null;
  mailAddress: string | null;
  textZipcodeId: number | null;
  textCity: string | null;
  textArea: string | null;
  textAddress: string | null;
  livingNames: (string | null)[];
  deadNames: (string | null)[];
}

export interface BelieverListResponse {
  items: BelieverListItem[];
  /** 真總數，只在 `page === 1` 有值；續載的後續批次為 null（後端刻意不重算）。 */
  total: number | null;
  page: number;
  pageSize: number;
}

export interface BelieverSearchQuery {
  name?: string | null;
  phone?: string | null;
  hallName?: string | null;
  livingName?: string | null;
  deadName?: string | null;
  /** 單一關鍵字：OR 比對姓名/電話/陽上 1-6/往生 1-6 共 14 欄（對齊舊 NewSignupForm txtQ）；與其餘條件 AND */
  searchKey?: string | null;
  /** 1-based。省略＝第一批。 */
  page?: number;
  /** 省略＝後端預設 200；超過 500 由後端 clamp。 */
  pageSize?: number;
}

export interface BelieverUpsertRequest {
  employeeType: number;
  name: string;
  mailAddress: string;
  hallName?: string | null;
  phone?: string | null;
  isFixedNumber?: boolean;
  mailZipcodeId?: number | null;
  textZipcodeId?: number | null;
  textAddress?: string | null;
  livingNames?: (string | null)[];
  deadNames?: (string | null)[];
}
