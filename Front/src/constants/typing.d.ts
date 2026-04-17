// type Variant = {
//     id: number;
//     lastName: string;
//     firstName: string;
//     midName?: string;
//     group: string;
// }
type Variant = {
    id: number;
    CompanyCode: string;
    CompanyName: string;
    DocumentCode: number;
    DocumentData: string;
    IsDocumentPayment: string;
    TermsOfPayment: string;
    PaymentCoust: string;
}

type Company = {
    id: number;
    CompanyCode: number;
    CompanyName: string;
}
// "id": 23,
//             "namsName": "MAX",
//             "groupId": 3,
//             "name": "Parkovka",
//             "numb": 333333,
//             "description": "aasd",
//             "createdAt": "2025-12-10T21:56:14.009995",
//             "updatedAt": "2025-12-11T05:32:23.6090871"