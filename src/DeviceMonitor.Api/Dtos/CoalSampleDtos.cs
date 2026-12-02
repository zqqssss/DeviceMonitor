using DeviceMonitor.Api.Entities;

namespace DeviceMonitor.Api.Dtos
{
    /// <summary>
    /// 煤样创建请求
    /// </summary>
    /// <param name="CoalBatchId"></param>
    /// <param name="SampleCode"></param>
    /// <param name="SampleType"></param>
    /// <param name="SamplingLocation"></param>
    /// <param name="SampledBy"></param>
    /// <param name="SampledAt"></param>
    /// <param name="Remark"></param>
    public sealed record CreateCoalSampleRequest(
        long CoalBatchId,
        string SampleCode,
        string SampleType,
        string? SamplingLocation,
        string? SampledBy,
        DateTimeOffset? SampledAt,
        string? Remark);

    /// <summary>
    /// 煤样更新请求
    /// </summary>
    /// <param name="Status"></param>
    /// <param name="Remark"></param>
    public sealed record UpdateCoalSampleStatusRequest(
        SampleStatus Status,
        string? Remark);

    /// <summary>
    /// 煤样结果返回请求
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="SampleCode"></param>
    /// <param name="CoalBatchId"></param>
    /// <param name="BatchNo"></param>
    /// <param name="SampleType"></param>
    /// <param name="SamplingLocation"></param>
    /// <param name="SampledBy"></param>
    /// <param name="SampledAt"></param>
    /// <param name="Status"></param>
    /// <param name="CreatedAtUtc"></param>
    /// <param name="UpdatedAtUtc"></param>
    /// <param name="Remark"></param>
    public sealed record CoalSampleResponse(
    long Id,
    string SampleCode,
    long CoalBatchId,
    string BatchNo,
    string SampleType,
    string? SamplingLocation,
    string? SampledBy,
    DateTimeOffset? SampledAt,
    SampleStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    string? Remark);

    /// <summary>
    /// 煤样分页数据
    /// </summary>
    /// <param name="Page"></param>
    /// <param name="PageSize"></param>
    /// <param name="Total"></param>
    /// <param name="Items"></param>
    public sealed record CoalSampleListResponse(
    int Page,
    int PageSize,
    int Total,
    IReadOnlyList<CoalSampleResponse> Items);
}
