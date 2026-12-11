// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-07
//
// Last Modified By : yxr
// Last Modified On : 2026-12-07
// ************************************************************************
// <copyright file="PostCorehrV2PreHiresByPreHireIdAddOrRemoveApproverBodyDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>加签/减签审批人 请求体</summary>
// ************************************************************************
namespace FeishuNetSdk.Corehr;
/// <summary>
/// 加签/减签审批人 请求体
/// <para>在员工入职流程的审批流转环节中，支持对当前审批节点执行添加审批人、移除已有审批人操作。</para>
/// <para>接口ID：7649325964702632919</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/corehr-v2/pre_hire/add_or_remove_approver</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fcorehr-v2%2fpre_hire%2fadd_or_remove_approver</para>
/// </summary>
public record PostCorehrV2PreHiresByPreHireIdAddOrRemoveApproverBodyDto
{
    /// <summary>
    /// <para>类型标识，用于区分进行加签或减签操作，add_approver表示加签，remove_approver表示减签。</para>
    /// <para>必填：是</para>
    /// <para>示例值：add_approver</para>
    /// </summary>
    [JsonPropertyName("approve_type")]
    public string ApproveType { get; set; } = string.Empty;

    /// <summary>
    /// <para>任务的标识ID,入职系统的任务分为预置任务和自定义任务，预置任务的task_id是系统写死的，如职位信息任务的task_id为1，自定义任务的task_id为一串UUID。待入职人员任务的task_id可以通过查询待入职接口获取。</para>
    /// <para>必填：是</para>
    /// <para>示例值：1</para>
    /// </summary>
    [JsonPropertyName("task_id")]
    public string TaskId { get; set; } = string.Empty;

    /// <summary>
    /// <para>加签原因，当类型标识为add_approver时，必填。文本匹配入职流程中设置的加签原因。</para>
    /// <para>必填：否</para>
    /// <para>最大长度：10</para>
    /// <para>最小长度：0</para>
    /// </summary>
    [JsonPropertyName("add_approver_reasons")]
    public string[]? AddApproverReasons { get; set; }

    /// <summary>
    /// <para>加签/减签审批人的雇佣 ID，当进行加签/减签动作时，必填，可从飞书人事网站获取。</para>
    /// <para>必填：是</para>
    /// <para>最大长度：10</para>
    /// <para>最小长度：0</para>
    /// </summary>
    [JsonPropertyName("approver_employment_ids")]
    public string[] ApproverEmploymentIds { get; set; } = [];

    /// <summary>
    /// <para>备注，中英文文本输入，最长支持500字符</para>
    /// <para>必填：否</para>
    /// <para>示例值：需行政准备新人工</para>
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; set; }
}
