// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-07
//
// Last Modified By : yxr
// Last Modified On : 2026-12-07
// ************************************************************************
// <copyright file="Test_PostCorehrV2PreHiresByPreHireIdAddOrRemoveApproverBodyDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>测试 加签/减签审批人 请求体</summary>
// ************************************************************************
namespace FeishuNetSdk.Tests.Corehr;

/// <summary>
/// 测试 加签/减签审批人 请求体
/// <para>接口ID：7649325964702632919</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/corehr-v2/pre_hire/add_or_remove_approver</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fcorehr-v2%2fpre_hire%2fadd_or_remove_approver</para>
/// </summary>
[TestClass]
public class Test_PostCorehrV2PreHiresByPreHireIdAddOrRemoveApproverBodyDto : TestBase
{
    [TestMethod]
    public void TestDto()
    {
        var json = """
{
    "approve_type": "add_approver",
    "task_id": "1",
    "add_approver_reasons": [
        "部门调整需额外审批"
    ],
    "approver_employment_ids": [
        "7249657093666866732"
    ],
    "note": "需行政准备新人工"
}
""";
        var result = Deserialize<FeishuNetSdk.Corehr.PostCorehrV2PreHiresByPreHireIdAddOrRemoveApproverBodyDto>(json);
        Assert.IsNotNull(result);
    }
}