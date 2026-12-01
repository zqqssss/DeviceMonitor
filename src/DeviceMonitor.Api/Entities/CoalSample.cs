namespace DeviceMonitor.Api.Entities
{
    /// <summary>
    /// 进行采制化存输的煤样
    /// </summary>
    public sealed class CoalSample
    {
        //主键
        public long Id { get; set; }

        //样品编码
        public string SampleCode { get; set; } = string.Empty;

        //煤批id
        public long CoalBatchId { get; set; }

        //样品类型
        public string SampleType { get; set; } = string.Empty;

        //采样地点
        public string? SamplingLocation { get; set; }

        //采样人
        public string SampledBy { get; set; } = string.Empty;

        //采样时间
        public DateTimeOffset SampledAt { get; set; }

        //煤样状态
        public SampleStatus Status { get; set; } = SampleStatus.Registered;

        //软删除
        public bool IsDeleted { get; set; }

        //系统登记时间
        public DateTimeOffset? CreatedAtUtc { get; set; }

        //最后更新时间
        public DateTimeOffset? UpdatedAtUtc { get;set; }

        //标注
        public string Remark { get; set; } = string.Empty;

        //导航到批次
        public CoalBatch? CoalBatch { get; set; }
    }
}
