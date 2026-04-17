import ErrorHandler from "@/components/ErrorHandler";
import { request, useModel } from "@umijs/max";
import { message } from "antd";
import React from "react";

// src/models/user.ts
export default () => {
  //const [data, setData] = React.useState<Variant[]>(studentDataSource);
  const [data, setData] = React.useState<Variant[]>([]);
  const [dataHome, setHomeData] = React.useState<Variant[]>([]);
  const { options, setOptions } = useModel('variantCathModel');
  const { refresh } = useModel('@@initialState');
  //let lData: Variant[];
  let cData: Company[];

  function loadVariants() {
    request('/api/Home/GetHome').then((data: Variant[]) => {
      //lData = data;
      //console.log(data);

      setData(data);
      // lData = data;
      // loadCategories();
    })
      .catch((resp: any) => {
        message.error(ErrorHandler(resp.response.status))
      })
  }
  function loadPaymentToInvoiceVariants() {
    console.log("asdasd");
    request('/api/Home/GetPayment').then((data: Variant[]) => {
      //lData = data;
      console.log(data);

      setHomeData(data);
      // lData = data;
      // loadCategories();
    })
      .catch((resp: any) => {
        message.error(ErrorHandler(resp.response.status))
      })
  }

  const loadCategories = () => {
    request('/api/Home/CompanyView').then((dataCp: Company[]) => {
      cData = dataCp;
      setOptions(dataCp);
    }).catch((resp: any) => {
      message.error(ErrorHandler(resp.response.status))
    })
  }

  return { data, dataHome, setData, setHomeData, loadVariants, loadCategories, loadPaymentToInvoiceVariants };
};