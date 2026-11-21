import React, { useMemo, useState } from 'react';
import { Column } from '@ant-design/plots';
import dayjs from 'dayjs';
import { ForecastResult } from '@/services/forecast';
import ColumnChart from '@ant-design/plots/es/components/column';

interface Props {
  result: ForecastResult;
}
interface itms {
    date: string;
    amount: number;
}
const PaymentSummaryChart: React.FC<Props> = ({ result }) => {
  const chartData = useMemo(() => {
    const map = new Map<string, number>();
    // Фактические платежи
    result.actualPayments.forEach((item) => {
      const key = dayjs(item.forecastPaymentDate).format('DD.MM.YYYY');
      map.set(key, (map.get(key) || 0) + item.paymentAmount);
    });
    
    // Прогнозные платежи
    result.forecastPayments.forEach((item) => {
      const key = dayjs(item.forecastPaymentDate).format('DD.MM.YYYY');
      map.set(key, (map.get(key) || 0) + item.paymentAmount);
    });
    
    return Array.from(map.entries())
    .map(([date, amount]) => ({ date, amount }))
    .sort((a, b) => dayjs(a.date, 'DD.MM.YYYY').valueOf() - dayjs(b.date, 'DD.MM.YYYY').valueOf());
  }, [result]);
  console.log((chartData[0].amount / 1_000_000).toFixed(1))
  const config = {
    data: chartData,
    xField: 'date',
    yField: 'amount',
    // columnWidthRatio: 0.3,
    // label: {
    //   position: 'top' as const,
    //   formatter: (v: any) => `${(v / 1_000_000).toFixed(1)} млн`,
    //   // formatter: (v: any) => {
    //   //   console.log(v)
    //   // },
    // },
    tooltip: {
      // showMarkers: false,
      // formatter: (datum: any) => ({
      //   name: 'Сумма платежа',
      //   value: `${datum.toLocaleString('ru-RU')} ₽`,
      // }),
      // formatter: (item: any) => {
      //   return {name: "sad", value: "sa"}
      // },
    },
    // xAxis: {
    //   label: {
    //     autoRotate: true,
    //     autoHide: true,
    //   },
    // },
    // yAxis: {
    //   label: {
    //     formatter: (v: any) => `${(v / 1_000_000).toFixed(1)} млн`,
    //   },
    // },
    // meta: {
    //   amount: { alias: 'Сумма платежа' },
    //   date: { alias: 'Дата платежа' },
    // },
    slider: {
      start: 0.1,
      end: 0.2
    }
  };

  return <Column {...config} height={400} />;
};

export default PaymentSummaryChart;