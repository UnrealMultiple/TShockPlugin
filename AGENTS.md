TShockPlugin 插件开发规范（AI 专用）
适用仓库：https://github.com/UnrealMultiple/TShockPlugin
适用对象：AI 在本仓库生成、修改或提交插件代码
性质：强制性约束，逐条对照，违反任一条视为不合格
=====================================================================


# 一、开发前置准备

1.1 必须拉取 TShock 官方源码
--------------------------------------------------
开发任何插件前，先把 TShock 官方仓库克隆到本地作为参考：
    https://github.com/Pryaxis/TShock

AI 不得凭记忆编写 TShock API 调用。涉及 TShock 基类、Hook 注册与注销、
配置读写、指令注册时，必须以官方源码中的实际方法签名为准。

1.2 优先使用 LazyAPI 作为前置库
--------------------------------------------------
本仓库多数插件依赖 LazyAPI，它简化了指令注册、权限校验、配置生成和
多语言处理。新插件应优先基于 LazyAPI 编写。

使用 LazyAPI 前，AI 必须先阅读 LazyAPI 的文档与源码，确认以下用法：
  - 指令类添加 [Command("指令名")]，LazyAPI 在插件实例化阶段自动注册。
  - 指令方法必须是 public static，第一个参数必须是 CommandArgs。
  - 子命令由公开静态方法自动生成，方法名即子命令名。
  - 用 [Alias("别名")] 给子命令起别名。
  - 用 [Main] 标记主方法，取消子命令行为。
  - 用 [Permissions("权限名")] 声明权限，无需手动 HasPermission 判断。
  - 用 [RealPlayer] 禁止控制台或机器人执行。
  - 用 [Flexible] 处理参数数量不固定的场景（如翻页）。
  - 参数类型支持 int、long、TSPlayer、bool、string、UserAccount、
    DateTime 等，LazyAPI 自动从 args.Parameters 转换。

不了解 Attribute 行为时，不得盲目生成 LazyAPI 指令代码。

1.3 先阅读现有插件作为结构参考
--------------------------------------------------
开发新插件前，至少阅读本仓库一个结构清晰的插件，重点观察：
  - Initialize() 的初始化顺序；
  - 指令的注册方式（LazyAPI Attribute 或 Commands.ChatCommands.Add）；
  - Hook 的注册与注销成对出现；
  - 配置的加载与重读；
  - Dispose(bool disposing) 的完整清理。

推荐参考 src/Platform 插件。它在 Initialize 中同时注册了
On.OTAPI.Hooks.MessageBuffer.InvokeGetData、ServerApi.Hooks.NetGreetPlayer、
指令和 PlayerHooks.PlayerChat，并在 Dispose 中逐一注销。
新插件的清理完整度不得低于该示例。


# 二、MonoMod 使用约束

MonoMod 是 TShock 服务端必须依赖的运行时库，用于 Hook 游戏方法。

禁止事项：
  - 禁止通过反射访问 MonoMod 的任何类型、方法或字段。
  - 禁止使用 Type.GetType、MethodInfo.Invoke、Delegate.CreateDelegate
    等反射手段间接操作 MonoMod。

原因：反射绕过编译期检查，运行时异常难以排查，且跨 TShock 版本极不稳定。
所有 MonoMod 相关 Hook 必须通过 OTAPI 提供的强类型 API 完成。


# 三、Terraria 方法访问约束

TShock 插件开发中，所有关于 Terraria 的公开方法、属性、字段，
都必须以强类型方式直接访问和调用。

禁止事项：
  - 禁止通过反射调用 Terraria 的方法。
  - 禁止通过反射读写 Terraria 的字段或属性。

TShock 和 OTAPI 已为插件开发者提供完整的公开访问面。反射会在游戏更新、
TShock 升级时大面积崩溃。


# 四、Terraria 游戏方法 Hook 规范

OTAPI 为 Terraria 的几乎所有方法提供了以 On. 开头的 Hook。
订阅 Terraria 游戏方法的 Hook 时，必须使用以下形式：
  - On.OTAPI.Hooks.*
  - On.Terraria.*

不得使用其他间接方式订阅 Terraria 游戏方法 Hook。

示例（参考 src/Platform）：
  Initialize 中：
```csharp
      On.OTAPI.Hooks.MessageBuffer.InvokeGetData += OnGetData;
```
  Dispose 中：
```csharp
      On.OTAPI.Hooks.MessageBuffer.InvokeGetData -= OnGetData;
```

注册与注销必须成对出现，不得只注册不注销。


# 五、多语言（I18n）规范

本仓库使用 src/Shared/I18n.cs 进行多语言适配。
所有面向用户的字符串都必须用 GetString() 包裹，禁止硬编码直接输出。

覆盖范围包括但不限于：
  - 插件 Description；
  - 指令反馈、成功/失败提示；
  - 错误消息；
  - 控制台输出；
  - 配置项说明文字。

正确示例：
    args.Player.SendErrorMessage(GetString("目标玩家不在线!"));

错误示例：
    args.Player.SendErrorMessage("目标玩家不在线!");

带变量的字符串同样要包裹：
    args.Player.SendInfoMessage(GetString($"玩家 `{player.Name}` 的设备是: {platform}"));

依赖 LazyAPI 的插件，LazyAPI 自身提供多语言配置生成支持，
但运行时输出字符串仍必须由 GetString 包裹。


# 六、配置文件规范

6.1 文件命名
--------------------------------------------------
  - 禁止使用中文名称作为配置文件名。
  - 禁止将配置命名为 xxxConfig.json。
  - 配置文件名必须与插件标识名一致。

正确：插件 AutoFish 的配置文件为 AutoFish.json。
错误：自动钓鱼配置.json、AutoFishConfig.json。

6.2 配置重读
--------------------------------------------------
配置文件必须支持重读，且必须使用 TShock 自带的配置重读事件
GeneralHooks.ReloadEvent，不得自行编写重读指令。

标准写法：
```csharp
    public override void Initialize()
    {
        LoadConfig();
        GeneralHooks.ReloadEvent += OnReload;
    }

    private void OnReload(ReloadEventArgs args)
    {
        LoadConfig();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            GeneralHooks.ReloadEvent -= OnReload;
        }
        base.Dispose(disposing);
    }
```
参考 src/HouseRegion：Initialize 中使用
GeneralHooks.ReloadEvent += (_) => RC();
注销时必须取消订阅该事件。


# 七、代码质量与结构

7.1 注释
--------------------------------------------------
禁止写冗余注释。注释只允许出现在以下情况：
  - 解释非显而易见的业务约束或边界条件；
  - 说明 Hook 参数含义或生命周期依赖；
  - 标注必须按特定顺序执行的步骤。

禁止出现“这是一个方法”“返回结果”这类无信息量注释。

7.2 函数粒度
--------------------------------------------------
禁止编写超大函数。单个方法只承担一个明确职责。
方法超过约 40 到 50 行时，必须按职责拆分。

7.3 类职责与文件组织
--------------------------------------------------
  - 函数与类职责分明。
  - 禁止在一个类中出现无关方法。
  - 禁止在一个 .cs 文件中堆放多个不相关的类。
  - 尽量保持一个类一个 .cs 文件。
  - 插件入口类、配置类、指令处理类、事件处理类应分文件存放。

7.4 线程与锁
--------------------------------------------------
Terraria 与 TShock 是单线程模型，通常不存在抢占线程问题。
因此尽量不使用 lock。只有在确有外部线程（如 IO 完成回调）访问共享状态、
必须同步时才使用 lock，并且必须注释说明原因。

7.5 多线程
--------------------------------------------------
尽量避免使用多线程代码。
仅在存在真实 IO 阻塞（网络请求、磁盘文件访问）且会阻塞主线程时，
才使用异步或后台线程。
纯 CPU 计算、游戏逻辑、内存数据读写不得引入多线程。

7.6 状态机与异常处理
--------------------------------------------------
  - 尽量避免使用复杂的状态机。单一功能如需状态标识，使用简单枚举配合
    switch 即可；不得为普通业务流程引入多层状态流转、状态迁移表或
    独立状态机框架。
  - 尽量少写 try 块。只在确实可能抛出异常且需要处理的边界使用 try，
    例如外部 IO、网络请求、用户输入解析、第三方库调用。
  - 禁止用 try/catch 吞掉异常、包裹大段业务逻辑，
    或用 try/catch 代替正常的条件判断。
  - 捕获异常时，至少要记录日志或给出可读的错误提示，不得空 catch。


# 八、插件卸载必须完善

Dispose(bool disposing) 中必须清理本插件注册的所有资源，缺一不可：
  - 注销所有 ServerApi.Hooks.*；
  - 注销所有 On.OTAPI.Hooks.* 或 On.Terraria.*；
  - 移除本插件添加的所有指令；
  - 取消订阅 GeneralHooks.ReloadEvent 及其他 TShock 事件；
  - 注销 PlayerHooks 等 TShock Hook。

推荐用程序集过滤移除指令，避免逐个硬编码：
```csharp
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            var asm = Assembly.GetExecutingAssembly();
            Commands.ChatCommands.RemoveAll(c =>
                c.CommandDelegate.Method?.DeclaringType?.Assembly == asm);

            GeneralHooks.ReloadEvent -= OnReload;

            ServerApi.Hooks.NetGreetPlayer.Deregister(this, OnGreet);
            On.OTAPI.Hooks.MessageBuffer.InvokeGetData -= OnGetData;
        }
        base.Dispose(disposing);
    }
```
未在 Dispose 中注销的 Hook 会在插件卸载后继续持有引用，
导致内存泄漏或热重载时重复触发。


# 九、本地测试要求

9.1 测试环境基准
--------------------------------------------------
测试结果必须以 TShock 官方支持的环境为准，包括但不限于：
  - Windows x64；
  - Linux x64；
  - 其他 TShock 官方发布并明确支持的平台。

不得以 arm64 处理器环境（含 Windows on ARM、Linux arm64、
Apple Silicon 上的虚拟机等）作为测试结果依据。

原因：MonoMod 在 arm64 环境下存在已知的运行时兼容问题，
这类问题不属于插件代码缺陷，无法通过修改插件代码解决。

9.2 arm64 问题的处理原则
--------------------------------------------------
若在 arm64 环境中出现由 MonoMod 运行时不支持导致的问题：
  - 不得将其判定为插件缺陷；
  - 不得为此做无意义的修复，包括但不限于：改用反射绕过 Hook、
    添加平台判断特判、降级或替换 Hook 方式、引入非官方补丁；
  - 不得为了“让代码在 arm64 上跑通”而削弱功能、删改逻辑或改变实现方式；
  - 应记录该现象，并以 x64 等 TShock 支持环境下的测试结果作为最终依据。

9.3 测试验收项
--------------------------------------------------
在 TShock 支持的平台上完成以下验证，全部通过后方可提交：
  - 插件能正常初始化，无异常日志；
  - 指令注册成功，权限与参数匹配符合预期；
  - Hook 触发的行为正确；
  - 执行 TShock 重读配置后，插件配置正确刷新；
  - 卸载插件后指令消失、Hook 不再触发、无残留异常；
  - 多语言字符串在中文与英文环境下显示正常。

未经过本地测试的代码不得上传。测试结论必须来自 9.1 规定的环境。


# 十、文档与 manifest 要求

10.1 README 中英文双版本
--------------------------------------------------
每个插件至少提供两个 README 文件：
  - README.md（中文）
  - README.en-US.md（英文）

内容应包含：插件功能说明、指令与权限、配置项说明、依赖项。
命名方式可参考 src/Platform 的 README 文件。

10.2 manifest.json
--------------------------------------------------
每个插件根目录必须提供 manifest.json。
该文件用于声明插件多语言说明，并供仓库工作流生成主页 README。

本仓库 manifest 结构以 README 文件名为键，值为包含 Description 的对象，
示例：
    {
      "README.en-US": {
        "Description": "Determine player device"
      },
      "README.es-ES": {
        "Description": "Determina el dispositivo del jugador"
      },
      "README": {
        "Description": "判断玩家设备"
      }
    }

插件依赖也必须在此文件中如实声明。
若插件依赖 LazyAPI，必须在 manifest 中体现对 LazyAPI 的依赖关系，
使 AutoPluginManager 或安装流程能正确解析前置库。

禁止修改仓库主页 README。
主页 README 由工作流根据各插件的 manifest.json 生成。


# 十一、硬性规定汇总（红线）

以下条款为红线，违反任一条即视为不合格：

1. 开发插件前必须拉取并参考 TShock 官方仓库代码。
2. 禁止通过反射访问 MonoMod 的任何类型、方法或字段。
3. 禁止通过反射调用 Terraria 的公开方法或成员。
4. Terraria 游戏方法 Hook 必须使用 On. 开头的 OTAPI Hook。
5. 所有面向用户的字符串必须用 GetString() 包裹。
6. 配置文件名禁止使用中文，禁止以 xxxConfig.json 结尾；
   配置重读必须使用 GeneralHooks.ReloadEvent，不得自写重读指令。
7. 插件 Dispose 必须完整注销所有 Hook、指令和事件订阅。
8. 禁止冗余注释，禁止超大函数，禁止一个类中出现无关方法，
   尽量一个类一个 .cs 文件。
9. 尽量避免多线程和 lock，仅在确有 IO 阻塞时例外。
10. 必须提供中文和英文 README，必须提供 manifest.json，
    禁止修改主页 README。
11. 必须在本地环境测试通过后才能上传。
12. 测试结果必须以 TShock 官方支持的环境（如 Windows x64、Linux x64）
    为准，不得以 arm64 处理器环境作为依据；不得因 MonoMod 在 arm64
    下不支持而做无意义修复（如改反射、加平台特判、替换 Hook 方式等）。
    遇到此类现象应记录，并以支持环境下的测试结果调整代码。
13. 尽量避免使用复杂状态机，尽量少写 try 块；
    禁止用 try/catch 吞异常或包裹大段业务逻辑。