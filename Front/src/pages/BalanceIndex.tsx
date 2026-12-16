import React, { useState, useEffect } from 'react';
import {
  Card, Form, DatePicker, Select, Button, Table, Row, Col,
  Statistic, Spin, message, Tag, Space, Switch,
  Typography,
} from 'antd';
import { FileSearchOutlined, DownloadOutlined, ArrowLeftOutlined } from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import dayjs, { Dayjs } from 'dayjs';
import {
  getSupplierBalance, getSuppliers,
  BalanceResult, BalanceRow, SupplierOption,
} from '@/services/balance';
import styles from './index.less';
import { history } from '@umijs/max';
const { Title, Text } = Typography;

const fmt = (v: number) => v.toLocaleString('ru-RU');

const BalancePage: React.FC = () => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<BalanceResult | null>(null);
  const [suppliers, setSuppliers] = useState<SupplierOption[]>([]);
  const [selectAll, setSelectAll] = useState(true);
  const [showForecastSplit, setShowForecastSplit] = useState(false);

  useEffect(() => {
    //console.log(suppliers);
    getSuppliers().then(setSuppliers).catch(() => {});
    
  }, []);

  const handleCalculate = async (values: any) => {
    setLoading(true);
    setResult(null);
    try {
      const data = await getSupplierBalance({
        monthFrom: values.monthFrom.format('YYYY.MM'),
        monthTo: values.monthTo.format('YYYY.MM'),
        supplierCodes: selectAll ? null : values.supplierCodes,
      });
      console.log(data)
      setResult(data);
      message.success('Отчёт сформирован');
    } catch {
      message.error('Ошибка формирования отчёта');
    } finally {
      setLoading(false);
    }
  };

  const columns: ColumnsType<BalanceRow> = [
    {
      title: 'Поставщик',
      dataIndex: 'supplierName',
      key: 'supplierName',
      width: 180,
      fixed: 'left',
      render: (v, r) => (
        <span><strong>{v}</strong><br /><small style={{ color: '#999' }}>{r.supplierCode}</small></span>
      ),
      filters: result ? [...new Set(result.rows.map(r => r.supplierCode))].map(c => ({
        text: String(c), value: c,
      })) : [],
      onFilter: (v, r) => r.supplierCode === v,
    },
    { title: 'Договор', dataIndex: 'contractCode', key: 'contractCode', width: 100 },
    {
      title: 'Месяц',
      dataIndex: 'month',
      key: 'month',
      width: 100,
      render: (v: string) => {
        const [y, m] = v.split('.');
        return <Tag color="blue">{m}.{y}</Tag>;
      },
    },
    {
      title: 'Долг на начало',
      dataIndex: 'debtStart',
      key: 'debtStart',
      width: 150,
      align: 'right',
      render: fmt,
    },
    ...(showForecastSplit
      ? [
          { title: 'Отгрузка факт', dataIndex: 'shipmentFact', key: 'shipmentFact', width: 140, align: 'right' as const, render: fmt },
          { title: 'Отгрузка прогноз', dataIndex: 'shipmentForecast', key: 'shipmentForecast', width: 150, align: 'right' as const, render: fmt },
        ]
      : []),
    {
      title: 'Отгрузка за месяц',
      dataIndex: 'shipmentTotal',
      key: 'shipmentTotal',
      width: 160,
      align: 'right',
      render: (v: number) => <strong>{fmt(v)}</strong>,
    },
    {
      title: 'Прогноз оплат',
      dataIndex: 'paymentForecast',
      key: 'paymentForecast',
      width: 150,
      align: 'right',
      render: (v: number) => <span style={{ color: '#3f8600' }}>{fmt(v)}</span>,
    },
    {
      title: 'Долг на конец',
      dataIndex: 'debtEnd',
      key: 'debtEnd',
      width: 150,
      align: 'right',
      render: (v: number) => (
        <span style={{ fontWeight: 700, color: v > 0 ? '#cf1322' : '#3f8600' }}>{fmt(v)}</span>
      ),
    },
  ];

  return (
    <div className={styles.container}>
      {/* ─── Шапка страницы ─── */}
      <div className={styles.header}>        
        <div>
          <Title level={3} style={{ margin: 0, color: '#fff' }}>
            <FileSearchOutlined /> Баланс поставщика
          </Title>
          <Text style={{ color: 'rgba(255,255,255,0.75)' }}>
            Просмотр и редактирование справочников и данных учёта
          </Text>
        </div>
        <button
          className={styles.backButton}
          onClick={() => history.push('/ForecastingCircust')}
        >
          <ArrowLeftOutlined /> Вернуться к расчёту
        </button>
      </div>

      {/* ─── Фильтры ─── */}
      <Card className={styles.filterCard}>
        <Form form={form} layout="inline" onFinish={handleCalculate}
          initialValues={{
            monthFrom: dayjs(),
            monthTo: dayjs().add(2, 'month'),
          }}>

          <Form.Item name="monthFrom" label="Месяц с"
            rules={[{ required: true, message: 'Выберите месяц' }]}>
            <DatePicker picker="month" format="MM.YYYY" />
          </Form.Item>

          <Form.Item name="monthTo" label="Месяц по"
            rules={[{ required: true, message: 'Выберите месяц' }]}>
            <DatePicker picker="month" format="MM.YYYY" />
          </Form.Item>

          <Form.Item label="Поставщики">
            <Space>
              <Switch checked={selectAll} onChange={setSelectAll}
                checkedChildren="Все" unCheckedChildren="Выбор" />
              {!selectAll && (
                <Form.Item name="supplierCodes" noStyle
                  rules={[{ required: true, message: 'Выберите поставщиков' }]}>
                  <Select mode="multiple" style={{ minWidth: 280 }}
                    placeholder="Выберите поставщиков"
                    maxTagCount="responsive"
                    options={
                      suppliers.map(s => ({
                      label: `${s.suppilerCode} — ${s.suppilerName} ${console.log(suppliers)}`,
                      value: s.suppilerCode,
                    }))
                  }
                  />
                </Form.Item>
              )}
            </Space>
          </Form.Item>

          <Form.Item>
            <Button type="primary" htmlType="submit" loading={loading}
              icon={<FileSearchOutlined />}>
              Сформировать
            </Button>
          </Form.Item>
        </Form>
      </Card>

      {/* ─── Настройка вида ─── */}
      {result && (
        <Card size="small" style={{ margin: '0 40px 16px', borderRadius: 10 }}>
          <Space>
            <span>Детализация отгрузок (факт / прогноз):</span>
            <Switch checked={showForecastSplit} onChange={setShowForecastSplit} />
          </Space>
        </Card>
      )}

      {/* ─── Результат ─── */}
      {loading && (
        <div className={styles.loading}><Spin size="large" tip="Формируется отчёт..." /></div>
      )}

      {result && !loading && (
        <Card className={styles.tableCard}>
          <Table
            columns={columns}
            dataSource={result.rows}
            rowKey={r => `${r.supplierCode}-${r.contractCode}-${r.month}`}
            pagination={{ pageSize: 20, showSizeChanger: true }}
            scroll={{ x: 'max-content' }}
            size="middle"
            summary={(pageData) => {
              const t = (fn: (r: BalanceRow) => number) => pageData.reduce((s, r) => s + fn(r), 0);
              return (
                <Table.Summary.Row>
                  <Table.Summary.Cell index={0} colSpan={3}><strong>Итого по странице</strong></Table.Summary.Cell>
                  <Table.Summary.Cell index={3} align="right"><strong>{fmt(t(r => r.debtStart))}</strong></Table.Summary.Cell>
                  {showForecastSplit && (<>
                    <Table.Summary.Cell index={4} align="right"><strong>{fmt(t(r => r.shipmentFact))}</strong></Table.Summary.Cell>
                    <Table.Summary.Cell index={5} align="right"><strong>{fmt(t(r => r.shipmentForecast))}</strong></Table.Summary.Cell>
                  </>)}
                  <Table.Summary.Cell index={showForecastSplit ? 6 : 4} align="right"><strong>{fmt(t(r => r.shipmentTotal))}</strong></Table.Summary.Cell>
                  <Table.Summary.Cell index={showForecastSplit ? 7 : 5} align="right"><strong>{fmt(t(r => r.paymentForecast))}</strong></Table.Summary.Cell>
                  <Table.Summary.Cell index={showForecastSplit ? 8 : 6} align="right"><strong>{fmt(t(r => r.debtEnd))}</strong></Table.Summary.Cell>
                </Table.Summary.Row>
              );
            }}
          />
        </Card>
      )}
    </div>
  );
};

export default BalancePage;