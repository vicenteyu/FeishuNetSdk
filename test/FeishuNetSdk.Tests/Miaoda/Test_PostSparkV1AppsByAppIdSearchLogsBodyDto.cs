// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-11
//
// Last Modified By : yxr
// Last Modified On : 2026-12-11
// ************************************************************************
// <copyright file="Test_PostSparkV1AppsByAppIdSearchLogsBodyDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>测试 查询应用日志 请求体</summary>
// ************************************************************************
namespace FeishuNetSdk.Tests.Miaoda;

/// <summary>
/// 测试 查询应用日志 请求体
/// <para>接口ID：7716970738935679993</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/spark-v1/app/search_logs</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fspark-v1%2fapp%2fsearch_logs</para>
/// </summary>
[TestClass]
public class Test_PostSparkV1AppsByAppIdSearchLogsBodyDto : TestBase
{
    [TestMethod]
    public void TestDto()
    {
        var json = """
{
    "app_env": "runtime",
    "start_timestamp_ns": "1781233409265000000",
    "end_timestamp_ns": "1781233409265000000",
    "limit": "20",
    "page_token": "eVQrYzJBNDNONlk4VFZBZVlSdzlKdFJ4bVVHVExENDNKVHoxaVdiVnViQT0=",
    "filter": {
        "levels": [
            "INFO"
        ],
        "log_ids": [
            "LOG7654111293514976789"
        ],
        "trace_ids": [
            "b14cd821aa8c9775496f6a91a4e73d54"
        ],
        "modules": [
            "gateway"
        ],
        "user_ids": [
            "1846640196867498"
        ],
        "pages": [
            "/home"
        ],
        "apis": [
            "/api/todos"
        ],
        "min_duration_ms": "100",
        "max_duration_ms": "100",
        "keyword": "foo"
    },
    "fetch_fields": [
        "module"
    ]
}
""";
        var result = Deserialize<FeishuNetSdk.Miaoda.PostSparkV1AppsByAppIdSearchLogsBodyDto>(json);
        Assert.IsNotNull(result);
    }
}