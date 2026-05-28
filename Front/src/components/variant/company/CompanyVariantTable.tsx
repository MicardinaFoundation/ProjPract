import { request, useModel } from "@umijs/max";
import { Button, message, Popconfirm, Space, Table, TableProps } from "antd";
import ErrorHandler from "../../ErrorHandler";
import { Column, Pie } from "@ant-design/charts";
import * as XLSX from 'xlsx';

export default function (props: any) {
    const { data, setData, loadVariants, loadCategories } = useModel('variantModel');
    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel } = useModel('variantAddModel');
    const { options, setOptions } = useModel('variantCathModel');


    const { isModalEditOpen, setIsModalEditOpen, handleStudentEditStart, handleStudentEdit, handleEditCancel, handleCompanyEditStart, handleCompanyEdit } = useModel('variantEditModel');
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

    const companyColumns: TableProps<any>['columns'] = [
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
            title: 'Действия',
            key: 'action',
            render: (_, record) => <Space>
                <a onClick={() => handleCompanyEditStart(record.id)}>Edit</a>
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
        request(`/api/Home/DiplicateCompany${id}`, { method: 'PUT', data: id }).then((data: any) => {
            loadCategories();
            console.log(data)
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status) + `. /api/Calculator/DiplicateCompany${id}`)
        })
    }


    const handleStudentRemove = (id: number) => {
        request(`/api/Home/CompanyDelete${id}`, { method: 'DELETE' }).then((newRow: Variant) => {
            loadCategories();
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status))
        }).finally(() => {
            form.resetFields();
            setIsModalCreateOpen(false);
        })


        setData(data.filter(x => x.id != id))
    }

    return (
        <>
            <Space>
                <Button onClick={() => setIsModalCreateOpen(true)}>Добавить данные</Button>
                <span>Количество данных: {options.length}</span>
            </Space>

            <Table dataSource={options} columns={companyColumns} />;
        </>
    );
}