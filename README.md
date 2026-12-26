# halcon-winforms-demo

![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8%20%2F%204.7.2-512BD4?logo=dotnet)
![License](https://img.shields.io/badge/License-MIT%20(original%20code%20only)-green)
![Status](https://img.shields.io/badge/Status-Archived%20%2F%20Learning%20Demo-lightgrey)

这是一个基于 **C# WinForms（.NET Framework）+ MVTec HALCON** 的**个人历史学习 / 练习归档项目**，用于记录形状匹配、灰度匹配、HDevEngine 引擎调用及基础缺陷检测的桌面端集成实验。本项目**非生产级工业视觉框架**，归档后仅供学习与代码参考。

## 目录结构

```text
halcon-winforms-demo/
├── WinForms_union_Halcon.sln       # Visual Studio 解决方案
├── WinForms_union_Halcon/          # 主程序项目（.NET Framework 4.8，x64）
│   ├── FrmMain.cs                  # 主窗体与 4 个功能页交互逻辑
│   ├── FrmMain.Designer.cs         # 窗体设计器代码
│   ├── FrmMain.resx                # 窗体资源（已内嵌选项卡图标）
│   ├── Program.cs                  # 程序入口
│   ├── Helper/XMLHelper.cs         # XML 序列化工具类
│   ├── Models/                     # 参数模型（ShapeModel / NccModel / BurrModel）
│   ├── Properties/                 # AssemblyInfo、资源与设置
│   ├── App.config
│   ├── packages.config             # NuGet 依赖配置（ReaLTaiizor 3.8.1.3）
│   └── WinForms_union_Halcon.csproj
├── HWindow_Tool/                   # 第三方 WinForms 图像显示与 ROI 控件库（.NET Framework 4.7.2）
│   ├── HWindow_Final.cs            # 主显示控件（保留 ChoiceTech HY-PL 版权头）
│   ├── ViewWindow.cs               # 视图窗口封装
│   ├── Common/HalconTool.cs        # 字体与文字显示辅助（HDevelop 导出）
│   ├── Config/                     # ROI / 图形对象序列化与辅助类型
│   ├── Model/                      # HWndCtrl / ROIController / 各类 ROI（衍生自 ViewROI）
│   ├── SupportROIModel/            # 未被主程序引用的历史参考代码
│   ├── Program.cs                  # 历史参考入口（已注释 Run）
│   ├── Properties/
│   └── HWindow_Tool.csproj
├── HalconFunc/                     # HALCON 算法过程库与参考脚本
│   ├── BurrDetection.hdpl          # 毛刺检测 HDevelop 外部过程库
│   ├── DetectMonkeyEyes.hdpl       # 猴子眼睛提取 HDevelop 外部过程库
│   ├── DetectMonkeyEyes.cs         # HDevelop 导出的 C# 参考实现（未加入编译）
│   └── hdev.hdev                   # HDevelop 调试脚本（参考用）
├── XML/                            # 运行时默认参数配置文件
│   ├── BurrModel.xml
│   ├── NccModel.xml
│   └── ShapeModel.xml
├── image/
│   └── icon/                       # 4 个选项卡 UI 图标（已内嵌于 FrmMain.resx）
├── .gitignore
├── .gitattributes
├── LICENSE
└── README.md
```

## 已实现功能

| 选项卡 | 说明 | 主要按钮 |
| --- | --- | --- |
| **形状匹配** | 基于 `ShapeModel` 创建与查找模板，支持绘制搜索区域/模板区域、交互式画笔掩膜编辑（保存为 `image/paint_region_final.reg`）及轮廓显示，参数持久化至 `XML/ShapeModel.xml`。 | `加载图像`、`搜索区域（裁切）`、`绘制模板`、`保存模板`、`修改模板（掩膜）`、`模板匹配`、`保存参数` |
| **灰度匹配** | 基于 `NccModel` 进行灰度归一化相关性匹配，支持绘制搜索区域/模板区域、显示匹配十字标记，参数持久化至 `XML/NccModel.xml`。 | `加载图像`、`搜索区域（裁切）`、`绘制模板`、`保存模板`、`模板匹配`、`保存参数` |
| **猴子眼睛提取** | 调用 `DetectMonkeyEyes.hdpl`（HDevEngine）或内联 C# 方法提取眼睛区域并叠加显示。 | `加载图像`、`开始提取（Halcon引擎）`、`开始提取（方法调用）` |
| **毛刺检测** | 调用 `BurrDetection.hdpl`（HDevEngine）检测目标区域宽、高或面积超阈值的毛刺缺陷，参数持久化至 `XML/BurrModel.xml`。 | `加载图像`、`缺陷检测（Halcon引擎）`、`保存参数`（`缺陷检测（方法调用）` 当前为空实现） |

## 环境要求

- **操作系统**：Windows 10 / 11（64 位）
- **开发工具**：Visual Studio 2019 / 2022 及以上（安装「.NET 桌面开发」工作负载）
- **目标框架**：
  - 主程序 `WinForms_union_Halcon`：`.NET Framework 4.8`
  - 控件库 `HWindow_Tool`：`.NET Framework 4.7.2`
- **MVTec HALCON**：需自行安装并具备合法授权的 HALCON（原开发环境中主程序使用 `25.05`，控件库曾基于 `20.11`）
- **NuGet 依赖**：`ReaLTaiizor 3.8.1.3`（MIT）

## 构建与运行步骤

1. **配置 HALCON 环境变量**
   - 确认系统环境变量 `HALCONROOT` 指向本机 HALCON 安装根目录（例如 `C:\Program Files\MVTec\HALCON-25.05-Progress`）。
   - 将 `%HALCONROOT%\bin\x64-win64` 加入系统 `PATH` 环境变量，避免运行时因找不到原生 DLL 抛出 `DllNotFoundException`。
   - `.csproj` 中已使用 `$(HALCONROOT)\bin\dotnet35\halcondotnet.dll` 与 `$(HALCONROOT)\bin\dotnet35\hdevenginedotnet.dll` 作为引用路径。如本机 HALCON 版本目录结构不同，请按实际情况调整引用路径。
2. **还原 NuGet 包**
   - 用 Visual Studio 打开 `WinForms_union_Halcon.sln`，右键解决方案选择「还原 NuGet 程序包」（还原 `ReaLTaiizor 3.8.1.3`）。
3. **选择平台并编译**
   - 选择 `Debug` 或 `Release` 配置以及 `x64` 或 `Any CPU`（主程序 `WinForms_union_Halcon` 两个配置均指定 `PlatformTarget` 为 `x64`）。
   - 构建时 MSBuild 会自动将 `XML/*.xml` 与 `HalconFunc/*.hdpl` 复制到输出目录。
4. **运行**
   - 启动 `WinForms_union_Halcon`，通过各选项卡中的 `加载图像` 按钮选择测试图像开始体验。

## 示例图片说明

因版权合规要求，本仓库**不包含**任何 MVTec HALCON 官方示例图片及运行时裁剪生成的模板/掩膜文件（`monkey.png`、`fin1.png`、`printer_chip_01.png`、`ModelImage.bmp`、`NccModelImage.bmp`、`ModelImage.hobj`、`paint_region_final.reg` 等）。

运行示例时，请直接通过界面 `加载图像` 选择本机 `%HALCONIMAGES%`（通常为 `%HALCONEXAMPLES%\images\`，例如 `%HALCONROOT%\examples\images\`）目录下的以下图片（可按文件名搜索，或使用自备测试图片）：

- `monkey.png`（适用于「猴子眼睛提取」）
- `fin1.png`（适用于「毛刺检测」）
- `printer_chip_01.png`（适用于「形状匹配」/「灰度匹配」）

## 使用与测试 SOP（4 个功能页签）

> **通用操作提示**
>
> - 各页签共用 `CurrImage`、`SearchRegion`、`ModelRegion` 等状态变量；**每次切换页签后请先重新点击该页的 `加载图像`**，避免沿用上一页的图像或区域。
> - 绘制矩形 ROI 时，程序会在**鼠标松开（`MouseUp`）**时读取矩形坐标；调整完矩形框大小和位置后务必正常松开左键，再点击下一步按钮。
> - 参数保存在**程序输出目录**（如 `bin\Debug\XML\` 或 `bin\x64\Debug\XML\`）下；模板图像与掩膜保存在程序输出目录的 `image\` 下。

### 1. 形状匹配（`ShapeModel`）

- **推荐测试图**：`printer_chip_01.png`（或其他包含明显边缘特征的图像）
- **预期结果**：在搜索区域内以**红色轮廓**标出匹配目标，并生成 `image\ModelImage.bmp` 与 `image\paint_region_final.reg`。
- **操作步骤**：
  1. 启动程序，默认停留在 `形状匹配` 页签（此时仅 `加载图像` 与 `保存参数` 可用）。
  2. 点击 `加载图像` → 选择 `printer_chip_01.png` → 解锁 `搜索区域（裁切）`。
  3. 点击 `搜索区域（裁切）` → 图像上出现默认矩形框（`100, 100, 200, 200`）→ 拖动边框/角点框选**较大的搜索范围**后松开鼠标左键 → 解锁 `绘制模板`。
  4. 点击 `绘制模板` → 再次出现默认矩形框 → 拖动框选**单个待匹配目标**后松开鼠标左键 → 解锁 `保存模板`。
  5. 点击 `保存模板` → 自动裁切保存 `image\ModelImage.bmp` 并执行初步匹配（显示十字标记），弹出 `模板保存成功！` → 解锁 `修改模板（掩膜）` 与 `模板匹配`。
  6. **（首次必做）** 点击 `修改模板（掩膜）` → 进入裁切图掩膜编辑模式，左上角提示 `右键结束涂抹`：
     - 如需屏蔽干扰区域：按住鼠标左键涂抹（画笔半径由右侧参数 `Size` 控制，默认 `6`）；
     - 如不需要屏蔽：无需涂抹，直接进入下一步结束即可；
     - **点击鼠标右键**结束涂抹 → 红色叠加显示涂抹区并生成 `image\paint_region_final.reg`（若忘记右键，直接点 `模板匹配` 也会触发结束并保存）。
  7. 点击 `模板匹配` → 程序读取 `image\ModelImage.bmp` 与 `image\paint_region_final.reg` 重新建模并匹配，搜索区域内以**红色轮廓**绘出结果。
  8. **（可选）参数持久化测试**：修改右侧参数（如 `NumMatches_FindModel`、`MinScore_FindModel`）后点击 `保存参数` → 弹窗 `保存成功！` → 重启程序确认参数仍保持修改后的值。

### 2. 灰度匹配（`NccModel`）

- **推荐测试图**：`printer_chip_01.png`（或其他灰度纹理明显的图像）
- **预期结果**：在搜索区域内以**绿色十字**标出匹配中心，并生成 `image\NccModelImage.bmp`。
- **操作步骤**：
  1. 切换到 `灰度匹配` 页签。**建议先检查右侧参数**：`XML\NccModel.xml` 中 `AngleExtent_CreateModel` / `AngleExtent_FindModel` 默认值为 `360`（角度制），而 HALCON NCC 算子期望**弧度制**（如 `6.28`），可先改为 `6.28`（`AngleStart_*` 按需设为 `0` 或 `-3.14`）并点击 `保存参数`。
  2. 点击 `加载图像` → 选择 `printer_chip_01.png` → 解锁 `搜索区域（裁切）`。
  3. 点击 `搜索区域（裁切）`（注：按钮点下时 `绘制模板` 会提前解锁，但**请务必先拖动矩形框选好搜索范围并松开鼠标左键**，再进行下一步）。
  4. 点击 `绘制模板`（`保存模板` 会提前解锁，同样**务必拖动矩形框选好单个目标并松开鼠标左键**）。
  5. 点击 `保存模板` → 自动裁切保存 `image\NccModelImage.bmp` 并执行初步匹配（显示十字标记），弹出 `模板保存成功！` → 解锁 `模板匹配`。
  6. 点击 `模板匹配` → 读取 `image\NccModelImage.bmp` 重新建模并匹配，搜索区域内以**绿色十字**标出结果（默认 `NumMatches_FindModel` 为 `4`，最多显示 4 个匹配点）。
  7. **（可选）参数持久化测试**：修改参数后点击 `保存参数` → 重启程序确认 `XML\NccModel.xml` 生效。

### 3. 猴子眼睛提取（`DetectMonkeyEyes`）

- **推荐测试图**：`monkey.png`（算法阈值 `130..255` 与面积筛选 `800..1000` 均针对此图调试，换用其他图片可能无提取结果）
- **预期结果**：在原图上叠加显示提取出的眼睛区域。
- **操作步骤**：
  1. 切换到 `猴子眼睛提取` 页签。
  2. 点击 `加载图像` → 选择 `monkey.png` → 解锁 `开始提取（Halcon引擎）` 与 `开始提取（方法调用）`。
  3. 点击 `开始提取（Halcon引擎）` → 通过 `HDevEngine` 加载执行 `HalconFunc\DetectMonkeyEyes.hdpl`，图像上叠加显示眼睛区域。
  4. **（可选对比）** 重新加载原图后点击 `开始提取（方法调用）` → 调用 `FrmMain.cs` 内联 C# 方法执行相同流程，验证结果与引擎方式一致。
  5. *注*：右侧属性面板暂未绑定参数模型，返回的 `Area` 数值当前不会在界面展示。

### 4. 毛刺检测（`BurrDetection`）

- **推荐测试图**：`fin1.png`
- **预期结果**：当检测区域的 `Width > Width_Thre`（默认 `10`）、`Height > Height_Thre`（默认 `10`）或 `Area > Area_Thre`（默认 `100`）**任一条件满足**时，在原图上叠加显示检测到的毛刺区域（无文字 OK/NG 弹窗）。
- **操作步骤**：
  1. 切换到 `毛刺检测` 页签。
  2. 点击 `加载图像` → 选择 `fin1.png` → 解锁 `缺陷检测（Halcon引擎）` 与 `缺陷检测（方法调用）`。
  3. 点击 `缺陷检测（Halcon引擎）` → 通过 `HDevEngine` 加载执行 `HalconFunc\BurrDetection.hdpl`，确认图像上叠加显示毛刺缺陷区域。
  4. **（可选）阈值验证**：在右侧将 `Width_Thre`、`Height_Thre`、`Area_Thre` 调至较大值（如 `99999`）→ 重新加载图像后再次点击 `缺陷检测（Halcon引擎）`，确认不再叠加显示缺陷区域；点击 `保存参数` 可将阈值写入 `XML\BurrModel.xml`。
  5. *注*：`缺陷检测（方法调用）` 按钮目前为空实现，点击无响应属于已知限制。

### 验收自检清单

- [ ] 解决方案在 Visual Studio 中还原 NuGet（`ReaLTaiizor 3.8.1.3`）后，选 `x64` 可无报错编译通过。
- [ ] 输出目录中已自动包含 `XML\*.xml` 与 `HalconFunc\*.hdpl`。
- [ ] 4 个页签按上述 SOP 均能跑通（除已知空实现的 `缺陷检测（方法调用）` 外），无 `DllNotFoundException` 或路径缺失报错。
- [ ] 修改任一参数点击 `保存参数` 并重启程序后，修改值能够正常回显。

## 已知限制 / 待改进

- 本项目为历史学习练习归档，未按生产环境稳定性与异常处理标准重构。
- 「毛刺检测」中的 `缺陷检测（方法调用）` 按钮目前为空实现，仅 `缺陷检测（Halcon引擎）` 可用。
- 「猴子眼睛提取」页面的 `propertyGrid_DetectMonkeyEyes` 暂未绑定参数模型，算法返回的 `Area` 数值未在界面展示。
- `NccModel` 中 `AngleExtent_CreateModel` / `AngleExtent_FindModel` 默认值为 `360`（角度制），而 HALCON 的 `CreateNccModel` / `FindNccModel` 期望**弧度制**（如 `6.28`）。
- 「形状匹配」在未先执行 `修改模板（掩膜）` 生成 `image/paint_region_final.reg` 的情况下，直接点击 `模板匹配` 会因文件缺失报错。
- `ShapeModel` 定义了缩放相关参数，但代码调用的是非缩放版 `CreateShapeModel` / `FindShapeModel`，缩放参数未实际生效。
- `XML/ShapeModel.xml`、`XML/NccModel.xml` 中个别默认值与 C# 模型类默认值存在轻微差异（如 `6.2` vs `6.28`、`4` vs `1`）。
- 部分历史参考文件（`HalconFunc/DetectMonkeyEyes.cs`、`HalconFunc/hdev.hdev`、`HWindow_Tool/Program.cs`、`HWindow_Tool/SupportROIModel/`）暂保留在仓库中作为学习参考，未参与主程序核心调用。
- 运行 `模板匹配` 等功能时会在程序目录创建 `image/` 并写入临时模板与掩膜文件；`.gitignore` 已配置忽略 `image/*`（仅保留 `image/icon/`）。

## 许可证与第三方声明

- **本仓库原创代码**：采用 [MIT License](LICENSE)。请注意该许可**仅适用于本仓库原创代码**，不涵盖以下商业软件或第三方组件。
- **MVTec HALCON**：专有商业软件。本仓库不包含任何 HALCON 动态库（`halcondotnet.dll`、`hdevenginedotnet.dll` 等）或官方示例图像；编译与运行需自行取得合法授权并安装。
- **`HWindow_Tool/`**：
  - `HWindow_Final.cs` 源自国内社区流传的第三方控件，保留原 **ChoiceTech 公共许可（HY-PL）** 版权声明（`http://choicetech.cn/hy-pl.html`）。
  - `Model/` 下的视图/ROI 类及 `Common/HalconTool.cs` 衍生自 MVTec `ViewROI` 与 HDevelop 标准导出示例。
  - 上述文件**均不适用本仓库 MIT 协议**，二次分发请遵守各自原始许可条款。
- **`ReaLTaiizor 3.8.1.3`**：通过 NuGet 引入的 WinForms 主题控件库（[MIT License](https://github.com/Taiizor/ReaLTaiizor)）。
- **`image/icon/`**：4 个 PNG 选项卡图标来源于 [iconfont（阿里巴巴矢量图标库）](https://www.iconfont.cn/)，仅作界面装饰素材（已内嵌于 `WinForms_union_Halcon/FrmMain.resx`），不适用本仓库 MIT 协议；二次分发请遵守原图标作者及平台使用条款。
