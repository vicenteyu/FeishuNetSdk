// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-11
//
// Last Modified By : yxr
// Last Modified On : 2026-12-11
// ************************************************************************
// <copyright file="Test_PostSparkV1AppsByAppIdSearchLogsResponseDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>测试 查询应用日志 响应体</summary>
// ************************************************************************
namespace FeishuNetSdk.Tests.Miaoda;

/// <summary>
/// 测试 查询应用日志 响应体
/// <para>接口ID：7716970738935679993</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/spark-v1/app/search_logs</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fspark-v1%2fapp%2fsearch_logs</para>
/// </summary>
[TestClass]
public class Test_PostSparkV1AppsByAppIdSearchLogsResponseDto : TestBase
{
    [TestMethod]
    public void TestDto()
    {
        var json = """
{
    "code": 0,
    "msg": "success",
    "data": {
        "log_items": [
            {
                "id": "LOG7654111293514976789",
                "body": "foo",
                "severity_text": "INFO",
                "timestamp_ns": "1781233409265000000",
                "attributes": [
                    {
                        "key": "foo",
                        "value": "bar"
                    }
                ],
                "span_id": "2235bb0f7cc5bc04",
                "trace_id": "b14cd821aa8c9775496f6a91a4e73d54"
            }
        ],
        "next_page_token": "eyJoYXNfbW9yZSI6dHJ1ZSwicGFnZV90b2tlbiI6Ilczc2lTMlY1SWpvaWRHbHRaVjkxYm1sNFgyNWhibThpTENKV1lXeDFaU0k2TVRjNE1qRXhNVEUxTWpBME9EQXdNREF3TUN3aVQzSmtaWElpT2lKRVJWTkRJbjBzZXlKTFpYa2lPaUpoZEhSeWFXSjFkR1Z6TG05aVgyUmhkR0ZmYVdRaUxDSldZV3gxWlNJNklreFBSemMyTlRReE1ETTFNakExTlRVM09UZ3dNemNpTENKUGNtUmxjaUk2SWtSRlUwTWlmVjA9In0=",
        "has_more": true
    }
}
""";
        var result = Deserialize<FeishuResponse<FeishuNetSdk.Miaoda.PostSparkV1AppsByAppIdSearchLogsResponseDto>>(json);
        Assert.IsNotNull(result);
    }
}