# 工业设备实时监控平台 · 项目设计文档

> 项目代号：DeviceMonitor
> 目标：用一个体量不大但全链路完整的项目，学习 .NET 8 后端、Vue 3 前端、Redis、RabbitMQ、异步处理、多线程与 Docker 部署。
> 文档更新时间：2026-11-13

## 1. 项目定位

这是一个模拟的工业设备监控系统。设备会持续上报温度、湿度等遥测数据，系统把数据写入数据库，同时提供实时大屏、历史查询、设备管理和批量统计。

项目刻意控制规模：只有设备、遥测数据、统计结果三个核心概念，但覆盖从浏览器到数据库、从消息队列到缓存、从本地开发到 Docker 部署的完整链路。

## 2. 最终使用效果

用户打开 Vue 3 页面后可以：

1. 使用用户名和密码登录，密码在数据库中只保存哈希值。
2. 查看设备列表和设备在线状态。
3. 向系统发送一条模拟遥测数据，并立即在页面上看到更新。
4. 查看某台设备的最新温度、湿度，数据命中 Redis 缓存时明显更快。
5. 按时间范围查询历史数据，结果支持分页。
6. 触发一次批量统计，系统用多线程并行计算多台设备的平均值、最大值、最小值。
7. 在大屏上看到实时刷新的数据曲线和告警颜色。
8. 按时间、用户、操作类型查询业务操作日志。
9. 在 Seq 中查询系统运行日志、接口耗时和异常堆栈。
10. 整个系统通过 Docker Compose 一键启动，前端、后端、数据库、Redis、RabbitMQ、Seq 自动编排。

## 3. 整体架构

```text
浏览器
  │  Vue 3 + Vite
  │  Element Plus + ECharts + SignalR Client
  ▼
Nginx（生产环境）
  │  /             → 前端静态文件
  │  /api          → 后端 API
  │  /hubs         → SignalR 实时通道
  ▼
ASP.NET Core 8 Web API
  ├─ 登录认证 / JWT / 密码哈希
  ├─ Controller / DTO / Validation / Middleware
  ├─ Application Service
  ├─ Repository + EF Core
  ├─ 审计日志记录
  ├─ Redis 客户端（缓存 + TTL）
  ├─ MassTransit 生产者
  ├─ SignalR Hub
  └─ Serilog 日志管道
       │
       ├──→ PostgreSQL（用户、角色、设备、遥测、统计、审计日志）
       ├──→ Redis（最新数据缓存、设备心跳）
       ├──→ RabbitMQ（遥测消息队列）
       └──→ Seq（结构化日志查询）
              │
              ▼
         MassTransit Consumer（后台进程，支持并发消费）
              │
              ├──→ 写入 PostgreSQL
              ├──→ 失效 Redis 缓存
              └──→ SignalR 推送实时数据
```

## 4. 核心模块与技术栈

| 模块 | 技术 | 在本项目中的用途 |
| --- | --- | --- |
| 认证 | ASP.NET Core Identity 或自定义用户体系 | 用户、角色、登录状态 |
| 密码安全 | PBKDF2 / BCrypt | 密码哈希存储与校验 |
| 令牌 | JWT Bearer | 接口鉴权与前端携带凭证 |
| 授权 | `[Authorize]` + Policy | 按角色控制接口访问 |
| 前端 | Vue 3 + Vite + TypeScript | 页面开发与构建 |
| 前端状态 | Pinia | 设备状态、用户交互状态管理 |
| 前端路由 | Vue Router | 页面导航 |
| UI | Element Plus | 表格、表单、按钮等组件 |
| 图表 | ECharts | 实时曲线与统计图表 |
| 通信 | Axios | 调用后端 REST API |
| 实时通信 | @microsoft/signalr | 接收后端推送 |
| 后端 | ASP.NET Core 8 | Web API、中间件、后台服务 |
| ORM | EF Core 8 | 数据库访问与迁移 |
| 数据库 | PostgreSQL | 持久化设备与遥测数据 |
| 缓存 | StackExchange.Redis | 最新数据缓存、缓存失效、TTL |
| 消息队列 | RabbitMQ + MassTransit | 遥测数据解耦、削峰、可靠投递 |
| 实时推送 | SignalR | 把处理结果推送到前端 |
| 并发处理 | Task / async-await / Channel / SemaphoreSlim | 异步接口与多线程消费者 |
| 批量并行 | Parallel.ForEachAsync | 多设备统计并行计算 |
| 日志 | Serilog | 结构化日志 |
| 日志查询 | Seq | 日志集中存储与检索界面 |
| 审计日志 | PostgreSQL + 审计中间件 | 记录关键操作，支持查询 |
| 校验 | FluentValidation | 请求参数校验 |
| 健康检查 | HealthChecks | 数据库、Redis、RabbitMQ 状态 |
| API 文档 | Swagger / OpenAPI | 接口调试 |
| 部署 | Docker + Docker Compose + Nginx | 本地开发、测试与生产部署 |
| 测试 | xUnit + Testcontainers | 单元测试与依赖服务测试 |

## 5. 业务模块

### 5.1 设备管理

- 新增、修改、删除、查询设备。
- 设备字段：编号、名称、类型、创建时间、最后在线时间。
- 删除使用软删除，不物理删除数据。

### 5.2 遥测数据

- 每条遥测数据包含：设备编号、温度、湿度、采集时间、来源节点。
- 数据入口是一个 POST 接口。
- 接口先把消息发布到 RabbitMQ，随后立即返回，实现异步解耦。

### 5.3 异步消费

- 后台 Consumer 从 RabbitMQ 读取消息。
- 通过 MassTransit 配置并发上限，允许多条消息同时处理。
- 处理结果写入 PostgreSQL。
- 写入成功后，主动让该设备的 Redis 最新数据缓存失效。
- 处理完成后，通过 SignalR 把最新数据推送给所有关注该设备的客户端。

### 5.4 实时大屏

- 前端使用 SignalR 订阅设备实时数据。
- 数据到达后，ECharts 曲线自动追加新点。
- 温度超过阈值时，设备卡片显示告警状态。

### 5.5 历史查询与分页

- 支持按设备、时间范围、分页查询。
- 使用 EF Core 异步查询，避免阻塞请求线程。

### 5.6 Redis 缓存

- 查询设备最新遥测时先读 Redis。
- 未命中时读 PostgreSQL，并写入 Redis 缓存。
- 缓存设置 TTL，避免数据长期过期。
- 新数据写入数据库时，主动删除对应缓存，保证缓存与数据库最终一致。

### 5.7 多线程批量统计

- 批量统计接口接收多个设备编号。
- 后端使用 `Parallel.ForEachAsync` 并行计算每台设备指定时间段内的平均值、最大值、最小值。
- 使用信号量或并行度限制防止数据库连接被耗尽。
- 接口使用 `async/await`，避免直接阻塞线程池。

### 5.8 登录认证与密码加密

- 用户表保存用户名、密码哈希、角色和状态。
- 密码使用带随机盐的哈希算法存储，例如 PBKDF2 或 BCrypt，绝不保存明文。
- 登录成功返回 JWT，前端在后续请求的 Authorization 头中携带 Bearer Token。
- 敏感接口使用 `[Authorize]` 保护，并按角色控制权限。
- 支持刷新令牌或短期 Token 过期策略。

### 5.9 系统日志与业务审计日志

- 系统日志：Serilog 输出到控制台、文件和 Seq，记录请求、异常、耗时和后台任务。
- 业务审计日志：关键操作写入 PostgreSQL 审计表，包含时间、用户、操作类型、对象编号、结果和请求编号。
- 提供审计日志查询接口，前端可以按时间、用户、操作类型筛选。
- 开发环境和生产环境都通过 Docker 启动 Seq，用于日志检索。

## 6. 主要接口设计

| 方法 | 路径 | 说明 |
| --- | --- | --- |
| GET | `/api/devices` | 分页查询设备 |
| GET | `/api/devices/{id}` | 查询单个设备 |
| POST | `/api/devices` | 新增设备 |
| PUT | `/api/devices/{id}` | 修改设备 |
| DELETE | `/api/devices/{id}` | 删除设备（软删除） |
| POST | `/api/devices/{id}/telemetry` | 上报遥测数据，投递到 MQ |
| GET | `/api/devices/{id}/telemetry/latest` | 查询最新遥测，带 Redis 缓存 |
| GET | `/api/devices/{id}/telemetry/history` | 历史数据分页查询 |
| POST | `/api/statistics/batch` | 多线程批量统计 |
| POST | `/api/auth/login` | 登录并获取 JWT |
| GET | `/api/auth/me` | 获取当前用户信息 |
| POST | `/api/auth/refresh` | 刷新令牌 |
| GET | `/api/logs/audit` | 分页查询业务审计日志 |
| GET | `/health` | 系统健康检查 |

## 7. 项目目录结构

```text
DeviceMonitor/
├─ src/
│  ├─ DeviceMonitor.Api/                 # ASP.NET Core Web API
│  │  ├─ Controllers/
│  │  ├─ Auth/
│  │  ├─ Dtos/
│  │  ├─ Entities/
│  │  ├─ Repositories/
│  │  ├─ Services/
│  │  ├─ Messaging/
│  │  ├─ BackgroundWorkers/
│  │  ├─ Hubs/
│  │  ├─ Middlewares/
│  │  ├─ Auditing/
│  │  ├─ Validators/
│  │  ├─ Data/
│  │  ├─ Program.cs
│  │  ├─ appsettings.json
│  │  └─ DeviceMonitor.Api.csproj
│  └─ DeviceMonitor.Frontend/            # Vue 3 前端
│     ├─ src/
│     │  ├─ api/
│     │  ├─ components/
│     │  ├─ router/
│     │  ├─ stores/
│     │  ├─ views/
│     │  └─ main.ts
│     ├─ Dockerfile
│     ├─ nginx.conf
│     └─ package.json
├─ tests/
│  └─ DeviceMonitor.Tests/
├─ docker/
│  ├─ postgres/
│  ├─ redis/
│  ├─ rabbitmq/
│  ├─ seq/
│  └─ nginx/
├─ docker-compose.yml
├─ docker-compose.dev.yml
├─ .env.example
├─ README.md
├─ CHECKLIST.md
└─ PROGRESS.md
```

## 8. 开发与部署流程

### 8.1 本地开发

只启动依赖服务，前后端使用本机开发环境：

```powershell
cd D:\GPT项目\c#学习项目\DeviceMonitor
docker compose -f docker-compose.dev.yml up -d
```

依赖服务包括 PostgreSQL、Redis、RabbitMQ、Seq。然后：

- 后端在 Visual Studio 中按 `F5` 运行。
- 前端进入 `src/DeviceMonitor.Frontend`，执行 `npm install` 和 `npm run dev`。

开发阶段前端代理 `/api` 和 `/hubs` 到本地后端，避免跨域问题。

### 8.2 一键启动完整环境

```powershell
cd D:\GPT项目\c#学习项目\DeviceMonitor
docker compose up -d --build
```

启动后访问：

```text
前端：http://localhost:8080
后端 API：http://localhost:8080/api
Swagger：http://localhost:8080/swagger
日志查询：http://localhost:5341
```

### 8.3 生产环境

生产使用多阶段 Docker 镜像：

- 后端：SDK 镜像编译，runtime 镜像运行。
- 前端：Node 镜像构建静态文件，Nginx 镜像提供静态服务和反向代理。
- 日志服务：Seq 容器统一接收并查询结构化日志。
- 数据库使用持久化卷保存数据。
- 通过健康检查决定容器是否就绪。
- 后端启动时自动执行 EF Core 迁移。

## 9. 学习目标映射

| 学习主题 | 在本项目中的体现 |
| --- | --- |
| Java 到 C# 迁移 | 项目分层、属性、接口、集合、LINQ |
| 异步与多线程 | async/await、MassTransit 并发消费、Parallel.ForEachAsync |
| ASP.NET Core | 路由、控制器、依赖注入、中间件、配置、日志 |
| PostgreSQL | EF Core 查询、索引、分页、事务 |
| Redis | 缓存、TTL、缓存失效 |
| 消息队列 | 解耦、削峰、可靠投递、失败重试 |
| Vue 3 | 组件、路由、Pinia、Axios、SignalR |
| Docker | 镜像、容器、网络、卷、Compose 编排 |
| 部署 | Nginx 反向代理、环境变量、健康检查 |

## 10. 完成标准

当以下内容全部可运行时，项目视为完成：

1. 用户能登录，密码以哈希形式存储，敏感接口需要携带 JWT。
2. 浏览器能完成设备增删改查。
3. 发送遥测数据后，页面无需刷新即可看到新数据。
4. 数据经过 RabbitMQ 异步写入 PostgreSQL。
5. 最新数据查询命中 Redis 缓存。
6. 批量统计使用多线程并行处理。
7. 系统日志可追踪请求和异常，并能在 Seq 中查询。
8. 业务审计日志可写入 PostgreSQL 并通过接口查询。
9. 前后端、数据库、Redis、RabbitMQ、Seq 可以通过 Docker Compose 一键启动。
10. 有基础单元测试和健康检查。
