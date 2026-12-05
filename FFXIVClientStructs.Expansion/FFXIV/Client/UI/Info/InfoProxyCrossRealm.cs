using FFXIVClientStructs.FFXIV.Client.UI.Info;
using NativeInfoProxyCrossRealm = FFXIVClientStructs.FFXIV.Client.UI.Info.InfoProxyCrossRealm;

namespace FFXIVClientStructs.Expansion.FFXIV.Client.UI.Info;

/// <summary>
///     跨服小队信息代理，保存队员招募列表的请求与分页设置。
/// </summary>
[GenerateInterop]
[Inherits<NativeInfoProxyCrossRealm>]
[InfoProxy(InfoProxyId.CrossRealmParty)]
[StructLayout(LayoutKind.Explicit, Size = 6744)]
public unsafe partial struct InfoProxyCrossRealm
{
    /// <summary>
    ///     每页请求的招募数量。客户端初始化为50，发送招募列表请求与计算分页序号时均读取此字段。
    ///     客户端最多处理单页100条招募，因此设置值应限制在1至100之间。
    /// </summary>
    [FieldOffset(1152)]
    public int ListingPageSize;
}
