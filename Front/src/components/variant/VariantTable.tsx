import { request, useModel } from "@umijs/max";
import { Button, message, Popconfirm, Space, Table, TableProps } from "antd";
import ErrorHandler from "../ErrorHandler";
import { Column, Pie } from "@ant-design/charts";
import * as XLSX from 'xlsx';

export default function (props: any) {
    const { data, setData, loadVariants, file, setFile} = useModel('variantModel');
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
                <a onClick={() => handleStudentEditStart(record.id)}>Edit</a>
                <a onClick={() => handleDiplicate(record.id)}>Diplicate</a>
                <Popconfirm
                    title="Delete this value?"
                    okText="Yes"
                    onConfirm={() => handleStudentRemove(record.id)}
                    cancelText="No"
                >
                    <a>Delete</a>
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
        request(`/api/Home/ClearVariants`, { method: 'DELETE'}).then((data: any) => {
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


    




    return (
        <>
            <Space>
                <Button onClick={() => setIsModalCreateOpen(true)}>Добавить данные</Button>
                <span>Количество данных: {data.length}</span>
                <Button onClick={() => setIsModalUploadOpen(true)}>Импорт данных</Button>
                <Button onClick={() => setIsModalExportOpen(true)}>Экспорт данных</Button>
                                <Popconfirm
                    title="Clear this data?"
                    okText="Yes"
                    onConfirm={() => handleClear()}
                    cancelText="No"
                >
                    <Button>Clear data</Button>
                </Popconfirm>

            </Space>

            <Table dataSource={convData} columns={studentColumns} />;
        </>
    );
}