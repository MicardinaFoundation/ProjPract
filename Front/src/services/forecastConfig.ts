import type { FormInstance } from 'antd';

export interface FieldConfig {
  name: string;
  label: string;
  type: 'number' | 'text' | 'date' | 'percent' | 'month';
  required?: boolean;
  width?: number;
  editable?: boolean; // можно ли редактировать в форме
}

export interface EntityConfig {
  key: string;
  title: string;
  icon: string;
  apiEntity: string;         // имя для API (Suppliers, Contracts...)
  importApi?: string;        // имя эндпоинта импорта (если есть)
  canImport: boolean;
  description: string;
  fields: FieldConfig[];
}

export const ENTITIES: EntityConfig[] = [
  {
    key: 'suppliers',
    title: 'Поставщики',
    icon: '🏭',
    apiEntity: 'Supplier',
    importApi: 'ImportSuppliers',
    canImport: true,
    description: 'Справочник поставщиков. Импортируется из внешней системы.',
    fields: [
      { name: 'suppilerCode', label: 'Код поставщика', type: 'number', required: true, width: 150 },
      { name: 'suppilerName', label: 'Название поставщика', type: 'text', required: true, width: 300 },
    ],
  },
  {
    key: 'contracts',
    title: 'Договоры (M)',
    icon: '📄',
    apiEntity: 'Contract',
    canImport: false,
    description: 'Договоры с поставщиками. Заносятся вручную.',
    fields: [
      { name: 'suppilerCode', label: 'Код поставщика', type: 'number', required: true, width: 140 },
      { name: 'contractCode', label: 'Внутренний номер', type: 'number', required: true, width: 150 },
      { name: 'externalNumber', label: 'Внешний номер', type: 'text', required: true, width: 150 },
      { name: 'contractDate', label: 'Дата договора', type: 'date', required: true, width: 140 },
    ],
  },
  {
    key: 'contractTerms',
    title: 'Условия договоров (M)',
    icon: '⚙️',
    apiEntity: 'ContractTerm',
    canImport: false,
    description: 'Отсрочки платежа по месяцам размещения заказов.',
    fields: [
      { name: 'contractCode', label: 'Внутренний номер договора', type: 'number', required: true, width: 200 },
      { name: 'orderYearMonth', label: 'Год.Месяц заказа', type: 'month', required: true, width: 160 },
      { name: 'paymentDelayDays', label: 'Дней отсрочки', type: 'number', required: true, width: 140 },
    ],
  },
  {
    key: 'shipmentShares',
    title: 'Доли отгрузки (M)',
    icon: '📊',
    apiEntity: 'ShipmentShare',
    canImport: false,
    description: 'Доли отгрузки заказов по месяцам (из статистики).',
    fields: [
      { name: 'suppilerCode', label: 'Код поставщика', type: 'number', required: true, width: 150 },
      { name: 'shareMouth0', label: 'Месяц заказа, %', type: 'percent', required: true, width: 140 },
      { name: 'shareMouth1', label: 'Месяц +1, %', type: 'percent', required: true, width: 140 },
      { name: 'shareMouth2', label: 'Месяц +2, %', type: 'percent', required: true, width: 140 },
    ],
  },
  {
    key: 'debts',
    title: 'Задолженности',
    icon: '💰',
    apiEntity: 'SupplierDebt',
    importApi: 'ImportSupplierDebts',
    canImport: true,
    description: 'Долг перед поставщиками на дату. Импорт из внешней системы.',
    fields: [
      { name: 'suppilerCode', label: 'Код поставщика', type: 'number', required: true, width: 140 },
      { name: 'contractCode', label: 'Код договора', type: 'number', required: true, width: 130 },
      { name: 'debtDate', label: 'Дата', type: 'date', required: true, width: 130 },
      { name: 'debtAmount', label: 'Сумма долга, ₽', type: 'number', required: true, width: 160 },
    ],
  },
  {
    key: 'shipments',
    title: 'Отгрузки (факт)',
    icon: '🚚',
    apiEntity: 'ActualShipment',
    importApi: 'ImportActualShipments',
    canImport: true,
    description: 'Фактические отгрузки от поставщиков. Импорт из внешней системы.',
    fields: [
      { name: 'suppilerCode', label: 'Код поставщика', type: 'number', required: true, width: 130 },
      { name: 'contractCode', label: 'Код договора', type: 'number', required: true, width: 120 },
      { name: 'orderNumber', label: 'Номер заказа', type: 'number', required: true, width: 140 },
      { name: 'shipmentDocNumber', label: 'Номер документа', type: 'number', required: true, width: 140 },
      { name: 'shipmentDate', label: 'Дата отгрузки', type: 'date', required: true, width: 130 },
      { name: 'shipmentAmount', label: 'Сумма, ₽', type: 'number', required: true, width: 150 },
    ],
  },
  // {
  //   key: 'payments',
  //   title: 'Оплаты',
  //   icon: '💳',
  //   apiEntity: 'PaymentToSupplier',
  //   importApi: 'ImportPayments',
  //   canImport: true,
  //   description: 'Фактические оплаты поставщикам. Импорт из внешней системы.',
  //   fields: [
  //     { name: 'supplierCode', label: 'Код поставщика', type: 'number', required: true, width: 150 },
  //     { name: 'contractCode', label: 'Код договора', type: 'number', required: true, width: 140 },
  //     { name: 'paymentDate', label: 'Дата оплаты', type: 'date', required: true, width: 140 },
  //     { name: 'paymentAmount', label: 'Сумма оплаты, ₽', type: 'number', required: true, width: 170 },
  //   ],
  // },
  {
    key: 'orders',
    title: 'Заказы поставщикам',
    icon: '📦',
    apiEntity: 'OrderToSupplier',
    importApi: 'ImportOrders',
    canImport: true,
    description: 'Размещённые заказы поставщикам. Импорт из внешней системы.',
    fields: [
      { name: 'suppilerCode', label: 'Код поставщика', type: 'number', required: true, width: 130 },
      { name: 'contractCode', label: 'Код договора', type: 'number', required: true, width: 120 },
      { name: 'orderNumber', label: 'Номер заказа', type: 'number', required: true, width: 140 },
      { name: 'orderYearMonth', label: 'Год.Месяц', type: 'month', required: true, width: 130 },
      { name: 'orderAmount', label: 'Сумма заказа, ₽', type: 'number', required: true, width: 160 },
    ],
  },
];