using NativeCharacter = FFXIVClientStructs.FFXIV.Client.Game.Character.Character;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.Game.Character;

/// <summary>
/// 角色的逻辑缩放、模型缩放及骨架参数同步接口。
/// </summary>
[GenerateInterop]
[Inherits<NativeCharacter>]
[StructLayout(LayoutKind.Explicit, Size = 9072)]
public unsafe partial struct Character
{
    /// <summary>
    /// 设置逻辑缩放，同步模型、碰撞半径及骨架定义的高度和特效倍率。
    /// </summary>
    /// <param name="scale">游戏对象的逻辑缩放。</param>
    [MemberFunction("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 48 8B F9 E8 ?? ?? ?? ?? 48 8D 8F")]
    public partial void SetScale(float scale);
}
