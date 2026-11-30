using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using AtkEventInterface = FFXIVClientStructs.FFXIV.Component.GUI.AtkModuleInterface.AtkEventInterface;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.UI.Agent;

/// <summary>
///     幻卡回收代理，保存当前事件的回收列表与服务器请求状态。
/// </summary>
[GenerateInterop]
[Agent(AgentId.TripleTriadCoinExchange)]
[Inherits<AgentInterface>]
[StructLayout(LayoutKind.Explicit, Size = 136)]
public unsafe partial struct AgentTripleTriadCoinExchange
{
    /// <summary>
    ///     接收回收与结束请求的事件场景处理器，不是界面代理。
    /// </summary>
    [FieldOffset(96)]
    public AtkEventInterface* EventHandler;

    /// <summary>
    ///     按事件原始索引存储的回收条目数组。
    /// </summary>
    [FieldOffset(104)]
    public Item* Items;

    /// <summary>
    ///     当前回收条目数量。
    /// </summary>
    [FieldOffset(120)]
    public uint ItemCount;

    /// <summary>
    ///     按事件原始索引访问当前回收条目的连续内存视图，仅在当前回收列表有效期间使用。
    /// </summary>
    public Span<Item> ItemsSpan => new(Items, (int)ItemCount);

    /// <summary>
    ///     已提交回收请求、尚未完成库存刷新时为真。
    /// </summary>
    [FieldOffset(133)]
    public bool IsRequestPending;

    /// <summary>
    ///     为指定条目打开原生回收确认框。
    /// </summary>
    /// <param name="item">当前事件列表中的回收条目。</param>
    [MemberFunction("41 56 41 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B 01 4C 8B FA 4C 8B F1")]
    public partial void OpenConfirmation(Item* item);

    /// <summary>
    ///     幻卡回收事件中的物品条目，包含原始索引、背包位置与可回收数量。
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 152)]
    public struct Item
    {
        /// <summary>
        ///     幻卡道具的物品编号。
        /// </summary>
        [FieldOffset(0)]
        public uint ItemID;

        /// <summary>
        ///     每张幻卡回收获得的金碟币数量。
        /// </summary>
        [FieldOffset(4)]
        public uint Price;

        /// <summary>
        ///     用于判断是否已经收录的幻卡编号。
        /// </summary>
        [FieldOffset(8)]
        public ushort CardID;

        /// <summary>
        ///     当前物品是否不可回收。
        /// </summary>
        [FieldOffset(125)]
        public bool IsUnavailable;

        /// <summary>
        ///     当前物品所在的背包容器。
        /// </summary>
        [FieldOffset(128)]
        public InventoryType InventoryType;

        /// <summary>
        ///     当前物品所在的背包槽位。
        /// </summary>
        [FieldOffset(132)]
        public byte InventorySlot;

        /// <summary>
        ///     当前背包槽位内可回收的幻卡数量。
        /// </summary>
        [FieldOffset(140)]
        public uint Quantity;
    }
}
