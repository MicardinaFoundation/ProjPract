import { Button, DatePicker, Empty, Form, Input, InputNumber, message, Modal, Popconfirm, Space, Table, Tooltip, Upload } from "antd";
import { useCallback, useEffect, useState } from "react";
import { addItem, deleteItem, editItem, importExcel, duplicateItem } from "@/services/forecast";
import { EntityConfig, FieldConfig } from "@/services/forecastConfig";
import {
  PlusOutlined, EditOutlined, DeleteOutlined,
  UploadOutlined, SearchOutlined, ReloadOutlined,
  CopyOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';
interface Props {
  config: EntityConfig;
  fetchFn: () => Promise<any[]>;
}

const CrudTable: React.FC<Props> = ({ config, fetchFn }) => {
  const [data, setData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [editingRecord, setEditingRecord] = useState<any | null>(null);
  const [searchText, setSearchText] = useState('');
  const [form] = Form.useForm();

  // ─── Загрузка данных ───
  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const result = await fetchFn();
      setData(Array.isArray(result) ? result : []);
    } catch (e) {
      message.error('Ошибка загрузки данных');
    } finally {
      setLoading(false);
    }
  }, [fetchFn]);

  useEffect(() => {
    loadData();
  }, [loadData]);
  // ─── Фильтрация ───
  const filteredData = data.filter((row) =>
    Object.values(row).some((val) =>
      String(val ?? '').toLowerCase().includes(searchText.toLowerCase()),
    ),
  );

  // ─── Открыть модалку добавления ───
  const openAddModal = () => {
    setEditingRecord(null);
    form.resetFields();
    setModalOpen(true);
  };

  // ─── Открыть модалку редактирования ───
  const openEditModal = (record: any) => {
    setEditingRecord(record);
    const formValues: any = { ...record };

    // Конвертируем даты для DatePicker
    config.fields.forEach((f) => {
      if (f.type === 'date' && record[f.name]) {
        formValues[f.name] = dayjs(record[f.name]);
      }
      if (f.type === 'percent' && record[f.name] != null) {
        // formValues[f.name] = record[f.name] * 100;
        formValues[f.name] = record[f.name];
      }
    });

    form.setFieldsValue(formValues);
    setModalOpen(true);
  };

  // ─── Сохранение (добавление/редактирование) ───
  const handleSubmit = async () => {
    try {
      const values = await form.validateFields();
      const payload: any = { ...values };

      // Конвертируем даты в строки
      config.fields.forEach((f) => {
        if (f.type === 'date' && payload[f.name]) {
          payload[f.name] = payload[f.name].format('YYYY-MM-DD');
        }
        if (f.type === 'month' && payload[f.name] && typeof payload[f.name] === 'object') {
          payload[f.name] = payload[f.name].format('YYYY.MM');
        }
        if (f.type === 'percent' && payload[f.name] != null) {
          // payload[f.name] = payload[f.name] / 100;
          payload[f.name] = payload[f.name];
        }
      });

      if (editingRecord) {
        payload.id = editingRecord.id;
        await editItem(config.apiEntity, payload);
        message.success('Запись обновлена');
      } else {
        await addItem(config.apiEntity, payload);
        message.success('Запись добавлена');
      }

      setModalOpen(false);
      form.resetFields();
      loadData();
    } catch (e: any) {
      if (e?.errorFields) return; // ошибка валидации формы
      message.error('Ошибка сохранения');
    }
  };

  // ─── Удаление ───
  const handleDelete = async (id: number) => {
    try {
      await deleteItem(config.apiEntity, id);
      message.success('Запись удалена');
      loadData();
    } catch {
      message.error('Ошибка удаления');
    }
  };
  // ─── Удаление ───
  const handleDuplicate = async (id: number) => {
    try {
      await duplicateItem(config.apiEntity, id);
      message.success('Запись дублирована');
      loadData();
    } catch {
      message.error('Ошибка дублирования');
    }
  };

  // ─── Импорт из Excel ───
  const handleImport = async (file: File, clear: boolean) => {
    if (!config.importApi) return;
    try {
      const res = await importExcel(config.importApi, file, clear);
      message.success(res?.message || 'Импорт завершён');
      loadData();
    } catch {
      message.error('Ошибка импорта файла');
    }
  };

  // ─── Генерация колонок таблицы ───
  console.log(data)
  const columns: any[] = config.fields.map((f: FieldConfig) => ({
    title: f.label,
    dataIndex: f.name,
    key: f.name,
    width: f.width,
    render: (val: any) => {
      if (f.type === 'date') return val ? dayjs(val).format('DD.MM.YYYY') : '—5';
      if (f.type === 'number') return val?.toLocaleString('ru-RU') ?? '—6';
      // if (f.type === 'percent') return val != null ? `${(val * 100).toFixed(0)}%` : '—3';
      if (f.type === 'percent') return val != null ? `${val}%` : '—3';
      return val ?? '—8';
    },
  }));

  columns.push({
    title: 'Действия',
    key: 'actions',
    width: 120,
    fixed: 'right' as const,
    render: (_: any, record: any) => (
      <Space size="small">
        <Tooltip title="Редактировать">
          <Button
            type="text"
            size="small"
            icon={<EditOutlined />}
            onClick={() => openEditModal(record)}
          />
        </Tooltip>
        <Tooltip title="Дублировать">
          <Button
            type="text"
            size="small"
            icon={<CopyOutlined />}
            onClick={() => handleDuplicate(record.id)}
          />
        </Tooltip>
        <Popconfirm
          title="Удалить запись?"
          description="Действие нельзя отменить"
          onConfirm={() => handleDelete(record.id)}
          okText="Удалить"
          cancelText="Отмена"
          okButtonProps={{ danger: true }}
        >
          <Tooltip title="Удалить">
            <Button type="text" size="small" danger icon={<DeleteOutlined />} />
          </Tooltip>
        </Popconfirm>
      </Space>
    ),
  });

  // ─── Генерация полей формы ───
  const renderFormField = (field: FieldConfig) => {
    switch (field.type) {
      case 'number':
        return <InputNumber style={{ width: '100%' }} precision={0} />;
      case 'date':
        return <DatePicker style={{ width: '100%' }} format="DD.MM.YYYY" />;
      case 'month':
        return <Input placeholder="2026.09" style={{ width: '100%' }} />;
      case 'percent':
        return (
          <InputNumber
            style={{ width: '100%' }}
            min={0}
            max={100}
            precision={0}
            addonAfter="%"
          />
        );
      default:
        return <Input style={{ width: '100%' }} />;
    }
  };

  return (
    <div>
      {/* ─── Панель инструментов ─── */}
      <div style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between', flexWrap: 'wrap', gap: 12 }}>
        <Space wrap>
          <Button type="primary" icon={<PlusOutlined />} onClick={openAddModal}>
            Добавить
          </Button>

          {config.canImport && (
            <Upload
              accept=".xlsx,.xls"
              showUploadList={false}
              beforeUpload={(file) => {
                Modal.confirm({
                  title: 'Импорт из Excel',
                  content: 'Очистить существующие данные перед импортом?',
                  okText: 'Очистить и импортировать',
                  cancelText: 'Добавить к существующим',
                  onOk: () => handleImport(file, true),
                  onCancel: () => handleImport(file, false),
                });
                return false;
              }}
            >
              <Button icon={<UploadOutlined />}>Импорт из Excel</Button>
            </Upload>
          )}

          <Button icon={<ReloadOutlined />} onClick={loadData}>
            Обновить
          </Button>
        </Space>

        <Input
          placeholder="Поиск по всем полям..."
          prefix={<SearchOutlined />}
          style={{ width: 280 }}
          value={searchText}
          onChange={(e) => setSearchText(e.target.value)}
          allowClear
        />
      </div>

      {/* ─── Таблица ─── */}
      <Table
        columns={columns}
        dataSource={filteredData}
        rowKey="id"
        loading={loading}
        pagination={{ pageSize: 15, showSizeChanger: true, showTotal: (t) => `Всего: ${t}` }}
        scroll={{ x: 'max-content' }}
        size="middle"
        locale={{
          emptyText: <Empty description="Нет данных" />,
        }}
      />

      {/* ─── Модальное окно ─── */}
      <Modal
        title={editingRecord ? `Редактирование записи #${editingRecord.id}` : 'Новая запись'}
        open={modalOpen}
        onOk={handleSubmit}
        onCancel={() => {
          setModalOpen(false);
          form.resetFields();
        }}
        okText="Сохранить"
        cancelText="Отмена"
        destroyOnClose
        width={520}
      >
        <Form form={form} layout="vertical" style={{ marginTop: 16 }}>
          {config.fields.map((field) => (
            <Form.Item
              key={field.name}
              name={field.name}
              label={field.label}
              rules={[
                {
                  required: field.required,
                  message: `Заполните поле "${field.label}"`,
                },
              ]}
            >
              {renderFormField(field)}
            </Form.Item>
          ))}
        </Form>
      </Modal>
    </div>
  );
};

export default CrudTable;