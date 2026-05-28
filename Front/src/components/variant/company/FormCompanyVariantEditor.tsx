import { useModel } from "@umijs/max";
import { Button, DatePicker, Form, Input, Select } from "antd";

export default function (props: any) {
  const { options, setOptions } = useModel('variantCathModel');
  const { Option } = Select;
  return (
    <>
      <Form.Item
        label="Филиал-код"
        name="companyCode"
        rules={[{ required: true, message: "Введите ваше companyCode" }]}
      >
        <Input placeholder="Введите companyCode" type={"number"} />
      </Form.Item>

      <Form.Item
        label="Название компании"
        name="companyName"
        rules={[{ required: true, message: "Введите ваше companyName" }]}
      >
        <Input placeholder="Введите companyName" type={"text"} />
      </Form.Item>
      <Form.Item>
        <Button type="primary" htmlType="submit">
          Отправить
        </Button>
      </Form.Item>
    </>
  );
}