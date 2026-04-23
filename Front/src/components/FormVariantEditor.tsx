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
        label="Код клиента"
        name="clientCompanyCode"
        rules={[{ required: true, message: "Введите ваше clientCompanyCode" }]}
      >
        <Input placeholder="Введите clientCompanyCode" type={"number"} />
      </Form.Item>
      <Form.Item
        label="Условие платежа"
        name="termsOfPayment"
        rules={[{ required: false, message: "Введите termsOfPayment" }]}
      >
        <Input placeholder="Введите description" type={"number"} />
      </Form.Item>
      <Form.Item
        label="Сумма документа"
        name="paymentCoust"
        rules={[{ required: false, message: "Введите paymentCoust" }]}
      >
        <Input placeholder="Введите paymentCoust" type={"number"} />
      </Form.Item>
      {/* <Form.Item
        label="Дата документа"
        name="isDocumentPayment"
        rules={[{ required: false, message: "Введите isDocumentPayment" }]}
      >
        <Input placeholder="Введите isDocumentPayment" type={"checkbox"} />
      </Form.Item>
      <Form.Item
        label="Дата документа"
        name="documentData"
      >
        <Input type={"date"}/>
      </Form.Item> */}
      {/* <Form.Item
        label="Сумма документа"
        name="paymentCoust"
        rules={[{ required: false, message: "Введите paymentCoust" }]}
      >
        <DatePicker showTime />
      </Form.Item> */}
      <Form.Item>
        <Button type="primary" htmlType="submit">
          Отправить
        </Button>
      </Form.Item>
    </>
  );
}