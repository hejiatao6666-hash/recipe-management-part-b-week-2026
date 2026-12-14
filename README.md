# 食谱管理系统：Part B

本项目在已完成的 Part A 基础上增加 LINQ 搜索、蛋白质报告和收藏功能，沿用供应的控制台、模型、加载器与 `IRecipeManager` 接口。

仓库：[recipe-management-part-b-week-2026](https://github.com/hejiatao6666-hash/recipe-management-part-b-week-2026)。Part A 起点为标签 `part-a-final-en`，原有历史和 56 项测试完整保留。

本次交付的源代码版本以标签 `part-b-final-20261214` 标识。功能、Design.md、本机集成测试、真实菜单演示、干净副本验证、包含 .git 的 ZIP 演练及本机最终回归已完成。最终 ZIP 的对应提交、SHA256 及解压验收结果记录在 ZIP 旁的《交付说明与验收结果.md》中；学校机房实测与 Canvas 上传回执仍需另行确认。

## 环境与首次运行

需要 **.NET 10 SDK**（目标框架 `net10.0`），以及可使用的 NuGet 包源或已有包缓存。只有 .NET 运行时无法编译和测试。本机已验证的 SDK 为 10.0.401，测试框架为 xUnit；项目不需要数据库、账户或 API 密钥。

解压或克隆仓库后，在包含 `RecipeManagement.sln` 的目录打开终端，依次执行：

```powershell
dotnet --list-sdks
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

首个命令应能看到 .NET 10 SDK。`dotnet build` 会按需还原项目依赖，先确认构建成功，再测试和运行。仓库根目录包含多个项目，运行时用 `--project` 明确选择控制台应用。

使用交互终端，例如 PowerShell、Windows Terminal 或 VS Code 终端。供应菜单会清屏、读取输入，并在操作后提示 `Press Enter to continue...`；按一次回车返回菜单，选择 `0` 退出。不要将交互输入输出重定向作为正常演示方式。

启动后先确认菜单中的 `Recipes` 为 **670**；启动加载提示可能被菜单清屏覆盖。随后用菜单 17 请求 3 条记录，预期显示 ID 398、594、397，蛋白质分别为 135.7、98.6、94.1 g。仅看到菜单或进程退出码 0 不足以确认数据和业务运行正确。

## 菜单演示

以下操作使用供应的 `data/recipes.json`。每完成一次菜单操作，按回车返回菜单，再选择下一个菜单；同一行包含多个菜单时也如此。选择 `0` 会直接退出，无需额外回车。两项搜索和收藏列表中的 ID 顺序不作要求；蛋白质报告须按蛋白质降序显示。

| 菜单 | 输入 | 预期结果 |
| --- | --- | --- |
| 15，标题搜索 | `HONEY SOY CHICKEN DRUMSTICKS` | 找到 ID 398，验证忽略大小写的部分匹配。 |
| 16，配料搜索 | `1KG CHICKEN DRUMSTICKS` | 找到 ID 97 和 398，每份食谱只出现一次。 |
| 17，最高蛋白质 | `3` | 依次返回 398（135.7 g）、594（98.6 g）、397（94.1 g）。 |
| 18，收藏 | `398` | 显示 `Recipe saved.`。 |
| 18，再次收藏 | `398` | 显示 `Operation was not completed.`，拒绝重复。 |
| 21，检查收藏 | `398` | 显示 `Recipe is saved.`。 |
| 20，收藏列表 | 无 | 列出 398 及其标题。 |
| 19，取消收藏 | `398` | 显示 `Recipe removed from saved list.`。 |
| 21，检查收藏 | `398` | 显示 `Recipe is not saved.`。 |
| 20，收藏列表 | 无 | 显示 `No saved recipes.`。 |

可在同一次会话继续验证 Part A：

| 菜单与输入 | 预期结果 |
| --- | --- |
| 4 输入 398，然后 5 | 购物清单有原顺序的 13 条配料。 |
| 7 输入 398，再 7 输入 594，然后 11 | 计划依次为 398、594。 |
| 8 输入 594，然后 9 | 从计划移除，历史栈顶部是 594。 |
| 10，然后 11 | 恢复成功，计划再次依次为 398、594。 |
| 12 输入 398 | 开始烹饪，共 5 条待办指令。 |
| 13 查看、14 完成，重复 5 次，再 13 | 按原顺序完成 5 条，之后显示 `Instruction queue is empty.`。 |
| 0 | 正常退出。 |

所有收藏、购物清单、计划和烹饪状态保存在当前进程内，重新启动后重新加载原始 JSON。

## 功能行为与代码位置

| 要求 | 实现 | 测试证据 |
| --- | --- | --- |
| B1 标题搜索 | LINQ 和 `OrdinalIgnoreCase`，部分匹配标题。 | `SearchByTitle_*`，12 项。 |
| B2 配料搜索 | LINQ `Any` 检查原始配料字符串，匹配食谱不重复。 | `SearchByIngredient_*`，13 项。 |
| B3 蛋白质报告 | 过滤缺失值、降序排列、最多返回指定数量。 | `GetHighestProteinRecipes_*`，12 项。 |
| B4 收藏 | 私有 `HashSet<int>` 保存唯一且添加时存在的 ID，支持增删查及只读快照。 | `RecipeManagerSavedRecipeTests`，32 项；[Design.md](Design.md)。 |
| B5 集成 | 通过同一个 `IRecipeManager` 与目录组合新旧操作，并使用供应加载器。 | `RecipeManagerIntegrationTests`，3 项；原 Part A 56 项保留。 |

两项搜索的 null、空串或纯空白查询返回全部食谱。其他查询按传入文本匹配，Core 不额外修剪；供应菜单读取文本时会去除两端空白。配料字符串保持原样。搜索结果顺序不作保证。

蛋白质报告排除缺失营养对象或缺失蛋白质数值的食谱，保留零值。请求数量不大于零时返回空结果；数量超过有效记录数时返回全部有效记录。并列蛋白质之间的 ID 顺序不作保证。

收藏不存在或重复的 ID 返回 false；删除未收藏的 ID 返回 false。收藏 ID 顺序不作保证。`GetSavedRecipes` 返回只读快照，不能通过它修改内部集合，后续收藏变更也不会修改旧快照。已收藏食谱后来从目录删除后的行为不在作业规定范围内。

- [RecipeManagement.Application](RecipeManagement.Application)：供应控制台，只引用 Core。
- [RecipeManagement.Core](RecipeManagement.Core)：供应 API、模型、加载器和 `RecipeManager`，不依赖 Application 或 Tests。
- [RecipeManagement.Tests](RecipeManagement.Tests)：xUnit 测试，只引用 Core；不依赖主数据中的固定记录。
- [集成测试 JSON 样例](RecipeManagement.Tests/Fixtures/integration-recipes.json)：随测试构建复制到输出目录，须保留在提交源文件中。
- [data/recipes.json](data/recipes.json)：供应的 670 条食谱，构建时复制到 Application 输出目录。
- [Design.md](Design.md)：收藏集合选择、集成方式和基本复杂度。

Part A 保留 Dictionary、List、LinkedList、Stack、Queue 的原有职责，业务逻辑位于 Core。测试项目的 NuGet 依赖是 xunit 2.9.3、xunit.runner.visualstudio 3.1.4、Microsoft.NET.Test.Sdk 17.14.1、coverlet.collector 6.0.4。

## 验证结果与环境问题

2026 年 12 月 13 日完成干净副本验证：初始无 bin/obj，使用全新的隔离 NuGet 目录在线还原 3 个项目，构建零警告、零错误；使用下述本机参数后，128 项测试通过、零失败、零跳过。交互菜单加载 670 条食谱，搜索、排行、收藏及购物清单实测成功并正常退出。详情见[干净副本核验记录](Verification/2026-12-13_节点13_干净副本核验.md)。

同日完成包含 .git 的 ZIP 演练：解压版全部 75 个文件与打包前逐字节一致，Git 历史、分支及标签一致，完整性检查通过。复用前述隔离包缓存重新还原并构建，零警告、零错误；使用下述参数后再次通过 128 项测试，菜单默认加载 670 条食谱并正常运行退出。这次验证不是新的无缓存依赖下载，演练包也不代替最终包。详情见[ZIP 打包与解压核验](Verification/2026-12-13_节点15_ZIP打包与解压核验.md)。

12 月 14 日在新的独立源码副本完成 Release 最终回归：构建零警告、零错误，128 项测试通过、零失败、零跳过；实际完成 Part B 全部菜单、输入错误处理及 Part A 的购物清单、计划移除与恢复、5 条指令队列流程，退出码为 0。供应文件与原 Part A 测试保持不变，运行后 27 个受测源文件与提交一致。详见[最终回归与评分要求核对](Verification/2026-12-14_节点16_最终回归与评分要求核对.md)。

上述测试在本机使用了测试宿主父进程监视的临时参数：

```powershell
dotnet test -p:_MSTestEnableParentProcessQuery=false
```

普通 `dotnet test` 是标准入口。本机受限自动化环境曾因父进程访问被拒绝而中止，12 月 13 日干净副本也复现了该限制；遇到这一具体错误时可用上述参数。首次应用该参数时不要添加 `--no-build`，因为需要构建以生成测试宿主配置；未执行或已中止的测试不算通过。学校机房中的普通命令尚待验证。

如果 Windows 的 `dotnet` 只能找到运行时，而 SDK 已安装到用户目录，可在当前 PowerShell 会话中选择该 SDK，再执行首次运行命令：

```powershell
$env:PATH = "$env:USERPROFILE\.dotnet;" + $env:PATH
$env:DOTNET_ROOT = "$env:USERPROFILE\.dotnet"
dotnet --list-sdks
```

这段配置要求用户目录已经存在 .NET 10 SDK，不负责安装。也可直接用 `& "$env:USERPROFILE\.dotnet\dotnet.exe"` 替换命令中的 `dotnet`。

默认数据定位已从仓库根目录、Application 目录及另一个含空格的目录验证。可省略显式数据参数：`dotnet run --project RecipeManagement.Application`；在 Application 目录内可用 `dotnet run`。显式相对数据路径以当前终端目录为基准，含空格路径需加引号。

加载路径错误或 JSON 无效时，供应程序会捕获错误并回退到空目录。若菜单显示 `Recipes: 0`，修正路径或数据后重新启动；回退后能退出不代表真实数据加载成功。

详细证据：

- [真实数据排行核验](Verification/2026-12-09_节点02_蛋白质报告核验.md)
- [完整菜单与 Part A 交互验收](Verification/2026-12-11_节点07与08_真实数据菜单验收.md)
- [B1—B5 测试核查](Verification/2026-12-11_节点09_B1-B5测试核查.md)
- [启动路径、加载失败与依赖核查](Verification/2026-12-12_节点10_启动路径与依赖核查.md)
- [干净副本、隔离依赖还原与运行核验](Verification/2026-12-13_节点13_干净副本核验.md)
- [包含 .git 的 ZIP 打包与解压运行核验](Verification/2026-12-13_节点15_ZIP打包与解压核验.md)
- [Release 最终回归与评分要求核对](Verification/2026-12-14_节点16_最终回归与评分要求核对.md)

覆盖率收集器在本机曾对实际执行的代码报告零命中，未采用该百分比，不宣称已达到某个覆盖率。

## 最终版本与 Git 历史

Part A 历史来自 11 月 5—8 日，Part B 本仓库从 12 月 7 日开始继续开发，随后按实际工作提交并推送。完整提交记录保留；早期标签 `week-day-1` 是历史检查点，不能当作当前最终版本。可运行：

```powershell
git log --date=iso-strict --format="%h %ad %s"
git log part-a-final-en..HEAD --oneline
git rev-parse HEAD
git rev-parse "part-b-final-20261214^{commit}"
git status --short
git fsck --full
```

[远程提交历史](https://github.com/hejiatao6666-hash/recipe-management-part-b-week-2026/commits/main)。本机可运行和提交次数不能代替教师对渐进开发证据的认定。

最终 ZIP 中 HEAD 与 `part-b-final-20261214` 解析出的提交应一致，`git status --short` 在首次解压时应无输出。标签页面：[part-b-final-20261214](https://github.com/hejiatao6666-hash/recipe-management-part-b-week-2026/tree/part-b-final-20261214)。

交付 ZIP 包含隐藏 `.git`、源代码、解决方案、项目文件、测试及 JSON 样例、主数据、README、Design 和验证记录；排除 bin、obj、NuGet 缓存及临时测试输出。先完整解压，再按本文运行；不要只在压缩软件预览窗口中打开项目。最终 ZIP 的校验文件和交付说明放在 ZIP 同目录，便于核对包、标签及远程提交。

计划于 12 月 14 日提交，教师已批准延期，具体截止时刻以教师通知为准。学校机房的 SDK、普通 build/test/run 和实际菜单仍需真实环境确认；Canvas 上传成功及回执也需单独确认。生成交付包不等于已上传。

最终版本定位及打包复核方法见[最终交付版本说明](Verification/2026-12-14_节点17_最终交付版本说明.md)。此前对应 c257857 的演练 ZIP，以及 12 月 6 日的旧包均不是本次最终交付包。最终标签创建后不改写已有历史；若需修复，应提交新版本并重新生成、核验交付包。

## AI 协助记录

使用 OpenAI Codex 查阅作业要求，协助实现 Part B 方法、编写功能与集成测试及 JSON 样例、核对运行结果、完成 Design.md、README 和开发计划。学生于 2026 年 12 月 8 日确认教师明确允许使用 AI，并要求忽略 PDF 第 4—5 页的禁止 AI 声明。本记录说明实际协助范围；未将未完成的验收、机房实测或最终提交写成已完成。
