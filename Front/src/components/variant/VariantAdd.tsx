import { Checkbox, Form, Input, Modal, Select, Switch } from "antd";
import FormVariantEditor from "../FormVariantEditor";
import { useModel } from "@umijs/max";

export default function (props: any) {

    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel } = useModel('variantAddModel');
    //const { options, setOptions } = useModel('variantCathModel');
    const { form } = useModel('formModel');

    return (
        <>
            <Modal
                title="Добавить данные"
                closable={{ 'aria-label': 'Custom Close Button' }}
                open={isModalCreateOpen}
                onOk={() => setIsModalCreateOpen(false)}
                onCancel={(handleCreateCancel)}
                footer={null}
            >
                <Form
                    form={form}
                    layout="vertical"
                    onFinish={handleVariantAdd}

                >
                    <FormVariantEditor />
                    <Form.Item
                        label="Вид платежа"
                        name="IsDocumentPayment"
                    >
                        <Switch checkedChildren="Счёт" unCheckedChildren="Платёж"/>
                        {/* <Checkbox>Checkbox</Checkbox> */}
                    </Form.Item>
                    <Form.Item
                        label="Дата документа"
                        name="documentData"
                        rules={[{ required: true, message: "Введите isDocumentPayment" }]}

                    >
                        <Input type={"date"} />
                    </Form.Item>
                </Form>
            </Modal>


        </>
    );
}