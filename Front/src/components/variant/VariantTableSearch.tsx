import { request, useModel } from "@umijs/max";
import { Button, message, Popconfirm, Space, Table, TableProps } from "antd";
import ErrorHandler from "../ErrorHandler";
import { Column, Pie } from "@ant-design/charts";
import * as XLSX from 'xlsx';

export default function (props: any) {
    const { data, setData, dataHome, dataHomeDebt, loadVariants } = useModel('variantModel');
    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel } = useModel('variantAddModel');
    const { options, setOptions } = useModel('variantCathModel');


    const { isModalEditOpen, setIsModalEditOpen, handleStudentEditStart, handleStudentEdit, handleEditCancel } = useModel('variantEditModel');
    const { form } = useModel('formModel');




    const studentColumns: TableProps<any>['columns'] = [
        {
            title: 'Филиал-код',
            dataIndex: 'companyCode',
            key: 'companyCode',
        },
        {
            title: 'Филиал название',
            dataIndex: 'companyName',
            key: 'companyName',
        },
        {
            title: 'Код клиента',
            dataIndex: 'clientCompanyCode',
            key: 'clientCompanyCode',
        },
        {
            title: 'Номер док. счёта',
            dataIndex: 'documentCheckNum',
            key: 'documentCheckNum',
        },
        {
            title: 'Дата документа',
            dataIndex: 'documentCheckData',
            key: 'documentCheckData',
        },
        {
            title: 'Условие платежа',
            dataIndex: 'termsOfPayment',
            key: 'termsOfPayment',
        },
        {
            title: 'Номер док. платежа',
            dataIndex: 'documentPaymentNum',
            key: 'documentPaymentNum',
        },
        {
            title: 'Дата док. платежа',
            dataIndex: 'documentPaymentData',
            key: 'documentPaymentData',
        },
        {
            title: 'Кол-во дней до оплаты',
            dataIndex: 'paydayCount',
            key: 'paydayCount',
        },
        {
            title: 'Сумма счёта',
            dataIndex: 'checkCoust',
            key: 'checkCoust',
        },
        {
            title: 'Сумма платежа',
            dataIndex: 'paymentCoust',
            key: 'paymentCoust',
        },
        {
            title: 'Сумма платежа к счету',
            dataIndex: 'paymentToInvoiceAmount',
            key: 'paymentToInvoiceAmount',
        },
        {
            title: 'Остаток',
            dataIndex: 'remainingAmount',
            key: 'remainingAmount',
        },
    ]
    const dolColumns: TableProps<any>['columns'] = [
        {
            title: 'Филиал-код',
            dataIndex: 'companyCode',
            key: 'companyCode',
        },
        {
            title: 'Филиал название',
            dataIndex: 'companyName',
            key: 'companyName',
        },
        {
            title: 'Условие платежа',
            dataIndex: 'termsOfPayment',
            key: 'termsOfPayment',
        },
        {
            title: 'Кол-во дней до оплаты',
            dataIndex: 'paydayCount',
            key: 'paydayCount',
        },
        {
            title: 'Доля',
            dataIndex: 'shareValue',
            key: 'shareValue',
        },
    ]
    const othColumns: TableProps<any>['columns'] = [
        {
            title: 'Филиал-код',
            dataIndex: 'companyCode',
            key: 'companyCode',
        },
        {
            title: 'Код клиента',
            dataIndex: 'clientCompanyCode',
            key: 'clientCompanyCode',
        },
        // {
        //     title: 'Условие платежа',
        //     dataIndex: 'termsOfPayment',
        //     key: 'termsOfPayment',
        // },
        // {
        //     title: 'Кол-во дней до оплаты',
        //     dataIndex: 'paydayCount',
        //     key: 'paydayCount',
        // },
        {
            title: 'Доплата/Переплата',
            dataIndex: 'descriptionDebt',
            key: 'descriptionDebt',
            width: 250,
        },
        {
            title: 'Сумма',
            dataIndex: 'remainingAmount',
            key: 'remainingAmount',
        },

    ]


    return (
        <>
            <h2>Таблица «Платежи»</h2>
            <Space>
                <span>Количество данных: {dataHome.length}</span>
            </Space>
            <Table dataSource={dataHome} columns={studentColumns} />;
            <h2>Таблица «Доли»</h2>
            <Space>
                <span>Количество данных: {dataHome.length}</span>
            </Space>
            <Table dataSource={dataHome} columns={dolColumns} />;
            <h2>Таблица «Доплата/Переплата»</h2>
            <Space>
                <span>Количество данных: {dataHomeDebt.length}</span>
            </Space>
            <Table dataSource={dataHomeDebt} columns={othColumns} />;

        </>
    );
}