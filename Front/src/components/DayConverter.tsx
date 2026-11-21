import dayjs from "dayjs";
export default function (resp: string) : string {

    let currentDateFormat = resp

    if(resp.at(-8) != "T") {
        currentDateFormat = dayjs(currentDateFormat).format('DD.MM.YYYY')
        return(currentDateFormat);
    }
    else {
        currentDateFormat = currentDateFormat.slice(0,-8)
        currentDateFormat = dayjs(currentDateFormat).format('DD.MM.YYYY')
        return(currentDateFormat);
    }
}