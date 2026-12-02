
namespace DeviceMonitor.Api.Entities
{
    /// <summary>
    /// 煤料批次
    /// </summary>
    public sealed class CoalBatch
    {
        //主键
        public long Id { get; set; }

        //批次号
        public string BatchNo { get; set; } = string.Empty;

        //矿点名称
        public string MineSource { get; set; } = string.Empty;

        //供应商名称
        public string SupplierName { get; set; } = string.Empty;

        //煤种名称
        public string CoalType { get; set; } = string.Empty;

        //运输车辆编号
        public string? VehicleNo { get; set; }

        //业务入场时间
        public DateTimeOffset ArrivalAt { get; set; }

        //登记时间
        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

        //软删除
        public bool IsDeleted { get; set; }

        //标注(可为空)
        public string? Remark { get; set; }
    }
}
