import { Button, Checkbox, Form, Input, Modal, Select, Switch } from "antd";
import FormVariantEditor from "../FormVariantEditor";
import { useModel } from "@umijs/max";

export default function (props: any) {

    const { isModalUploadOpen, setIsModalUploadOpen, handleUploadCancel, handleUpload, handleFileChange } = useModel('variantAddModel');
    const { data, setData, setFile, file, loadVariants, clear, clearFile } = useModel('variantModel');
    //const { options, setOptions } = useModel('variantCathModel');
    const { form } = useModel('formModel');

    

    const handleDev = (event) => {
        clearFile(event);
    };


    return (
        <>
            <Modal
                title="Добавить данные"
                closable={{ 'aria-label': 'Custom Close Button' }}
                open={isModalUploadOpen}
                onOk={() => setIsModalUploadOpen(false)}
                onCancel={(handleUploadCancel)}
                footer={null}
            >
                <Form
                    form={form}
                    layout="vertical"
                    onFinish={handleUpload}

                >
                    <Form.Item
                        label="Загрузить документ xlsx"
                        name="document"
                        rules={[{ required: true, message: "Введите isDocumentPayment" }]}

                    >
                        <Input
                            type="file"
                            accept=".xlsx"
                            onChange={handleFileChange}
                        />
                    </Form.Item>
                    <Form.Item
                        label="Перезапись данных"
                        name="overwriteDocData"
                    >
                        <Switch onChange={handleDev}/>
                    </Form.Item>
                    <Form.Item>
                        <Button type="primary" htmlType="submit">
                            Загрузить
                        </Button>
                    </Form.Item>

                </Form>
            </Modal>


        </>
    );
}