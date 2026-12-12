# Design

## 1. Saved recipe collection

收藏使用私有 `HashSet<int> _savedRecipes`，只存食谱 ID。集合本身保证唯一性，且作业不要求收藏顺序，因此适合这个功能。与 `List<int>` 相比，HashSet 无需为成员检查和重复判断逐项扫描；这里也不需要额外存储食谱对象或维持排序。

`AddSavedRecipe` 先用目录的 `ContainsKey` 确认食谱存在，再调用 HashSet 的 `Add`；不存在或已收藏均返回 false。`RemoveSavedRecipe` 使用 `Remove` 的返回值，未收藏时返回 false；`IsRecipeSaved` 用 `Contains` 检查成员。`GetSavedRecipes` 复制 ID 后返回只读列表，不暴露内部集合；之后的收藏变化不会改变已返回的快照。收藏只保存在当前实例内，返回顺序未作保证。

## 2. Integration

Part B 在原 `RecipeManager` 中扩展，继续通过 `IRecipeManager` 使用同一个 `Dictionary<int, Recipe>` 目录。标题搜索用 LINQ 检查标题，配料搜索用 `Any` 检查原始字符串，让每份匹配食谱只返回一次；两者均忽略大小写。蛋白质报告过滤缺失营养或蛋白质数值的记录，降序选出最多指定数量，保留零值，非正数请求返回空结果。搜索和报告返回的目录食谱 ID 可直接用于收藏、购物清单、烹饪计划和指令队列。原 Part A 的 List、LinkedList、Stack、Queue 继续承担原有职责；供应模型、加载器、菜单和接口不变。完整集成测试覆盖搜索、报告、收藏增删及计划恢复和烹饪，原 56 项 Part A 测试也保留并通过。

## 3. Basic complexity

设 n 为目录食谱数，p 为计划食谱数，s 为收藏数。表中搜索的 O(n) 按每份食谱的文本规模有界计算。

| 操作 | 数据结构 | 预期时间复杂度 | 原因 |
| --- | --- | --- | --- |
| 按 ID 查找食谱：FindRecipe | Dictionary<int, Recipe> | 平均 O(1) | TryGetValue 通过键的哈希定位。 |
| 遍历烹饪计划：GetCookingPlan | LinkedList<int> | O(p) | 依次访问计划中的节点，复制为返回列表；额外空间为 O(p)。 |
| 完成下一条指令：CompleteNextInstruction | Queue<string> | O(1) | TryDequeue 移除队首一项，不扫描其余指令；空队列返回 null。 |
| 标题或配料 LINQ 搜索 | 目录的 Recipe 集合 | O(n) | 最坏需检查每份食谱；配料 Any 找到匹配后可提前停止该食谱的配料检查。 |
| 检查是否收藏：IsRecipeSaved | HashSet<int> | 平均 O(1) | Contains 通过 ID 的哈希查找成员。 |
| 添加收藏：AddSavedRecipe | Dictionary + HashSet | 平均摊还 O(1) | 一次目录查找，再执行集合添加与去重；偶尔扩容的成本分摊到多次添加。 |
| 删除收藏：RemoveSavedRecipe | HashSet<int> | 平均 O(1) | Remove 按哈希定位并移除 ID。 |

哈希操作的平均成本不等于最坏保证：大量冲突时，字典查找可退化为 O(n)，收藏的查询或删除可退化为 O(s)；HashSet 单次扩容也可能需要 O(s)。搜索若考虑字符串长度、查询长度及每份食谱的配料数量，实际成本还取决于文本比较的工作量。返回搜索结果和收藏快照需要枚举并复制，不能把它们当作一次 O(1) 的成员检查。本作业只解释这些基本操作成本，不需要计时实验。

