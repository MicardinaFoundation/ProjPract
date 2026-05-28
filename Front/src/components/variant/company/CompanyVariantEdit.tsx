import { Form, Input, Modal, Select } from "antd";
import { useModel } from "@umijs/max";
import FormCompanyVariantEditor from "./FormCompanyVariantEditor";

export default function (props: any) {

  const { isModalEditOpen, setIsModalEditOpen, handleStudentEditStart, handleStudentEdit, handleEditCancel, handleCompanyEdit} = useModel('variantEditModel');
      //const { options, setOptions } = useModel('variantCathModel');
    const { form } = useModel('formModel');

    return (
        <>
        <Modal
          title="Редактировать данные"
          closable={{ 'aria-label': 'Custom Close Button' }}
          open={isModalEditOpen}
          onCancel={(handleEditCancel)}
          footer={null}
        >
          <Form
            form={form}
            layout="vertical"
            onFinish={handleCompanyEdit}

          >
            <Form.Item name="id" hidden>
              <Input />
            </Form.Item>
            <FormCompanyVariantEditor />
          </Form>
        </Modal>



        </>
    );
}