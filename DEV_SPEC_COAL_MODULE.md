# 煤样台账模块开发规格书

> 用途：作为 C-02 至 C-08 的开发和评审契约。只定义职责、字段、方法签名和接口约定，不给出完整实现。
> 使用方式：先按本规格自行编写代码，再把代码与规格对照，最后由 AI 评审差异。
> 更新日期：2026-12-01

## 1. 模块目标

建立煤批和煤样的基础台账，实现煤批登记、煤样登记、煤样查询和煤样状态流转。

## 2. 分层职责

```text
Controller   接收 HTTP 请求，调用 Service，返回标准状态码
Service      执行业务规则、状态转换和异常判断
Repository   封装 EF Core 数据访问和分页
Entity       只描述数据库结构，不包含业务方法
DTO          只描述接口输入和输出
Validator    只描述字段校验规则
```

## 3. 实体规格

### 3.1 CoalBatch

文件位置：`Entities/CoalBatch.cs`

| 字段 | 类型 | 必填 | 约束 |
| --- | --- | --- | --- |
| Id | long | 是 | 主键 |
| BatchNo | string | 是 | 最大 64，唯一 |
| MineSource | string | 是 | 最大 128 |
| SupplierName | string | 是 | 最大 128 |
| CoalType | string | 是 | 最大 64 |
| VehicleNo | string? | 否 | 最大 32 |
| ArrivalAt | DateTimeOffset | 是 | 业务入厂时间 |
| CreatedAtUtc | DateTimeOffset | 是 | 系统登记时间，默认 UTC |
| IsDeleted | bool | 是 | 软删除标记 |
| Remark | string? | 否 | 最大 500 |

实体类应为 `public sealed class`，不写业务方法。

### 3.2 SampleStatus 枚举

文件位置：`Entities/SampleStatus.cs`

建议值：

```text
Registered        已登记
Sampled           已采样
Preparing         制样中
ReadyForTesting   待化验
Testing           化验中
Tested            已化验
Stored            已留样
Transferred       已流转
Destroyed         已销毁
Cancelled         已作废
```

### 3.3 CoalSample

文件位置：`Entities/CoalSample.cs`

| 字段 | 类型 | 必填 | 约束 |
| --- | --- | --- | --- |
| Id | long | 是 | 主键 |
| SampleCode | string | 是 | 最大 64，唯一 |
| CoalBatchId | long | 是 | 外键 |
| SampleType | string | 是 | 最大 64 |
| SamplingLocation | string? | 否 | 最大 128 |
| SampledBy | string? | 否 | 最大 64 |
| SampledAt | DateTimeOffset? | 否 | 采样时间 |
| Status | SampleStatus | 是 | 当前状态 |
| IsDeleted | bool | 是 | 软删除标记 |
| CreatedAtUtc | DateTimeOffset | 是 | 系统登记时间 |
| UpdatedAtUtc | DateTimeOffset? | 否 | 最后更新时间 |
| Remark | string? | 否 | 最大 500 |

允许一个 `CoalSample` 存在导航属性 `CoalBatch? CoalBatch`，但 DTO 不应直接返回整个导航对象。

## 4. DTO 规格

文件位置：`Dtos/CoalLedgerDtos.cs`

### CreateCoalBatchRequest

```csharp
public sealed record CreateCoalBatchRequest(
    string BatchNo,
    string MineSource,
    string SupplierName,
    string CoalType,
    string? VehicleNo,
    DateTimeOffset ArrivalAt,
    string? Remark);
```

### CoalBatchResponse

```csharp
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
```

### CoalBatchListResponse

```csharp
public sealed record CoalBatchListResponse(
    int Page,
    int PageSize,
    int Total,
    IReadOnlyList<CoalBatchResponse> Items);
```

### CreateCoalSampleRequest

```csharp
public sealed record CreateCoalSampleRequest(
    long CoalBatchId,
    string SampleCode,
    string SampleType,
    string? SamplingLocation,
    string? SampledBy,
    DateTimeOffset? SampledAt,
    string? Remark);
```

### UpdateCoalSampleStatusRequest

```csharp
public sealed record UpdateCoalSampleStatusRequest(
    SampleStatus Status,
    string? Remark);
```

### CoalSampleResponse

```csharp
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
```

### CoalSampleListResponse

```csharp
public sealed record CoalSampleListResponse(
    int Page,
    int PageSize,
    int Total,
    IReadOnlyList<CoalSampleResponse> Items);
```

## 5. 校验规格

文件位置：`Validators/CoalLedgerValidators.cs`

煤批规则：

- `BatchNo`：非空，最大 64。
- `MineSource`：非空，最大 128。
- `SupplierName`：非空，最大 128。
- `CoalType`：非空，最大 64。
- `VehicleNo`：最大 32。
- `ArrivalAt`：不能是默认时间值。
- `Remark`：最大 500。

煤样规则：

- `SampleCode`：非空，最大 64。
- `CoalBatchId`：大于 0。
- `SampleType`：非空，最大 64。
- `SampledBy`：最大 64。
- `Remark`：最大 500。

状态流转校验不属于字段校验，应放在 Service 层。

## 6. 仓储规格

### ICoalBatchRepository

文件位置：`Repositories/ICoalBatchRepository.cs`

```csharp
Task<IReadOnlyList<CoalBatch>> GetPageAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken);

Task<int> CountAsync(CancellationToken cancellationToken);

Task<CoalBatch?> GetByIdAsync(
    long id,
    CancellationToken cancellationToken);

Task<bool> BatchNoExistsAsync(
    string batchNo,
    long? excludeId,
    CancellationToken cancellationToken);

void Add(CoalBatch batch);

Task SaveChangesAsync(CancellationToken cancellationToken);
```

### ICoalSampleRepository

文件位置：`Repositories/ICoalSampleRepository.cs`

```csharp
Task<IReadOnlyList<CoalSample>> GetPageAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken);

Task<CoalSample?> GetByIdAsync(
    long id,
    CancellationToken cancellationToken);

Task<bool> SampleCodeExistsAsync(
    string sampleCode,
    long? excludeId,
    CancellationToken cancellationToken);

void Add(CoalSample sample);

void Update(CoalSample sample);

Task SaveChangesAsync(CancellationToken cancellationToken);
```

查询列表应使用 `AsNoTracking`，分页后按 `Id` 降序。

## 7. Service 规格

### ICoalBatchService

```csharp
Task<CoalBatchResponse> CreateAsync(
    CreateCoalBatchRequest request,
    CancellationToken cancellationToken);

Task<CoalBatchListResponse> GetPageAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken);

Task<CoalBatchResponse> GetByIdAsync(
    long id,
    CancellationToken cancellationToken);
```

### ICoalSampleService

```csharp
Task<CoalSampleResponse> RegisterAsync(
    CreateCoalSampleRequest request,
    CancellationToken cancellationToken);

Task<CoalSampleListResponse> GetPageAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken);

Task<CoalSampleResponse> GetByIdAsync(
    long id,
    CancellationToken cancellationToken);

Task<CoalSampleResponse> ChangeStatusAsync(
    long id,
    UpdateCoalSampleStatusRequest request,
    CancellationToken cancellationToken);
```

业务规则：

- 登记煤批时，`BatchNo` 重复应返回冲突错误。
- 登记煤样时，必须确认 `CoalBatchId` 对应的煤批存在。
- 登记煤样时，`SampleCode` 重复应返回冲突错误。
- 新建煤样默认状态为 `Registered`。
- 状态更新必须符合状态机，不允许跳过关键流程或任意倒退。
- `Cancelled` 状态必须要求填写原因。

## 8. 异常契约

建议创建以下异常：

```text
EntityNotFoundException      资源不存在，返回 404
DuplicateResourceException  资源编码重复，返回 409
InvalidStateTransitionException 非法状态流转，返回 422
```

全局异常中间件需要把这些异常转换为对应 Problem Details。

## 9. Controller 规格

### CoalBatchesController

路由前缀：`api/coal-batches`

```text
GET    /api/coal-batches        分页查询
POST   /api/coal-batches        创建煤批
GET    /api/coal-batches/{id}   查询煤批详情
```

### CoalSamplesController

路由前缀：`api/coal-samples`

```text
GET    /api/coal-samples            分页查询煤样
POST   /api/coal-samples            登记煤样
GET    /api/coal-samples/{id}       查询煤样详情
PUT    /api/coal-samples/{id}/status  更新煤样状态
```

Controller 中不应出现数据库查询、重复编码判断和状态机判断，只负责：

- 接收参数。
- 调用 Service。
- 返回状态码和 DTO。

## 10. 标准状态码

| 场景 | 状态码 |
| --- | --- |
| 创建成功 | 201 |
| 查询成功 | 200 |
| 参数错误 | 400 |
| 资源不存在 | 404 |
| 编码重复 | 409 |
| 非法状态流转 | 422 |
| 未处理异常 | 500 |

## 11. EF Core 映射要求

- `CoalBatch.BatchNo` 和 `CoalSample.SampleCode` 建唯一索引。
- 唯一索引需要过滤 `IsDeleted = false`，避免删除记录影响后续新编码。
- `CoalSample.CoalBatchId` 建外键和索引。
- 字符串字段按上表长度设置 `HasMaxLength`。
- 使用 `HasQueryFilter` 过滤已软删除的煤批和煤样。

## 12. 评审方式

完成代码后，我会检查：

1. 字段命名和类型是否符合规格。
2. 是否出现 Controller 直接访问 DbContext。
3. 是否出现 Service 只做转发而没有业务判断。
4. 状态机是否遗漏非法转换。
5. 是否使用 DTO 而不是直接返回实体。
6. 是否在查询中使用 `AsNoTracking` 和分页。
7. 是否把错误状态码标准化。

## 13. 当前实现顺序

不要一次写完整个模块，按以下顺序提交评审：

1. 先实现 `CoalBatch` 实体和 `SampleStatus` 枚举。
2. 实现 `CoalSample` 实体。
3. 实现 DTO。
4. 实现校验器。
5. 实现仓储。
6. 实现 Service 和异常。
7. 实现 Controller。
8. 生成数据库迁移。
