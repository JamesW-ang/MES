# 设备端 MES 通讯标准（JSON）

本说明与 **A项目_设备端mes功能开发_标准V2.0** 兼容，设备商按此格式发送数据，MES 负责接收、解析与清洗后入库。

## 通讯方式

- **串口**：设备通过串口发送 JSON 文本，单条或多条（换行 `\r\n` 或分隔符 `||` 分隔）。
- **编码**：UTF-8。
- **粘包**：MES 支持缓冲与拆包，自动识别完整 JSON 对象并解析。

## 报文类型 msgType

| 值       | 说明     |
|----------|----------|
| `report` | 生产上报（默认） |
| `heartbeat` | 心跳   |
| `alarm`  | 设备报警 |

## 生产上报 JSON 格式（report）

```json
{
  "msgType": "report",
  "equipmentCode": "EQ001",
  "orderNo": "PO20250219001",
  "productCode": "P001",
  "quantity": 10,
  "passQty": 9,
  "failQty": 1,
  "qualityStatus": "OK",
  "timestamp": "2025-02-19T10:30:00",
  "parameters": {}
}
```

### 字段说明

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| msgType | string | 否 | 默认 `report` |
| equipmentCode | string | **是** | 设备编码 |
| orderNo | string | 否 | 订单号（未绑定时可空，MES 界面选择订单时以界面为准） |
| productCode | string | 否 | 产品编码 |
| quantity | int | 是 | 本批总数量 |
| passQty | int | 否 | 合格数量，与 failQty 二选一或同时提供 |
| failQty | int | 否 | 不良数量 |
| qualityStatus | string | 否 | 单件状态：OK/NG，缺省时由 passQty/failQty 推导 |
| timestamp | string | 否 | 设备时间，ISO8601 或毫秒时间戳 |
| parameters | object | 否 | 扩展键值对 |

### 数据清洗规则（MES 侧）

- equipmentCode 去空格，不可为空。
- quantity &lt; 0 时按 0 处理；passQty/failQty 负值按 0 处理。
- qualityStatus 缺省时：failQty==0 视为合格，否则不合格。
- 解析失败或校验不通过的报文不会入库，并在采集界面显示「清洗失败」原因。

## 报警报文（alarm）

```json
{
  "msgType": "alarm",
  "equipmentCode": "EQ001",
  "timestamp": "2025-02-19T10:35:00",
  "parameters": { "code": "E01", "message": "温度过高" }
}
```

MES 收到后生成设备异常预警，并在「预警提醒」中展示。

## 示例：多条换行发送

```
{"msgType":"report","equipmentCode":"EQ001","orderNo":"PO001","quantity":5,"passQty":5}
{"msgType":"report","equipmentCode":"EQ001","orderNo":"PO001","quantity":3,"passQty":2,"failQty":1}
```

以上两行会解析为两条生产上报并分别入库，同时更新订单完成数量与良率，并触发良率过低预警（若配置了阈值）。
