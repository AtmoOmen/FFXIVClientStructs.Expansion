using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using NativeAgentTryon = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentTryon;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.UI.Agent;

[Agent(AgentId.Tryon)]
[GenerateInterop]
[Inherits<NativeAgentTryon>]
[StructLayout(LayoutKind.Explicit, Size = 1760)]
public unsafe partial struct AgentTryon
{
    /// <summary>
    ///     是否在武器更换并加载完成后重新拔出武器。
    /// </summary>
    [FieldOffset(873)]
    public bool PendingRedrawWeapon;

    /// <summary>
    ///     当前试穿项数组（含扩展字段）。
    /// </summary>
    [FieldOffset(880), FixedSizeArray]
    internal FixedSizeArray14<TryOnItem> TryOnItemEntriesStorage;

    /// <summary>
    ///     当前角色现有装备数组（含扩展字段）。
    /// </summary>
    [FieldOffset(1272), FixedSizeArray]
    internal FixedSizeArray14<TryOnItem> GearItemEntriesStorage;

    /// <summary>
    ///     当前全部试穿项占用与连体遮挡的装备槽位位掩码。
    /// </summary>
    [FieldOffset(1664)]
    public uint BlockedSlotsBitmask;

    /// <summary>
    /// 试穿眼镜：寻找首个空试穿槽位，写入槽位类别 13、眼镜表行号与眼镜表图标，然后置位试穿项变更标记。
    /// </summary>
    [MemberFunction("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 7C 24 ?? 41 56 48 83 EC ?? 33 ED 44 0F B7 F2")]
    public partial void TryOnGlasses
    (
        ushort glassesID
    );

    /// <summary>
    /// 眼镜试穿入口：试穿室隐藏时先打开试穿室，然后写入眼镜项。
    /// </summary>
    [MemberFunction("48 89 74 24 ?? 57 48 83 EC ?? 8B F9 0F B7 F2")]
    public partial void TryOnGlassesEntry
    (
        ushort glassesID
    );

    /// <summary>
    /// 刷新试穿室界面：构造界面参数并发送给试穿室 addon。
    /// </summary>
    [MemberFunction("48 89 5C 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 80 B9 ?? ?? ?? ?? ?? 48 8B F9")]
    public partial void RefreshAddon();

    /// <summary>
    /// 清空全部试穿项：逐项重置槽位类别与字段，然后刷新角色视图与试穿室界面。
    /// </summary>
    [MemberFunction("40 53 48 83 EC ?? 48 C7 81 ?? ?? ?? ?? ?? ?? ?? ?? 33 C0")]
    public partial void ClearTryOnItems();

    /// <summary>
    ///     试穿项扩展结构。
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 28)]
    public struct TryOnItem
    {
        /// <summary>
        ///     目标装备槽位索引（0–12 为装备槽位，13 为眼镜，14 为待客户端自动解析）。
        /// </summary>
        [FieldOffset(0)]
        public byte EquipSlotCategory;

        /// <summary>
        ///     物品所属的 EquipSlotCategory 表行号。
        /// </summary>
        [FieldOffset(1)]
        public byte GlamourEquipSlotCategory;

        /// <summary>
        ///     原始染色通道 1 的染剂 ID。
        /// </summary>
        [FieldOffset(2)]
        public byte Stain0ID;

        /// <summary>
        ///     原始染色通道 2 的染剂 ID。
        /// </summary>
        [FieldOffset(3)]
        public byte Stain1ID;

        /// <summary>
        ///     染色预览通道 1 的染剂 ID。
        /// </summary>
        [FieldOffset(4)]
        public byte GlamourStain0ID;

        /// <summary>
        ///     染色预览通道 2 的染剂 ID。
        /// </summary>
        [FieldOffset(5)]
        public byte GlamourStain1ID;

        /// <summary>
        ///     主手武器职业 ID 或副手盾牌标记。
        /// </summary>
        [FieldOffset(6)]
        public byte ClassJobID;

        /// <summary>
        ///     是否应用部队徽章。
        /// </summary>
        [FieldOffset(7)]
        public bool ApplyCompanyCrest;

        /// <summary>
        ///     是否支持染色通道 1。
        /// </summary>
        [FieldOffset(8)]
        public bool HasStain0;

        /// <summary>
        ///     是否支持染色通道 2。
        /// </summary>
        [FieldOffset(9)]
        public bool HasStain1;

        /// <summary>
        ///     是否启用染色预览。
        /// </summary>
        [FieldOffset(10)]
        public bool IsDyePreviewEnabled;

        /// <summary>
        ///     是否因染色解锁条件未满足而锁定染色。
        /// </summary>
        [FieldOffset(11)]
        public byte IsItemStainConditionLocked;

        /// <summary>
        ///     物品 ID 或眼镜表行号（取决于 <see cref="EquipSlotCategory"/>）。
        /// </summary>
        [FieldOffset(12)]
        public uint ID;

        /// <summary>
        ///     幻化外观物品 ID。
        /// </summary>
        [FieldOffset(16)]
        public uint GlamourID;

        /// <summary>
        ///     物品或眼镜图标 ID。
        /// </summary>
        [FieldOffset(20)]
        public uint IconID;

        /// <summary>
        ///     该装备所属 EquipSlotCategory 中标记为 -1 的连体遮挡槽位位掩码。
        /// </summary>
        [FieldOffset(24)]
        public uint BlockedSlotsBitmask;
    }
}
