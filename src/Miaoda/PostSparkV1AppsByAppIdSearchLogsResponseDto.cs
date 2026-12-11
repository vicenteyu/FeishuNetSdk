// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-11
//
// Last Modified By : yxr
// Last Modified On : 2026-12-11
// ************************************************************************
// <copyright file="PostSparkV1AppsByAppIdSearchLogsResponseDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>查询应用日志 响应体</summary>
// ************************************************************************
namespace FeishuNetSdk.Miaoda;
/// <summary>
/// 查询应用日志 响应体
/// <para>查询指定应用的日志，支持按环境、时间范围、日志级别和关键词筛选。</para>
/// <para>接口ID：7716970738935679993</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/spark-v1/app/search_logs</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fspark-v1%2fapp%2fsearch_logs</para>
/// </summary>
public record PostSparkV1AppsByAppIdSearchLogsResponseDto : IPageableResponse<PostSparkV1AppsByAppIdSearchLogsResponseDto.OpenApiLogItem>
{
    /// <inheritdoc/>
    public OpenApiLogItem[]? Items => LogItems;

    /// <summary>
    /// <para>日志</para>
    /// <para>必填：否</para>
    /// </summary>
    [JsonPropertyName("log_items")]
    public OpenApiLogItem[]? LogItems { get; set; }

    /// <summary>
    /// <para>日志</para>
    /// </summary>
    public record OpenApiLogItem
    {
        /// <summary>
        /// <para>日志ID</para>
        /// <para>必填：是</para>
        /// <para>示例值：LOG7654111293514976789</para>
        /// <para>最大长度：20</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// <para>日志主体内容</para>
        /// <para>必填：是</para>
        /// <para>示例值：foo</para>
        /// <para>最大长度：100000</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("body")]
        public string Body { get; set; } = string.Empty;

        /// <summary>
        /// <para>日志级别</para>
        /// <para>必填：是</para>
        /// <para>示例值：INFO</para>
        /// <para>最大长度：10</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("severity_text")]
        public string SeverityText { get; set; } = string.Empty;

        /// <summary>
        /// <para>打印日志的时间戳，单位：纳秒</para>
        /// <para>必填：是</para>
        /// <para>示例值：1781233409265000000</para>
        /// <para>最大长度：20</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("timestamp_ns")]
        public string TimestampNs { get; set; } = string.Empty;

        /// <summary>
        /// <para>日志属性。包括各种系统属性：tenant_id, module, user_id 等</para>
        /// <para>必填：否</para>
        /// <para>最大长度：1000</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("attributes")]
        public Kv[]? Attributes { get; set; }

        /// <summary>
        /// <para>日志属性。包括各种系统属性：tenant_id, module, user_id 等</para>
        /// </summary>
        public record Kv
        {
            /// <summary>
            /// <para>key</para>
            /// <para>必填：是</para>
            /// <para>示例值：foo</para>
            /// <para>最大长度：1000</para>
            /// <para>最小长度：1</para>
            /// </summary>
            [JsonPropertyName("key")]
            public string Key { get; set; } = string.Empty;

            /// <summary>
            /// <para>value</para>
            /// <para>必填：是</para>
            /// <para>示例值：bar</para>
            /// <para>最大长度：1000</para>
            /// <para>最小长度：1</para>
            /// </summary>
            [JsonPropertyName("value")]
            public string Value { get; set; } = string.Empty;
        }

        /// <summary>
        /// <para>日志关联的SpanID</para>
        /// <para>必填：否</para>
        /// <para>示例值：2235bb0f7cc5bc04</para>
        /// <para>最大长度：20</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("span_id")]
        public string? SpanId { get; set; }

        /// <summary>
        /// <para>日志关联的TraceID</para>
        /// <para>必填：否</para>
        /// <para>示例值：b14cd821aa8c9775496f6a91a4e73d54</para>
        /// <para>最大长度：32</para>
        /// <para>最小长度：1</para>
        /// </summary>
        [JsonPropertyName("trace_id")]
        public string? TraceId { get; set; }
    }

    /// <summary>
    /// <para>下一页的token</para>
    /// <para>必填：是</para>
    /// <para>示例值：eyJoYXNfbW9yZSI6dHJ1ZSwicGFnZV90b2tlbiI6Ilczc2lTMlY1SWpvaWRHbHRaVjkxYm1sNFgyNWhibThpTENKV1lXeDFaU0k2TVRjNE1qRXhNVEUxTWpBME9EQXdNREF3TUN3aVQzSmtaWElpT2lKRVJWTkRJbjBzZXlKTFpYa2lPaUpoZEhSeWFXSjFkR1Z6TG05aVgyUmhkR0ZmYVdRaUxDSldZV3gxWlNJNklreFBSemMyTlRReE1ETTFNakExTlRVM09UZ3dNemNpTENKUGNtUmxjaUk2SWtSRlUwTWlmVjA9In0=</para>
    /// <para>最大长度：5000</para>
    /// <para>最小长度：1</para>
    /// </summary>
    [JsonPropertyName("next_page_token")]
    public string NextPageToken { get; set; } = string.Empty;

    /// <summary>
    /// <para>是否还有更多项</para>
    /// <para>必填：是</para>
    /// <para>示例值：true</para>
    /// </summary>
    [JsonPropertyName("has_more")]
    public bool? HasMore { get; set; }

    /// <inheritdoc/>
    public string? PageToken => NextPageToken;
}
