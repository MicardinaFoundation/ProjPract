import { theme } from 'antd';

export const lightTheme = {
    algorithm: theme.defaultAlgorithm, // Стандартный светлый алгоритм
    token: {
        colorPrimary: '#1677ff', // Основной цвет
        colorBgBase: '#ffffff',  // Базовый фон
        headerBg: '#141414',
        headerColor: '#141414',

    },
    components: {
        Button: {
            //colorPrimary: '#1677ff',
            colorAdd: '#00b176',
            //   colorPrimary: '#1677ff',
        },
        Layout: {
            headerBg: '#ffffff',
            headerColor: '#111111',
            siderBg: '#ffffff',
            triggerColor: '#111111',
            //headerColor: '#141414',
        },
        Menu: {
            darkItemBg: '#dadada',
            itemBg: '#fafafa',
            darkItemColor: '#111111',
            darkItemHoverColor: '#111111',
        }

    },
};