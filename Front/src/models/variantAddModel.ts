import ErrorHandler from "@/components/ErrorHandler";
import { request, useModel } from "@umijs/max";
import { message } from "antd";
import React, { useState } from "react";

// src/models/user.ts
export default () => {
    const { data, setData, setFile, file, loadVariants, clear, clearFile } = useModel('variantModel');
    const [isModalCreateOpen, setIsModalCreateOpen] = useState(false);
    const [isModalUploadOpen, setIsModalUploadOpen] = useState(false);
    const [isModalExportOpen, setIsModalExportOpen] = useState(false);
    const { options, setOptions } = useModel('variantCathModel');
    const { form } = useModel('formModel');

    let clearTag : boolean;
    const handleCreateCancel = () => {
        setIsModalCreateOpen(false);
        form.resetFields();
    };
    const handleUploadCancel = () => {
        setIsModalUploadOpen(false);
        form.resetFields();
    };
    const handleExportCancel = () => {
        setIsModalExportOpen(false);
        form.resetFields();
    };


    const handleVariantAdd = (values: Variant) => {
        request('/api/Home/', { method: 'PUT', data: values }).then((newRow: Variant) => {
            console.log(newRow);
            setData([newRow, ...data])
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status))
        }).finally(() => {
            form.resetFields();
            setIsModalCreateOpen(false);
        })
    };
    // const handleVariantImport = (values: Variant) => {
    //     request('/api/Home/', { method: 'PUT', data: values }).then((newRow: Variant) => {
    //         console.log(newRow);
    //         setData([newRow, ...data])
    //     }).catch((resp: any) => {
    //         message.error(ErrorHandler(resp.response.status))
    //     }).finally(() => {
    //         form.resetFields();
    //         setIsModalCreateOpen(false);
    //     })
    // };

    const handleFileChange = (event) => {
        setFile(event.target.files[0]);
    };


    const handleCompanyAdd = (values: Company) => {
        request('/api/Home/CompanyAdd', { method: 'PUT', data: values }).then((newRow: Company) => {
            console.log(newRow);
            setOptions([newRow, ...options])
        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status))
        }).finally(() => {
            form.resetFields();
            setIsModalCreateOpen(false);
        })
    };

    const handleUpload = (id: number) => {
        if (!file) {
            //setUploadStatus('Выберите файл');
            return;
        }
        const formData = new FormData();
        formData.append('file', file);


        request(`/api/Home/UploadFromXlsxFile`, { method: 'POST', data: formData, params: {clear: clear,}}).then((data: any) => {
            loadVariants();
            console.log(data);
            console.log(`/api/Home/UploadFromXlsxFile/${clear}`);

        }).catch((resp: any) => {
            message.error(ErrorHandler(resp.response.status))
        })
        .finally(() => {
             form.resetFields();
             setIsModalUploadOpen(false);
         })
    }


    return { isModalCreateOpen, setIsModalCreateOpen, handleVariantAdd, handleCreateCancel, handleCompanyAdd, handleFileChange, handleUpload, handleUploadCancel, isModalUploadOpen, setIsModalUploadOpen, isModalExportOpen, setIsModalExportOpen, handleExportCancel };
};