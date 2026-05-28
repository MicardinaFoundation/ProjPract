import { Button, Checkbox, Form, Input, message, Modal, Select, Switch } from "antd";
import FormVariantEditor from "../FormVariantEditor";
import { request, useModel } from "@umijs/max";
import * as XLSX from 'xlsx';
import ErrorHandler from "../ErrorHandler";


export default function (props: any) {

    const { isModalUploadOpen, setIsModalUploadOpen, handleExportCancel, handleUpload, handleFileChange, isModalExportOpen, setIsModalExportOpen } = useModel('variantAddModel');
    const { data, dataHome, dataHomeDebt, setData, setFile, file, loadVariants, clear, clearFile, ex1, ex2, ex3, ex4, ex1toggle, ex2toggle, ex3toggle, ex4toggle } = useModel('variantModel');
    //const { options, setOptions } = useModel('variantCathModel');
    const { form } = useModel('formModel');




    const handleExp1 = (event) => {
        ex1toggle(event);
    };
    const handleExp2 = (event) => {
        ex2toggle(event);
    };
    const handleExp3 = (event) => {
        ex3toggle(event);
    };
    const handleExp4 = (event) => {
        ex4toggle(event);
    };




    const exportDataToXslx = async (data: any[]) => {
        const promises: Promise<void>[] = [];
        const workbook = XLSX.utils.book_new();
        if (ex1) {
            promises.push(
                request('/api/Home/GetHome').then((data: any[]) => {
                    const preparedHomeData = data.map(item => ({
                        'Филиал-код': item.companyCode,
                        'Филиал название': item.companyName,
                        'Код клиента': item.clientCompanyCode,
                        'Номер документа': item.documentCode,
                        'Дата документа': item.documentData,
                        'Вид документа': item.documentPayment,
                        'Условие платежа': item.termsOfPayment,
                        'Сумма документа': item.paymentCoust,
                    }))

                    console.log(preparedHomeData);

                    const worksheet = XLSX.utils.json_to_sheet(preparedHomeData);
                    XLSX.utils.book_append_sheet(workbook, worksheet, 'Общее');
                })
                    .catch((resp: any) => {
                        message.error(ErrorHandler(resp.response.status))
                    })
            )
        }
        if (ex2) {
            promises.push(
                request('/api/Home/GetHome').then((data: any[]) => {
                    const preparedHomeData = data.map(item => ({
                        'Филиал-код': item.companyCode,
                        'Филиал название': item.companyName,
                        'Код клиента': item.clientCompanyCode,
                        'Номер док. счёта': item.documentCheckNum,
                        'Дата документа': item.documentCheckData,
                        'Условие платежа': item.termsOfPayment,
                        'Номер док. платежа': item.documentPaymentNum,
                        'Дата док. платежа': item.documentPaymentData,
                        'Кол-во дней до оплаты': item.paydayCount,
                        'Сумма счёта': item.checkCoust,
                        'Сумма платежа': item.paymentCoust,
                        'Сумма платежа к счету': item.paymentToInvoiceAmount,
                        'Остаток': item.remainingAmount,
                    }))

                    console.log(preparedHomeData);


                    const worksheet = XLSX.utils.json_to_sheet(preparedHomeData);

                    XLSX.utils.book_append_sheet(workbook, worksheet, 'Платежи');
                })
                    .catch((resp: any) => {
                        message.error(ErrorHandler(resp.response.status))
                    })
            )
        }
        if (ex3) {

            promises.push(
                request('/api/Home/GetPayment').then((data: any[]) => {
                    const preparedHomeData = data.map(item => ({
                        'Филиал-код': item.companyCode,
                        'Филиал название': item.companyName,
                        'Условие платежа': item.termsOfPayment,
                        'Кол-во дней до оплаты': item.paydayCount,
                        'Доля': item.shareValue,
                    }))

                    console.log(preparedHomeData);


                    const worksheet = XLSX.utils.json_to_sheet(preparedHomeData);

                    XLSX.utils.book_append_sheet(workbook, worksheet, 'Доли');

                })
                    .catch((resp: any) => {
                        message.error(ErrorHandler(resp.response.status))
                    })
            )
        }
        if (ex4) {
            promises.push(
                request('/api/Home/GetPayment').then((data: any[]) => {
                    const preparedHomeData = data.map(item => ({
                        'Филиал-код': item.companyCode,
                        'Код клиента': item.clientCompanyCode,
                        'Доплата/Переплата': item.descriptionDebt,
                        'Сумма': item.remainingAmount,
                    }))

                    console.log(preparedHomeData);


                    const worksheet = XLSX.utils.json_to_sheet(preparedHomeData);

                    XLSX.utils.book_append_sheet(workbook, worksheet, 'Долги');

                })
                    .catch((resp: any) => {
                        message.error(ErrorHandler(resp.response.status))
                    })
            )
        }
        if (promises.length === 0) {
            message.warning('Пожалуйста, выберите хотя бы один чекбокс для экспорта!');
            return;
        }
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


    return (
        <>
            <Modal
                title="Экспорт данных в книгу"
                closable={{ 'aria-label': 'Custom Close Button' }}
                open={isModalExportOpen}
                onOk={() => setIsModalExportOpen(false)}
                onCancel={(handleExportCancel)}
                footer={null}
            >
                <Form
                    form={form}
                    layout="horizontal"
                    onFinish={() => exportDataToXslx(data)}

                >
                    <Form.Item
                        label="Главная страница"
                        name="handleExp1"
                    >
                        <Switch onChange={handleExp1} />
                    </Form.Item>
                    <Form.Item
                        label="Доли"
                        name="handleExp2"
                    >
                        <Switch onChange={handleExp2} />
                    </Form.Item>
                    <Form.Item
                        label="Платежи"
                        name="handleExp3"
                    >
                        <Switch onChange={handleExp3} />
                    </Form.Item>
                    <Form.Item
                        label="Долги"
                        name="handleExp4"
                    >
                        <Switch onChange={handleExp4} />
                    </Form.Item>
                    <Form.Item>
                        <Button type="primary" htmlType="submit">
                            Экспорт
                        </Button>
                    </Form.Item>

                </Form>
            </Modal>


        </>
    );
}