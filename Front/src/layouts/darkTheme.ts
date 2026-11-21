import { Layout, Menu, theme } from 'antd';

export const darkTheme = {
    algorithm: theme.darkAlgorithm, // Темный алгоритм от antd
    token: {
        colorPrimary: '#722ed1',      // Фиолетовый акцент для темной темы
        colorBgBase: '#141414',       // Темный фон
    },
    components: {
        Button: {
            colorPrimary: '#722ed1',
        },
        Layout: {
            headerBg: '#111111',
            headerColor: '#ffffff',
            siderBg: '#111111',
            triggerColor: '#ffffff',
            //headerColor: '#141414',
        },
        Menu: {
            darkItemBg: '#111111',
            darkItemColor: '#ffffff',
        }
    },
};
