# FFXIVClientStructs.Expansion IDA 导入说明

这套工具用于从编译后的 `FFXIVClientStructs.Expansion.dll` 中提取扩展声明（结构体、枚举、位域、成员函数、静态地址、虚函数与 XML 文档注释），结合目标客户端二进制解析特征码，再导入 IDA 数据库。

整个流程分为两步：

1. `ffxiv_expansion_export.py`：在 IDA 外部离线运行，解析程序集元数据与目标端 `ffxiv_dx11.exe`，生成包含符号与类型定义的 JSON 文件。
2. `ffxiv_expansion_ida.py`：在 IDA 内部运行，读取导出的 JSON 文件并调用 FFCS 的导入逻辑，将扩展类型与符号增量写入当前数据库。

## 环境与准备

- **Python 环境**：Python 3.10 及以上，安装 `dnfile`、`PyYAML`、`pefile`、`capstone`（`PyYAML` 需支持 `CSafeLoader`，Windows 官方 wheel 默认包含）：

```bash
python -m pip install dnfile PyYAML pefile capstone
```

- **FFCS IDA 目录**：本机需具备包含 `ffxiv_crossclient.py`、`ffxiv_crossclient_ida.py`、`ffxiv_structs.yml` 和 `structs_schema.py` 的 FFCS `ida` 目录。
- **IDA 环境**：IDA 9 及以上，且目标客户端的 IDA 数据库已完成基础 FFCS 的符号与结构体导入（参见 FFCS `ida` 目录下的 `README.crossclient.md`）。

## 第一步：编译程序集并导出扩展数据

1. 编译 `FFXIVClientStructs.Expansion` 项目。推荐在构建命令中附加 `-p:GenerateDocumentationFile=true`，使输出目录同时生成与 `.dll` 同名的 `.xml` 注释文件；导出脚本会自动读取该 XML，并在导入 IDA 时写入结构体成员注释。

2. 在本目录（`src/lib/FFXIVClientStructs.Expansion/ida`）下执行 `ffxiv_expansion_export.py`：

```bash
python -X utf8 -B ffxiv_expansion_export.py \
  --assembly "D:/Personal/Document/GitHub/DailyRoutines/bin/Debug/FFXIVClientStructs.Expansion.dll" \
  --ffcs-ida "D:/Personal/Document/GitHub/Dalamud/lib/FFXIVClientStructs/ida" \
  --client "E:/Program Files (x86)/SquareEnix/FINAL FANTASY XIV - A Realm Reborn/clients/7.58/ffxiv_dx11.exe" \
  --output "expansion.generated.json"
```

### 命令行参数

| 参数 | 必填 | 说明 |
| --- | --- | --- |
| `--assembly` | 是 | 编译产出的 `FFXIVClientStructs.Expansion.dll` 路径；同目录存在同名 `.xml` 时会自动读取文档注释 |
| `--ffcs-ida` | 是 | FFCS 的 `ida` 目录路径，用于读取 `ffxiv_structs.yml` 及复用 `ffxiv_crossclient.py` |
| `--client` | 是 | 目标客户端的 `ffxiv_dx11.exe` 路径（仅支持 x64 PE，不限国服或国际服） |
| `--output` | 是 | 导出的 JSON 文件路径；不可覆盖程序集、客户端或 FFCS 目录下的 `data.yml`、`ffxiv_structs.yml` |

### 导出内容与控制台摘要

脚本仅提取 `FFXIVClientStructs.Expansion.FFXIV.` 命名空间下未标记 `CExporterIgnoreAttribute` 的枚举和显式布局结构体（`ExplicitLayout`），自动处理字段重叠（拆分为 `Layout*` 联合体与 `View*` 视图）并与 `ffxiv_structs.yml` 中的依赖类型按拓扑顺序合并。

执行完成后，控制台会输出一段 JSON 统计摘要：

- `expansion_structs` / `expansion_enums`：扩展程序集自身导出的结构体与枚举数量。
- `required_structs` / `required_enums`：连同依赖的基础类型与自动生成的布局辅助类型在内的总数量。
- `resolved_signatures`：在目标客户端中成功唯一命中的特征码数量。
- `unresolved`：未能唯一解析的特征码、静态成员或虚表条目数量（具体条目可在输出 JSON 的 `unresolved` 字段中查看）。

导出的 JSON 中会写入 `--ffcs-ida` 的绝对路径以及目标客户端的 `target_sha256`。如果之后移动了 FFCS 目录或更换了目标客户端，需重新执行导出。

## 第二步：导入 IDA 数据库

1. 在 IDA 中打开与 `--client` 一致的目标客户端数据库，确保基础 FFCS 类型已导入且初始自动分析已完成。
2. 通过 `File -> Script file...` 运行本目录下的 `ffxiv_expansion_ida.py`。
3. 在文件选择对话框中选中第一步生成的 `expansion.generated.json`。
4. 按界面提示完成结构体导入（建议选择 SrcLang 模式），等待控制台输出 `生成数据导入完成`。

### 导入机制说明

`ffxiv_expansion_ida.py` 会根据 JSON 中记录的 `ffcs_ida` 路径加载 `structs_schema.py` 与 `ffxiv_crossclient_ida.py`，并自动处理以下事项：

- **指纹与基址校验**：核对 JSON 中的 `target_sha256` 与当前 IDA 数据库输入文件一致，并按当前数据库的 `image_base` 自动重定位所有地址。
- **增量写入、复用基础类型**：已存在于当前 IDA 数据库中的 FFCS 基础结构体与枚举会被直接复用，仅创建扩展新增的结构体、枚举与辅助布局类型。
- **成员注释与位域说明**：将程序集 XML 注释及 `BitFieldAttribute` 定义的起始位、位宽和类型写入对应结构体成员注释。
- **不改动上游文件**：整个导入过程在内存中替换文档读取，不会修改 FFCS 目录下的 `data.yml` 和 `ffxiv_structs.yml`。
