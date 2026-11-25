using FFXIVClientStructs.FFXIV.Component.GUI;
using NativeAetheryteEventHandler = FFXIVClientStructs.FFXIV.Client.Game.Event.AetheryteEventHandler;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.Game.Event;

/// <summary>
/// 以太之光交互事件处理器，包含跨界传送界面的结束回调。
/// </summary>
[GenerateInterop]
[Inherits<NativeAetheryteEventHandler>]
[StructLayout(LayoutKind.Explicit, Size = 1056)]
public unsafe partial struct AetheryteEventHandler
{
    /// <summary>
    /// 跨界传送界面关闭后接收事件的接口，用于继续等待中的交互脚本。
    /// </summary>
    [FieldOffset(952)]
    public AtkModuleInterface.AtkEventInterface WorldTravelEventInterface;
}
