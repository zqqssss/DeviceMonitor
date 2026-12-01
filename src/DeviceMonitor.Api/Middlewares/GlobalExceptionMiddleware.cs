using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace DeviceMonitor.Api.Middlewares;

/// <summary>
/// 全局异常处理中间件。
/// 负责捕获后续请求管道中的未处理异常，记录完整异常日志，
/// 并向客户端返回不包含堆栈细节的统一 Problem Details JSON。
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    /// <summary>
    /// 创建全局异常处理中间件实例。
    /// </summary>
    /// <param name="next">
    /// ASP.NET Core 请求管道中的下一个中间件或最终请求处理器。
    /// </param>
    /// <param name="logger">
    /// 用于记录未处理异常、请求路径和 TraceId 的日志对象。
    /// </param>
    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// 执行当前请求，并统一处理后续管道抛出的异常。
    /// 正常请求会继续向下执行；客户端取消请求时只记录信息日志；
    /// 其他异常会写入完整日志，并返回安全的 Problem Details JSON。
    /// </summary>
    /// <param name="context">
    /// 当前 HTTP 请求的上下文，包含请求、响应、取消令牌和跟踪信息。
    /// </param>
    /// <returns>
    /// 表示中间件异步执行过程的任务。
    /// </returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Request was cancelled by the client: {RequestMethod} {RequestPath}",
                context.Request.Method,
                context.Request.Path);
        }
        catch (Exception exception)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            var statusCode = StatusCodes.Status500InternalServerError;

            _logger.LogError(
                exception,
                "Unhandled exception for {RequestMethod} {RequestPath}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                traceId);

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Type = $"https://httpstatuses.com/{statusCode}",
                Title = "服务器内部错误",
                Status = statusCode,
                Detail = "服务器处理请求时发生错误，请稍后重试。",
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = traceId;

            await JsonSerializer.SerializeAsync(
                context.Response.Body,
                problem,
                cancellationToken: context.RequestAborted);
        }
    }
}
