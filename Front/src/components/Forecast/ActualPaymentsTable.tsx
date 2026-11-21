import Table, { ColumnsType } from "antd/es/table";
import React from "react";
import { ActualPaymentItem } from "@/services/forecast";
import dayjs from "dayjs";
import { Tag, Tooltip } from "antd";

interface Props {
    data: ActualPaymentItem[];
}

const ActualPaymentsTable: React.FC<Props> = ({data}) => {
    const columns: ColumnsType<ActualPaymentItem> = [
        {
            title: 'Номер заказа',
            dataIndex: 'orderNumber',
            key: 'orderNumber',
            width: 130
        },
        {
            title: 'Номер документа',
            dataIndex: 'shipmentDocNumber',
            key: 'shipmentDocNumber',
            width: 140
        },
        {
            title: 'Дата отгрузки',
            dataIndex: 'shipmentDate',
            key: 'shipmentDate',
            width: 120,
            render: (val: string) => dayjs(val).format('DD.MM.YYYY'),
        },
        {
            title: 'Сумма отгрузки',
            dataIndex: 'shipmentAmount',
            key: 'shipmentAmount',
            width: 150,
            align: 'right',
            render: (val: number) => val.toLocaleString('ru-RU'),
        },
        {
            title: 'Дата платежа по условию',
            dataIndex: 'paymentDateByTerms',
            key: 'paymentDateByTerms',
            width: 160,
            render: (val: string) => dayjs(val).format('DD.MM.YYYY'),
        },
        {
            title: 'Прогнозная дата платежа',
            dataIndex: 'forecastPaymentDate',
            key: 'forecastPaymentDate',
            width: 160,
            render: (val: string) => (
                <Tag color={"blue"}>{dayjs(val).format('DD.MM.YYYY')}</Tag>
            ),
        },
        {
            title: 'Сумма платежа',
            dataIndex: 'paymentAmount',
            key: 'paymentAmount',
            width: 150,
            align: 'right',
            render: (val: number, record) => (
                <span style={{fontWeight: record.wasAdjusted ? 'bold' : 'normal'}}>
                    {val.toLocaleString('ru-RU')}
                </span>
            ),
        },
        {
            title: 'Примечание',
            key: 'note',
            width: 120,
            align: 'right',
            render: (_, record) => (
                record.wasAdjusted ? (
                    <Tooltip title="Сумма уменьшена для соответствия долгу">
                        <Tag color={"orange"}>Скорректировано</Tag>
                    </Tooltip>
                ) : null
            ),
        },
    ]

    return (
        <Table
        columns={columns}
        dataSource={data}
        rowKey={(r) => `${r.shipmentDocNumber}-${r.shipmentDate}`}
        pagination={{pageSize: 20}}
        scroll={{x: 1100}}
        summary={(pageData) => {
            const total = pageData.reduce((sum, r) => sum + r.paymentAmount, 0)
            return (
                <Table.Summary.Row>
                    <Table.Summary.Cell index={0} colSpan={6}>
                        <strong>Итого</strong>
                    </Table.Summary.Cell>
                    <Table.Summary.Cell index={1} align='right'>
                        <strong>{total.toLocaleString('ru-RU')}</strong>
                    </Table.Summary.Cell>
                    <Table.Summary.Cell index={2}/>
                </Table.Summary.Row>
            )
        }}
        />
    );
};

export default ActualPaymentsTable;