// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-11
//
// Last Modified By : yxr
// Last Modified On : 2026-12-11
// ************************************************************************
// <copyright file="PostSparkV1AppsByAppIdSearchLogsBodyDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>查询应用日志 请求体</summary>
// ************************************************************************
namespace FeishuNetSdk.Miaoda;
/// <summary>
/// 查询应用日志 请求体
/// <para>查询指定应用的日志，支持按环境、时间范围、日志级别和关键词筛选。</para>
/// <para>接口ID：7716970738935679993</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/spark-v1/app/search_logs</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fspark-v1%2fapp%2fsearch_logs</para>
/// </summary>
public record PostSparkV1AppsByAppIdSearchLogsBodyDto
{
    /// <summary>
    /// <para>环境。目前只支持线上：runtime</para>
    /// <para>必填：是</para>
    /// <para>示例值：runtime</para>
    /// <para>最大长度：20</para>
    /// <para>最小长度：1</para>
    /// </summary>
    [JsonPropertyName("app_env")]
    public string AppEnv { get; set; } = string.Empty;

    /// <summary>
    /// <para>搜索开始时间戳（纳秒）</para>
    /// <para>必填：否</para>
    /// <para>示例值：1781233409265000000</para>
    /// <para>最大长度：19</para>
    /// <para>最小长度：1</para>
    /// </summary>
    [JsonPropertyName("start_timestamp_ns")]
    public string? StartTimestampNs { get; set; }

    /// <summary>
    /// <para>搜索结束时间戳（纳秒）</para>
    /// <para>必填：否</para>
    /// <para>示例值：1781233409265000000</para>
    /// <para>最大长度：19</para>
    /// <para>最小长度：1</para>
    /// </summary>
    [JsonPropertyName("end_timestamp_ns")]
    public string? EndTimestampNs { get; set; }

    /// <summary>
    /// <para>一页大小</para>
    /// <para>必填：是</para>
    /// <para>示例值：20</para>
    /// <para>最大长度：5</para>
    /// <para>最小长度：1</para>
    /// </summary>
    [JsonPropertyName("limit")]
    public string Limit { get; set; } = string.Empty;

    /// <summary>
    /// <para>分页标记，第一次请求不填，表示从头开始遍历；分页查询结果还有更多项时会同时返回新的 page_token，下次遍历可采用该 page_token 获取查询结果</para>
    /// <para>必填：否</para>
    /// <para>示例值：eVQrYzJBNDNONlk4VFZBZVlSdzlKdFJ4bVVHVExENDNKVHoxaVdiVnViQT0=</para>
    /// </summary>
    [JsonPropertyName("page_token")]
    public string? PageToken { get; set; }

    /// <summary>
    /// <para>and 过滤器，条件</para>
    /// <para>必填：否</para>
    /// </summary>
    [JsonPropertyName("filter")]
    public LogFilter? Filter { get; set; }

    /// <summary>
    /// <para>and 过滤器，条件</para>
    /// </summary>
    public record LogFilter
    {
        /// <summary>
        /// <para>日志级别</para>
        /// <para>必填：否</para>
        /// <para>最大长度：5</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("levels")]
        public string[]? Levels { get; set; }

        /// <summary>
        /// <para>日志ID</para>
        /// <para>必填：否</para>
        /// <para>最大长度：1000</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("log_ids")]
        public string[]? LogIds { get; set; }

        /// <summary>
        /// <para>TraceID</para>
        /// <para>必填：否</para>
        /// <para>最大长度：1000</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("trace_ids")]
        public string[]? TraceIds { get; set; }

        /// <summary>
        /// <para>模块</para>
        /// <para>必填：否</para>
        /// <para>最大长度：100</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("modules")]
        public string[]? Modules { get; set; }

        /// <summary>
        /// <para>用户ID</para>
        /// <para>必填：否</para>
        /// <para>最大长度：100</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("user_ids")]
        public string[]? UserIds { get; set; }

        /// <summary>
        /// <para>页面路径</para>
        /// <para>必填：否</para>
        /// <para>最大长度：100</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("pages")]
        public string[]? Pages { get; set; }

        /// <summary>
        /// <para>接口路径</para>
        /// <para>必填：否</para>
        /// <para>最大长度：100</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("apis")]
        public string[]? Apis { get; set; }

        /// <summary>
        /// <para>最小耗时</para>
        /// <para>必填：否</para>
        /// <para>示例值：100</para>
        /// <para>最大长度：10</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("min_duration_ms")]
        public string? MinDurationMs { get; set; }

        /// <summary>
        /// <para>最大耗时</para>
        /// <para>必填：否</para>
        /// <para>示例值：100</para>
        /// <para>最大长度：10</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("max_duration_ms")]
        public string? MaxDurationMs { get; set; }

        /// <summary>
        /// <para>模糊搜索的关键词</para>
        /// <para>必填：否</para>
        /// <para>示例值：foo</para>
        /// <para>最大长度：1000</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("keyword")]
        public string? Keyword { get; set; }
    }

    /// <summary>
    /// <para>只返回指定字段，不指定默认返回所有字段</para>
    /// <para>必填：否</para>
    /// <para>最大长度：1000</para>
    /// <para>最小长度：1</para>
    /// </summary>
    [JsonPropertyName("fetch_fields")]
    public string[]? FetchFields { get; set; }
}
