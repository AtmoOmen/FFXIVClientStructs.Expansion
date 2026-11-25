using NativeModelContainer = FFXIVClientStructs.FFXIV.Client.Game.Character.ModelContainer;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.Game.Character;

/// <summary>
/// 角色模型及其碰撞半径的同步接口。
/// </summary>
[GenerateInterop]
[Inherits<NativeModelContainer>]
[StructLayout(LayoutKind.Explicit, Size = 88)]
public unsafe partial struct ModelContainer
{
    /// <summary>
    /// 根据坐骑半径或角色逻辑缩放与未缩放半径，重新计算所属角色的碰撞半径。
    /// </summary>
    [MemberFunction("48 89 5C 24 ?? 57 48 83 EC ?? 48 8B 59 ?? 48 8B F9 66 83 BB ?? ?? ?? ?? ?? 74")]
    public partial void UpdateRadius();
}
