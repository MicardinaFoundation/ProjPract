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

type ShareValueVariant = {
    companyCode: number;
    companyName: string;
    paymentCoust: number;
    paymentDate: string;
    shareValue: number;
    termsOfPayment: number;
}
type Ssd = {
    companyCode: number;
    companyName: string;
    paydayCount: number;
    payloadCoust: number;
    payloadDate: string;
    paymentCoust: number;
    paymentDate: string;
    shareValue: number;
    termsOfPayment: number;
}

type CS = {
    companyCode: number;
    paymentMoney: Ssd[];
    paymentShare: ShareValueVariant[];
    sharesValue: any;
    inputComp: InpComp[];
    idx: number;
}
type InpComp = {
    companyIndvCode: number;
    forecastClaim: number;
    plannedDate: any;
}
type InpCosdmp = {
    companyCode: any;
    forecastClaim: any;
    plannedDate: any;
}
type CompStat = {
    companyIndvCode: number;
    companyName: string;
    viruchka: any;
    zadolzhenost: any;
    finalSum: any;
}
type Fin = {
    viruchka: any;
    zadolzhenost: any;
    finalSum: any;
}
type SCSI = {
    file: any,
    sales: InpCosdmp[]
}