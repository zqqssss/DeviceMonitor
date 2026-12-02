namespace DeviceMonitor.Api.Dtos
{
  
/// <summary>
/// 创建煤批请求
/// </summary>
/// <param name="BatchNo"></param>
/// <param name="MineSource"></param>
/// <param name="SupplierName"></param>
/// <param name="CoalType"></param>
/// <param name="VehicleNo"></param>
/// <param name="ArrivalAt"></param>
/// <param name="Remark"></param>
    public sealed record CreateCoalBatchRequest(
        string BatchNo,
        string MineSource,
        string SupplierName,
        string CoalType,
        string? VehicleNo,
        DateTimeOffset ArrivalAt,
        string? Remark);

    /// <summary>
    /// 煤批接口响应
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="BatchNo"></param>
    /// <param name="MineSource"></param>
    /// <param name="SupplierName"></param>
    /// <param name="CoalType"></param>
    /// <param name="VehicleNo"></param>
    /// <param name="ArrivalAt"></param>
    /// <param name="CreatedAtUtc"></param>
    /// <param name="Remark"></param>
    public sealed record CoalBatchResponse(
         long Id,
    string BatchNo,
    string MineSource,
    string SupplierName,
    string CoalType,
    string? VehicleNo,
    DateTimeOffset ArrivalAt,
    DateTimeOffset CreatedAtUtc,
    string? Remark);

    /// <summary>
    /// 煤批分页
    /// </summary>
    /// <param name="Page"></param>
    /// <param name="PageSize"></param>
    /// <param name="Total"></param>
    /// <param name="Items"></param>
    public sealed record CoalBatchListResponse(
    int Page,
    int PageSize,
    int Total,
    IReadOnlyList<CoalBatchResponse> Items);
}
