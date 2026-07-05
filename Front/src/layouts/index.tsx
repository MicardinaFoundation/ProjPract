import { Link, Outlet } from 'umi';
import './index.css';
import { Breadcrumb, Button, ConfigProvider, Layout, Menu, Space, theme } from 'antd';
import JoinLogicButton from '@/components/JoinLogicButton';
import { useState } from 'react';
import { lightTheme } from './lightTheme';
import { darkTheme } from './darkTheme';
import { MoonOutlined, SunOutlined, UserOutlined } from '@ant-design/icons';
const { Header, Content, Footer } = Layout;

const items = [
  {
    key: 'home',
    label: <Link to="/">Полный список</Link>
  },
  {
    key: 'WalletAggr',
    label: <Link to="/WalletAggr">Поиск платежей</Link>
  },
  {
    key: 'CompanyManager',
    label: <Link to="/CompanyManager">Менеджер компаний</Link>
  },
  // {
  //   key: 'join',
  //   label: <Link to="/join">Войти</Link>
  // }
]


export default function LayoutPage() {

  // // Хук для получения темного и светлого алгоритмов
  // const { defaultAlgorithm, darkAlgorithm } = theme;

  // Состояние для переключения темы
  const [isDarkMode, setIsDark] = useState(false);

  const currentTheme = isDarkMode ? darkTheme : lightTheme;
  return (
    <ConfigProvider theme={{ ...currentTheme, cssVar: true }}>
      <Layout style={{minHeight: '100vh'}}>
        <Header style={{ display: 'flex', alignItems: 'center' }}>
          <div className="demo-logo" />
          <Menu
            theme="dark"
            mode="horizontal"
            defaultSelectedKeys={['2']}
            items={items}
            style={{ flex: 1, minWidth: 0 }}
          />
          <Space>

            <Button 
              onClick={() => setIsDark(!isDarkMode)}
              type="default"
              title= {`Переключить на ${isDarkMode ? "светлую" : "темную"} тему`}
            >
              {isDarkMode ? <SunOutlined /> : <MoonOutlined />}
            </Button>
            <JoinLogicButton />
          </Space>
        </Header>
        <Content style={{ padding: '0 48px' }}>
          <Breadcrumb
            style={{ margin: '16px 0' }}
          // items={[{ title: 'Home' }, { title: 'List' }, { title: 'App' }]}
          />
          <div
          // style={{
          //   background: colorBgContainer,
          //   minHeight: 280,
          //   padding: 24,
          //   borderRadius: borderRadiusLG,
          // }}
          >
            <Outlet />
          </div>
        </Content>
        <Footer style={{ textAlign: 'center' }}>
          Ant Design ©2025 - {new Date().getFullYear()} Created by Ant UED
        </Footer>
      </Layout>
    </ConfigProvider>
  );
}
