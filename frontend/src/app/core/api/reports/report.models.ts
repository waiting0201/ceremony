import type { SignupSearchQuery } from '../signups/signup.models';

/**
 * 報表類型。普桌有兩種紙（v2.7.3）：`worshipa4` 是 A4 全尺寸（給驅動「4 合 1」批次印再裁），
 * `worship` 是 10.5×15cm 單張。兩者同一份排版，只差紙張與縮放——
 * 半張版再交給 4 合 1 會被縮兩次（葫蘆只剩 1/4 大），所以必須讓使用者選。
 */
export type SingleReportType =
  | 'datacard'
  | 'receipt'
  | 'tablet'
  | 'text'
  | 'worship'
  | 'worshipa4'
  | 'worshipcard';

export interface BatchReportRequest {
  reportType: SingleReportType;
  numberStart?: number | null;
  numberEnd?: number | null;
  year?: number | null;
  yearGte?: boolean;
  ceremonyCategoryId?: string | null;
  signupType?: number | null;
  /** 勾選任意幾筆（不論編號是否連續）只印這幾筆；有給值時優先於 numberStart/numberEnd。 */
  signupIds?: string[] | null;
  /**
   * 「選取符合條件的全部 N 筆」：送搜尋條件、由後端重查（2026-08-31）。
   *
   * 報名搜尋改成捲到底續載之後，前端手上只有已載入的批次，湊不出完整的 id 集合；
   * 而且 id 陣列本來就有 SQL 2100 參數上限。優先序低於 signupIds、高於編號區間。
   */
  searchQuery?: SignupSearchQuery | null;
}

export interface ReportPdf {
  blob: Blob;
  fileName: string;
  signupCount?: number;
}

/** POST /reports/batch/jobs 的回應：job 已建立，總筆數在此就是確定值。 */
export interface BatchJobCreated {
  jobId: string;
  total: number;
  fileName: string;
  reportType: SingleReportType;
}

export type BatchJobStatus = 'running' | 'completed' | 'failed' | 'canceled';

/** GET /reports/batch/jobs/{id} 的回應。 */
export interface BatchJobState {
  jobId: string;
  status: BatchJobStatus;
  total: number;
  completed: number;
  fileName: string;
  errorCode?: string;
  message?: string;
}
