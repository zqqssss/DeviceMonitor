# DeviceMonitor 完成清单

> 使用说明：每完成一项，我会把对应的 `[ ]` 改成 `[x]`，并在 `PROGRESS.md` 中记录完成时间、验证方式和产出物。
> 更新日期：2026-11-13

## 阶段 0：准备与基础设施

- [x] D-01 创建标准解决方案、`src` 目录和后端项目目录结构。
- [ ] D-02 编写 `.env.example`，定义数据库、Redis、RabbitMQ、端口等环境变量。
- [ ] D-03 编写 `docker-compose.dev.yml`，本地一键启动 PostgreSQL、Redis、RabbitMQ。
- [ ] D-04 验证三个依赖容器都能启动，并能通过健康检查。

## 阶段 1：后端基础框架

- [x] B-01 创建 ASP.NET Core 8 Web API 项目。
- [ ] B-02 配置 Serilog 结构化日志。
- [ ] B-03 配置 Swagger / OpenAPI。
- [ ] B-04 配置全局异常处理中间件。
- [ ] B-05 配置 FluentValidation 参数校验。
- [ ] B-06 配置 PostgreSQL 连接和 EF Core 上下文。
- [ ] B-07 配置 HealthChecks，检查数据库、Redis、RabbitMQ。

## 阶段 2：设备模块

- [ ] B-08 定义设备实体和 DTO。
- [ ] B-09 实现设备仓储和分页查询。
- [ ] B-10 实现设备增删改查 Controller。
- [ ] B-11 创建 EF Core 迁移并在容器中执行。

## 阶段 3：遥测、Redis 与异步

- [ ] B-12 定义遥测实体和 DTO。
- [ ] B-13 实现遥测上报接口，使用 async/await 投递消息。
- [ ] B-14 接入 MassTransit 和 RabbitMQ 生产者。
- [ ] B-15 实现 MassTransit Consumer 并配置并发消费。
- [ ] B-16 实现遥测写入 PostgreSQL。
- [ ] B-17 接入 Redis，实现最新遥测缓存、TTL 和缓存失效。
- [ ] B-18 实现最新遥测和历史查询接口。

## 阶段 4：实时推送与多线程

- [ ] B-19 配置 SignalR Hub。
- [ ] B-20 Consumer 处理完成后推送实时数据。
- [ ] B-21 实现批量统计接口，使用 Parallel.ForEachAsync 并行计算。
- [ ] B-22 使用 SemaphoreSlim 限制统计并发度。

## 阶段 5：登录认证与日志查询

- [ ] A-01 定义用户、角色实体，并加入 EF Core 上下文。
- [ ] A-02 使用 PBKDF2 或 BCrypt 实现密码哈希和校验。
- [ ] A-03 实现登录接口，成功后返回 JWT。
- [ ] A-04 使用 `[Authorize]` 和角色策略保护敏感接口。
- [ ] A-05 实现刷新令牌或 Token 过期处理。
- [ ] A-06 前端实现登录页、Token 保存和 Axios 请求拦截器。
- [ ] L-01 配置 Serilog，输出控制台和文件结构化日志。
- [ ] L-02 在 Docker Compose 中增加 Seq 服务，并接入日志。
- [ ] L-03 实现审计日志实体和记录中间件。
- [ ] L-04 实现审计日志分页查询接口。
- [ ] L-05 前端实现日志查询页面。
- [ ] L-06 验证系统日志可在 Seq 查询，业务日志可在前端查询。

## 阶段 6：前端 Vue 3

- [ ] F-01 创建 Vite + Vue 3 + TypeScript 项目。
- [ ] F-02 配置 Vue Router 和页面骨架。
- [ ] F-03 配置 Pinia 状态管理。
- [ ] F-04 封装 Axios 请求工具。
- [ ] F-05 实现设备列表和增删改查页面。
- [ ] F-06 实现遥测上报页面。
- [ ] F-07 接入 SignalR 客户端，实现实时曲线。
- [ ] F-08 实现批量统计页面和结果图表。

## 阶段 7：Docker 部署

- [ ] K-01 编写后端多阶段 Dockerfile。
- [ ] K-02 编写前端多阶段 Dockerfile 和 Nginx 配置。
- [ ] K-03 编写生产 `docker-compose.yml`，编排全部服务。
- [ ] K-04 配置数据库和 RabbitMQ 持久化卷。
- [ ] K-05 配置服务间健康检查和启动依赖。
- [ ] K-06 配置前端反向代理 `/api` 和 `/hubs`。
- [ ] K-07 验证一键启动后前后端全链路可用。

## 阶段 8：测试与交付

- [ ] T-01 编写 Service 层单元测试。
- [ ] T-02 编写 Controller 层接口测试。
- [ ] T-03 使用 Testcontainers 测试 Redis 和 PostgreSQL 相关逻辑。
- [ ] T-04 编写 README 使用说明。
- [ ] T-05 最终验收：完整走通设备、遥测、实时推送、批量统计和 Docker 部署。
