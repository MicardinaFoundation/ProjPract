import { request } from "@umijs/max";

export interface ForecastRequest{
    calculationStartDate: string;
    suppilerCode: number;
    contractCode: number;
}

export interface ActualPaymentItem {
    suppilerCode: number;
    contractCode: number;
    orderNumber: number;
    shipmentDocNumber: number;
    shipmentDate: string;
    shipmentAmount: number;
    paymentDateByTerms: string;
    forecastPaymentDate: string;
    paymentAmount: number;
    wasAdjusted: boolean;
}
export interface ForecastPaymentItem {
    suppilerCode: number;
    contractCode: number;
    orderNumber: number;
    forecastYearMonth: string;
    forecastShipmentDate: string;
    forecastShipmentAmount: number;
    forecastPaymentDate: string;
    paymentAmount: number;
}

export interface ForecastResult {
    calculationStartDate: string;
    suppilerCode: number;
    suppilerName: string;
    contractCode: number;
    debtOnStartDate: number;
    debtCalculated: number;
    debtDifference: number;
    actualPayments: ActualPaymentItem[];
    forecastPayments: ForecastPaymentItem[];
}
export interface PaymentSummaryItem {
    paymentDate: string;
    totalAmount: number;
}

//#region ТИПЫ ДАННЫХ
export interface Supplier {
  id: number;
  supplierCode: number;
  supplierName: string;
}

export interface Contract {
  id: number;
  supplierCode: number;
  contractInternalNumber: number;
  contractExternalNumber: string;
  contractDate: string;
}

export interface ContractTerm {
  id: number;
  contractInternalNumber: number;
  orderYearMonth: string;
  paymentDelayDays: number;
}

export interface SupplierDebt {
  id: number;
  supplierCode: number;
  contractCode: number;
  debtDate: string;
  debtAmount: number;
}

export interface ActualShipment {
  id: number;
  supplierCode: number;
  contractCode: number;
  orderNumber: number;
  shipmentDocNumber: number;
  shipmentDate: string;
  shipmentAmount: number;
}

export interface PaymentToSupplier {
  id: number;
  supplierCode: number;
  contractCode: number;
  paymentDate: string;
  paymentAmount: number;
}

export interface OrderToSupplier {
  id: number;
  supplierCode: number;
  contractCode: number;
  orderNumber: number;
  orderYearMonth: string;
  orderAmount: number;
}

export interface ShipmentShare {
  id: number;
  supplierCode: number;
  shareMonth0: number;
  shareMonth1: number;
  shareMonth2: number;
}
//#endregion

// ─── GET (просмотр) ───
export const getSuppliers = () => request('/api/Forecast/Suppliers');
export const getContracts = () => request('/api/Forecast/Contracts');
export const getContractTerms = () => request('/api/Forecast/ContractTerms');
export const getSupplierDebts = () => request('/api/Forecast/SupplierDebts');
export const getActualShipments = () => request('/api/Forecast/ActualShipments');
export const getPayments = () => request('/api/Forecast/Payments');
export const getOrders = () => request('/api/Forecast/Orders');
export const getShipmentShares = () => request('/api/Forecast/ShipmentShares');

// ─── POST / PUT / PATCH / DELETE (CRUD) ───
export const addItem = (entity: string, data: any) =>
  request(`/api/Forecast/${entity}`, { method: 'PUT', data });

export const editItem = (entity: string, data: any) =>
  request(`/api/Forecast/${entity}`, { method: 'PATCH', data });

export const deleteItem = (entity: string, id: number) =>
  request(`/api/Forecast/${entity}/${id}`, { method: 'DELETE' });

export const duplicateItem = (entity: string, id: number) =>
  request(`/api/Forecast/${entity}/${id}`, { method: 'PUT' });

// ─── Импорт из Excel ───
export const importExcel = (entity: string, file: File, clear: boolean) => {
  const formData = new FormData();
  formData.append('file', file);
  return request(`/api/Forecast/${entity}?clear=${clear}`, {
    method: 'POST',
    data: formData,
  });
};
// export const exportExcel = (entity: string, file: File, clear: boolean) => {
//   const formData = new FormData();
//   formData.append('file', file);
//   return request(`/api/Forecast/${entity}?clear=${clear}`, {
//     method: 'POST',
//     data: formData,
//   });
// };


/**
 * Произведение полного расчёта (фактический + прогнозный)
 */
export async function calculateForecast(data: ForecastRequest) : Promise<ForecastResult> {
    console.log(data)
    return request('/api/Forecast/CalculateAll', {
        method: 'POST',
        data
    });
}

/**
 * Произведение фактического расчёта
 */
export async function calculateActualPayments(data: ForecastRequest) : Promise<ActualPaymentItem> {
    return request('/api/Forecast/CalculateActual', {
        method: 'POST',
        data
    });
}

/**
 * Произведение прогнозного расчёта
 */
export async function calculateForecastPayments(data: ForecastRequest) : Promise<ForecastPaymentItem> {
    return request('/api/Forecast/CalculateForecast', {
        method: 'POST',
        data
    });
}

/**
 * Сводка платежей по датам
 */
export async function getPaymentSummaryByDate(data: ForecastRequest) : Promise<PaymentSummaryItem> {
    return request('/api/Forecast/PaymentSummaryByDate', {
        method: 'POST',
        data
    });
}
