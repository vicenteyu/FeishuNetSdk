// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-07
//
// Last Modified By : yxr
// Last Modified On : 2026-12-07
// ************************************************************************
// <copyright file="Test_GetCorehrV2OnboardingFlowsResponseDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>测试 获取入职流程列表 响应体</summary>
// ************************************************************************
namespace FeishuNetSdk.Tests.Corehr;

/// <summary>
/// 测试 获取入职流程列表 响应体
/// <para>接口ID：7711671141139844044</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/corehr-v2/onboarding_flow/list</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fcorehr-v2%2fonboarding_flow%2flist</para>
/// </summary>
[TestClass]
public class Test_GetCorehrV2OnboardingFlowsResponseDto : TestBase
{
    [TestMethod]
    public void TestDto()
    {
        var json = """
{
    "code": 0,
    "msg": "success",
    "data": {
        "flow_list": [
            {
                "id": "628caefb0eb4ac9c806982ee",
                "name": {
                    "zh_cn": "王冰",
                    "en_us": "Bob"
                }
            }
        ]
    }
}
""";
        var result = Deserialize<FeishuResponse<FeishuNetSdk.Corehr.GetCorehrV2OnboardingFlowsResponseDto>>(json);
        Assert.IsNotNull(result);
    }
}