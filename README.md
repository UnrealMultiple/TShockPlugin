<div align="center">

[![TShockPlugin](https://socialify.git.ci/UnrealMultiple/TShockPlugin/image?description=1&descriptionEditable=A%20TShock%20Chinese%20Plugin%20Collection%20Repository&forks=1&issues=1&language=1&logo=https%3A%2F%2Fgithub.com%2FUnrealMultiple%2FTShockPlugin%2Fblob%2Fmaster%2Ficon.png%3Fraw%3Dtrue&name=1&pattern=Circuit%20Board&pulls=1&stargazers=1&theme=Auto)](https://github.com/UnrealMultiple/TShockPlugin)
[![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/UnrealMultiple/TShockPlugin/.github%2Fworkflows%2Fbuild.yml)](https://github.com/UnrealMultiple/TShockPlugin/actions)
[![GitHub contributors](https://img.shields.io/github/contributors/UnrealMultiple/TShockPlugin?style=flat)](https://github.com/UnrealMultiple/TShockPlugin/graphs/contributors)
[![NET6](https://img.shields.io/badge/Core-%20.NET_6-blue)](https://dotnet.microsoft.com/zh-cn/)
[![QQ](https://img.shields.io/badge/QQ-EB1923?logo=tencent-qq&logoColor=white)](https://qm.qq.com/cgi-bin/qm/qr?k=54tOesIU5g13yVBNFIuMBQ6AzjgE6f0m&jump_from=webapi&authKey=6jzafzJEqQGzq7b2mAHBw+Ws5uOdl83iIu7CvFmrfm/Xxbo2kNHKSNXJvDGYxhSW)
[![TShock](https://img.shields.io/badge/TShock5.2.0-2B579A.svg?&logo=TShock&logoColor=white)](https://github.com/Pryaxis/TShock)

**&gt; 简体中文 &lt;** | [English](README.en-US.md) | [Spanish/Español](README.es-ES.md)

</div>

## 前言
- 这是一个致力于收集整合`TShock`插件的仓库。
- 我们将持续收集优质的`TShock`插件，进行及时的更新。并跟进`TShock`的最新版本。
- 如果你也想加入我们，请按照仓库WIKI中的`开发者注意事项`的规定对本仓库`提交PR`。
- 如果你想要参与翻译工作，欢迎访问我们的[Crowdin](https://zh.crowdin.com/project/tshock-chinese-plugin) 链接

## 使用注意事项
- `安装插件前`请查看对应插件的文档： [TShock中文插件库文档](http://docs.terraria.ink/zh/)
- 注意有些插件可能需要`安装依赖`，请查看下方列表安装依赖插件。
- 每个插件都有一个使用说明，在`下方列表`点击链接查看具体说明事项。

> [!IMPORTANT]
> 许多插件依赖于`LazyAPI`,而`LazyAPI`依赖于`linq2db`。使用本仓库插件前，推荐先安装`LazyAPI.dll`和`linq2db.dll`  
> 推荐使用`AutoPluginManager`安装本插件库插件，会自动补齐相应的依赖

## 下载 (推荐使用APM安装插件)

- APM镜像(国内推荐): [Plugins.zip](http://api.terraria.ink:11434/plugin/get_all_plugins)
- Github发布: [Plugins.zip](https://github.com/UnrealMultiple/TShockPlugin/releases/download/V1.0.0.0/Plugins.zip)

#### AutoPluginManager插件 (推荐)  
     /apm l 列出所有插件  
     /apm i <插件名> 一键安装插件  
     /apm u [插件名] 检查并且更新插件  

## 反馈

- [反馈BUG](https://github.com/UnrealMultiple/TShockPlugin/issues/new?template=report_bug.yaml)  

- [新功能建议](https://github.com/UnrealMultiple/TShockPlugin/issues/new?template=feature_request.yaml)

- [空白Issue](https://github.com/UnrealMultiple/TShockPlugin/issues/new)

> [!IMPORTANT]
> 反馈BUG时务必按照要求填写模板，提供详细的详细，必要时请安装`pdb`文件


### 已收集插件

> 点击`链接`可查看`插件文档`

<Details>
<Summary>插件列表</Summary>

| 名称 | 插件说明 | 依赖 |
| :-: | :-: | :-: |
| [AdditionalPylons](./src/AdditionalPylons/README.md) | 放置更多晶塔 | [LazyAPI](./src/LazyAPI/README.md) |
| [AIChatPlugin](./src/AIChatPlugin/README.md) | AI聊天插件 |  |
| [AnnouncementBoxPlus](./src/AnnouncementBoxPlus/README.md) | 广播盒功能强化 | [LazyAPI](./src/LazyAPI/README.md) |
| [AutoAirItem](./src/AutoAirItem/README.md) | 自动垃圾桶插件 | [LazyAPI](./src/LazyAPI/README.md) |
| [AutoBroadcast](./src/AutoBroadcast/README.md) | 自动广播 | [LazyAPI](./src/LazyAPI/README.md) |
| [AutoClear](./src/AutoClear/README.md) | 智能自动扫地 | [LazyAPI](./src/LazyAPI/README.md) |
| [AutoEat](./src/AutoEat/README.md) | 自动进食/自动喝药：低血蓝自动吃食物，增益到期自动续（仅续你用过、刚过期的），可分别开关续食物/药水/增益 |  |
| [AutoFish](./src/AutoFish/README.md) | 自动钓鱼重置版 | [LazyAPI](./src/LazyAPI/README.md) |
| [AutoPluginManager](./src/AutoPluginManager/README.md) | 一键自动更新插件 |  |
| [AutoReset](./src/AutoReset/README.md) | 完全自动重置 | [LazyAPI](./src/LazyAPI/README.md) |
| [AutoStoreItems](./src/AutoStoreItems/README.md) | 自动储存 | [LazyAPI](./src/LazyAPI/README.md) |
| [AutoTeam](./src/AutoTeam/README.md) | 自动队伍 | [LazyAPI](./src/LazyAPI/README.md) |
| [Back](./src/Back/README.md) | 死亡回溯 | [LazyAPI](./src/LazyAPI/README.md) |
| [BadApplePlayer](./src/BadApplePlayer/README.md) | BadApple播放器 |  |
| [BanNpc](./src/BanNpc/README.md) | 阻止怪物生成 | [LazyAPI](./src/LazyAPI/README.md) |
| [BedSet](./src/BedSet/README.md) | 设置并记录重生点 | [LazyAPI](./src/LazyAPI/README.md) |
| [BetterWhitelist](./src/BetterWhitelist/README.md) | 白名单插件 | [LazyAPI](./src/LazyAPI/README.md) |
| [BossLock](./src/BossLock/README.md) | 进度锁插件 |  |
| [BottleRefund](./src/BottleRefund/README.md) | 喝药自动返还玻璃瓶：延迟数秒全面结算背包流水后发放，合并堆叠/入箱/丢弃等批量操作不会误发，生长无需任何指令 |  |
| [BridgeBuilder](./src/BridgeBuilder/README.md) | 快速铺桥 | [LazyAPI](./src/LazyAPI/README.md) |
| [BuildMaster](./src/BuildMaster/README.md) | 豆沙小游戏·建筑大师模式 | [MiniGamesAPI](./src/MiniGamesAPI/README.md) |
| [CaiBotLite](./src/CaiBotLite/README.md) | CaiBotLite 官方机器人适配插件 | [linq2db]() [GenerateMap](./src/GenerateMap/README.md) |
| [CaiCustomEmojiCommand](./src/CaiCustomEmojiCommand/README.md) | 自定义表情命令 | [LazyAPI](./src/LazyAPI/README.md) |
| [CaiPacketDebug](./src/CaiPacketDebug/README.md) | Cai数据包调试工具 |  |
| [CaiRewardChest](./src/CaiRewardChest/README.md) | 将自然生成的箱子变为所有人都可以领一次的奖励箱 | [linq2db]() [LazyAPI](./src/LazyAPI/README.md) |
| [CGive](./src/CGive/README.md) | 离线命令 |  |
| [Challenger](./src/Challenger/README.md) | 挑战者模式 |  |
| [Chameleon](./src/Chameleon/README.md) | 进服前登录 | [LazyAPI](./src/LazyAPI/README.md) |
| [ChattyBridge](./src/ChattyBridge/README.md) | 用于跨服聊天 | [LazyAPI](./src/LazyAPI/README.md) |
| [ChestRestore](./src/ChestRestore/README.md) | 资源服无限物品 |  |
| [Chireiden.TShock.Omni](https://github.com/sgkoishi/yaaiomni/blob/master/README.md) | 恋恋工具箱核心,用于修复各种TShock问题 (建议安装) |  |
| [Chireiden.TShock.Omni.Misc](https://github.com/sgkoishi/yaaiomni/blob/master/README.md) | 恋恋工具箱扩展 |  |
| [CNPCShop](./src/CNPCShop/README.md) | 自定义NPC商店 |  |
| [ConsoleSql](./src/ConsoleSql/README.md) | 允许你在控制台执行SQL语句 |  |
| [ConvertWorld](./src/ConvertWorld/README.md) | 击败怪物转换世界物品 |  |
| [CreateSpawn](./src/CreateSpawn/README.md) | 出生点建筑生成 | [LazyAPI](./src/LazyAPI/README.md) |
| [CriticalHit](./src/CriticalHit/README.md) | 击打提示 |  |
| [Crossplay](https://github.com/UnrealMultiple/Crossplay/blob/main/README.md) | 跨版本游玩 |  |
| [DailyMerchant](./src/DailyMerchant/README.md) | 旅商与骷髅商人每天到访，各自可单独开关 |  |
| [DamageRuleLoot](./src/DamageRuleLoot/README.md) | 伤害规则掉落 |  |
| [DamageStatistic](./src/DamageStatistic/README.md) | 在每次 Boss 战后显示每个玩家造成的伤害 |  |
| [DataSync](./src/DataSync/README.md) | 进度同步 |  |
| [DeathDrop](./src/DeathDrop/README.md) | 怪物死亡随机和自定义掉落物品 |  |
| [DeltaForce.Core](./src/DeltaForce.Core/README.md) | 三角洲行动玩法插件的特勤处 | [LazyAPI](./src/LazyAPI/README.md) [DeltaForce.Protocol](./src/DeltaForce.Protocol/README.md) [linq2db]() |
| [DeltaForce.Game](./src/DeltaForce.Game/README.md) | 三角洲行动玩法游戏插件 | [DeltaForce.Protocol](./src/DeltaForce.Protocol/README.md) [LazyAPI](./src/LazyAPI/README.md) |
| [DeltaForce.Protocol](./src/DeltaForce.Protocol/README.md) | 三角洲行动的通信协议库 |  |
| [DisableMonsLoot](./src/DisableMonsLoot/README.md) | 禁怪物掉落 |  |
| [DonotFuck](./src/DonotFuck/README.md) | 禁止脏话 | [LazyAPI](./src/LazyAPI/README.md) |
| [DTEntryBlock](./src/DTEntryBlock/README.md) | 阻止进入地牢或神庙 |  |
| [Dummy](./src/Dummy/README.md) | 服务器假人 |  |
| [DumpTerrariaID](./src/DumpTerrariaID/README.md) | 输出 ID |  |
| [DwTP](./src/DwTP/README.md) | 定位传送 |  |
| [Economics.Core](./src/Economics.Core/README.md) | 经济插件前置 |  |
| [Economics.Deal](./src/Economics.Deal/README.md) | 交易插件 | [Economics.Core](./src/Economics.Core/README.md) |
| [Economics.NPC](./src/Economics.NPC/README.md) | 自定义怪物奖励 | [Economics.Core](./src/Economics.Core/README.md) [Economics.Script]() |
| [Economics.Plugin](./src/Economics.Plugin/README.md) | 用于JavaScript开发的插件 | [Economics.Script]() |
| [Economics.Projectile](./src/Economics.Projectile/README.md) | 自定义弹幕 | [Economics.Core](./src/Economics.Core/README.md) [Economics.RPG](./src/Economics.RPG/README.md) |
| [Economics.Regain](./src/Economics.Regain/README.md) | 物品回收 | [Economics.Core](./src/Economics.Core/README.md) |
| [Economics.RPG](./src/Economics.RPG/README.md) | RPG | [Economics.Core](./src/Economics.Core/README.md) |
| [Economics.Shop](./src/Economics.Shop/README.md) | 商店插件 | [Economics.Core](./src/Economics.Core/README.md) [Economics.RPG](./src/Economics.RPG/README.md) |
| [Economics.Skill](./src/Economics.Skill/README.md) | 技能插件 | [Economics.Core](./src/Economics.Core/README.md) [Economics.RPG](./src/Economics.RPG/README.md) |
| [Economics.Task](./src/Economics.Task/README.md) | 任务插件 | [Economics.Core](./src/Economics.Core/README.md) [Economics.RPG](./src/Economics.RPG/README.md) |
| [Economics.WeaponPlus](./src/Economics.WeaponPlus/README.md) | 强化武器 | [Economics.Core](./src/Economics.Core/README.md) |
| [EndureBoost](./src/EndureBoost/README.md) | 拥有指定数量物品给指定buff |  |
| [EssentialsPlus](./src/EssentialsPlus/README.md) | 更多管理指令 | [LazyAPI](./src/LazyAPI/README.md) |
| [ExplosionGuard](./src/ExplosionGuard/README.md) | 爆炸守卫：非玩家炮弹/爆炸保留伤害但不破坏方块，白名单/黑名单可控，绑定失败自动降级 |  |
| [Ezperm](./src/Ezperm/README.md) | 批量改权限 |  |
| [FishShop](https://github.com/UnrealMultiple/TShockFishShop/blob/master/README.md) | 鱼店 |  |
| [FullHealthRespawn](./src/FullHealthRespawn/README.md) | 复活满血 |  |
| [GenerateMap](./src/GenerateMap/README.md) | 生成地图 |  |
| [GhostView](./src/GhostView/README.md) | 死亡后能在鬼魂状态下观战，重连不刷新复活cd |  |
| [GlyphForge](./src/GlyphForge/README.md) | 将物品名拆解为单个汉字，玩家自由组合字灵铸造新武器的 TShock 插件。 | [LazyAPI](./src/LazyAPI/README.md) [linq2db]() |
| [GolfRewards](./src/GolfRewards/README.md) | 高尔夫奖励 |  |
| [GoodNight](./src/GoodNight/README.md) | 宵禁 |  |
| [GroundCraft](./src/GroundCraft/README.md) | 把掉落物丢在一起自动合成，支持 JSON 配方、条件、精确匹配和螺旋动画 |  |
| [HardPlayerDrop](./src/HardPlayerDrop/README.md) | 硬核死亡掉生命水晶 |  |
| [HelpPlus](./src/HelpPlus/README.md) | 修复和增强 Help 命令 |  |
| [HerbBloom](./src/HerbBloom/README.md) | 全草药常开：成熟即开花、无视昼夜/天气/月相条件，开花后永不回退；生长速度默认保持原版（可配置加速） |  |
| [History](./src/History/README.md) | 历史图格记录 |  |
| [HouseRegion](./src/HouseRegion/README.md) | 圈地插件 | [LazyAPI](./src/LazyAPI/README.md) |
| [Invincibility](./src/Invincibility/README.md) | 限时无敌 |  |
| [ItemBox](./src/ItemBox/README.md) | 离线背包系统，物品盒子 |  |
| [ItemDecoration](./src/ItemDecoration/README.md) | 手持物品浮动消息显示 | [LazyAPI](./src/LazyAPI/README.md) |
| [ItemPreserver](./src/ItemPreserver/README.md) | 指定物品不消耗 |  |
| [JourneyUnlock](./src/JourneyUnlock/README.md) | 解锁旅途物品 |  |
| [Lagrange.XocMat.Adapter](./src/Lagrange.XocMat.Adapter/README.md) | Lagrange.XocMat的适配插件 | [SixLabors.ImageSharp]() |
| [LazyAPI](./src/LazyAPI/README.md) | 插件基础库 | [linq2db]() |
| [LifemaxExtra](./src/LifemaxExtra/README.md) | 吃更多生命果/水晶 | [LazyAPI](./src/LazyAPI/README.md) |
| [ListPlugins](./src/ListPlugins/README.md) | 查已装插件 |  |
| [MapTp](./src/MapTp/README.md) | 双击大地图传送 |  |
| [MazeGenerator](./src/MazeGenerator/README.md) | 迷宫生成器插件 | [LazyAPI](./src/LazyAPI/README.md) |
| [MiniGamesAPI](./src/MiniGamesAPI/README.md) | 豆沙小游戏 API |  |
| [ModifyWeapons](./src/ModifyWeapons/README.md) | 修改武器 | [LazyAPI](./src/LazyAPI/README.md) |
| [MonsterRegen](./src/MonsterRegen/README.md) | 怪物进度回血 |  |
| [MusicPlayer](./src/MusicPlayer/README.md) | 简易音乐播放器 |  |
| [Noagent](./src/Noagent/README.md) | 禁止代理 ip 进入 | [LazyAPI](./src/LazyAPI/README.md) |
| [NormalDropsBags](./src/NormalDropsBags/README.md) | 普通难度宝藏袋 |  |
| [NoteWall](./src/NoteWall/README.md) | 留言墙 | [LazyAPI](./src/LazyAPI/README.md) [linq2db]() |
| [NurseHeal](./src/NurseHeal/README.md) | 护士治疗 |  |
| [OneBlockChallenge](./src/OneBlockChallenge/README.md) | 单方块挑战：出生点随机换方块，按 BOSS 进度解锁 |  |
| [OnlineGiftPackage](./src/OnlineGiftPackage/README.md) | 在线礼包 |  |
| [PacketsStop](./src/PacketsStop/README.md) | 数据包拦截 |  |
| [PermaBuff](./src/PermaBuff/README.md) | 永久 Buff |  |
| [PerPlayerLoot](./src/PerPlayerLoot/README.md) | 玩家战利品单独箱子 |  |
| [PersonalPermission](./src/PersonalPermission/README.md) | 为玩家单独设置权限 |  |
| [Platform](./src/Platform/README.md) | 判断玩家设备 |  |
| [PlayerManager](https://github.com/UnrealMultiple/TShockPlayerManager/blob/master/README.md) | Hufang的玩家管理器 |  |
| [PlayerRandomSwapper](./src/PlayerRandomSwapper/README.md) | 玩家位置随机交换 | [LazyAPI](./src/LazyAPI/README.md) |
| [PlayerSpeed](./src/PlayerSpeed/README.md) | 玩家速度 | [LazyAPI](./src/LazyAPI/README.md) |
| [ProgressBag](./src/ProgressBag/README.md) | 进度礼包 | [LazyAPI](./src/LazyAPI/README.md) |
| [ProgressControls](./src/ProgressControls/README.md) | 计划书（自动化控制服务器） |  |
| [ProgressRestrict](./src/ProgressRestrict/README.md) | 超进度检测 | [DataSync](./src/DataSync/README.md) |
| [ProxyProtocolSocket](./src/ProxyProtocolSocket/README.md) | 接受 proxy protocol 协议 |  |
| [PvPer](./src/PvPer/README.md) | 决斗系统 |  |
| [QRCoder](./src/QRCoder/README.md) | 二维码生成器 | [LazyAPI](./src/LazyAPI/README.md) |
| [RainbowChat](./src/RainbowChat/README.md) | 每次说话颜色不一样 |  |
| [RandomBroadcast](./src/RandomBroadcast/README.md) | 随机广播 |  |
| [RandomFishingLoot](./src/RandomFishingLoot/README.md) | 按当前进度阶段替换钓到的物品 |  |
| [RandRespawn](./src/RandRespawn/README.md) | 随机出生点 |  |
| [RealTime](./src/RealTime/README.md) | 使服务器内时间同步现实时间 |  |
| [RebirthCoin](./src/RebirthCoin/README.md) | 复活币 |  |
| [RecipesBrowser](./src/RecipesBrowser/README.md) | 合成表 |  |
| [ReFishTask](./src/ReFishTask/README.md) | 自动刷新渔夫任务 |  |
| [RegionView](./src/RegionView/README.md) | 显示区域边界 |  |
| [Respawn](./src/Respawn/README.md) | 原地复活 |  |
| [RestInventory](./src/RestInventory/README.md) | 提供 REST 查询背包接口 |  |
| [ReverseWorld](./src/ReverseWorld/README.md) | 世界反转和放置地雷 |  |
| [RolesModifying](./src/RolesModifying/README.md) | 修改玩家背包 |  |
| [Sandstorm](./src/Sandstorm/README.md) | 切换沙尘暴 |  |
| [ServerTools](./src/ServerTools/README.md) | 服务器管理工具 | [LazyAPI](./src/LazyAPI/README.md) [linq2db]() |
| [SessionSentinel](./src/SessionSentinel/README.md) | 处理长时间不发送数据包的玩家 |  |
| [ShortCommand](./src/ShortCommand/README.md) | 简短指令 |  |
| [ShowArmors](./src/ShowArmors/README.md) | 展示装备栏 |  |
| [SignInSign](./src/SignInSign/README.md) | 告示牌登录插件 |  |
| [SmartRegions](./src/SmartRegions/README.md) | 智能区域 |  |
| [SpawnInfra](./src/SpawnInfra/README.md) | 生成基础建设 |  |
| [SpclPerm](./src/SpclPerm/README.md) | 服主特权 |  |
| [Starfall](./src/Starfall/README.md) | 服务端控制坠落之星生成速率、掉落与天气事件倍率 |  |
| [StatusTextManager](./src/StatusTextManager/README.md) | PC端模板文本管理插件 |  |
| [SurfaceBlock](./src/SurfaceBlock/README.md) | 禁地表弹幕插件 | [LazyAPI](./src/LazyAPI/README.md) |
| [SurvivalCrisis](./src/SurvivalCrisis/README.md) | 类among us小游戏 |  |
| [SwitchCommands](./src/SwitchCommands/README.md) | 区域执行指令 |  |
| [TeleportRequest](./src/TeleportRequest/README.md) | 传送请求 |  |
| [TerraNews](./src/TerraNews/README.md) | 每日渔夫任务、月相、沙尘暴与旅商播报 |  |
| [TimeRate](./src/TimeRate/README.md) | 时间加速插件 |  |
| [TimerKeeper](./src/TimerKeeper/README.md) | 保存计时器状态 |  |
| [TownNPCHomes](./src/TownNPCHomes/README.md) | NPC 快速回家 |  |
| [TransferPatch](./src/TransferPatch/README.md) | 翻译补丁 |  |
| [UnseenInventory](./src/UnseenInventory/README.md) | 允许服务器端生成“无法获取”的物品 |  |
| [VBY.Common](https://github.com/UnrealMultiple/MyPlugin/blob/master/docs/VBY.Common.md) | VBY插件的基础库 |  |
| [VBY.GameContentModify](https://github.com/UnrealMultiple/MyPlugin/blob/master/docs/VBY.GameContentModify.md) | 对一些游戏内容的可自定义修改 (超强) |  |
| [VBY.OtherCommand](https://github.com/UnrealMultiple/MyPlugin/blob/master/docs/VBY.OtherCommand.md) | 提供一些其他的辅助命令 |  |
| [VBY.PluginLoader](https://github.com/UnrealMultiple/MyPlugin/blob/master/docs/VBY.PluginLoader.md) | 一个允许热重载的插件加载器 |  |
| [VBY.PluginLoaderAutoReload](https://github.com/UnrealMultiple/MyPlugin/blob/master/docs/VBY.PluginLoaderAutoReload.md) | VBY.PluginLoader的扩展, 自动热重载插件 |  |
| [VeinMiner](./src/VeinMiner/README.md) | 连锁挖矿 |  |
| [VotePlus](./src/VotePlus/README.md) | 多功能投票 |  |
| [WeaponPlus](./src/WeaponPlus/README.md) | 武器强化钱币版 |  |
| [WikiLangPackLoader](./src/WikiLangPackLoader/README.md) | 为服务器加载 Wiki 语言包 |  |
| [WorldEdit](./src/WorldEdit/README.md) | 添加用于批量编辑方块的命令 |  |
| [WorldModify](https://github.com/UnrealMultiple/TShockWorldModify/blob/master/README.md) | 世界编辑器,可以修改大部分的世界参数 |  |

</Details>


## 友情链接

- [TShock 插件开发文档](https://github.com/ACaiCat/TShockPluginDocument)
- [Tshock 相关内容大全导航](https://github.com/UnrealMultiple/Tshock-nav)

