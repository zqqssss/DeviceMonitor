using DeviceMonitor.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeviceMonitor.Api.Data;

/// <summary>
/// DeviceMonitor 应用的 EF Core 数据库上下文。
/// 负责建立与 PostgreSQL 的连接，并通过 DbSet 暴露业务实体。
/// 当前只保留数据库框架配置，煤批、煤样等业务实体由开发者后续添加。
/// </summary>
public sealed class DeviceMonitorDbContext : DbContext
{
    /// <summary>
    /// 创建数据库上下文实例。
    /// 依赖注入容器会把已经配置好的数据库选项传入构造函数。
    /// </summary>
    /// <param name="options">
    /// EF Core 数据库上下文选项，包含 PostgreSQL 连接字符串和数据库提供者配置。
    /// </param>
    public DeviceMonitorDbContext(
        DbContextOptions<DeviceMonitorDbContext> options)
        : base(options)
    {
    }

    public DbSet<CoalBatch> CoalBatches => Set<CoalBatch>();

    public DbSet<CoalSample> CoalSamples => Set<CoalSample>();

}
