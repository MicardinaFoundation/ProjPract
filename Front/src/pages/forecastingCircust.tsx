import { Button, Card, Col, DatePicker, Form, InputNumber, message, Row, Space, Spin, Statistic, Tabs, Tooltip } from 'antd';
import React, { Children, useState } from 'react';
import { history } from '@umijs/max';
import ActualPaymentsTable from '@/components/Forecast/ActualPaymentsTable';
import ForecastPaymentsTable from '@/components/Forecast/ForecastPaymentsTable';
import PaymentSummaryChart from '@/components/Forecast/PaymentsSummaryChart';
import { calculateForecast, ForecastRequest, ForecastResult } from '@/services/forecast';
import dayjs from "dayjs";
import { request } from "@umijs/max";
import { CalculatorOutlined, DownloadOutlined, FileExcelOutlined, FileSearchOutlined, SettingOutlined } from '@ant-design/icons';
import { exportCombinedToExcel } from '@/services/balance';
//import styles from './forecast.less';
const ForecastPage: React.FC = () => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<ForecastResult | null>(null);

  const handleCalculate = async (values: ForecastRequest) => {
    setLoading(true);
    setResult(null);
    console.log(values?.suppilerCode)
    try {
      const request: ForecastRequest = {
        calculationStartDate: values.calculationStartDate.format('YYYY-MM-DD'),
        suppilerCode: values.suppilerCode,
        contractCode: values.contractCode,
      };
      console.log(request)
      const data = await calculateForecast(request);
      setResult(data);
      message.success('Расчёт выполнен успешно');
    }
    catch (error) {
      message.error('Ошибка при выполнении расчёта');
      console.error(error);
    }
    finally {
      setLoading(false);
    }
  };
  const handleCombinedExport = async () => {
    const values = form.getFieldsValue();
    try {
      console.log(values.suppilerCode);
      const blob = await exportCombinedToExcel({
        calculationStartDate: values.calculationStartDate.format('YYYY-MM-DD'),
        suppilerCode: values.suppilerCode,
        contractCode: values.contractCode,
        monthFrom: values.calculationStartDate.format('YYYY.MM'),
        monthTo: values.calculationStartDate.add(2, 'month').format('YYYY.MM'),
        supplierCodes: [values.suppilerCode],
      });
      const url = window.URL.createObjectURL(new Blob([blob]));
      const link = document.createElement('a');
      link.href = url;
      link.download = `Прогноз_и_Баланс_${dayjs().format('YYYYMMDD_HHmmss')}.xlsx`;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(url);
      message.success('Комбинированный файл выгружен');
    } catch {
      message.error('Ошибка комбинированного экспорта');
    }
  };
  const handleExport = async () => {
    const values = form.getFieldsValue();

    try {
      const responce = await fetch('/api/Forecast/ExportToExcel', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          calculationStartDate: values.calculationStartDate.format('YYYY-MM-DD'),
          suppilerCode: values.suppilerCode,
          contractCode: values.contractCode,
        })
      });

      if (!responce.ok) throw new Error("Ошибка экспорта");

      const blob = await responce.blob();
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;

      const disposition = responce.headers.get('Content-Disposition');
      const fileName = disposition ? decodeURIComponent(disposition.split("filename*=UTF-8''")[1])
        : 'Прогноз_Платежей.xlsx';

      link.download = fileName;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(url);
      message.success('Файл успешно выгружен')
    } catch (error) {
      message.error("Ошибка при экспорте в Excel");
    }
  }
  const tabItems = result
    ? [
      {
        key: 'actual',
        label: 'Фактические отгрузки',
        children: <ActualPaymentsTable data={result.actualPayments} />
      },
      {
        key: 'forecast',
        label: 'Прогнозные отгрузки',
        children: <ForecastPaymentsTable data={result.forecastPayments} />
      },
      {
        key: 'summary',
        label: 'Сводка по датам',
        children: <PaymentSummaryChart result={result} />
      },
    ] : [];

  return (
    <>
      <Card
        title="Параметры расчёта"
        extra={
          <Space>
            <Button
              type='primary'
              ghost
              icon={<SettingOutlined />}
              onClick={() => history.push('/ForecastManager')}
            >
              Редактировать данные
            </Button>
            <Button type='dashed' icon={<FileSearchOutlined />} onClick={() => history.push('/balance')}>
              Балансы поставщика (-ов)
            </Button>
          </Space>
        }>
        <Form
          form={form}
          layout="inline"
          onFinish={handleCalculate}
          initialValues={{
            calculationStartDate: dayjs(),
            suppilerCode: 10001,
            contractCode: 245,
          }}
        >
          <Form.Item
            name="calculationStartDate"
            label="Дата начала расчёта"
            rules={[{ required: true, message: 'Выберите дату' }]}
          >
            <DatePicker format="DD.MM.YYYY" />
          </Form.Item>

          <Form.Item
            name="suppilerCode"
            label="Код поставщика"
            rules={[{ required: true, message: 'Введите код' }]}
          >
            <InputNumber style={{ width: 150 }} />
          </Form.Item>

          <Form.Item
            name="contractCode"
            label="Код договора"
            rules={[{ required: true, message: 'Введите код' }]}
          >
            <InputNumber style={{ width: 150 }} />
          </Form.Item>
          <Space>
            <Form.Item>
              <Button
                type="primary"
                htmlType="submit"
                loading={loading}
                icon={<CalculatorOutlined />}
              >
                Рассчитать
              </Button>
            </Form.Item>
            <Form.Item>
              <Button
                type="primary"
                onClick={handleExport}
                icon={<DownloadOutlined />}
                disabled={!result}
                title={!result ? 'Сначала выполните расчёт' : ''}
              >
                Export in *xlsx
              </Button>
            </Form.Item>
            <Form.Item>
              <Tooltip title="Прогноз + Баланс в одном файле">
                <Button
                  icon={<FileExcelOutlined />}
                  onClick={handleCombinedExport}
                  disabled={!result}
                >
                  Полный отчёт
                </Button>
              </Tooltip>
            </Form.Item>
          </Space>
        </Form>
      </Card>


      {result && (
        <Row gutter={16} /* className={styles.statsRow} */>
          <Col span={6}>
            <Card>
              <Statistic
                title="Название поставщика"
                value={result.suppilerName}
              />
            </Card>
          </Col>
          <Col span={6}>
            <Card>
              <Statistic
                title="Долг на дату начала расчёта"
                value={result.debtOnStartDate}
                precision={0}
                suffix="₽"
              />
            </Card>
          </Col>
          <Col span={6}>
            <Card>
              <Statistic
                title="Рассчитанный долг"
                value={result.debtCalculated}
                precision={0}
                suffix="₽"
              />
            </Card>
          </Col>
          <Col span={6}>
            <Card>
              <Statistic
                title="Отклонение"
                value={result.debtDifference}
                precision={0}
                suffix="₽"
                valueStyle={{
                  color: result.debtDifference === 0 ? '#3f8600' : '#cf1322',
                }}
              />
            </Card>
          </Col>
        </Row>
      )}

      {/* ─── Таблицы результатов ─── */}
      {loading ? (
        <div /* className={styles.loadingWrapper} */>
          <Spin size="large" tip="Выполняется расчёт..." />
        </div>
      ) : (
        result && (
          <Card /* className={styles.resultCard} */>
            <Tabs items={tabItems} />
          </Card>
        )
      )}
    </>
  )
}

export default ForecastPage;