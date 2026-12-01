using DeviceMonitor.Api.Data; // 引入数据库上下文。
using DeviceMonitor.Api.Middlewares; // 引入全局异常处理中间件。
using DotNetEnv; // 引入本地 .env 文件加载能力。
using FluentValidation; // 引入校验器注册扩展方法。
using FluentValidation.AspNetCore; // 引入 MVC 自动校验扩展方法。
using Microsoft.EntityFrameworkCore; // 引入 EF Core 数据库提供者扩展方法。
using Serilog; // 引入 Serilog，提供 UseSerilog 等日志扩展方法。

var environmentFile = Path.Combine(Directory.GetCurrentDirectory(), ".env"); // 优先在当前目录查找 .env。

if (!File.Exists(environmentFile)) // 当前目录没有 .env 时。
{
    environmentFile = Path.GetFullPath(
        Path.Combine(
            Directory.GetCurrentDirectory(),
            "..",
            "..",
            ".env")); // 向上查找项目根目录的 .env。
}

if (File.Exists(environmentFile)) // 只有文件存在时才加载，避免启动失败。
{
    Env.Load(environmentFile); // 把 .env 中的键值对加载为进程环境变量。
}

var builder = WebApplication.CreateBuilder(args); // 创建 Web 应用构建器，并读取配置、环境变量和启动参数。

builder.Host.UseSerilog((context, services, configuration) => // 使用 Serilog 接管 ASP.NET Core 默认日志系统。
{ // 开始配置 Serilog。
    configuration // 获取 Serilog 配置对象。
        .ReadFrom.Configuration(context.Configuration) // 从 appsettings.json 的 Serilog 节点读取配置。
        .ReadFrom.Services(services) // 允许 Serilog 使用依赖注入容器中的服务。
        .Enrich.FromLogContext() // 允许日志自动附加请求上下文信息。
        .Enrich.WithProperty("Application", "DeviceMonitor.Api"); // 为每条日志添加应用名称标签。
}); // 结束 Serilog 配置委托。

// Add services to the container.
builder.Services.AddControllers(); // 注册控制器功能，使 API 控制器可以被框架发现。
builder.Services.AddFluentValidationAutoValidation(); // 请求进入控制器前自动执行参数校验。

var postgresConnectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection is not configured."); // 获取 PostgreSQL 连接字符串。

builder.Services.AddDbContext<DeviceMonitorDbContext>(options =>
    options.UseNpgsql(postgresConnectionString)); // 注册 EF Core DbContext 和 Npgsql 提供者。

var redisConnectionString =
    builder.Configuration["Redis:ConnectionString"]
    ?? "localhost:6380"; // 获取 Redis 连接字符串。

var rabbitMqConnectionString =
    builder.Configuration["RabbitMq:ConnectionString"]
    ?? "amqp://guest:guest@localhost:5672"; // 获取 RabbitMQ 连接字符串。

builder.Services.AddHealthChecks() // 开始注册健康检查。
    .AddNpgSql(
        postgresConnectionString,
        name: "postgresql",
        tags: ["db"]) // 检查 PostgreSQL 连接。
    .AddRedis(
        redisConnectionString,
        name: "redis",
        tags: ["cache"]) // 检查 Redis 连接。
    .AddRabbitMQ(
        rabbitMqConnectionString,
        name: "rabbitmq",
        tags: ["mq"]); // 检查 RabbitMQ 连接。

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer(); // 注册接口探索器，为 Swagger 收集 API 元数据。
builder.Services.AddSwaggerGen(); // 注册 Swagger 文档生成器。

var app = builder.Build(); // 根据已注册的服务和配置创建 Web 应用实例。

// Configure the HTTP request pipeline.
app.UseSerilogRequestLogging(); // 记录每个 HTTP 请求的方法、路径、状态码和耗时。
app.UseMiddleware<GlobalExceptionMiddleware>(); // 统一捕获并处理未处理异常。

if (app.Environment.IsDevelopment()) // 判断当前是否运行在开发环境。
{ // 开始开发环境专用中间件配置。
    app.UseSwagger(); // 启用 OpenAPI JSON 文档。
    app.UseSwaggerUI(); // 启用 Swagger 可视化测试页面。
} // 结束开发环境专用中间件配置。

app.UseHttpsRedirection(); // 尝试把 HTTP 请求重定向到 HTTPS。

app.UseAuthorization(); // 启用授权中间件；登录认证接入后会在这里检查权限。

app.MapControllers(); // 将 Controller 中定义的 HTTP 路由映射到请求管道。
app.MapHealthChecks("/health"); // 暴露 /health 健康检查接口。

app.Run(); // 启动 Web 服务器并持续监听请求，直到应用停止。
