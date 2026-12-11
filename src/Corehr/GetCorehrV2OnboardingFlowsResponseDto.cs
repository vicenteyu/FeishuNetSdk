// ************************************************************************
// Assembly         : FeishuNetSdk
// Author           : yxr
// Created          : 2026-12-07
//
// Last Modified By : yxr
// Last Modified On : 2026-12-07
// ************************************************************************
// <copyright file="GetCorehrV2OnboardingFlowsResponseDto.cs" company="Vicente Yu">
//     MIT
// </copyright>
// <summary>获取入职流程列表 响应体</summary>
// ************************************************************************
namespace FeishuNetSdk.Corehr;
/// <summary>
/// 获取入职流程列表 响应体
/// <para>入职系统配置好流程后，通过此接口获取所有流程列表</para>
/// <para>接口ID：7711671141139844044</para>
/// <para>文档地址：https://open.feishu.cn/document/uAjLw4CM/ukTMukTMukTM/corehr-v2/onboarding_flow/list</para>
/// <para>JSON地址：https://open.feishu.cn/document_portal/v1/document/get_detail?fullPath=%2fuAjLw4CM%2fukTMukTMukTM%2fcorehr-v2%2fonboarding_flow%2flist</para>
/// </summary>
public record GetCorehrV2OnboardingFlowsResponseDto
{
    /// <summary>
    /// <para>入职流程信息列表</para>
    /// <para>必填：否</para>
    /// </summary>
    [JsonPropertyName("flow_list")]
    public OnboardingFlow[]? FlowLists { get; set; }

    /// <summary>
    /// <para>入职流程信息列表</para>
    /// </summary>
    public record OnboardingFlow
    {
        /// <summary>
        /// <para>流程id</para>
        /// <para>必填：否</para>
        /// <para>示例值：628caefb0eb4ac9c806982ee</para>
        /// </summary>
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// <para>流程名称</para>
        /// <para>必填：否</para>
        /// </summary>
        [JsonPropertyName("name")]
        public I18nV2? Name { get; set; }

        /// <summary>
        /// <para>流程名称</para>
        /// </summary>
        public record I18nV2
        {
            /// <summary>
            /// <para>zh-CN</para>
            /// <para>必填：否</para>
            /// <para>示例值：王冰</para>
            /// </summary>
            [JsonPropertyName("zh_cn")]
            public string? ZhCn { get; set; }

            /// <summary>
            /// <para>en-US</para>
            /// <para>必填：否</para>
            /// <para>示例值：Bob</para>
            /// </summary>
            [JsonPropertyName("en_us")]
            public string? EnUs { get; set; }
        }
    }
}
