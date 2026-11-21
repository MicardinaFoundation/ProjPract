import { Alert, Card, Tabs, Tag, Typography } from "antd";
import { useState } from "react";
import { history } from '@umijs/max';
import CrudTable from "./CRUD-ForecastTable";
import { ENTITIES } from "@/services/forecastConfig";
import { DatabaseOutlined, ArrowLeftOutlined } from '@ant-design/icons';
import { getActualShipments, getContracts, getContractTerms, getOrders, getPayments, getShipmentShares, getSupplierDebts, getSuppliers } from '@/services/forecast';
import styles from '@/pages/ForecastManager.less';
const { Title, Text } = Typography;

// Маппинг ключа сущности → функция загрузки
const FETCH_MAP: Record<string, () => Promise<any[]>> = {
  suppliers: getSuppliers,
  contracts: getContracts,
  contractTerms: getContractTerms,
  shipmentShares: getShipmentShares,
  debts: getSupplierDebts,
  shipments: getActualShipments,
  payments: getPayments,
  orders: getOrders,
};


const ReferenceDataPage: React.FC = () => {
    const [activeTab, setActiveTab] = useState('suppilers');

    const activeEntity = ENTITIES.find((e) => e.key === activeTab)!;

    const tabItems = ENTITIES.map((entity) => ({
    key: entity.key,
    label: (
      <span>
        {entity.icon} {entity.title}
      </span>
    ),
    children: (
      <div>
        <Alert
          message={entity.description}
          type={entity.canImport ? 'info' : 'warning'}
          showIcon
          style={{ marginBottom: 16 }}
          action={
            <Tag color={entity.canImport ? 'blue' : 'orange'}>
              {entity.canImport ? 'Импорт из внешней системы' : 'Ручной ввод'}
            </Tag>
          }
        />
        <CrudTable config={entity} fetchFn={FETCH_MAP[entity.key]} />
      </div>
    ),
  }));

  return (
<div className={styles.container}>
      {/* ─── Шапка страницы ─── */}
      <div className={styles.header}>        
        <div>
          <Title level={3} style={{ margin: 0, color: '#fff' }}>
            <DatabaseOutlined style={{ marginRight: 12 }} />
            Управление данными
          </Title>
          <Text style={{ color: 'rgba(255,255,255,0.75)' }}>
            Просмотр и редактирование справочников и данных учёта
          </Text>
        </div>
        <button
          className={styles.backButton}
          onClick={() => history.push('/ForecastingCircust')}
        >
          <ArrowLeftOutlined /> Вернуться к расчёту
        </button>
      </div>

      <Card className={styles.tabsCard}>
        <Tabs
          activeKey={activeTab}
          onChange={setActiveTab}
          items={tabItems}
          tabBarStyle={{ marginBottom: 24 }}
        />
      </Card>
    </div>
  );
};

export default ReferenceDataPage;

