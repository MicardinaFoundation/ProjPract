import { Checkbox, Form, Input, Modal, Select, Switch } from "antd";
import { useModel } from "@umijs/max";
import FormCompanyVariantEditor from "./FormCompanyVariantEditor";

export default function (props: any) {

    const { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel, handleCompanyAdd } = useModel('variantAddModel');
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
                    onFinish={handleCompanyAdd}

                >
                    <FormCompanyVariantEditor />
                </Form>
            </Modal>


        </>
    );
}