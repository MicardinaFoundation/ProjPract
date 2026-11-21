import { Button, Checkbox, DatePicker, Form, Space, Table, TableProps } from "antd";
import { useEffect, useState } from "react";
import React from "react";
import dayjs from "dayjs";
import DayConverter from "@/components/DayConverter";


export default function (props: CS) {

    //const [items, setItems] = useState(initialItems);
    const [data, setData] = React.useState<CS>();
    const [dat, setDat] = React.useState<Ssd[]>([]);
    const [datM, setDatM] = React.useState<Ssd[]>([]);
    const [datD, setDatD] = React.useState<Ssd[]>([]);

    const shareColumns: TableProps<any>['columns'] = [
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
            title: 'Доля, %',
            dataIndex: 'shareValue',
            key: 'shareValue',
        },
    ]
    const shareTwoColumns: TableProps<any>['columns'] = [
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
            title: 'Дата',
            dataIndex: 'paymentDateStr',
            key: 'paymentDateStr',
        },
        {
            title: 'Условие платежа',
            dataIndex: 'termsOfPayment',
            key: 'termsOfPayment',
        },
        {
            title: 'Выручка, руб',
            dataIndex: 'paymentCoust',
            key: 'paymentCoust',
        },
    ]
    const shareThreeColumns: TableProps<any>['columns'] = [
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
            title: 'Дата платежа',
            dataIndex: 'payloadDateStr',
            key: 'payloadDateStr',
        },
        {
            title: 'Условие платежа',
            dataIndex: 'termsOfPayment',
            key: 'termsOfPayment',
        },
        {
            title: 'Сумма платежа',
            dataIndex: 'payloadCoust',
            key: 'payloadCoust',
        },
    ]
    const shareFourColumns: TableProps<any>['columns'] = [
        {
            title: 'Филиал-код',
            dataIndex: 'companyCode',
            key: 'companyCode',
        },
        // {
        //     title: 'Филиал название',
        //     dataIndex: 'companyName',
        //     key: 'companyName',
        // },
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
            title: 'Доля, %',
            dataIndex: 'shareValue',
            key: 'shareValue',
        },

    ]

    const seen = new Set();
    const unique = new Map();
    let uniq1: Ssd[];
    let uniq2: Ssd[];
    useEffect(() => {

        console.log(props);
        setData(props);

        uniq1 = props.paymentMoney.filter(item => {
            const day = `${new Date(item.paymentDate).toDateString()}_${item.paymentCoust}_${item.termsOfPayment}_${item.payloadCoust}`;
            if (seen.has(day)) return false;

            seen.add(day);
            return true;
        }

        );

        uniq2 = props.paymentMoney.filter(item => {
            const day = `${new Date(item.paymentDate).toDateString()}_${item.paymentCoust}_${item.termsOfPayment}`;
            if (seen.has(day)) return false;

            seen.add(day);
            return true;
        }

        );

        console.log(uniq1);
        setDat(uniq1)
        setDatM(uniq2);
        setDatD(uniq1);
    }, []);

    const changeDtMMM = (e: any) => {
        if (e.revDate == false) {
            setDatM(dat)
        }
        else {
            let mounthDate = dat;
            mounthDate = mounthDate?.filter(x => x.paymentDateStr >= dayjs(e.startDate.toISOString()).format('DD.MM.YYYY') && x.paymentDateStr <= dayjs(e.endDate.toISOString()).format('DD.MM.YYYY'))
            setDatM(mounthDate)
            console.log(mounthDate);
        }
    }
    const changeDtDDD = (e: any) => {
        if (e.revDate == false) {
            setDatD(dat)
        }
        else {
            let mounthDate = dat;
            mounthDate = mounthDate?.filter(x => x.payloadDateStr >= dayjs(e.startDate.toISOString()).format('DD.MM.YYYY') && x.payloadDateStr <= dayjs(e.endDate.toISOString()).format('DD.MM.YYYY'))
            setDatD(mounthDate)
            console.log(mounthDate);
        }
    }

    return (
        <>
            <h3>Определение доли каждого условия платежа в продажах филиала</h3>
            <Table dataSource={props.paymentShare} columns={shareColumns} style={{ minWidth: 1000 }} />
            <br />
            <h3>Проводится расчёт выручки от продаж для филиала «<i><u>{props.paymentShare[props.idx].companyName}</u></i>» (Код: <i><u>{props.inputComp.companyCode}</u></i>) на <i><u>{props.inputComp.plannedDate.$y}.{props.inputComp.plannedDate.$M + 1}</u></i> с выручкой в размере <i><u>{props.inputComp.forecastClaim}</u></i> рублей.</h3>
            <br />
            <h3>План выручки от продаж на месяц в разрезе условий платежа</h3>
            <Table dataSource={props.paymentShare} columns={shareTwoColumns} style={{ minWidth: 1000 }} />
            <h3>План выручки от продаж по дням в разрезе условий платежа</h3>
            <Form
                layout="horizontal"
                onFinish={changeDtMMM}

            >
                <Space>

                    <Form.Item
                        label="Диапозон дат"
                        name="revDate"
                        valuePropName="checked"
                        rules={[{ required: false }]}


                    >
                        <Checkbox value={false} />
                    </Form.Item>
                    <Form.Item
                        name={"startDate"}
                        label="Начальный период"
                        rules={[{ required: false, message: 'Отсутствует начатьлая дата' }]}
                    >
                        <DatePicker placeholder='' title='Введите начальную дату' />
                    </Form.Item>

                    <Form.Item
                        name={"endDate"}
                        label="Конечный период"
                        rules={[{ required: false, message: 'Отсутствует конечная дата' }]}
                    >
                        <DatePicker placeholder='' title='Введите конечную дату' />
                    </Form.Item>

                    <Form.Item>
                        <Button type="primary" htmlType="submit">
                            Обновить
                        </Button>
                    </Form.Item>
                </Space>

            </Form>
            <Table dataSource={datM} columns={shareTwoColumns} style={{ minWidth: 1000 }} />
            <h3>Расчет платежей от клиентов из плановой выручки</h3>
            <Form
                layout="horizontal"
                onFinish={changeDtDDD}

            >
                <Space>

                    <Form.Item
                        label="Диапозон дат"
                        name="revDate"
                        valuePropName="checked"
                        rules={[{ required: false }]}


                    >
                        <Checkbox value={false} />
                    </Form.Item>
                    <Form.Item
                        name={"startDate"}
                        label="Начальный период"
                        rules={[{ required: false, message: 'Отсутствует начатьлая дата' }]}
                    >
                        <DatePicker placeholder='' title='Введите начальную дату' />
                    </Form.Item>

                    <Form.Item
                        name={"endDate"}
                        label="Конечный период"
                        rules={[{ required: false, message: 'Отсутствует конечная дата' }]}
                    >
                        <DatePicker placeholder='' title='Введите конечную дату' />
                    </Form.Item>

                    <Form.Item>
                        <Button type="primary" htmlType="submit">
                            Обновить
                        </Button>
                    </Form.Item>
                </Space>

            </Form>
            <Table dataSource={datD} columns={shareThreeColumns} style={{ minWidth: 1000 }} />
            <h3>Долевые коэффициенты (Высчитан алгоритмом)</h3>
            <Table dataSource={props.sharesValue} columns={shareFourColumns} style={{ minWidth: 1000 }} />
        </>
    );
}