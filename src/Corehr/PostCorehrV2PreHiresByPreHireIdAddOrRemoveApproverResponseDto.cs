// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-07
//
// Last Modified By : yxr
// Last Modified On : 2026-12-07
// ************************************************************************
// <copyright file="PostCorehrV2PreHiresByPreHireIdAddOrRemoveApproverResponseDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>加签/减签审批人 响应体</summary>
// ************************************************************************
namespace FeishuNetSdk.Corehr;
/// <summary>
/// 加签/减签审批人 响应体
/// <para>在员工入职流程的审批流转环节中，支持对当前审批节点执行添加审批人、移除已有审批人操作。</para>
/// <para>接口ID：7649325964702632919</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/corehr-v2/pre_hire/add_or_remove_approver</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fcorehr-v2%2fpre_hire%2fadd_or_remove_approver</para>
/// </summary>
public record PostCorehrV2PreHiresByPreHireIdAddOrRemoveApproverResponseDto
{
    /// <summary>
    /// <para>是否成功加签/减签</para>
    /// <para>必填：否</para>
    /// <para>示例值：true</para>
    /// </summary>
    [JsonPropertyName("success")]
    public bool? Success { get; set; }
}
