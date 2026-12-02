# DeviceMonitor 进度记录

> 此文件记录项目每次实际完成的内容。每当用户完成一项清单任务，我会更新 `CHECKLIST.md`，并在此追加一条记录。
> 初始创建：2026-11-13

## 已完成记录

### 2026-11-13 · D-01 创建标准解决方案和后端项目结构

- 完成内容：将解决方案移动到项目根目录，将后端项目整理到 `src\DeviceMonitor.Api`，并改名为 `DeviceMonitor.Api`。
- 目录结构：后端项目包含 `Controllers`、`Data`、`Dtos`、`Entities`、`Repositories`、`Services` 和 `Properties`。
- 解决方案：`D:\GPT项目\c#学习项目\DeviceMonitor\DeviceMonitor.sln`。
- 项目路径：`D:\GPT项目\c#学习项目\DeviceMonitor\src\DeviceMonitor.Api\DeviceMonitor.Api.csproj`。
- 验证方式：从新解决方案执行 `dotnet build` 成功，生成 `bin\Debug\net8.0\DeviceMonitor.Api.dll`，0 个警告、0 个错误。
- 重复结构清理：已将旧的多层解决方案移至 `C:\Users\Lenovo\AppData\Local\Temp\DeviceMonitor_old_layout_20261113`，工作区现在只有 1 个解决方案和 1 个项目。
- 说明：根目录的新解决方案是后续开发的唯一入口。

### 2026-11-13 · B-01 创建 ASP.NET Core 8 Web API 项目

- 完成内容：创建 `DeviceMonitor` ASP.NET Core Web API 项目，并将目标框架统一为 `net8.0`。
- 配套调整：将 .NET 9 模板的 OpenAPI 写法替换为 .NET 8 的 Swagger 写法。
- 验证方式：`dotnet build` 成功，生成 `bin\Debug\net8.0\DeviceMonitor.dll`，0 个警告、0 个错误。
- 产出文件：`DeviceMonitor.Api.csproj`、`Program.cs`。
- 遇到的问题：本机 NuGet 配置包含不存在的本地源 `D:\Dev18\Components\System\Components\Packages`；使用 `--ignore-failed-sources` 完成依赖还原。后续可单独清理无效包源。

### 2026-11-14 · D-02 配置环境变量与 Git 忽略规则

- 完成内容：项目根目录已有 `.env`、`.env.example` 和 `.gitignore`。
- 安全验证：`git check-ignore -v .env` 成功，`.env` 已被 `.gitignore` 第 5 条规则忽略。
- Git 状态：本地 `main` 分支已完成初始提交，工作区干净；远程 `origin` 已配置。
- 产出文件：`.env.example`、`.gitignore`。

### 2026-11-14 · D-03 创建开发环境 Docker Compose

- 完成内容：创建 PostgreSQL、Redis、RabbitMQ 和 Seq 的开发环境编排文件。
- 端口规划：PostgreSQL `5433`、Redis `6380`、RabbitMQ `5672/15672`、Seq `5341`。
- 数据持久化：为 PostgreSQL、RabbitMQ 和 Seq 配置命名卷。
- 验证方式：`docker compose config --quiet` 校验通过。
- 产出文件：`docker-compose.dev.yml`。

### 2026-11-14 · D-04 启动并验证开发依赖容器

- 完成内容：成功启动 PostgreSQL、Redis、RabbitMQ 和 Seq。
- PostgreSQL：`localhost:5433`，容器健康检查通过，`pg_isready` 返回 accepting connections。
- Redis：宿主机端口调整为 `6380`，避免已有 `kb-redis` 占用 `6379`；`redis-cli ping` 返回 PONG。
- RabbitMQ：`localhost:5672` 和 `localhost:15672` 正常，健康检查通过。
- Seq：`http://localhost:5341` 返回 HTTP 200；开发环境明确启用免登录。
- Docker 网络：初始化时修复 Docker Desktop 运行时 socket，并配置 Registry Mirror；Seq 使用备用镜像下载后标记为标准镜像名。
- 验证方式：`docker compose ps` 显示 PostgreSQL、Redis、RabbitMQ 均为 healthy，Seq 正常运行且页面可访问。
- 产出文件：`docker-compose.dev.yml`、`.env.example`。

### 2026-11-14 · B-02 配置 Serilog 结构化日志

- 完成内容：接入 Serilog，将日志同时输出到控制台、按天滚动文件 `logs/device-monitor-YYYYMMDD.log` 和 Seq。
- 请求日志：启用 `UseSerilogRequestLogging`，自动记录 HTTP 方法、路径、状态码和耗时。
- 验证方式：访问 `GET /weatherforecast` 返回 200；日志文件生成成功；Seq 查询到请求事件及 `RequestMethod`、`RequestPath`、`StatusCode`、`Elapsed` 结构化字段。
- 依赖：Serilog.AspNetCore `10.0.0`、Serilog.Sinks.File `7.0.0`、Serilog.Sinks.Seq `9.1.0`。
- 其他修复：恢复缺失的 `WeatherForecast.cs`；增加项目级 `NuGet.Config`，隔离失效的 DevExpress 本地包源。
- 产出文件：`Program.cs`、`appsettings.json`、`DeviceMonitor.Api.csproj`、`NuGet.Config`。

### 2026-11-14 · B-03 配置并验证 Swagger / OpenAPI

- 完成内容：启用 Swagger 文档和可视化调试页面。
- 验证方式：`/swagger/v1/swagger.json` 返回 HTTP 200 和 JSON；`/swagger/index.html` 返回 HTTP 200 和 HTML。
- 易用性调整：将 `http` 和 `https` 启动配置设为自动打开 Swagger。
- 产出文件：`Program.cs`、`DeviceMonitor.Api.csproj`。

### 2026-11-14 · B-04 配置全局异常处理中间件

- 完成内容：新增 `GlobalExceptionMiddleware`，统一捕获未处理异常并返回标准 Problem Details JSON。
- 安全处理：响应中只返回通用错误说明和 TraceId，不暴露异常堆栈或内部实现。
- 日志记录：完整异常、请求方法、路径和 TraceId 写入控制台、滚动文件和 Seq。
- 取消处理：客户端主动取消请求时记录 Information 日志，不返回 500。
- 验证方式：临时诊断接口触发异常后返回 HTTP 500 JSON，响应包含 TraceId；日志文件与 Seq 记录到完整异常堆栈；验证后已移除诊断接口。
- 产出文件：`Middlewares\GlobalExceptionMiddleware.cs`、`Program.cs`。

### 2026-11-14 · 教学模式重置

- 原因：用户要求后续由自己编写项目代码，AI 只提供分步教学、代码讲解与检查。
- 已撤回：Serilog 依赖与配置、全局异常中间件、自动打开 Swagger 的启动设置，以及为安装依赖新增的 `NuGet.Config`。
- 已删除：`Middlewares\GlobalExceptionMiddleware.cs` 和恢复用的 `WeatherForecast.cs`。
- 天气模板清理：已删除 `Controllers\WeatherForecastController.cs` 和只包含天气请求的 `DeviceMonitor.Api.http`；全项目搜索无 `WeatherForecast` 残留。
- 保留：Docker Compose、环境变量、项目结构和教学文档。
- 清单状态：`B-02`、`B-03`、`B-04` 已恢复为未完成，等待用户按教学步骤亲手实现。

### 2026-11-16 · B-02 重新完成 Serilog 结构化日志

- 完成内容：按用户确认后写入 Serilog 主配置，并将 Console、按天滚动文件、Seq 配置加入 `appsettings.json`。
- 注释要求：`Program.cs` 的每一行有效代码都添加了中文说明。
- 验证方式：解决方案构建成功；启动 API 后访问 `/swagger/index.html` 返回 HTTP 200。
- 文件日志：生成 `logs/device-monitor-20261116.log`。
- Seq 验证：Seq 查询到 `/swagger/index.html` 的 Information 请求事件。
- 产出文件：`Program.cs`、`appsettings.json`、`DeviceMonitor.Api.csproj`。

### 2026-11-16 · 后端基础框架与设备 CRUD

- 完成内容：完成 Swagger、全局异常处理、FluentValidation、EF Core + PostgreSQL、健康检查，以及设备实体、DTO、仓储、服务和 Controller。
- 数据库迁移：安装本地 `dotnet-ef` 8.0.34，生成并执行 `InitialCreate` 迁移，PostgreSQL 创建 `devices` 表。
- 接口验证：POST 返回 201、GET 列表返回 200、DELETE 返回 204，测试数据随后清理。
- 健康检查：`/health` 返回 Healthy，Swagger 可列出设备接口。
- 配置：`.env` 增加数据库、Redis、RabbitMQ 连接字符串，`Program.cs` 在启动时加载。
- 产出文件：`Program.cs`、`appsettings.json`、`Entities`、`Dtos`、`Repositories`、`Services`、`Controllers`、`Middlewares`、`Validators`、`Data`、`Migrations`、`.config/dotnet-tools.json`、`BUILD_GUIDE.md`。

### 2026-11-16 · 删除 CRUD 业务实现，保留框架配置

- 原因：用户要求设备实体、DTO、校验器、仓储、Service、Controller 等业务代码由自己实现。
- 已回滚业务数据库迁移：删除空 `devices` 表，数据库回到只有连接配置的干净状态。
- 已删除：`DevicesController`、设备 DTO、`Device` 实体、设备校验器、设备仓储、设备 Service、业务异常和初始迁移文件。
- 已简化：`DeviceMonitorDbContext` 保留为空上下文；全局异常中间件保留通用 500 处理。
- 保留配置：Serilog、Swagger、FluentValidation、EF Core + Npgsql、DotNetEnv、PostgreSQL/Redis/RabbitMQ 健康检查、本地 `dotnet-ef` 工具。
- 验证方式：解决方案构建成功；`/swagger` 返回 200 且没有业务接口；`/health` 返回 Healthy。
- 清单状态：`B-08` 至 `B-11` 恢复为未完成，等待用户实现业务代码。

### 2026-11-27 · C-01 完成煤样业务模型基线

- 完成内容：将项目方向调整为煤样采制化存输全流程追溯与燃料管控平台。
- 业务闭环：煤批登记、采样、制样、化验、质量判定、留样、流转、燃料分析。
- 核心对象：煤批、煤样、采样记录、制样记录、化验结果、异常规则和角色。
- 文档产出：`DOMAIN_MODEL.md`、`TRANSFER_PLAN.md`。
- 说明：当前采用演示版最小模型，具体状态、指标和权限仍需结合公司实际 SOP 修正。

### 2026-12-01 · C-02 完成煤批实体

- 完成内容：创建 `CoalBatch` 实体，并加入 `DeviceMonitorDbContext.CoalBatches`。
- 业务字段：批次号、矿点、供应商、煤种、车号、入厂时间、系统登记时间、软删除标记和备注。
- 验收状态：解决方案构建成功，0 个错误；保留 3 个 CS8618 可空类型警告，按用户当前标准暂不阻塞进度。
- 产出文件：`Entities/CoalBatch.cs`、`Data/DeviceMonitorDbContext.cs`。

### 2026-12-01 · C-03 完成煤样实体和状态枚举

- 完成内容：创建 `SampleStatus` 枚举和 `CoalSample` 实体，并加入 `DeviceMonitorDbContext.CoalSamples`。
- 状态枚举：已登记、已采样、制样中、待化验、化验中、已化验、已留样、已流转、已销毁、已作废。
- 煤样字段：样品编码、煤批外键、样品类型、采样地点、采样人、采样时间、状态、软删除、登记时间、更新时间和备注。
- 验收状态：煤样相关 CS8618 警告已消除；当前仅保留煤批原有 3 个警告，0 个错误。
- 产出文件：`Entities/SampleStatus.cs`、`Entities/CoalSample.cs`、`Data/DeviceMonitorDbContext.cs`。

### 2026-12-02 · 进度检查点

- 当前完成：`C-01`、`C-02`、`C-03`。
- 下一步：`C-04` 煤批和煤样 DTO。
- 当前构建：0 个警告，0 个错误。
- 工作区状态：已推送，`main` 与 `origin/main` 同步。
- 跟踪规则：以清单和代码为准，允许一天完成多个任务。
- 跟踪修正：原 12/02 计划中的数据库约束未完成，补记为 `C-02A`；下一步优先完成，再进入 `C-05`。

### 2026-12-02 · C-04 完成煤批和煤样 DTO

- 完成内容：创建煤批、煤样请求 DTO、响应 DTO 和分页响应 DTO。
- 命名修正：`CreatCoalBatchRequest` 修正为 `CreateCoalBatchRequest`，`VechVehicleNo` 修正为 `VehicleNo`。
- 类型统一：煤批和煤样时间字段统一为 `DateTimeOffset`。
- 可空类型：统一 `VehicleNo`、`SampledBy`、`SampledAt`、`UpdatedAtUtc` 和 `Remark` 等可选字段。
- 构建验证：0 个警告，0 个错误。
- 产出文件：`Dtos/CoalBatchDtos.cs`、`Dtos/CoalSampleDtos.cs`、`Entities/CoalBatch.cs`、`Entities/CoalSample.cs`。

### 2026-12-02 · C-02A 完成 EF Core 数据库约束

- 完成内容：配置煤批和煤样表名、字段最大长度、必填字段、唯一索引、软删除查询过滤和外键关系。
- 关键修正：将唯一索引过滤字段拼写从 `IsDelted` 修正为 `IsDeleted`；为煤批补充 `ToTable("coal_batches")`；批次号长度统一为 64。
- 软删除：煤批编号和样品编码的唯一索引只约束未删除记录，普通查询自动过滤软删除记录。
- 外键：一个煤批可关联多个煤样，煤样通过 `CoalBatchId` 关联煤批，删除行为使用 `Restrict`。
- 构建验证：0 个警告，0 个错误。
- 产出文件：`Data/DeviceMonitorDbContext.cs`。

## 记录格式

每条记录包含：

- 日期
- 清单编号与任务名称
- 完成内容摘要
- 验证方式
- 产出或修改的文件
- 遇到的问题与解决方式
