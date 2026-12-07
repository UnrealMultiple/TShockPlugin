# ShimmerItemReplace 微光转换与配方自定义

- 作者: yu、羽学（原插件）；本版本由 3145518248 适配 TShock 6.2.1 / Terraria 1.4.5.8
- 出处: 原插件 ShimmerItemReplace v1.2.2
- 自定义物品的微光分解产物，并按进度（击败指定 Boss）解锁微光 / 配方
- 可改写任意配方的产物、材料、需求数量、工作台、猩红/腐化，以及是否可被微光分解
- 所有改动可一键重置回原版

## 指令

| 指令 | 权限 | 说明 |
| --- | --- | --- |
| `/sirc load [-d]` | `sirc.admin` | 应用配置，`-d` 打印详细映射 |
| `/sirc reset` | `sirc.admin` | 还原所有改动（转换表、配方、IsCrafted 系列表） |
| `/sirc reload` | `sirc.admin` | 重新读取配置文件后应用 |
| `/sirc help` | `sirc.admin` | 帮助 |

指令名与权限可在配置中修改（`CommandNames`、`CommandPermission`）。

## 配置
> 配置文件位置：tshock/ShimmerItemReplace.json（首次启动自动生成）
```json5
{
  "CommandNames": ["sirc"],
  "CommandPermission": "sirc.admin",
  "AddToReload": true,
  "Replace": [
    {
      // 把物品 ID 为 itemID 的物品的微光产物改成 targetID
      "itemID": 0,
      "targetID": 0,
      // 为 0 表示覆盖到「所有物品都适用」的兜底表
      "progress": 0,
      "clear": false
    }
  ],
  "Recipe": [
    {
      "createItemID": 0,          // 产物
      "requiredItem": [0],        // 材料（原版配方不足以匹配时才会新建配方）
      "requiredStack": [1],       // 各材料数量
      "requiredTile": -1,         // 工作台，-1 表示不需要
      "progress": 0,              // 需要的 Boss 进度
      "crimson": false,
      "corruption": false,
      "decraftable": false        // 是否允许被微光分解
    }
  ]
}
```

## 更新日志
### v1.2.2-1458
- 适配 TShock 6.2.1 / Terraria 1.4.5.8
- `Sets.*` → `ItemID.Sets.*`，`RequiredItemEntry` → `Recipe.RequiredItemEntry`
- 不再覆写 `WorldItem.GetShimmered`（1.4.5.8 原版已优先读取 `ItemID.Sets.ShimmerTransformToItem`），
  只保留 `Item.CanShimmer` 的钩子处理进度门槛
- 重置改为快照还原：修复原实现 `recipeGroups.Clear() + SetupRecipes()` 抛 `KeyNotFoundException`、
  以及重置后 `IsCrafted` 表停留在半截状态（所有物品不可微光）的问题
- 不再调用客户端专用的 `Recipe.UpdateRecipeList()`（服务端调用会因越界写导致 stack smashing 崩服）
- 配方表改到 `GamePostInitialize` 后应用（插件构造阶段 `Recipe.numRecipes == 0`）

## 反馈
- 优先发 issues -> 共同维护的插件库：https://github.com/UnrealMultiple/TShockPlugin
- TShock官方群：816771079
