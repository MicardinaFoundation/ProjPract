import React, { useEffect, useState } from 'react';
import { Button, Checkbox, DatePicker, Form, Input, InputNumber, message, Select, Space, Switch, Table, TableProps, Tabs, TabsProps } from 'antd';
//import avatar from '../assets/avatar.png';
import { UserOutlined, LockOutlined, MailOutlined, UserAddOutlined, MinusCircleOutlined, PlusOutlined } from '@ant-design/icons';
import { Helmet } from 'umi';
import { Access, useAccess, history, useModel, request } from '@umijs/max';
//import PaymentTable from '@/components/variant/PaymentTable';
import { CompatibilityProps } from 'antd/es/tabs';
import { Tab } from '@rc-component/tabs/lib/interface';
import * as XLSX from 'xlsx';
import dayjs from "dayjs";

import PaymentTable from '@/components/variant/PaymentTable';

// const initialItems = [
//     { label: 'Tab 1', children: 'Content of Tab 1', key: '1' },
//     { label: 'Tab 2', children: 'Content of Tab 2', key: '2' },
//     {
//         label: 'Tab 3',
//         children: 'Content of Tab 3',
//         key: '3',
//         closable: false,
//     },
// ];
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

const itemsa: TabsProps['items'] = [
    {
        key: '1',
        label: 'Ожидание',
        children: 'Ожидаются данные',
    },
];
const finalCountColumns: TableProps<any>['columns'] = [
    {
        title: 'Выручка',
        dataIndex: 'viruchka',
        key: 'viruchka',
    },
    {
        title: 'Задолженость',
        dataIndex: 'zadolzhenost',
        key: 'zadolzhenost',
    },
    {
        title: 'Общая сумма',
        dataIndex: 'finalSum',
        key: 'finalSum',
    },
]
const countPerCompanyColumns: TableProps<any>['columns'] = [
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
        title: 'Выручка',
        dataIndex: 'viruchka',
        key: 'viruchka',
    },
    {
        title: 'Задолженость',
        dataIndex: 'zadolzhenost',
        key: 'zadolzhenost',
    },
    {
        title: 'Общая сумма',
        dataIndex: 'finalSum',
        key: 'finalSum',
    },
]
const countFinalColumns: TableProps<any>['columns'] = [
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
        dataIndex: 'dateRep',
        key: 'dateRep',
    },
    {
        title: 'Сумма',
        dataIndex: 'coustRep',
        key: 'coustRep',
    },
]
const DocsPage = () => {
    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel } = useModel('variantAddModel');
    const { refresh } = useModel('@@initialState');
    const [itemas, setItemas] = useState(itemsa);
    const [visible, setVision] = useState(false);
    const [formate, setFormate] = useState(false);
    const [data, setData] = React.useState<CS[]>([]);
    const [SPCData, setSPCData] = React.useState<CompStat[]>([]);
    const [SCSIData, setSCSIData] = React.useState<SCSI>();
    const [finalData, setFinalData] = React.useState<any>();
    const [formData, setFormData] = React.useState<any>();
    const [finalSum, setfinalSum] = React.useState<any>();
    const [dat, setDat] = React.useState(null);


    useEffect(() => {
    }, [])

    const access = useAccess();

    const onFinish = (values: any) => {
        console.log(values);
        setFormData(values.sales);
        if (visible) {
            request(`/api/Home/ClaimedForecastPayment`, {
                method: 'POST',
                data: values,
            }).then((data: any) => {
                console.log(data)
                add(data.value, values);
            }).catch((resp: any) => {
                console.log(resp);
                message.error("Ошибкаs")
            })

        }
        else {
            loadFileOnServer(values)
        }

    };

    const onChange = (key: string) => {
        console.log(key);
    };


    const add = (itm: any, inpdat: any) => {
        console.log(itm)
        let itemssd: (Tab & CompatibilityProps)[] = []
        itm.forEach((x, index) => {
            // console.log(x.companyCode)
            itemssd.push({
                key: `${Math.random()}`,
                label: `Tab ${x.companyCode}`,
                //children: <PaymentTable CompanyCode={x.companyCode} PaymentMoney={x.paymentMoney} PaymentShare={x.paymentShare} forecastClaim={inpdat.sales[index].forecastClaim} companyIndvCode={inpdat.sales[index].companyCode} plannedDate={inpdat.sales[index].plannedDate}/>
                children: <PaymentTable companyCode={x.companyCode} paymentMoney={x.paymentMoney} paymentShare={x.paymentShare} inputComp={inpdat.sales[index]} idx={index} sharesValue={x.sharesValue} />
            }

            )
        })
        setItemas(itemssd);
        //setActiveKey(newActiveKey);
    };

    function appendToFormData(formData, data, parentKey = '') {
        for (const key in data) {
            if (Object.prototype.hasOwnProperty.call(data, key)) {
                const value = data[key];
                const formKey = parentKey ? `${parentKey}.${key}` : key;

                if (value && typeof value === 'object' && !(value instanceof File)) {
                    appendToFormData(formData, value, formKey);
                } else {
                    formData.append(formKey, value === null ? '' : value);
                }
            }
        }
    }

    const loadFileOnServer = (values: InpCosdmp[]) => {

        if (!datas) {
            return;
        }
        setSCSIData({ file: datas, sales: values })
        const formData = new FormData();
        let sa = { datas }
        formData.append('file', datas);
        console.log(values);
        const jsonString = JSON.stringify(values);

        // 2. Create the Blob specifying the JSON MIME type
        const blob = new Blob([jsonString], { type: "application/json" });
        formData.append('sales', JSON.stringify(values));//appendToFormData(formData, sa)
        // values?.forEach((item, index) => {
        //     formData.append(`sales[${index}].companyCode`, item.companyCode);
        //     formData.append(`sales[${index}].forecastClaim`, item.forecastClaim);
        //     formData.append(`sales[${index}].plannedDate`, item.plannedDate);
        // });
        console.log(Object.fromEntries(formData))
        request(`/api/Home/ClaimedForecastPaymentFinCount`, {
            method: 'POST',
            data: formData,
        }).then((data: any) => {
            console.log(data)
            add(data.cv, values);
            setSPCData(data.spc);
            setFinalData(data);
            setfinalSum(data.finSum)
        }).catch((resp: any) => {
            console.log(resp);
            message.error("Ошибкаz")
        })

        // request(`/api/Home/ForecastPaymentUploadExcelFile`, { method: 'POST', data: formData }).then((data: any) => {
        //     setDat(data);
        //     console.log(data);
        // }).catch((resp: any) => {
        //     message.error("Ошибка")
        // })


    };

    const handleSolveSimple = () => {
        document.getElementById("fileDataFormButton")?.click();
    };
    const handleSolveMtp = (v: any) => {
        document.getElementById("fileDataFormButton")?.click();

    };

    const [datas, setDatas] = React.useState(null);

    const handleFileChange = (event) => {
        setDatas(event.target.files[0]);
        // loadFileOnServer();
        // document.getElementById("fileDataFormButton")?.click();
    };

    const exportDataToXslx = async () => {
        console.log(finalData);
        const date = new Date();
        const formatted = new Intl.DateTimeFormat('ru-RU', {
            day: '2-digit',
            month: '2-digit',
            year: 'numeric'
        }).format(date);
        console.log(formatted);
        console.log(finalData.cv);
        const promises: Promise<void>[] = [];
        const workbook = XLSX.utils.book_new();
        let shareSheet;
        let paymentMSheet;
        let paymentM1Sheet;
        let paymentDSheet;
        let capton;
        let SharesSheet;
        let dat: string = "";
        const seen = new Set();
        let uniq1: Ssd[];
        let uniq2: Ssd[];
        let globalSum: number = 0;
        finalData.cv.forEach((element, index) => {
            console.log(element)
            capton = element;
            let sum: number = 0;
            dat = element.paymentShare[0].paymentDateStr;
            shareSheet = element.paymentShare.map(item => ({
                'Филиал-код': item.companyCode,
                'Филиал название': item.companyName,
                'Условие платежа': item.termsOfPayment,
                'Доля, %': item.shareValue
                ,
            }))
            paymentMSheet = element.paymentShare.map(item => ({
                'Филиал-код': item.companyCode,
                'Филиал название': item.companyName,
                'Дата': item.paymentDateStr,
                'Условие платежа': item.termsOfPayment,
                'Выручка, руб': item.paymentCoust
                ,
            }))

            uniq1 = capton.paymentMoney.filter(item => {
                const day = `${new Date(item.paymentDate).toDateString()}_${item.paymentCoust}_${item.termsOfPayment}_${item.payloadCoust}`;
                if (seen.has(day)) return false;

                seen.add(day);
                return true;
            }

            );

            uniq2 = capton.paymentMoney.filter(item => {
                const day = `${new Date(item.paymentDate).toDateString()}_${item.paymentCoust}_${item.termsOfPayment}`;
                if (seen.has(day)) return false;

                seen.add(day);
                return true;
            }

            );
            let Ma = element.paymentMoney;
            if (formate) {
                if (formData[index].FromFormateData != null && formData[index].ToFormateData != null) {
                    Ma = Ma.filter(item => {
                        const itemDate = new Date(item.paymentDate).getTime();
                        const startDate = new Date(formData[index].FromFormateData).getTime();
                        const endDate = new Date(formData[index].ToFormateData).getTime();


                        return itemDate >= startDate && itemDate <= endDate;

                    })
                    console.log(uniq2);
                    uniq2 = uniq2.filter(item => {
                        const itemDate = new Date(item.paymentDate).getTime();
                        const startDate = new Date(formData[index].FromFormateData).getTime();
                        const endDate = new Date(formData[index].ToFormateData).getTime();


                        return itemDate >= startDate && itemDate <= endDate;

                    })
                    uniq2.forEach(item => {
                        sum += item.payloadCoust;
                    })
                    console.log(Ma);
                    console.log(uniq2);
                }
                else {
                    message.error("Проверьте диапозон дат в форме (Возможное отсутствие значений)")
                }

            }
            paymentM1Sheet = Ma.map(item => ({
                'Филиал-код': item.companyCode,
                'Филиал название': item.companyName,
                'Дата': item.payloadDateStr,
                // 'Условие платежа': item.termsOfPayment,
                'Сумма платежа, руб': item.payloadCoust
                ,
            }))
            paymentDSheet = uniq2.map(item => ({
                'Филиал-код': item.companyCode,
                'Филиал название': item.companyName,
                'Дата': item.paymentDateStr,
                // 'Условие платежа': item.termsOfPayment,
                'Выручка, руб': item.paymentCoust
                ,
            }))
            SharesSheet = element.sharesValue.map(item => ({
                'Филиал-код': item.companyCode,
                'Условие платежа': item.termsOfPayment,
                'Кол-во дней до оплаты': item.paydayCount,
                'Доля, %': item.shareValue
                ,
            }))

            // const worksheet = XLSX.utils.json_to_sheet(shareSheet);
            const worksheet = XLSX.utils.json_to_sheet(shareSheet);
            XLSX.utils.sheet_add_json(worksheet, [[""]], { origin: -1 });
            console.log(dat);
            XLSX.utils.sheet_add_json(worksheet, [[`Проводится расчёт выручки от продаж для филиала «${capton.paymentShare[0].companyName}» (Код: ${capton.paymentShare[0].companyCode}) на ${dat.slice(3)} с выручкой в размере ${SCSIData?.sales.sales[0].forecastClaim} рублей.`]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, [[""]], { origin: -1 });

            XLSX.utils.sheet_add_json(worksheet, [[`Выбран диапозон дат ${dayjs(new Date(formData[index].FromFormateData).toISOString()).format('DD.MM.YYYY')}-${dayjs(new Date(formData[index].ToFormateData).toISOString()).format('DD.MM.YYYY')}`]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, [["План выручки от продаж на месяц"]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, paymentMSheet, { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, [["План выручки от продаж по дням"]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, paymentDSheet, { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, [["Расчет платежей от клиентов из плановой выручки"]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, paymentM1Sheet, { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, [["Долевые коэффициенты"]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, SharesSheet, { origin: -1 });
            XLSX.utils.sheet_add_json(worksheet, [[`Сумма для выбранного диапозона (${dayjs(new Date(formData[index].FromFormateData).toISOString()).format('DD.MM.YYYY')}-${dayjs(new Date(formData[index].ToFormateData).toISOString()).format('DD.MM.YYYY')}): ${sum}`]], { origin: -1 });
            worksheet['I3'] = { t: 's', v: `${formatted}` }
            // XLSX.utils.sheet_add_aoa(worksheet, [['Определение доли каждого условия платежа в продажах филиала']], { origin: 'I2' });
            XLSX.utils.book_append_sheet(workbook, worksheet, `Фирма ${capton.paymentShare[0].companyCode}`);
        });

        if (!visible) {
            let fina;
            let fin;
            fin = finalData.fcsObj.map(item => ({
                'Филиал-код': item.companyCode,
                'Филиал название': item.companyName,
                'Дата': item.documentPaymentDataStr,
                'Сумма платежа, руб': item.paymentCoust
            }))
            const worksheet = XLSX.utils.json_to_sheet(fin);
            XLSX.utils.sheet_add_json(worksheet, [[`Сумма для выбранного диапозона (${dayjs(new Date(formData[0].FromFormateData).toISOString()).format('DD.MM.YYYY')}-${dayjs(new Date(formData[0].ToFormateData).toISOString()).format('DD.MM.YYYY')}): ${finalData.fcssum}`]], { origin: -1 });
            XLSX.utils.book_append_sheet(workbook, worksheet, `Прогноз оплат из задолженности`);

            fina = finalData.spc.map(item => ({
                'Филиал-код': item.companyCode,
                'Филиал название': item.companyName,
                'Дата': item.viruchka,
                'Сумма платежа, руб': item.finalSum
            }))
            const worksheetd = XLSX.utils.json_to_sheet([["Финальная сводная статистика"]]);
            XLSX.utils.sheet_add_json(worksheetd, [["План поступления денежных средств из задолжености"]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, [[`Период: ${finalData?.finSum.rangeDateFrom}-${finalData?.finSum.rangeDateTo}`]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, finalData?.finSum.repZdlzh, { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, [[`Итого за выдел. Период: ${finalData?.finSum.repZdlzhSum}`]], { origin: -1 });

            XLSX.utils.sheet_add_json(worksheetd, [["План поступления денежных средств из плановой выручки"]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, [[`Период: ${finalData?.finSum.rangeDateFrom}-${finalData?.finSum.rangeDateTo}`]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, finalData?.finSum.repVirch, { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, [[`Итого за выдел. Период: ${finalData?.finSum.repVirchSum}`]], { origin: -1 });
            
            XLSX.utils.sheet_add_json(worksheetd, [["План поступления денежных средств общий"]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, [[`Период: ${finalData?.finSum.rangeDateFrom}-${finalData?.finSum.rangeDateTo}`]], { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, finalData?.finSum.repSum, { origin: -1 });
            XLSX.utils.sheet_add_json(worksheetd, [[`Итого за выдел. Период: ${finalData?.finSum.repSumSum}`]], { origin: -1 });


            // XLSX.utils.sheet_add_json(worksheetd, fina, { origin: -1 });
            // console.log(fin);
            // XLSX.utils.sheet_add_json(worksheetd, [[`Полная общая выручка по всем комапниям составила: ${finalData.fs.viruchka}`]], { origin: -1 });
            // XLSX.utils.sheet_add_json(worksheetd, [[`Общая задолженость по всем комапниям составила: ${finalData.fs.zadolzhenost}`]], { origin: -1 });
            // XLSX.utils.sheet_add_json(worksheetd, [[`Полная Сумма по всем комапниям составила: ${finalData.fs.finalSum}`]], { origin: -1 });

            // XLSX.utils.sheet_add_aoa(worksheet, [['Определение доли каждого условия платежа в продажах филиала']], { origin: 'I2' });
            XLSX.utils.book_append_sheet(workbook, worksheetd, `Финальная сводная статистика`);


        }
        promises.push(
        )

        try {
            // Показываем индикатор загрузки, так как запросы могут занять время
            const hideLoading = message.loading('Формирование Excel-файла...', 0);

            // 2. ЖДЕМ, пока выполнятся абсолютно все выбранные API-запросы
            await Promise.all(promises);

            // Убираем индикатор загрузки
            hideLoading();

            // 3. Проверяем, добавился ли в итоге хоть один лист (на случай, если все запросы упали в ошибку)
            if (workbook.SheetNames.length === 0) {
                message.error('Не удалось получить данные для экспорта.');
                return;
            }

            // 4. Теперь книга гарантированно заполнена данными — скачиваем её!
            XLSX.writeFile(workbook, `data(${Date.now()}).xlsx`);
            message.success('Файл успешно скачан!');
        } catch (error) {
            message.error('Произошла непредвиденная ошибка при создании файла.');
            console.error(error);
        }
        //XLSX.writeFile(workbook, `data(${Date.now()}).xlsx`);
    }

    const onFormateDate = (e) => {
        setFormate(e.target.checked)
    }
    return (
        <>
            <Helmet>
                <title>Выручка от продаж - расчёт</title>
            </Helmet>
            <h2>Расчёт выручки от продаж</h2>
            <Form
                name="dynamic_form_nest_item"
                onFinish={onFinish}
                style={{ maxWidth: 1500 }}
                autoComplete="off"
            >
                <Form.List name="sales">
                    {(fields, { add, remove }) => (
                        <>
                            {fields.map(({ key, name, ...restField }) => (
                                <Space key={key} style={{ display: 'flex', marginBottom: 8 }} align="baseline">
                                    <Form.Item
                                        {...restField}
                                        name={[name, 'companyCode']}
                                        rules={[{ required: true, message: 'Введите код компании' }]}
                                    >
                                        <InputNumber step={1} min={1} placeholder="Код компании" defaultValue={1001} />
                                    </Form.Item>
                                    <Form.Item
                                        {...restField}
                                        name={[name, 'forecastClaim']}
                                        label="Плановая выручка"
                                        rules={[{ required: true, message: 'Введите планируемую выручку' }]}
                                    >
                                        <InputNumber min={0} placeholder="Планируемая выручка" defaultValue={3133.50} />
                                    </Form.Item>
                                    <Form.Item
                                        {...restField}
                                        name={[name, 'plannedDate']}
                                        label="Период"
                                        rules={[{ required: true, message: 'Отсутствует дата' }]}
                                    >
                                        <DatePicker placeholder='' title='Введите дату (учитывается только месяц и год)' />
                                    </Form.Item>
                                    {formate && (
                                        <>
                                            <Form.Item
                                                {...restField}
                                                name={[name, 'FromFormateData']}
                                                label="С"
                                                rules={[{ required: formate, message: 'Отсутствует дата' }]}
                                            >
                                                <DatePicker placeholder='' title='Введите дату (учитывается только месяц и год)' />
                                            </Form.Item>
                                            <Form.Item
                                                {...restField}
                                                name={[name, 'ToFormateData']}
                                                label="По"
                                                rules={[{ required: formate, message: 'Отсутствует дата' }]}
                                            >
                                                <DatePicker placeholder='' title='Введите дату (учитывается только месяц и год)' />
                                            </Form.Item>
                                        </>
                                    )}
                                    <MinusCircleOutlined onClick={() => remove(name)} />
                                </Space>
                            ))}
                            <Form.Item>
                                <Button type="dashed" onClick={() => add()} block icon={<PlusOutlined />}>
                                    Добавить запись
                                </Button>
                            </Form.Item>
                        </>
                    )}
                </Form.List>
                {!visible && (

                    <Form.Item
                        label="Загрузить документ xlsx"
                        name="file"
                        rules={[{ required: !visible }]}

                    >
                        <Input
                            type="file"
                            accept=".xlsx"
                            onChange={handleFileChange}
                        />
                    </Form.Item>
                )}
                {formate && (
                    <>
                        <Form.Item
                            name={'fromRangeDate'}
                            label="С"
                            rules={[{ required: formate, message: 'Отсутствует дата' }]}
                        >
                            <DatePicker placeholder='' title='Введите дату (учитывается только месяц и год)' />
                        </Form.Item>
                        <Form.Item
                            name={'toRangeDate'}
                            label="По"
                            rules={[{ required: formate, message: 'Отсутствует дата' }]}
                        >
                            <DatePicker placeholder='' title='Введите дату (учитывается только месяц и год)' />
                        </Form.Item>
                    </>
                )}


                <Form.Item hidden>
                    <Button type="primary" htmlType="submit" hidden id="fileDataFormButton">
                        Расчитать
                    </Button>
                </Form.Item>
            </Form>
            <Switch checkedChildren="Расчёт" unCheckedChildren="Итоговый расчёт" checked={visible} onChange={(checked) => setVision(checked)} />
            {visible && (
                <Button type="primary" onClick={handleSolveSimple}>
                    Расчитать
                </Button>
            )}
            {!visible && (
                <p>
                    <Space>
                        <span>Задолжености: </span>
                        {/* <Input
                            type="file"
                            accept=".xlsx"
                            onChange={handleFileChange}
                        /> */}

                        <Button type="primary" onClick={handleSolveMtp}>
                            Вычислить
                        </Button>
                    </Space>
                    <p> </p>
                    <p>



                    </p>
                    <h4>План поступления денежных средств из задолжености</h4>
                    <p>Период: {finalData?.finSum.rangeDateFrom}-{finalData?.finSum.rangeDateTo}  ||  Итого за выдел. Период: {finalData?.finSum.repZdlzhSum}</p>
                    <Table dataSource={finalData?.finSum.repZdlzh} columns={countFinalColumns} />

                    <h4>План поступления денежных средств из плановой выручки</h4>
                    <p>Период: {finalData?.finSum.rangeDateFrom}-{finalData?.finSum.rangeDateTo}  ||  Итого за выдел. Период: {finalData?.finSum.repVirchSum}</p>
                    <Table dataSource={finalData?.finSum.repVirch} columns={countFinalColumns} />

                    <h4>План поступления денежных средств общий</h4>
                    <p>Период: {finalData?.finSum.rangeDateFrom}-{finalData?.finSum.rangeDateTo}  ||  Итого за выдел. Период: {finalData?.finSum.repSumSum}</p>
                    <Table dataSource={finalData?.finSum.repSum} columns={countFinalColumns} />
                    {/* <Table dataSource={finalData} columns={finalCountColumns} /> */}
                    {/* <p>Общая выручка по всем комапниям составила: {finalData?.fs.viruchka}</p>
                    <p>Общая задолженость по всем комапниям составила: {finalData?.fs.zadolzhenost}</p>
                    <p>Сумма по всем комапниям составила: {finalData?.fs.finalSum.repZdlzh}</p> */}
                    <Button type="primary" onClick={exportDataToXslx}>
                        Скачать отчёт в формате XLSX
                    </Button>
                    <Checkbox onClick={onFormateDate}>Включить диапозон</Checkbox>

                </p>
            )}




            {/* <Form
                onFinish={onFinish}
                autoComplete="off"
            >
                <Form.Item
                    name={'companyCode'}
                    rules={[{ required: true, message: 'Введите код компании' }]}
                >
                    <InputNumber step={1} min={1} placeholder="Код компании" defaultValue={1001} />
                </Form.Item>
                <Form.Item
                    name={'forecastClaim'}
                    label="Плановая выручка"
                    rules={[{ required: true, message: 'Введите планируемую выручку' }]}
                >
                    <InputNumber min={0} placeholder="Планируемая выручка" defaultValue={3133.50} />
                </Form.Item>
                <Form.Item
                    name={'plannedDate'}
                    label="Период"
                    rules={[{ required: true, message: 'Отсутствует дата' }]}
                >
                    <DatePicker placeholder='' title='Введите дату (учитывается только месяц и год)' />
                </Form.Item>

                <Form.Item>
                    <Button type="primary" htmlType="submit">
                        Расчитать
                    </Button>
                </Form.Item>
            </Form> */}
            <h2></h2>
            <Tabs defaultActiveKey="1" items={itemas} onChange={onChange} />
            {/* <Access accessible={!access.isAuth}>
        <Space>
          <span>User is not authorization</span>
          <Button onClick={join}>Join</Button>
        </Space>

      </Access>
      <Access accessible={access.isAuth}>
      </Access> */}
        </>
    );
};

export default DocsPage;
