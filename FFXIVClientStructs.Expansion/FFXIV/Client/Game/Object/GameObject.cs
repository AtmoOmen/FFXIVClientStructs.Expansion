using NativeGameObject = FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.Game.Object;

/// <summary>
/// 游戏对象及其模型缩放同步接口。
/// </summary>
[GenerateInterop]
[Inherits<NativeGameObject>]
[StructLayout(LayoutKind.Explicit, Size = 416)]
public unsafe partial struct GameObject
{
    /// <summary>
    /// 将对象当前的逻辑缩放同步至绘制对象或共享布局实例，不重建模型。
    /// </summary>
    [MemberFunction("48 83 EC ?? 83 B9 ?? ?? ?? ?? ?? 0F 85 ?? ?? ?? ?? F6 81")]
    public partial void UpdateVisualScale();
}
