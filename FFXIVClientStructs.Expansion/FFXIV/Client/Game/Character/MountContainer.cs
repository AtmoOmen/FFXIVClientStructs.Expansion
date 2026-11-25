using NativeMountContainer = FFXIVClientStructs.FFXIV.Client.Game.Character.MountContainer;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.Game.Character;

/// <summary>
/// 角色坐骑与下骑状态的同步接口。
/// </summary>
[GenerateInterop]
[Inherits<NativeMountContainer>]
[StructLayout(LayoutKind.Explicit, Size = 104)]
public unsafe partial struct MountContainer
{
    /// <summary>
    /// 按照指定选项开始下骑，恢复所属角色的模型、移动状态与碰撞半径。
    /// </summary>
    /// <param name="options">客户端下骑选项，由四个连续的单字节标志组成。</param>
    [MemberFunction("48 89 5C 24 ?? 55 56 41 54 41 56 41 57 48 8D AC 24")]
    public partial void Dismount(byte* options);

    /// <summary>
    /// 清理并销毁坐骑对象，同时重算所属角色的碰撞半径。
    /// </summary>
    [MemberFunction("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 33 ED 48 8B D9 89 69 ?? 66 89 69")]
    public partial void ClearMount();
}
