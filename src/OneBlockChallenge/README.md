# OneBlockChallenge 单方块挑战

- 作者: DeepSeek Harness
- 出处: 原插件 OneBlockChallenge v1.4.3.0（作者 35117），本仓库为反编译还原并适配 TShock 6.2.1 / Terraria 1.4.5.8 的版本
- 单方块生存：出生点固定只有一格方块，玩家挖掉后自动换成随机图格
- 随机池按 BOSS 击败进度解锁，可自定义每个 BOSS 对应的图格
- 附带 `/obc create yes` 一键把当前世界清成单方块地图（生成祭坛、水/熔岩/微光、地牢点提示）

## 指令

| 指令 | 说明 |
| --- | --- |
| `/obc` | 查看帮助 |
| `/obc place` | 立刻在出生点随机换一次方块 |
| `/obc place <图格ID>` | 在出生点放置指定图格 |
| `/obc create yes` | 清空当前世界并生成单方块地图（会广播进度，请勿在有人的时候用） |

权限节点：`OBC`（与原版一致）。

## 配置

> 配置文件位置：tshock/单方块挑战.json

```json5
{
  "启用插件": true,                  // 总开关
  "生成地图时随机位置": false,        // true: 建筑随机撒在地图上；false: 按出生点固定坐标摆放
  "围液体的方块": 0,                 // 围住水/熔岩/微光的方块图格ID
  "BOSS对应图格": {
    "无限制": [1, 6, 7],            // 一开始就进随机池的图格
    "史莱姆王": [8, 45],            // 击败该 BOSS 后追加的图格
    "世界吞噬者": [],
    "克苏鲁之脑": [],
    "邪恶BOSS": [25, 37],           // 世吞 / 克脑任意一只即可解锁
    "一王": [],                     // 三王任意一只即可解锁
    "三王": []                      // 三王全部击败才解锁
  },
  "BOSS击败检测": {
    "无限制": true,
    "史莱姆王": false               // 插件会自动写回 true
  },
  "广播设置": {
    "所有BOSS": true,
    "邪恶BOSS": true,
    "一王": true,
    "三王": true,
    "调试广播": false,
    "生成地图广播": true
  }
}
```

## 适配说明（1.4.4 → TShock 6.2.1 / Terraria 1.4.5.8）

- 目标框架 net9.0，引用 TShock 6.2.1（Terraria 1.4.5.8）。
- `GetDataHandlers.TileEdit` 改为 `Register/UnRegister`，`EditAction` 用枚举判断，`args.Handled = true`。
- `NetMessage.SendTileSquare` 显式传 `TileChangeType.None`。
- BOSS 识别改为按 NPC 类型映射配置键，不再依赖 `Lang.GetNPCName`：1.4.5 起该方法返回 `LocalizedText`，而且英文服务端拿到的名字和中文配置键对不上，会导致永远不解锁图格。
- 配置读取后会补齐缺失的默认键（旧配置、手改过的配置也能正常用）。
- 地图范围改为在用的时候取 `Main.maxTilesX/maxTilesY`（原版在插件构造时就算，世界还没加载，值不可靠）。
- `Dispose` 里移除 `/obc` 命令，热重载不会堆出重复命令。
- 击杀配置里没有的 BOSS 不再抛 `KeyNotFoundException`；开服/重载时会把世界已击败的 BOSS 同步回配置，重开服不会丢进度。
- 随机池改为 `Random.Next(Count)`：原版 `Next(Count - 1)` 会让最后一个图格永远抽不到，池里只有一个图格时还会抛异常。
- `/obc place <图格ID>` 修正了取值下标（原版取到的是子指令名，永远走随机），并校验 ID 范围。
- 固定坐标生成时把坐标夹到世界范围内；随机选点最多试 1000 次，避免卡死。
- 清图前会重置随机池和结构位置记录，重复生成不会沿用上一次的坐标。

## 已知限制

- `/obc create yes` 会逐格清空并逐格发包，大世界非常慢（原版行为，未改动）。建议在空世界、没人时执行。
- `BOSS击败检测["无限制"] = true` 会让「无限制」图格在随机池里出现两次（原版行为，等价于权重翻倍）。

## 反馈

- 共同维护的插件库：https://github.com/UnrealMultiple/TShockPlugin
