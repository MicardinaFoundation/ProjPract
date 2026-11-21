import ErrorHandler from "@/components/ErrorHandler";
import { request, useModel } from "@umijs/max";
import { message } from "antd";
import React from "react";

// src/models/user.ts
export default () => {
  //const [data, setData] = React.useState<Variant[]>(studentDataSource);
  const [data, setData] = React.useState<Variant[]>([]);
  const [dataHome, setHomeData] = React.useState<Variant[]>([]);
  const [file, setFile] = React.useState(null);
  const [clear, clearFile] = React.useState(false);
  const [ex1, ex1toggle] = React.useState(false);
  const [ex2, ex2toggle] = React.useState(false);
  const [ex3, ex3toggle] = React.useState(false);
  const [ex4, ex4toggle] = React.useState(false);
  const [dataHomeDebt, setHomeDebtData] = React.useState<Variant[]>([]);
  const { options, setOptions } = useModel('variantCathModel');
  const { refresh } = useModel('@@initialState');
  //let lData: Variant[];
  let cData: Company[];

  function loadVariants() {
    request('/api/Home/GetHome').then((data: Variant[]) => {
      //lData = data;
      console.log(data);

      setData(data);
      // lData = data;
      // loadCategories();
    })
      .catch((resp: any) => {
        message.error(ErrorHandler(resp.response.status))
        if(resp.response.status == 401 && localStorage.getItem("auth_token")){
            localStorage.removeItem("auth_token");
            localStorage.removeItem("userName");
            localStorage.removeItem("TAD3E7S%vCgk");
            location.reload();

        }
      })
  }
  function loadPaymentToInvoiceVariants() {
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

  function loadPaymentDebtors() {
    request('/api/Home/DebtorsOverpayment').then((data: Variant[]) => {
      //lData = data;
      console.log(data);

      setHomeDebtData(data);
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

  return { data, dataHome, dataHomeDebt, setData, setHomeData, setHomeDebtData, loadVariants, loadCategories, loadPaymentToInvoiceVariants, loadPaymentDebtors, file, setFile, clear, clearFile, ex1, ex2, ex3, ex4, ex1toggle, ex2toggle, ex3toggle, ex4toggle };
};