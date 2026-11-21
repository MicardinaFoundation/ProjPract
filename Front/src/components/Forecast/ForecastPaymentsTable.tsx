import Table, { ColumnsType } from "antd/es/table";
import React, { useMemo, useState } from "react";
import { ForecastPaymentItem } from "@/services/forecast";
import dayjs from "dayjs";
import { Select, Space, Tag, Tooltip } from "antd";

interface Props {
    data: ForecastPaymentItem[];
}

const ForecastPaymentsTable: React.FC<Props> = ({data}) => {

    const [filterMonth, setFilterMonth] = useState<string | null>(null);
    const [filterOrder, setFilterOrder] = useState<number[]>([]);

    const month = [...new Set(data.map((r) => r.forecastYearMonth))].sort();
    const months = useMemo(
      () => {
        return [...new Set(data.map((r) => r.forecastYearMonth))].sort()
        
      },
      [data]
    )
    const orders = useMemo(
      () => {
        return [...new Set(data.map((r) => r.orderNumber))].sort()
      },
      [data]
    )
    //const orders = [...new Set(data.map((r) => r.orderNumber))].sort();

    // const filteredData = filterMonth
    // ? data.filter((r) => {
    //     const matchMonth = filterMonth ? r.forecastYearMonth === filters.month : true;
    //     const matchOrder = filterOrder ? r.orderNumber === filters.order : true;

    //     return matchMonth && matchOrder;
    // })
    // : data;
    // const filteredData = data.filter((r) => {
    //     const matchMonth = !filters.month || r.forecastYearMonth === filters.month;
    //     const matchOrder = !filters.order || r.orderNumber === filters.order;

    //     return matchMonth && matchOrder;
    // });
  // const filteredData = filterMonth
  //   ? data.filter((r) => r.forecastYearMonth === filterMonth)
  //   : data;
  const filteredData = useMemo(() => {
    return data.filter((r) => {
      const matchMonth = !filterMonth || r.forecastYearMonth === filterMonth;
      const matchOrder = filterOrder.length === 0 || filterOrder.some(r.orderNumber);
      return matchMonth && matchOrder;
    });

  }, [data, filterMonth, filterOrder]);


    const columns: ColumnsType<ForecastPaymentItem> = [
        {
        title: 'Номер заказа',
        dataIndex: 'orderNumber',
        key: 'orderNumber',
        width: 130,
        },
        {
        title: 'Месяц прогноза',
        dataIndex: 'forecastYearMonth',
        key: 'forecastYearMonth',
        width: 120,
        render: (val: string) => {
            const [y, m] = val.split('.');
            return `${m}.${y}`;
        },
        },
        {
        title: 'Дата прогнозной отгрузки',
        dataIndex: 'forecastShipmentDate',
        key: 'forecastShipmentDate',
        width: 160,
        render: (val: string) => dayjs(val).format('DD.MM.YYYY'),
        },
        {
        title: 'Сумма прогнозной отгрузки',
        dataIndex: 'forecastShipmentAmount',
        key: 'forecastShipmentAmount',
        width: 170,
        align: 'right',
        render: (val: number) => val.toLocaleString('ru-RU'),
        },
        {
        title: 'Прогнозная дата платежа',
        dataIndex: 'forecastPaymentDate',
        key: 'forecastPaymentDate',
        width: 160,
        render: (val: string) => (
            <Tag color="green">{dayjs(val).format('DD.MM.YYYY')}</Tag>
        ),
        },
        {
        title: 'Сумма платежа',
        dataIndex: 'paymentAmount',
        key: 'paymentAmount',
        width: 150,
        align: 'right',
        render: (val: number) => val.toLocaleString('ru-RU'),
        },
    ]

    return (
<div>
      <Space style={{ marginBottom: 16 }}>
        <span>Фильтр по заказам:</span>
        <Select
          style={{ width: 150 }}
          allowClear
          placeholder="Все заказы"
          value={filterOrder}
          onChange={setFilterOrder}
          options={orders.map((m) => ({ label: m, value: m }))}
        />
        <span>Фильтр по месяцу:</span>
        <Select
          style={{ width: 150 }}
          allowClear
          placeholder="Все месяцы"
          value={filterMonth}
          onChange={setFilterMonth}
          options={months.map((m) => ({ label: m, value: m }))}
        />
      </Space>

      <Table
        columns={columns}
        dataSource={filteredData}
        rowKey={(r) => `${r.orderNumber}-${r.forecastShipmentDate}`}
        pagination={{ pageSize: 30 }}
        scroll={{ x: 900 }}
        summary={(pageData) => {
          const total = pageData.reduce((sum, r) => sum + r.paymentAmount, 0);
          return (
            <Table.Summary.Row>
              <Table.Summary.Cell index={0} colSpan={5}>
                <strong>Итого</strong>
              </Table.Summary.Cell>
              <Table.Summary.Cell index={1} align="right">
                <strong>{total.toLocaleString('ru-RU')}</strong>
              </Table.Summary.Cell>
            </Table.Summary.Row>
          );
        }}
      />
    </div>
    );
};

export default ForecastPaymentsTable;