import { Link, Outlet } from 'umi';
import './index.css';
import { Breadcrumb, Button, ConfigProvider, GetProp, Layout, Menu, MenuProps, Space, theme, Typography } from 'antd';
import JoinLogicButton from '@/components/JoinLogicButton';
import { useState } from 'react';
import { lightTheme } from './lightTheme';
import { darkTheme } from './darkTheme';
import { AppstoreOutlined, CalendarOutlined, LinkOutlined, MailOutlined, MenuFoldOutlined, MenuUnfoldOutlined, MoonOutlined, SettingOutlined, SunOutlined, UserOutlined } from '@ant-design/icons';
import Sider from 'antd/es/layout/Sider';
import Title from 'antd/es/typography/Title';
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
  {
    key: 'SalesForecast',
    label: <Link to="/SalesForecast">Расчет выручки</Link>
  },
  {
    key: 'forecastingCircust',
    label: <Link to="/ForecastingCircust">Прогнозирование обязательств</Link>
  },
  // {
  //   key: 'join',
  //   label: <Link to="/join">Войти</Link>
  // }
]
type MenuTheme = GetProp<MenuProps, 'theme'>;

type MenuItem = GetProp<MenuProps, 'items'>[number];
const items2: MenuItem[] = [
  {
    key: '1',
    icon: <MailOutlined />,
    label: 'Navigation One',
  },
  {
    key: '2',
    icon: <CalendarOutlined />,
    label: 'Navigation Two',
  },
  {
    key: 'sub1',
    label: 'Navigation Two',
    icon: <AppstoreOutlined />,
    children: [
      { key: '3', label: 'Option 3' },
      { key: '4', label: 'Option 4' },
      {
        key: 'sub1-2',
        label: 'Submenu',
        children: [
          { key: '5', label: 'Option 5' },
          { key: '6', label: 'Option 6' },
        ],
      },
    ],
  },
  {
    key: 'sub2',
    label: 'Navigation Three',
    icon: <SettingOutlined />,
    children: [
      { key: '7', label: 'Option 7' },
      { key: '8', label: 'Option 8' },
      { key: '9', label: 'Option 9' },
      { key: '10', label: 'Option 10' },
    ],
  },
  {
    key: 'link',
    icon: <LinkOutlined />,
    label: (
      <a href="https://ant.design" target="_blank" rel="noopener noreferrer">
        Ant Design
      </a>
    ),
  },
]

const siderStyle: React.CSSProperties = {
  position: 'absolute',
  top: 0,
  bottom: 0,
  insetInlineStart: 0,
  zIndex: 10,
};

export default function LayoutPage() {
  const { Text, Link } = Typography;
  const [collapsed, setCollapsed] = useState(true);
  // // Хук для получения темного и светлого алгоритмов
  // const { defaultAlgorithm, darkAlgorithm } = theme;

  // Состояние для переключения темы
  const [isDarkMode, setIsDark] = useState(false);

  const currentTheme = isDarkMode ? darkTheme : lightTheme;
  return (
    <ConfigProvider theme={{ ...currentTheme, cssVar: true }}>
      <Layout style={{ minHeight: '100vh' }}>
        <Header style={{ display: 'flex', alignItems: 'center' }}>
          {/* <div className="demo-logo" /> */}
          <Space>
            <Text style={{ fontWeight: 700, fontSize: 16 }}>Калькулятор</Text>
          </Space>

          <Menu
            theme="dark"
            mode="horizontal"
            defaultSelectedKeys={['2']}
            style={{ flex: 1, minWidth: 0}}
          />
          <Space>

            <Button
              onClick={() => setIsDark(!isDarkMode)}
              type="default"
              title={`Переключить на ${isDarkMode ? "светлую" : "темную"} тему`}
            >
              {isDarkMode ? <SunOutlined /> : <MoonOutlined />}
            </Button>
            <JoinLogicButton />
          </Space>
        </Header>
        <Layout>
          <Sider
            width={200}
            collapsible
            collapsed={collapsed}
            collapsedWidth="0"
            style={siderStyle}
            trigger={collapsed ? <MenuUnfoldOutlined /> : <MenuFoldOutlined />}
            onCollapse={setCollapsed}
          >
            <div style={{ width: '100%', height: 64 }}>
            </div>
            <Menu
              mode="inline"
              defaultSelectedKeys={['1']}
              defaultOpenKeys={['sub1']}
              style={{ height: '100%', borderInlineEnd: 0, boxShadow: "4px, 4px	" }}
              items={items}
            />
          </Sider>
          <Layout>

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
        </Layout>
      </Layout>
    </ConfigProvider>
  );
}
