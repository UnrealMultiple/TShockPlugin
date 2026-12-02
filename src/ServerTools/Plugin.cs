using LazyAPI;
using System.Reflection;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace ServerTools;

[ApiVersion(2, 1)]
public partial class Plugin : LazyPlugin
{
    public override string Author => "少司命";

    public override string Description => GetString("服务器工具");

    public override string Name => Assembly.GetExecutingAssembly().GetName().Name!;

    public override Version Version => new Version(1, 3, 1, 2);

    public const string ReaderPath = "ReaderPlayers";

    public Plugin(Main game) : base(game)
    {
        if (!Directory.Exists(ReaderPath))
        {
            Directory.CreateDirectory(ReaderPath);
        }
    }

    private bool usingDetours;

    public override void Initialize()
    {
        try
        {
            ModifyClientDetect.Initialize();
        }
        catch (Exception ex) when (ex is DllNotFoundException or BadImageFormatException or EntryPointNotFoundException)
        {
            // 检测库只提供x86-64版本
            TShock.Log.ConsoleWarn(GetString("[ServerTools] 修改客户端检测库无法在当前平台加载，已停用该功能。"));
        }
        CommandPlaceholderHandle.Register();
        ServerApi.Hooks.GamePostInitialize.Register(this, this.PostInitialize);
        ServerApi.Hooks.ServerJoin.Register(this, this.OnJoin);
        ServerApi.Hooks.GameInitialize.Register(this, this.OnInitialize);
        ServerApi.Hooks.NetGreetPlayer.Register(this, this.OnGreetPlayer);
        ServerApi.Hooks.GameUpdate.Register(this, this.OnUpdate);
        ServerApi.Hooks.NetGetData.Register(this, this.GetData);
        ServerApi.Hooks.NetGreetPlayer.Register(this, this.OnGreet);
        ServerApi.Hooks.ServerLeave.Register(this, this.OnLeave);
        ServerApi.Hooks.NpcStrike.Register(this, OnStrike);
        ServerApi.Hooks.NpcAIUpdate.Register(this, OnNPCUpdate);
        GetDataHandlers.NewProjectile.Register(this.NewProj);
        GetDataHandlers.ItemDrop.Register(this.OnItemDrop);
        GetDataHandlers.KillMe.Register(this.KillMe);
        GetDataHandlers.PlayerSpawn.Register(this.OnPlayerSpawn);
        GetDataHandlers.PlayerUpdate.Register(this.OnUpdate);
        PlayerHooks.PlayerCommand += CommandPlaceholderHandle.Handle;
        OnTimer += this.OnUpdatePlayerOnline;
        try
        {
            On.Terraria.NPC.Spawner.GetSpawnRate += this.Spawner_GetSpawnRate;
            HookManager.Add(typeof(TSRestPlayer).GetConstructor([typeof(string), typeof(TShockAPI.Group)])!, RestPlayerCtor);
            HookManager.Add(typeof(Commands).GetMethod("ViewAccountInfo", BindingFlags.NonPublic | BindingFlags.Static)!, ViewAccountInfo);
            On.OTAPI.Hooks.MessageBuffer.InvokeGetData += this.MessageBuffer_InvokeGetData;
            IL.Terraria.MessageBuffer.GetData += this.MessageBuffer_GetData;
            IL.Terraria.Projectile.AI_067_FreakingPirates_HitIntention += this.Projectile_AI_067_FreakingPirates_HitIntention;
            this.usingDetours = true;
        }
        catch (NotImplementedException)
        {
            // MonoMod有些平台不支持运行时挂钩(例如Linux ARM64)：刷怪率、聊天长度限制等依赖钩子的功能停用，其余功能正常
            TShock.Log.ConsoleWarn(GetString("[ServerTools] 当前平台不支持MonoMod钩子，刷怪率、聊天长度限制等功能已停用。"));
        }
        HandleCommandLine(Environment.GetCommandLineArgs());
    }


    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CommandPlaceholderHandle.Deregister();
            HookManager.Clear();
            ServerApi.Hooks.GamePostInitialize.Deregister(this, this.PostInitialize);
            ServerApi.Hooks.ServerJoin.Deregister(this, this.OnJoin);
            ServerApi.Hooks.GameInitialize.Deregister(this, this.OnInitialize);
            ServerApi.Hooks.NetGreetPlayer.Deregister(this, this.OnGreetPlayer);
            ServerApi.Hooks.ServerLeave.Deregister(this, this.OnLeave);
            ServerApi.Hooks.GameUpdate.Deregister(this, this.OnUpdate);
            ServerApi.Hooks.NetGetData.Deregister(this, this.GetData);
            ServerApi.Hooks.NetGreetPlayer.Deregister(this, this.OnGreet);
            ServerApi.Hooks.ServerLeave.Deregister(this, this.OnLeave);
            ServerApi.Hooks.NpcStrike.Deregister(this, OnStrike);
            ServerApi.Hooks.NpcAIUpdate.Deregister(this, OnNPCUpdate);
            GetDataHandlers.NewProjectile.UnRegister(this.NewProj);
            GetDataHandlers.ItemDrop.UnRegister(this.OnItemDrop);
            GetDataHandlers.KillMe.UnRegister(this.KillMe);
            GetDataHandlers.PlayerSpawn.UnRegister(this.OnPlayerSpawn);
            GetDataHandlers.PlayerUpdate.UnRegister(this.OnUpdate);
            if (this.usingDetours)
            {
                On.OTAPI.Hooks.MessageBuffer.InvokeGetData -= this.MessageBuffer_InvokeGetData;
                On.Terraria.NPC.Spawner.GetSpawnRate -= this.Spawner_GetSpawnRate;
                IL.Terraria.MessageBuffer.GetData -= this.MessageBuffer_GetData;
                IL.Terraria.Projectile.AI_067_FreakingPirates_HitIntention -= this.Projectile_AI_067_FreakingPirates_HitIntention;
            }
            OnTimer -= this.OnUpdatePlayerOnline;
        }
        base.Dispose(disposing);
    }
}
