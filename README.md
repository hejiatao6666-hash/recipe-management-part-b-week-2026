# Recipe Management System: Part B Redevelopment

Target framework: .NET 10. Test framework: xUnit.

Repository: https://github.com/hejiatao6666-hash/recipe-management-part-b-week-2026

## 当前进度

本仓库从已完成的 Part A 标签 `part-a-final-en` 开始，保留原有历史和 56 项测试。12 月 7 日已完成标题搜索和配料搜索。此前另一仓库中的 Part B 完成版属于另一版本，不代表本仓库已经完成。

两项搜索使用 LINQ 和 `StringComparison.OrdinalIgnoreCase` 进行部分匹配；空白查询返回全部食谱，配料搜索检查原始字符串并且每份食谱只返回一次。12 月 8 日新增蛋白质报告，排除缺失营养对象或缺失蛋白质数值的食谱，保留蛋白质为零的食谱，按蛋白质降序返回最多指定数量的结果；数量不大于零时返回空结果。

当前共有 128 项测试：56 项 Part A、12 项标题搜索、13 项配料搜索、12 项蛋白质报告、32 项收藏及 3 项集成测试。前五个节点的新增功能测试先在对应占位实现上复现失败，再验证实现后的结果；后续节点在已实现功能上增加集成和边界回归。七个 Part B API 方法、接口集成测试、本机真实数据整体菜单演示、B1—B5 功能测试核查和 `Design.md` 均已完成；最终 README 整理、机房验证和交付验收仍待完成。本版本是开发检查点，尚不能作为完整的 Part B 提交。

12 月 9 日完成第二个节点的独立真实数据核对：670 条食谱中有 664 条蛋白质有效记录、6 条缺失记录及 4 条零值记录；10 组数量请求均与独立排序逐项一致。供应菜单的前三名、零或负数请求、非整数输入后的重试及正常退出均已实测。构建零警告、零错误，使用本机测试宿主参数后 90 项测试通过。详见[节点 02 验证记录](Verification/2026-12-09_节点02_蛋白质报告核验.md)。

12 月 9 日完成第三个节点：选择私有 `HashSet<int>` 保存收藏 ID，`AddSavedRecipe` 先确认 ID 存在于目录，再通过集合的 `Add` 返回值拒绝重复。集合无需维持顺序，哈希查找与添加的预期平均成本为 O(1)。继续使用 .NET 标准库，无新增依赖。新增 10 项测试覆盖有效 ID、重复、不同 ID、不存在的 ID、空目录、目录增删后的添加、各实例状态独立及 Part A 状态保持；实现前均因占位异常失败，实现后全部 100 项测试通过、零跳过，构建零警告、零错误。

第三节点的供应菜单实测加载 670 条食谱：菜单 18 保存 ID 398 显示 `Recipe saved.`，重复保存 398 和保存缺失 ID 999999 均显示 `Operation was not completed.`，再保存 ID 594 成功，菜单 0 正常退出。该节点结束时，收藏检查、删除和列表仍待完成。

12 月 10 日完成第四个节点：`IsRecipeSaved` 使用同一个私有 HashSet 的 `Contains` 检查成员，`RemoveSavedRecipe` 通过 `Remove` 的返回值区分成功删除与未收藏。新增 15 项测试覆盖未收藏或不存在的 ID、空目录、检查不改变状态、实例隔离、删除后不再收藏、重复删除、保留其他收藏、重新收藏及 Part A 状态保持。15 项新增测试先在占位实现上全部失败，实现后全量 115 项通过、零失败、零跳过，构建零警告、零错误，使用此前记录的本机测试宿主参数。

第四节点的供应菜单实测加载 670 条食谱：菜单 21 检查 ID 398 初始未收藏；菜单 18 保存后检查为已收藏；菜单 19 删除成功，再检查为未收藏，重复删除被拒绝；再次保存成功；检查缺失 ID 999999 返回未收藏。菜单 0 正常退出。该节点结束时，收藏 ID 列表仍待实现。

12 月 10 日完成第五个节点：`GetSavedRecipes` 将 HashSet 中的 ID 复制成列表，再返回只读包装。调用者不能通过返回值添加、替换或清空内部收藏；已经返回的快照不会随之后的收藏变动而改变。输出顺序不作保证。该方法的时间和额外空间成本均为 O(s)，s 为当前收藏数量。

第五节点新增 7 项测试覆盖初始空列表、空目录、唯一 ID、删除与重新添加后的列表、返回值修改保护、快照独立及不同实例的列表隔离。7 项测试先在占位实现上全部失败，实现后全量 122 项通过、零失败、零跳过，构建零警告、零错误，使用此前记录的本机测试宿主参数。

第五节点的供应菜单实测加载 670 条食谱：菜单 20 初始显示 `No saved recipes.`；保存 ID 398 和 594 后，再次保存 398 被拒绝，列表各显示一次；删除 398 后列表只显示 594，删除 594 后列表恢复为空。菜单 0 正常退出。

12 月 10 日完成第六个节点，新增 3 项通过 `IRecipeManager` 调用的集成测试：

- `CompleteWorkflow_CombinesAllPartBMethodsWithPartACollections`：在同一个目录中执行两项搜索、蛋白质报告及收藏添加、检查、读取和删除；继续完成购物清单、计划移除与栈恢复、队列逐步烹饪，检查收藏操作不会破坏其余状态。
- `CatalogueChanges_AppearInSearchReportAndSavedWorkflow`：从空目录开始添加食谱，确认搜索、排行和收藏及时反映新增记录；先取消收藏再删除食谱，验证结果均恢复为空，避免规定范围之外的已收藏食谱目录删除行为。
- `LoadedCatalogue_UsesSuppliedModelsAndLoaderThroughoutWorkflow`：通过供应 `RecipeLoader` 读取测试自带的 3 条 JSON 记录，验证模型映射、缺失营养或蛋白质数据排除、搜索、排行、收藏、购物清单和指令完成。

加载器测试最初因本机临时目录写入权限而失败，最终改为随测试构建复制的只读样例 `RecipeManagement.Tests/Fixtures/integration-recipes.json`，按 `AppContext.BaseDirectory` 定位，运行时无需写入临时文件。修正后全量 125 项通过、零失败、零跳过，构建零警告、零错误，使用此前记录的本机测试宿主参数。本节点未修改 Core、供应菜单、模型、加载器、原 Part A 测试或主数据。

12 月 11 日在一次工作中完成节点 07、08：使用 670 条真实食谱独立比对标题搜索、配料搜索和报告，随后连续验证收藏四方法、13 条配料购物清单、计划移除与栈恢复、5 条指令的 FIFO 完成。补充会话确认取消收藏后，购物清单、计划和待办指令保持正常。两次会话均正常退出，主数据哈希不变，未发现需修复的业务缺陷。本次新增运行证据，测试仍为 125 项全部通过，构建零警告、零错误。详见[真实数据菜单验收记录](Verification/2026-12-11_节点07与08_真实数据菜单验收.md)。

12 月 11 日完成节点 09：逐项对应 B1—B5 的实现与测试断言，补充同名不同 ID、非空配料搜索跳过空列表、并列最高蛋白质截断三项用例，并强化全部记录缺失蛋白质的已有测试。全量 128 项通过、零失败、零跳过，构建零警告、零错误；TRX 分组结果已核对。本次未发现需要修改业务代码的缺陷。覆盖率收集器对已执行的代码报告零命中，因此不采用其百分比。详见[B1—B5 核查记录](Verification/2026-12-11_节点09_B1-B5测试核查.md)。

12 月 12 日完成节点 10：验证仓库根目录的显式及默认数据路径、Application 目录默认启动、其他含空格目录通过显式项目路径启动，均加载 670 条食谱并正确输出最高蛋白质记录；缺失文件、无效 JSON、空 recipes 和重复 ID 均可回退到可操作的空目录并正常退出。核对三项目引用和数据复制，128 项测试通过，构建零警告、零错误。本次未修改业务或测试代码，详见[启动路径与依赖核查](Verification/2026-12-12_节点10_启动路径与依赖核查.md)。

12 月 12 日完成节点 11：[Design.md](Design.md) 已填写集合选择、集成方式、基本复杂度三个要求部分。说明与当前私有 HashSet、目录检查、集合增删查、只读快照及 Part A 结构逐项对应；表格包含要求的五类操作和收藏增删成本，区分平均、摊还和最坏情况，并说明搜索复杂度的文本规模假设。本次只改文档，没有重新运行测试；最近一次同版本代码的验证为 128 项通过，构建零警告、零错误。

## 12 月 8—14 日开发安排

以下日期均为北京时间。学生已确认教师批准延期，并计划 12 月 14 日提交；最终允许提交的具体时刻以教师通知为准。原来的三天及四节点计划由本表替代，已有提交完整保留。

| 日期 | 节点 | 本次应完成的工作 | 状态 |
| --- | --- | --- | --- |
| 12 月 8 日 | 01 | 核对 Part A 继承关系、需求和评分标准；完成蛋白质报告及 11 项测试，重排七天计划。 | 已完成实现与验证 |
| 12 月 9 日（由 8 日顺延） | 02 | 独立核对真实 JSON 数据中的蛋白质排序、缺失值和菜单输出，记录可复核的运行结果。 | 已完成 |
| 12 月 9 日 | 03 | 完成收藏添加与重复防护，新增 10 项测试并验证供应菜单。 | 已完成 |
| 12 月 10 日（由 9 日顺延） | 04 | 完成收藏成员检查与删除，新增 15 项测试并实测菜单状态变化。 | 已完成 |
| 12 月 10 日 | 05 | 完成收藏 ID 获取和只读快照保护，新增 7 项测试并实测菜单列表变化。 | 已完成 |
| 12 月 10 日 | 06 | 完成 3 项接口集成测试，覆盖 Part B 与 Part A 集合交互、目录变化和供应 JSON 加载。 | 已完成 |
| 12 月 11 日（由 10 日顺延） | 07、08 | 在同次工作中完成真实数据整体菜单演示与 Part A 集合交互核验。 | 已完成 |
| 12 月 11 日 | 09 | 对照 B1—B5 审核测试，新增 3 项边界用例并强化已有缺失值用例。 | 已完成 |
| 12 月 12 日（由 11 日顺延） | 10 | 完成四种启动路径、四类加载失败回退和三项目依赖核查。 | 已完成 |
| 12 月 12 日 | 11 | 完成 Design.md 的集合选择、集成和复杂度说明，并与代码逐项核对。 | 已完成 |
| 12 月 12 日 | 12 | 整理最终 README 的运行、测试及演示步骤。 | 待进行 |
| 12 月 13 日 | 13、14、15 | 从无 bin/obj 的干净副本构建测试；在机房验证 SDK 和命令；演练包含 .git 的 ZIP 打包及解压检查。 | 待进行 |
| 12 月 14 日 | 16、17 | 最终回归并记录结果；标识最终版本、核对远程、生成和验证提交 ZIP，实际上传并核对 Canvas 回执。 | 待进行 |

共安排 17 个工作节点，通常每天 2—3 次。节点 07、08 已在一次工作中合并验收并提交，因此工作节点与提交次数不再一一对应。每次只在完成实际改动或新增可复核的验证证据后提交并及时推送，不做空提交，不修改提交时间，不将计划写成已完成事项。同一天可分时段进行；节点根据实际问题调整，提交次数本身不是评分目标。核心功能和接口集成于 12 月 10 日完成，真实菜单整体演示于 12 月 11 日完成，后续继续交付检查和修复。

正式 Part B PDF 第 6、8、9 页限定了食谱项目范围，不要求性能实验或增长率图。Canvas 截图中的“完整游戏”“Phase 4”与此不一致；如教师另有明确补充要求，再据此调整。

## Implementation Progress

### 5 November 2026: Recipe Catalogue

- Store recipes in a `Dictionary<int, Recipe>`.
- Validate null collection arguments, non-positive IDs, blank titles and duplicate IDs during construction.
- Add, find and remove recipes, with safe handling of invalid input and missing IDs.
- Create private fields for the five required collections and expose their counts.
- Pass 18 catalogue tests.

### 6 November 2026: Shopping List

- Append ingredients to a `List<string>` in their original order, preserving the original strings and duplicates.
- Return 0 for a missing recipe; recipes without ingredients leave the shopping list unchanged.
- Return a read-only view to protect the internal list from modification by callers.
- Clear the shopping list and update its count without changing the recipe's ingredients.
- Add 9 shopping list tests, bringing the passing total to 27.
- Fix a build error caused by extra blank lines before the solution file header.

### 7 November 2026: Cooking Plan and Removal History

- Store the cooking plan in a `LinkedList<int>` in insertion order, rejecting missing and duplicate recipe IDs.
- Remove a planned recipe by ID and push the ID onto a `Stack<int>` only when removal succeeds.
- Peek at the most recently removed ID without changing the history; restore by popping the ID and appending it to the end of the plan.
- Handle an empty stack safely. A deleted or already-planned recipe cannot be restored, but its history entry is still consumed.
- Return a read-only copy of the plan and prevent catalogue deletion of recipes currently in the plan.
- Add 15 linked-list, stack and interaction tests. Together with the supplied history example, 43 tests pass.

### 8 November 2026: Instruction Queue and Final Verification

- Load instructions into a `Queue<string>` in their original order. Peek leaves the queue unchanged; completion removes exactly one instruction from the front.
- Return `null` for empty queue operations. A valid new session replaces the previous instructions; an unsuccessful start leaves the current session unchanged.
- Add 12 queue and workflow tests. All 56 tests pass, including the supplied queue example.
- Test interactions across the catalogue, shopping list, cooking plan, removal history and instruction queue.
- Build all three projects with zero warnings and errors. Verify the console workflow using the supplied dataset of 670 recipes.

Part A 与七个 Part B API 方法均已实现，Core 中已无占位异常，接口集成、真实数据整体菜单和 Design.md 已完成。下一阶段整理最终 README 并继续干净副本、机房和交付验收。

## Development Checkpoints

| Date | Work completed |
| --- | --- |
| 2026-11-05 | Starter projects, Git setup, recipe catalogue and catalogue tests |
| 2026-11-06 | Shopping list and list tests |
| 2026-11-07 | Cooking plan, removal history, linked-list and stack tests |
| 2026-11-08 | Instruction queue, workflow tests, full verification and submission packaging |

Earlier commit messages are retained in their original language. The summaries above describe each checkpoint in English.

## Project Structure

- `RecipeManagement.Application`: the supplied console application; references Core.
- `RecipeManagement.Core`: the supplied models, loader and interface, together with the Part A implementation of `RecipeManager`.
- `RecipeManagement.Tests`: xUnit tests; references Core.
- `RecipeManagement.Tests/RecipeManagerPartBTests.cs`: tests for Part B methods completed in this redevelopment.
- `RecipeManagement.Tests/RecipeManagerSavedRecipeTests.cs`：收藏功能的测试，目前包含 10 项添加、7 项成员检查、8 项删除和 7 项列表测试。
- `RecipeManagement.Tests/RecipeManagerIntegrationTests.cs`：3 项接口与加载器集成测试。
- `RecipeManagement.Tests/Fixtures/integration-recipes.json`：测试自带的小型 JSON 样例，构建时复制到测试输出目录，须随源代码一同保留。
- `data/recipes.json`: the supplied recipe dataset.
- `Design.md`：已完成的收藏集合选择、集成方式及基本复杂度说明。
- `Verification/2026-12-09_节点02_蛋白质报告核验.md`：独立数据核对、菜单实测及本机测试限制记录。
- `Verification/2026-12-11_节点07与08_真实数据菜单验收.md`：真实数据搜索、排行、收藏及 Part A 集合的整体菜单验收。
- `Verification/2026-12-11_节点09_B1-B5测试核查.md`：功能要求与测试证据对照、边界补充和 TRX 分组结果。
- `Verification/2026-12-12_节点10_启动路径与依赖核查.md`：不同工作目录启动、加载失败回退及项目依赖记录。

## Build, Test and Run

Run these commands from the repository root:

```powershell
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

也可从仓库根目录运行 `dotnet run --project RecipeManagement.Application` 使用默认数据定位；在 Application 目录中可用 `dotnet run`。显式相对数据路径以当前终端目录为基准。启动后须确认菜单中有 670 条食谱，并实际执行搜索或报告；加载失败后供应程序会回退到空目录，该回退不代表数据加载成功。

If the default Windows `dotnet` command cannot find an SDK installed in the user directory, use:

```powershell
& "$env:USERPROFILE\.dotnet\dotnet.exe" build
```

供应项目目标框架是 `net10.0`，需要 .NET 10 SDK。仅安装运行时不能编译和测试。先用 `dotnet --list-sdks` 检查当前终端实际选择的 SDK，再执行上述命令；机房环境尚待验证。

受限自动化终端可能阻止测试宿主启动。应在普通终端重新验证，不能将“测试运行已中止”记为通过。本次使用正常 Windows 进程权限完成验证，命令保留此前针对测试父进程查询的本机参数：

```powershell
dotnet test -p:_MSTestEnableParentProcessQuery=false
```

Generated `bin`, `obj`, test results and temporary IDE files are excluded from Git.

## Development Version and Git History

The Part A baseline is identified by `part-a-final-en`. The first checkpoint retains its original `week-day-1` tag. The inherited November commits belong to Part A. To inspect the new redevelopment only, run:

```powershell
git log --oneline --date=iso-strict --format="%h %ad %s"
git log part-a-final-en..HEAD --oneline
git show week-day-1 --stat
```

本仓库的最终打包安排在 12 月 14 日。ZIP 应包含隐藏的 `.git`、源代码、项目文件、测试、数据、README、Design 和仓库链接，排除 `bin`、`obj` 和临时测试输出。本次重新开发尚未生成最终提交 ZIP。

## AI Acknowledgement

AI 协助记录：使用 OpenAI Codex 查阅作业要求、实现标题搜索、配料搜索、蛋白质报告、收藏添加、成员检查、删除和 ID 列表、编写功能与集成测试及 JSON 样例、核对运行结果、完成 Design.md 并更新说明及计划。学生于 2026 年 12 月 8 日确认，教师明确允许使用 AI，并要求忽略 PDF 第 4—5 页的禁止 AI 声明。本记录说明实际协助范围，不声称已经完成未来计划中的工作。

