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

    /// <summary>
    /// 煤批的操作
    /// </summary>
    public DbSet<CoalBatch> CoalBatches => Set<CoalBatch>();

    /// <summary>
    /// 煤样的操作
    /// </summary>
    public DbSet<CoalSample> CoalSamples => Set<CoalSample>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //煤批的配置
        var coalBatch = modelBuilder.Entity<CoalBatch>();

        // 指定煤批表名
        coalBatch.ToTable("coal_batches");

        coalBatch.HasKey(batch => batch.Id);
        coalBatch.Property(batch => batch.BatchNo)
            .HasMaxLength(64)
            .IsRequired();
        coalBatch.Property(batch => batch.MineSource)
            .HasMaxLength(128)
            .IsRequired();
        coalBatch.Property(batch => batch.CoalType)
            .HasMaxLength(64)
            .IsRequired();
        coalBatch.Property(batch => batch.SupplierName)
            .HasMaxLength(128)
            .IsRequired();
        coalBatch.Property(batch => batch.VehicleNo)
            .HasMaxLength(32);
        coalBatch.Property(batch => batch.Remark)
            .HasMaxLength(500);

        // 未删除煤批的批次号必须唯一
        coalBatch.HasIndex(batch => batch.BatchNo)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        //普通查询过滤删除记录
        coalBatch.HasQueryFilter(batch => !batch.IsDeleted);

        var coalSample = modelBuilder.Entity<CoalSample>();

        // 指定煤样表名
        coalSample.ToTable("coal_samples");

        // 主键和字段长度
        coalSample.HasKey(sample => sample.Id);
        coalSample.Property(sample => sample.SampleCode)
            .HasMaxLength(64)
            .IsRequired();
        coalSample.Property(sample => sample.SampleType)
            .HasMaxLength(64)
            .IsRequired();
        coalSample.Property(sample => sample.SamplingLocation)
            .HasMaxLength(128);
        coalSample.Property(sample => sample.SampledBy)
            .HasMaxLength(64);
        coalSample.Property(sample => sample.Remark)
            .HasMaxLength(500);

        // 未删除的样品编码必须唯一
        coalSample.HasIndex(sample => sample.SampleCode)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        //外键查询建立索引
        coalSample.HasIndex(sample => sample.CoalBatchId);

        //软删除过滤
        coalSample.HasQueryFilter(sample => !sample.IsDeleted);

        //一个煤批对应多个煤样
        coalSample.HasOne(sample=>sample.CoalBatch)
            .WithMany()
            .HasForeignKey(sample=>sample.CoalBatchId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
