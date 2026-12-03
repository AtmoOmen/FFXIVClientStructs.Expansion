using NativeGameObject = FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject;
using Vector3 = FFXIVClientStructs.FFXIV.Common.Math.Vector3;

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

    /// <summary>
    /// 根据对象位置、名称牌偏移和逻辑缩放计算名称牌的世界坐标。
    /// </summary>
    /// <param name="position">用于接收名称牌世界坐标的向量。</param>
    /// <returns>写入名称牌世界坐标后的向量指针。</returns>
    [MemberFunction("48 89 5C 24 ?? 57 48 83 EC ?? 33 C0 0F 57 C0 48 89 02")]
    public partial Vector3* GetNamePlateWorldPosition(Vector3* position);
}
