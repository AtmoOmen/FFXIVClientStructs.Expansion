using FFXIVClientStructs.FFXIV.Client.Game.Network;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using NativeAgentLookingForGroup = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentLookingForGroup;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.UI.Agent;

/// <summary>
///     队员招募处理系统，提供招募列表的原生比较函数和当前排序方向。
/// </summary>
[GenerateInterop]
[Inherits<NativeAgentLookingForGroup>]
[Agent(AgentId.LookingForGroup)]
[StructLayout(LayoutKind.Explicit, Size = 14040)]
public unsafe partial struct AgentLookingForGroup
{
    /// <summary>
    ///     比较两条招募的原生优先级、任务分类及显示顺序。
    /// </summary>
    /// <param name="left">参与比较的第一条招募，仅在本次调用期间使用。</param>
    /// <param name="right">参与比较的第二条招募，仅在本次调用期间使用。</param>
    /// <returns>第一条招募应排在第二条之前时返回真。</returns>
    [MemberFunction("40 53 48 83 EC ?? 0F B6 82 ?? ?? ?? ?? 48 8B DA 38 81")]
    public static partial bool CompareListings(PartyFinderListing* left, PartyFinderListing* right);

    /// <summary>
    ///     获取原生招募排序方向的地址；零表示默认方向，非零表示反向排序。
    /// </summary>
    /// <returns>当前排序方向的地址，不应保存此指针。</returns>
    [StaticAddress("0F B6 05 ?? ?? ?? ?? 84 C0 48 89 74 24", 3)]
    public static partial byte* GetListingSortDirection();

    /// <summary>
    ///     客户端招募列表条目，在服务器招募数据后附加本地筛选与排序状态。
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 416)]
    public struct PartyFinderListing
    {
        /// <summary>
        ///     服务器返回的招募数据，包含发布者、任务、剩余时间和招募条件。
        /// </summary>
        /// PartyFinderListing
        [FieldOffset(0)]
        public CrossRealmListingSegmentPacket.CrossRealmListing Listing;

        /// <summary>
        ///     是否未通过招募条件或关键词筛选。此状态优先于其他排序条件。
        /// </summary>
        [FieldOffset(408)]
        public byte IsFiltered;

        /// <summary>
        ///     是否应按隐藏未解锁任务或黑名单招募的设置隐藏。
        /// </summary>
        [FieldOffset(409)]
        public byte IsHidden;

        /// <summary>
        ///     是否无法显示任务信息，原生排序将此状态排在黑名单状态之后比较。
        /// </summary>
        [FieldOffset(410)]
        public byte IsDutyUnavailable;

        /// <summary>
        ///     招募发布者是否在黑名单中，原生排序优先于任务信息可用状态比较此字段。
        /// </summary>
        [FieldOffset(411)]
        public byte IsBlacklisted;
    }
}
