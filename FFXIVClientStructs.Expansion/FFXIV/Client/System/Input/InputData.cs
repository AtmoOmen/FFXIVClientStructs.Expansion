using FFXIVClientStructs.FFXIV.Client.System.Input;
using NativeInputData = FFXIVClientStructs.FFXIV.Client.System.Input.InputData;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.System.Input;

/// <summary>
///     扩展原生输入数据，提供十字热键栏专用的输入状态查询。
/// </summary>
[GenerateInterop]
[Inherits<NativeInputData>]
[StructLayout(LayoutKind.Explicit, Size = 2512)]
public unsafe partial struct InputData
{
    /// <summary>
    ///     查询指定十字热键栏槽位是否持续按下，手柄输入不要求修饰键完全匹配。
    /// </summary>
    /// <param name="inputID">待查询的十字热键栏槽位输入编号。</param>
    /// <returns>对应按键持续按下时返回真，否则返回假。</returns>
    [MemberFunction
    (
        "E8 ?? ?? ?? ?? 84 C0 0F 84 ?? ?? ?? ?? BA ?? ?? ?? ?? 48 8B CE E8 ?? ?? ?? ?? 84 C0 0F 84"
    )]
    public partial bool IsCrossHotbarSlotDown(InputId inputID);
}
