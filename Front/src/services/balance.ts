import { request } from '@umijs/max';

export interface BalanceRequest {
  monthFrom: string;          // "2026.09"
  monthTo: string;            // "2026.11"
  supplierCodes: number[] | null;  // null = все
  calculationDate?: string;
}

export interface BalanceRow {
  supplierCode: number;
  supplierName: string;
  contractCode: number;
  month: string;
  debtStart: number;
  shipmentFact: number;
  shipmentForecast: number;
  shipmentTotal: number;
  paymentForecast: number;
  debtEnd: number;
}

export interface BalanceResult {
  monthFrom: string;
  monthTo: string;
  calculationDate: string;
  rows: BalanceRow[];
}

export interface SupplierOption {
  id: number;
  supplierCode: number;
  supplierName: string;
}

export async function getSupplierBalance(data: BalanceRequest): Promise<BalanceResult> {
  return request('/api/Forecast/SupplierBalance', { method: 'POST', data });
}

export async function getSuppliers(): Promise<SupplierOption[]>  {
  //console.log(request('/api/Forecast/Suppliers'));  
  return request('/api/Forecast/Suppliers');
}


export async function exportBalanceToExcel(data: BalanceRequest): Promise<Blob> {
  return request('/api/Forecast/ExportBalanceToExcel', {
    method: 'POST',
    data,
    responseType: 'blob',
  });
}

export interface CombinedExportRequest {
  calculationStartDate: string;
  supplierCode: number;
  contractCode: number;
  monthFrom: string;
  monthTo: string;
  supplierCodes: number[] | null;
}

export async function exportCombinedToExcel(data: CombinedExportRequest): Promise<Blob> {
  return request('/api/Forecast/ExportCombinedToExcel', {
    method: 'POST',
    data,
    responseType: 'blob',
  });
}

// export async function getSuppliers(): Promise<SupplierOption[]> {
//   console.log(request('/api/Forecast/Suppliers'))
//   return request('/api/Forecast/Suppliers');
// }