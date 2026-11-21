import { request, useModel } from "@umijs/max";
import { Button, ConfigProvider, FloatButton, message, Popconfirm, Space, Table, TableProps, Tooltip } from "antd";
import ErrorHandler from "../ErrorHandler";
//import Draggable from 'react-draggable';
import { Column, Pie } from "@ant-design/charts";
import * as XLSX from 'xlsx';
import { UserOutlined, FormOutlined, CopyOutlined, DeleteOutlined, ClearOutlined, ExportOutlined, ImportOutlined, FileAddOutlined, SignatureOutlined } from '@ant-design/icons';
import Draggable from 'react-draggable';
import { useEffect, useState } from "react";



export default function (props: any) {
    const { data, setData, loadVariants, file, setFile } = useModel('variantModel');
    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, setIsModalUploadOpen, setIsModalExportOpen } = useModel('variantAddModel');
    const { options, setOptions } = useModel('variantCathModel');


    const { isModalEditOpen, setIsModalEditOpen, handleStudentEditStart, handleStudentEdit, handleEditCancel } = useModel('variantEditModel');
    const { form } = useModel('formModel');

    const convData = data;
    //console.log(data)
    // convData.forEach((el) => {
    //     if (parseInt(el.groupId) < options.length) el.groupId = options[parseInt(el.groupId)].cathegories;
    //     else {
    //         if (parseInt(el.groupId) < options.length)
    //             el.groupId = `<NULL GROUP FOR THIS ID> | <ID = ${el.groupId}> <${el.name}>`
    //     }
    // })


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
            title: 'Номер документа',
            dataIndex: 'documentCode',
            key: 'documentCode',
        },
        {
            title: 'Дата документа',
            dataIndex: 'documentData',
            key: 'documentData',
        },
        {
            title: 'Вид документа',
            dataIndex: 'documentPayment',
            key: 'documentPayment',
        },
        {
            title: 'Условие платежа',
            dataIndex: 'termsOfPayment',
            key: 'termsOfPayment',
        },
        {
            title: 'Сумма документа',
            dataIndex: 'paymentCoust',
            key: 'paymentCoust',
        },
        {
            title: 'Действия',
            key: 'action',
            render: (_, record) => <Space>
                <ConfigProvider
                    theme={{
                        components: {
                            Button: {

                                //обычное состояние
                                // defaultBorderColor: '#19d800', 
                                // //defaultBg: '#62ff4d', 
                                // defaultColor: '#19d800', 

                                //наведение
                                defaultHoverBorderColor: '#19d800',
                                //defaultHoverBg: '#62ff4d',
                                defaultHoverColor: '#19d800',

                                //актив
                                defaultActiveColor: '#119200',
                                defaultActiveBorderColor: '#119200',
                                //defaultActiveBg: '#119200',

                                //отключенный

                            },
                        },
                    }}
                >
                    <Button title="Редактировать" onClick={() => handleStudentEditStart(record.id)} type="default"><FormOutlined /></Button>
                </ConfigProvider>
                <ConfigProvider
                    theme={{
                        components: {
                            Button: {

                                //обычное состояние
                                // defaultBorderColor: '#d8c200', 
                                // //defaultBg: '#d8c200', 
                                // defaultColor: '#d8c200', 

                                //наведение
                                defaultHoverBorderColor: '#cfbb00',
                                //defaultHoverBg: '#cfbb00',
                                defaultHoverColor: '#cfbb00',

                                //актив
                                defaultActiveColor: '#d8c200',
                                defaultActiveBorderColor: '#d8c200',
                                //defaultActiveBg: '#d8c200',

                                //отключенный

                            },
                        },
                    }}
                >
                    <Button title="Дублировать" onClick={() => handleDiplicate(record.id)} type="default"><CopyOutlined /></Button>
                </ConfigProvider>

                <Popconfirm
                    title="Удалить эту запись?"
                    okText="Да"
                    onConfirm={() => handleStudentRemove(record.id)}
                    cancelText="Нет"
                >
                    <Button title="Удалить"><DeleteOutlined /></Button>
                </Popconfirm>
            </Space>
        }
    ]

    const handleDiplicate = (id: number) => {
        request(`/api/Home/DiplicateVariant${id}`, { method: 'PUT', data: id }).then((data: any) => {
            loadVariants();
            console.log(data)
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status) + `. /api/Calculator/DiplicateVariant${id}`)
        })
    }
    const handleClear = () => {
        request(`/api/Home/ClearVariants`, { method: 'DELETE' }).then((data: any) => {
            loadVariants();
            console.log(data)
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status) + `. /api/Home/ClearVariants`)
        })
    }


    const handleStudentRemove = (id: number) => {
        request(`/api/Home?id=${id}`, { method: 'DELETE' }).then((newRow: Variant) => {
            loadVariants();
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status))
        }).finally(() => {
            form.resetFields();
            setIsModalCreateOpen(false);
        })


        setData(data.filter(x => x.id != id))
    }






    //const [uploadStatus, setUploadStatus] = useState('');


    // const handleUpload = async () => {
    //     if (!file) {
    //         setUploadStatus('Выберите файл');
    //         return;
    //     }

    //     const formData = new FormData();
    //     formData.append('file', file);

    //     try {
    //         const response = await fetch('http://localhost:5000/api/ExcelUpload/upload', {
    //             method: 'POST',
    //             body: formData
    //         });

    //         const result = await response.json();

    //         if (response.ok) {
    //             setUploadStatus(`Успешно: ${result.FileName} (${result.FileSize} байт)`);
    //         } else {
    //             setUploadStatus(`Ошибка: ${result.Message || 'Неизвестная ошибка'}`);
    //         }
    //     } catch (error) {
    //         setUploadStatus(`Ошибка сети: ${error.message}`);
    //     }
    // };



    const [isFloatButtonOpen, setIsFloatButtonOpen] = useState(false);

    useEffect(() => {
        // Показываем tooltip автоматически после монтирования компонента
        setIsFloatButtonOpen(true);

        // Опционально: скрываем через 5 секунд, чтобы не мешать пользователю
        const timer = setTimeout(() => {
            setIsFloatButtonOpen(false);
        }, 5000);

        return () => clearTimeout(timer);
    }, []);


    return (
        <>
            <Space>
                <span>Количество данных: <b>{data.length}</b></span>
            </Space>

            <Table dataSource={convData} columns={studentColumns} style={{ minWidth: 1000 }} />

            <FloatButton.Group
                trigger="click"
                type="primary"
                placement="left"
                open={isFloatButtonOpen}
                onOpenChange={(visible) => setIsFloatButtonOpen(visible)}
                style={{ insetInlineEnd: 24 }}
                icon={<SignatureOutlined />}
            >
                <ConfigProvider
                    theme={{
                        components: {
                            Button: {

                                //обычное состояние
                                // defaultBorderColor: '#00e000', 
                                // //defaultBg: '#00e000', 
                                // defaultColor: '#00e000', 

                                //наведение
                                defaultHoverBorderColor: '#00e000',
                                //defaultHoverBg: '#00e000',
                                defaultHoverColor: '#00e000',

                                //актив
                                defaultActiveColor: '#00c200',
                                defaultActiveBorderColor: '#00c200',
                                //defaultActiveBg: '#00c200',

                                //отключенный

                            },
                        },
                    }}
                >
                    {/* <Button title="Импорт данных" onClick={() => setIsModalUploadOpen(true)}><ImportOutlined /></Button> */}
                    <FloatButton tooltip="Добавить данные" onClick={() => setIsModalCreateOpen(true)} icon={<FileAddOutlined />} />
                </ConfigProvider>

                <ConfigProvider
                    theme={{
                        components: {
                            Button: {

                                //обычное состояние
                                // defaultBorderColor: '#00e9f1', 
                                // //defaultBg: '#00e9f1', 
                                // defaultColor: '#00e9f1', 

                                //наведение
                                defaultHoverBorderColor: '#00e9f1',
                                //defaultHoverBg: '#00e9f1',
                                defaultHoverColor: '#00e9f1',

                                //актив
                                defaultActiveColor: '#00c2c9',
                                defaultActiveBorderColor: '#00c2c9',
                                //defaultActiveBg: '#00c2c9',

                                //отключенный

                            },
                        },
                    }}
                >
                    {/* <Button title="Импорт данных" onClick={() => setIsModalUploadOpen(true)}><ImportOutlined /></Button> */}
                    <FloatButton tooltip="Импорт данных" onClick={() => setIsModalUploadOpen(true)} icon={<ImportOutlined />} />
                </ConfigProvider>


                <ConfigProvider
                    theme={{
                        components: {
                            Button: {

                                //обычное состояние
                                // defaultBorderColor: '#f1b100', 
                                // //defaultBg: '#f1b100', 
                                // defaultColor: '#f1b100', 

                                //наведение
                                defaultHoverBorderColor: '#f1b100',
                                //defaultHoverBg: '#f1b100',
                                defaultHoverColor: '#f1b100',

                                //актив
                                defaultActiveColor: '#dfa300',
                                defaultActiveBorderColor: '#dfa300',
                                //defaultActiveBg: '#dfa300',

                                //отключенный

                            },
                        },
                    }}
                >
                    {/* <Button title="Экспорт данных" onClick={() => setIsModalExportOpen(true)}><ExportOutlined /></Button> */}
                    <FloatButton tooltip="Экспорт данных" onClick={() => setIsModalExportOpen(true)} icon={<ExportOutlined />} />
                </ConfigProvider>

                <ConfigProvider
                    theme={{
                        components: {
                            Button: {

                                //обычное состояние
                                // defaultBorderColor: '#f10000', 
                                // //defaultBg: '#f10000', 
                                // defaultColor: '#f10000', 

                                //наведение
                                defaultHoverBorderColor: '#f10000',
                                //defaultHoverBg: '#f10000',
                                defaultHoverColor: '#f10000',

                                //актив
                                defaultActiveColor: '#a50000',
                                defaultActiveBorderColor: '#a50000',
                                //defaultActiveBg: '#a50000',

                                //отключенный

                            },
                        },
                    }}
                >
                    <Popconfirm
                        title="Будут удалены все данные в базе. Продолжить?"
                        okText="Да"
                        onConfirm={() => handleClear()}
                        cancelText="Нет"
                    >
                        {/* <Button title="Очистить данные"><ClearOutlined /></Button> */}
                        <FloatButton tooltip="Очистить данные" icon={<ClearOutlined />} />
                    </Popconfirm>
                </ConfigProvider>

                {/* <FloatButton icon={<CommentOutlined />} /> */}
            </FloatButton.Group>
        </>
    );
}