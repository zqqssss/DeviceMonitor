# DeviceMonitor 搭建指南

> 用途：按组件记录搭建步骤、成功标准、组件作用和项目获得的能力。
> 记录原则：先讲用途，再给步骤，最后说明验证标准。
> 更新日期：2026-11-16

> 当前边界：B-03 至 B-07 的框架配置已经完成。B-08 至 B-11 只保留为后续教学指南，设备实体、DTO、校验器、仓储、Service、Controller 和迁移代码由用户自己实现。

## 阅读说明

每个组件统一按下面结构记录：

1. 组件解决什么问题。
2. 需要做什么。
3. 如何验证配置成功。
4. 项目因此获得了什么能力。

## B-03 Swagger / OpenAPI

### 组件解决什么问题

后端 API 没有可视化文档和测试入口时，前端联调和手工验证都需要额外工具。

### 操作步骤

1. 在 `Program.cs` 注册 `AddEndpointsApiExplorer()` 和 `AddSwaggerGen()`。
2. 在开发环境中注册 `UseSwagger()` 和 `UseSwaggerUI()`。
3. 保持 `MapControllers()` 正常映射控制器。
4. 保存并重新构建。

### 成功标准

- `/swagger/v1/swagger.json` 返回 HTTP 200。
- `/swagger/index.html` 返回 HTTP 200。
- 页面能列出当前 Controller 的全部接口。

### 组件完成的事情

Swagger 根据 Controller、DTO、路由和 HTTP 方法自动生成接口文档，并提供 Try it out 测试能力。

### 项目获得的能力

- 前端可以查看接口地址、参数和返回结构。
- 开发人员无需第三方工具即可调用接口。
- 接口定义成为可阅读、可共享的文档。

## B-04 全局异常处理中间件

### 组件解决什么问题

不同接口各自处理异常，会导致错误响应格式不一致，甚至把内部堆栈暴露给前端。

### 操作步骤

1. 创建 `Middlewares/GlobalExceptionMiddleware.cs`。
2. 在 `InvokeAsync` 中包裹后续请求管道。
3. 捕获异常后写入 Serilog，并保留 TraceId。
4. 返回统一 Problem Details JSON。
5. 在 `Program.cs` 注册 `UseMiddleware<GlobalExceptionMiddleware>()`。

### 成功标准

- 未处理异常返回统一的 HTTP 500 或业务状态码。
- 响应中包含 `type`、`title`、`status`、`detail` 和 `traceId`。
- 响应中不包含异常堆栈。
- 完整异常出现在控制台、文件和 Seq。

### 组件完成的事情

它统一接管所有 Controller 和中间件的未处理异常，把“记录日志”和“返回安全错误”拆开。

### 项目获得的能力

- 前后端错误格式统一。
- 可以凭 TraceId 在 Seq 中快速定位问题。
- 内部实现细节不会泄露到前端。

## B-05 FluentValidation 参数校验

### 组件解决什么问题

Controller 中手工判断每个字段是否为空，会使校验逻辑重复且容易遗漏。

### 操作步骤

1. 安装 `FluentValidation.AspNetCore`。
2. 创建继承 `AbstractValidator<T>` 的校验器。
3. 使用 `RuleFor` 定义非空、长度等规则。
4. 在 `Program.cs` 注册 `AddFluentValidationAutoValidation()` 和程序集校验器。

### 成功标准

- 请求体字段为空时自动返回 400。
- 错误响应包含字段和错误信息。
- Controller 中不写重复的校验代码。

### 组件完成的事情

FluentValidation 在请求进入 Controller 之前完成参数校验，把校验规则集中到独立类中。

### 项目获得的能力

- 非法请求在业务层之前被拦截。
- 校验规则可复用、可测试。
- 接口更安全，Controller 更简洁。

## B-06 PostgreSQL 与 EF Core

### 组件解决什么问题

应用需要把设备数据持久化到 PostgreSQL，而不是每次启动后丢失。

### 操作步骤

1. 安装 `Npgsql.EntityFrameworkCore.PostgreSQL`。
2. 创建继承 `DbContext` 的 `DeviceMonitorDbContext`。
3. 在 `Program.cs` 注册 `AddDbContext` 并配置 `UseNpgsql`。
4. 把连接字符串放入 `.env`，由 `DotNetEnv` 在启动时加载。

### 成功标准

- `/health` 中的 PostgreSQL 检查为 Healthy。
- 项目能够连接 `localhost:5433` 的 PostgreSQL。
- 生成迁移后能创建数据表。

### 组件完成的事情

EF Core 把实体、DbSet、查询和数据库映射连接起来，Npgsql 负责实际连接 PostgreSQL。

### 项目获得的能力

- 实体和数据库表可以自动同步。
- 数据库访问使用异步方法，避免阻塞请求线程。
- 连接信息集中在 `.env`，不散落在代码中。

## B-07 健康检查

### 组件解决什么问题

容器和运维需要知道应用、数据库、缓存和消息队列是否可用。

### 操作步骤

1. 安装 `AspNetCore.HealthChecks.NpgSql`、`AspNetCore.HealthChecks.Redis`、`AspNetCore.HealthChecks.Rabbitmq`。
2. 注册 `AddHealthChecks()`。
3. 分别添加 PostgreSQL、Redis、RabbitMQ 检查。
4. 注册 `MapHealthChecks("/health")`。

### 成功标准

- `GET /health` 返回 HTTP 200。
- PostgreSQL、Redis、RabbitMQ 都可连接。

### 组件完成的事情

应用在 `/health` 统一报告关键依赖状态，供人工或容器探针判断。

### 项目获得的能力

- 能快速判断系统是否健康。
- Docker 可以基于健康状态控制启动顺序。
- 部署和排障时有了统一检查入口。

## B-08 设备实体与 DTO

### 组件解决什么问题

数据库对象和接口返回对象混用，容易导致字段泄露和职责混乱。

### 操作步骤

1. 在 `Entities` 创建 `Device` 实体。
2. 在 `Dtos` 创建请求和响应对象。
3. 实体只描述数据库结构，DTO 只描述接口契约。

### 成功标准

- `Device` 能被 EF Core 识别。
- Swagger 能显示 `CreateDeviceRequest`、`DeviceResponse` 等结构。

### 组件完成的事情

实体与 DTO 分离，把数据库模型和接口模型解耦。

### 项目获得的能力

- 数据库字段变化不会直接破坏前端契约。
- 只暴露前端需要的字段。
- 代码职责清晰，便于后续扩展。

## B-09 设备仓储

### 组件解决什么问题

Controller 直接操作 DbContext 会导致数据库逻辑分散。

### 操作步骤

1. 定义 `IDeviceRepository` 接口。
2. 实现分页、查询、新增、更新、删除和保存方法。
3. 在 `Program.cs` 注册为 `Scoped` 服务。

### 成功标准

- Controller 不直接依赖 `DeviceMonitorDbContext`。
- 仓储方法可以独立测试。

### 组件完成的事情

仓储封装所有设备数据访问，上层只调用仓储接口。

### 项目获得的能力

- 数据访问层可替换、可测试。
- 分页、过滤、排序等规则集中在仓储。
- Controller 与数据库解耦。

## B-10 设备 Controller

### 组件解决什么问题

系统需要向外提供设备增删改查接口。

### 操作步骤

1. 创建 `DevicesController`。
2. 使用 `[ApiController]` 和 `[Route("api/devices")]`。
3. 实现 `GET`、`POST`、`PUT`、`DELETE`。
4. 只负责接收参数、调用 Service、返回 HTTP 响应。

### 成功标准

- 新增设备返回 201。
- 查询列表返回 200。
- 删除设备返回 204。

### 组件完成的事情

Controller 把 HTTP 请求转换为业务服务调用，并返回合适的响应状态。

### 项目获得的能力

- 前端可以管理设备。
- 接口状态码符合 REST 约定。
- 后续可以在此基础上加权限和日志。

## B-11 EF Core 初始迁移

### 组件解决什么问题

实体定义修改后，需要把数据库表结构同步到 PostgreSQL。

### 操作步骤

1. 在项目根目录初始化本地工具清单。
2. 安装本地 `dotnet-ef` 工具。
3. 执行 `migrations add InitialCreate`。
4. 执行 `database update`。

### 成功标准

- 项目生成 `Migrations` 文件夹。
- PostgreSQL 中出现 `devices` 表。
- 设备 CRUD 可以真实写入和读取数据。

### 组件完成的事情

EF Core 根据实体生成数据库迁移代码，并把迁移应用到目标数据库。

### 项目获得的能力

- 数据库结构可版本化。
- 团队可以在新环境重建数据库。
- 后续实体变更通过新迁移平滑升级。

## 当前批次完成说明

本批次已经完成的框架配置：

- Swagger。
- 全局异常处理。
- FluentValidation。
- PostgreSQL 与 EF Core。
- 数据库、Redis、RabbitMQ 健康检查。
- Serilog 日志。
- `.env` 加载和连接配置。
- 本地 `dotnet-ef` 工具。

明确未提供、由用户后续实现：

- 设备实体与 DTO。
- 设备校验器。
- 设备仓储。
- 设备 Service。
- 设备 Controller。
- EF Core 业务迁移。

尚未开始：

- 遥测数据。
- Redis 缓存。
- RabbitMQ 消息队列。
- SignalR 实时推送。
- 登录认证。
- Vue 3 前端。
- 生产 Docker 部署。
- 单元测试与最终交付。
