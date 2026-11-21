// import React from 'react';
// import { InboxOutlined } from '@ant-design/icons';
// import type { UploadProps } from 'antd';
// import { Button, Form, Input, message, Switch, Upload } from 'antd';
// import { request, Access, Navigate, useAccess, useModel, history } from "@umijs/max";

// const { Dragger } = Upload;




// const App: React.FC = () => {
//   const [messageApi, contextHolder] = message.useMessage();
//   const handleLogin = (data: any) => {
//       // request('api/auth', { data, method: 'POST' }).then((response: any) => {
//       //     console.log(response);
//       //     localStorage.setItem('auth_token', response.token);
//       //     localStorage.setItem('TAD3E7S%vCgk', response.userIndex);
//       //     localStorage.setItem('userName', response.uName);
//       //     history.push('/');
//       //     //refresh();
//       //     location.reload();
//       // }).catch((resp: any) => {
//       //     let inf = "";
//       //     // switch (resp.response.status) {
//       //     //   case 405:
//       //     //     inf = "Некорректный ответ с сервера!"
//       //     //     break;
//       //     //   default:
//       //     //     inf = "Другая ошибка!"
//       //     //     break;
//       //     // }
//       //     switch (resp.response.status) {
//       //         // --- 4xx Ошибки клиента ---
//       //         case 400:
//       //             inf = "Bad Request: Неверный запрос";
//       //             break;
//       //         case 401:
//       //             inf = "Unauthorized: Требуется авторизация";
//       //             break;
//       //         case 403:
//       //             inf = "Forbidden: Доступ запрещен";
//       //             break;
//       //         case 404:
//       //             inf = "Not Found: Страница не найдена";
//       //             break;
//       //         case 405:
//       //             inf = "Method Not Allowed: Метод не поддерживается";
//       //             break;
//       //         case 408:
//       //             inf = "Request Timeout: Время ожидания истекло";
//       //             break;
//       //         case 429:
//       //             inf = "Too Many Requests: Слишком много запросов";
//       //             break;
  
//       //         // --- 5xx Ошибки сервера ---
//       //         case 500:
//       //             inf = "Internal Server Error: Ошибка сервера";
//       //             break;
//       //         case 502:
//       //             inf = "Bad Gateway: Ошибка шлюза";
//       //             break;
//       //         case 503:
//       //             inf = "Service Unavailable: Сервис временно недоступен";
//       //             break;
//       //         case 504:
//       //             inf = "Gateway Timeout: Шлюз не отвечает";
//       //             break;
  
//       //         // --- Значение по умолчанию ---
//       //         default:
//       //             inf = `Unknown Status: Неизвестный код ошибки (${resp.response.status})`;
//       //     }
//       //     message.error(`${resp.response.data} ${inf}. (👇F12)`);
//       //     console.log(resp);
//       // })
  
//       console.log(data);
//   }

//   const props: UploadProps = {
//     name: 'file',
//     multiple: false,
//     action: handleLogin,
//     onChange(info) {
//       const { status } = info.file;
//       if (status !== 'uploading') {
//         console.log(info.file, info.fileList);
//       }
//       if (status === 'done') {
//         messageApi.success(`${info.file.name} file uploaded successfully.`);
//       } else if (status === 'error') {
//         messageApi.error(`${info.file.name} file upload failed.`);
//       }
//     },
//     onDrop(e) {
//       console.log('Dropped files', e.dataTransfer.files);
//     },
//   };

//   return (
//     <>
//                 <Form
//                     form={form}
//                     layout="vertical"
//                     onFinish={handleUpload}

//                 >
//                     <Form.Item
//                         label="Загрузить документ xlsx"
//                         name="document"
//                         rules={[{ required: true, message: "Введите isDocumentPayment" }]}

//                     >
//                         <Input
//                             type="file"
//                             accept=".xlsx"
//                             onChange={handleFileChange}
//                         />
//                     </Form.Item>
//                     <Form.Item>
//                         <Button type="primary" htmlType="submit">
//                             Загрузить
//                         </Button>
//                     </Form.Item>

//                 </Form>
//     </>
//   );
// };

// export default App;