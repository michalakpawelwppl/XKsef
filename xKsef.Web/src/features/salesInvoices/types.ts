export type Basis = 'Net' | 'Gross';
export type Method = 'PerLineNet' | 'PerLineGross' | 'ByNetTotals' | 'ByGrossTotals';
export type DiscountKind = 'Percent' | 'Amount' | 'UnitAmount';
export interface Discount { kind: DiscountKind; value: string | null }
export interface Party { [key: string]: unknown; name: string | null; identifierKind: string; identifier: string | null; sourceContractorId?: string | null; identifierCountryCode?: string | null; address?: { countryCode: string; line1: string; line2?: string | null } | null }
export interface Line { [key: string]: unknown; id: string; description: string | null; unit: string | null; quantity: string | null; unitPrice: string | null; priceBasis: Basis; taxCode: string; discount: Discount | null; saleDate?: string | null }
export interface Rate { [key: string]: unknown; id: string; fromCurrency: string; toCurrency: string; rate: string; quotedUnits: string; source: string; rateDate: string | null }
export interface Draft { [key: string]: unknown; kind: string; currency: string; vatMethod: Method; numberSeriesId: string | null; plannedIssueDate: string | null; saleDate: string | null; saleDateMode?: string | null; salePeriod?: { from: string | null; to: string | null } | null; seller: Party | null; buyer: Party | null; lines: Line[]; exchangeRates: Rate[]; globalDiscount: Discount | null; globalDiscountBasis: Basis; details: { [key: string]: unknown; paymentMethod?: number | null; otherPaymentDescription?: string | null; paymentTerms?: { dueDate: string | null; [key: string]: unknown }[]; bankAccounts?: { number: string; [key: string]: unknown }[]; additionalDescriptions?: { lineId?: string | null; [key: string]: unknown }[] } }
export interface Action { action: string; allowed: boolean; reasons: string[] }
export interface Options { seller: Party; series: { id: string; name: string; isDefault: boolean }[]; currencies: string[]; taxCodes: string[]; allowedActions: Action[]; defaultTaxCode?: string | null; defaultTaxOrigin?: string | null; referenceCatalog?: import('../referenceData/ReferenceCatalogClient').ReferenceCatalog | null; defaultExemption?: import('../referenceData/VatSettingsClient').ExemptionBasis | null }
export interface Issue { path: string; code: string; message: string }
export interface Money { net: string | null; vat: string | null; gross: string | null; vatPln: string | null }
export interface LineResult extends Money { id: string }
export interface Group extends Money { taxCode: string }
export interface Calculation { calculationVersion: string; isComplete: boolean; resultsBeforeGlobalDiscount: boolean; totals: Money; lines: LineResult[]; taxSummaries: Group[]; issues: Issue[] }
export interface Invoice { resultsBeforeGlobalDiscount?: boolean; id: string; documentStatus: string; revision: number; version: string; draft: Draft; calculationVersion: string; calculationComplete: boolean; totals: Money; lineResults: LineResult[]; taxSummaries: Group[]; calculationIssues: Issue[]; missingData: Issue[]; allowedActions: Action[]; invoiceNumber: string | null }
