import { request, useModel } from "@umijs/max";
import { Button, Checkbox, DatePicker, Form, Input, message, Popconfirm, Space, Table, TableProps } from "antd";
import ErrorHandler from "../ErrorHandler";
import { Column, Pie } from "@ant-design/charts";
import * as XLSX from 'xlsx';
import React from "react";

export default function (props: any) {
    const { data, setData, dataHome, dataHomeDebt, loadVariants } = useModel('variantModel');
    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel } = useModel('variantAddModel');
    const { options, setOptions } = useModel('variantCathModel');
    const [datas, setDatas] = React.useState(null);
    const [dat, setDat] = React.useState([]);


    const { isModalEditOpen, setIsModalEditOpen, handleStudentEditStart, handleStudentEdit, handleEditCancel } = useModel('variantEditModel');
    const { form } = useModel('formModel');

    const openFileDB = () => {
        document.getElementById("fileData")?.click();
    };
    const ff = () => {
        console.log(dataHomeDebt);
    };

    const loadFileOnServer = (dt: any) => {

        if (!datas) {
            return;
        }
            console.log(dt.revDate);

        if (dt.revDate == false) {
            console.log(dt.revDate);
            const formData = new FormData();
            formData.append('file', datas);


            // Добавляем файл в FormData (берем первый выбранный файл)
            request(`/api/Home/ForecastPaymentUploadExcelFile`, { method: 'POST', data: formData }).then((data: any) => {
                setDat(data);
                console.log(data);
            }).catch((resp: any) => {
                message.error("Ошибка")
            })
        }
        else {
            const formData = new FormData();
            formData.append('file', datas);
            formData.append('startDate', dt.startDate.toISOString());
            formData.append('endDate', dt.endDate.toISOString());
            
            
            // Добавляем файл в FormData (берем первый выбранный файл)
            request(`/api/Home/ForecastPaymentUploadExcelFileRevDate`, { method: 'POST', data: formData }).then((data: any) => {
                console.log(data);
                setDat(data);
            }).catch((resp: any) => {
                message.error("Ошибка")
            })

        }

    };




    const handleFileChange = (event) => {
        setDatas(event.target.files[0]);
        // loadFileOnServer();
        document.getElementById("fileDataFormButton")?.click();
    };

    const exportDataToXslx = async () => {
        const date = new Date();
        const formatted = new Intl.DateTimeFormat('ru-RU', {
            day: '2-digit',
            month: '2-digit',
            year: 'numeric'
        }).format(date);
        console.log(formatted);
        const promises: Promise<void>[] = [];
        const workbook = XLSX.utils.book_new();
        const preparedHomeData = dataHomeDebt.map(item => ({
            'Филиал-код': item.companyCode,
            'Филиал название': item.companyName,
            'Код клиента': item.clientCompanyCode,
            'Номер документа': item.documentCheckNum,
            'Дата документа': item.documentCheckDataStr,
            'Вид документа': item.documentPayment,
            'Условие платежа': item.termsOfPayment,
            'Сумма документа': item.remainingAmount,
        }))

        console.log(preparedHomeData);

        const worksheet = XLSX.utils.json_to_sheet(preparedHomeData);
        worksheet['I3'] = { t: 's', v: `${formatted}` }
        XLSX.utils.sheet_add_aoa(worksheet, [['Дата формирования:']], { origin: 'I2' });
        XLSX.utils.book_append_sheet(workbook, worksheet, 'Задолженость');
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
            dataIndex: 'documentCheckDataStr',
            key: 'documentCheckDataStr',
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
            dataIndex: 'documentPaymentDataStr',
            key: 'documentPaymentDataStr',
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
    const paymentForecustColumns: TableProps<any>['columns'] = [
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
            dataIndex: 'documentPaymentData',
            key: 'documentPaymentData',
        },
        {
            title: 'Кол-во дней до оплаты',
            dataIndex: 'paydayCount',
            key: 'paydayCount',
        },
        {
            title: 'Сумма платежа',
            dataIndex: 'paymentCoust',
            key: 'paymentCoust',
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
        // {
        //     title: 'Доплата/Переплата',
        //     dataIndex: 'descriptionDebt',
        //     key: 'descriptionDebt',
        //     width: 250,
        // },
        {
            title: 'Сумма',
            dataIndex: 'remainingAmount',
            key: 'remainingAmount',
        },

    ]
    const paymentForecastColumns: TableProps<any>['columns'] = [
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
            dataIndex: 'documentPaymentDataStr',
            key: 'documentPaymentDataStr',
        },
        {
            title: 'Условие платежа',
            dataIndex: 'termsOfPayment',
            key: 'termsOfPayment',
        },
        {
            title: 'Сумма платежа',
            dataIndex: 'paymentCoust',
            key: 'paymentCoust',
        },
    ]


    return (
        <>
            <h2>Таблица «Платежи»</h2>
            <Space>
                <span>Количество данных: {dataHome.length}</span>
            </Space>
            <Table dataSource={dataHome} columns={studentColumns} />
            <h2>Таблица «Прогноз оплат из задолжености»</h2>
            <Space>
                <span>Количество данных: {dat.length}</span> <Button onClick={openFileDB}>Загрузить из файла</Button>
                {/* <input type="file" accept=".xlsx" id="fileData" onChange={handleFileChange} hidden /> */}

            </Space>
            <Form
                form={form}
                layout="horizontal"
                onFinish={loadFileOnServer}

            >
                <Space>

                    <Form.Item
                        label="Диапозон дат"
                        name="revDate"
                        valuePropName="checked"
                        rules={[{ required: false }]}
                        

                    >
                        <Checkbox value={false}/>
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

                    <Form.Item
                        label="Загрузить документ xlsx"
                        name="document"
                        rules={[{ required: true }]}
                        hidden
                    >
                        <Input
                            type="file"
                            accept=".xlsx"
                            id="fileData"
                            onChange={handleFileChange}
                        />
                    </Form.Item>
                    <Form.Item hidden>
                        <Button type="primary" htmlType="submit" hidden id="fileDataFormButton">
                            Загрузить
                        </Button>
                    </Form.Item>
                </Space>

            </Form>

            <Table dataSource={dat} columns={paymentForecastColumns} />
            <h2>Таблица «Доли»</h2>
            <Space>
                <span>Количество данных: {dataHome.length}</span>
            </Space>
            <Table dataSource={dataHome} columns={dolColumns} />
            <h2>Таблица «Задолжености»</h2>
            <Space>

                {dataHomeDebt.length > 0 ? <><span>Количество данных: {dataHomeDebt.length}</span> <Button onClick={exportDataToXslx}>Выгрузка</Button></> : <></>}
            </Space>
            {dataHomeDebt.length > 0 ? <Table dataSource={dataHomeDebt} columns={othColumns} /> : <><h4>Задолженостей нет</h4></>}


        </>
    );
}