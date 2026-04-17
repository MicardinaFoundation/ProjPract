import { request, useModel } from "@umijs/max";
import { Button, message, Popconfirm, Space, Table, TableProps } from "antd";
import ErrorHandler from "../ErrorHandler";
import { Column, Pie } from "@ant-design/charts";
import * as XLSX from 'xlsx';

export default function (props: any) {
    const { data, setData, loadVariants } = useModel('variantModel');
    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel } = useModel('variantAddModel');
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
                {/* <a onClick={() => handleDiplicate(record.id)}>Diplicate</a> */}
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



    const handleStudentRemove = (id: number) => {
        request(`/api/Calculator?id=${id}`, { method: 'DELETE' }).then((newRow: Variant) => {
            loadVariants();
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status))
        }).finally(() => {
            form.resetFields();
            setIsModalCreateOpen(false);
        })


        setData(data.filter(x => x.id != id))
    }




    // const calculateGraphData = () => {
    //     let dt = options.map(item => ({
    //         groupName: item.cathegories,
    //         id: item.idChanged,
    //         count: 0
    //     }))

    //     for (let i = 0; i < dt.length; i++) {
    //         let sum = 0;
    //         for (let j = 0; j < data.length; j++) {
    //             if (dt[i].id == parseInt(data[j].CompanyCode)) sum++
    //         }
    //         dt[i].count = sum
    //     }

    //     const cleanData = dt.map(item => ({
    //         type: item.groupName,
    //         value: item.count
    //     }))
    //     console.log(dt);
    //     return cleanData;
    // };

    // const cleanData = calculateGraphData();
    // const config = {
    //     data: cleanData,
    //     xField: 'type',
    //     yField: 'value',
    //     colorField: 'type',
    // };
    // <Column {...config} />;
    // const config = {
    //     data: cleanData,
    //     angleField: 'value',
    //     colorField: 'type'
    // }

    // const exportDataToXslx = (data: any[]) => {

    //     const preparedData = data.map(item => ({
    //         'Имя': item.name,
    //         'Фамилия': item.namsName,
    //         'Номер': item.numb,
    //         'Описание': item.description,
    //         'Группа': item.groupId,
    //     }))



    //     const worksheet = XLSX.utils.json_to_sheet(preparedData);
    //     const workbook = XLSX.utils.book_new();
    //     XLSX.utils.book_append_sheet(workbook, worksheet, 'Data');
    //     XLSX.writeFile(workbook, `data(${Date.now()}).xlsx`);
    // }



    // const handleDiplicate = (id: number) => {
    //     request(`/api/Calculator/DiplicateVariant${id}`, { method: 'PUT', data: id }).then((data: any) => {
    //         loadVariants();
    //         console.log(data)
    //     }).catch((resp: any) => {
    //         message.error(ErrorHandler(resp.response.status) + `. /api/Calculator/DiplicateVariant${id}`)
    //     })
    // }

    return (
        <>
            <Space>
                <Button onClick={() => setIsModalCreateOpen(true)}>Add Student</Button>
                <span>Количество данных: {data.length}</span>
                {/* <Button onClick={() => exportDataToXslx(data)}>Export Contacts</Button> */}
            </Space>

            <Table dataSource={convData} columns={studentColumns} />;
            {/* <Pie {...config} /> */}
            {/* <h2>Диаграмма кол-ва пользователей по группам</h2> */}
            {/* <Column {...config} />; */}
        </>
    );
}