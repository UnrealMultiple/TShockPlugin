using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Terraria;
using TShockAPI;

namespace ServerTools;

public class ModifyClientDetect
{
    private const int PlayerSlots = 255;
    private const string SoResource = "ServerTools.Resources.detector.so";
    private const string DllResource = "ServerTools.Resources.detector.dll";
    private static readonly bool[] Pending = new bool[PlayerSlots];

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint InitDelegate(uint seed);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate uint DetectDelegate(byte* msg, nuint msgLen, uint slot);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint ResetDelegate(uint slot);

    private static IntPtr _library;
    private static DetectDelegate? _detect;
    private static ResetDelegate? _reset;

    public static bool Ready => _detect is not null;

    public static void Initialize()
    {
        if (Ready)
        {
            return;
        }

        var path = Environment.GetEnvironmentVariable("DETECTOR_LIB");
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            path = FindExternalLibrary();
        }

        path ??= OperatingSystem.IsWindows()
                ? ExtractNative(DllResource, ".dll")
                : ExtractNative(SoResource, ".so");

        _library = NativeLibrary.Load(path);
        var init = Marshal.GetDelegateForFunctionPointer<InitDelegate>(NativeLibrary.GetExport(_library, "init"));
        _detect = Marshal.GetDelegateForFunctionPointer<DetectDelegate>(NativeLibrary.GetExport(_library, "detect"));
        _reset = Marshal.GetDelegateForFunctionPointer<ResetDelegate>(NativeLibrary.GetExport(_library, "reset"));
        init((uint) Environment.TickCount64);
    }

    public static void Reset(int slot)
    {
        if (slot < 0 || slot >= PlayerSlots)
        {
            return;
        }

        _reset?.Invoke((uint)slot);
        Pending[slot] = false;
    }

    public static void OnJoin(int slot)
    {
        if (slot < 0 || slot >= PlayerSlots || !Pending[slot])
        {
            return;
        }

        Pending[slot] = false;
        var player = TShock.Players[slot];
        if (player is not null)
        {
            HandleHit(player);
        }
    }

    public static unsafe void CheckModify(MessageBuffer instance, int start, int length, int value)
    {
        if (_detect is null || (uint)instance.whoAmI >= PlayerSlots)
        {
            return;
        }

        var player = TShock.Players[instance.whoAmI];

        if (start < 2 || length <= 0 || start + length > instance.readBuffer.Length)
        {
            return;
        }

        var total = length + 2;
        uint result;
        fixed (byte* msg = &instance.readBuffer[start - 2])
        {
            result = _detect(msg, (nuint)total, (uint)instance.whoAmI);
        }

        if (result == 0)
        {
            return;
        }

        if (player is null)
        {
            Pending[instance.whoAmI] = true;
            TShock.Log.ConsoleWarn($"[ServerTools] detector hit for slot {instance.whoAmI}");
            return;
        }

        HandleHit(player);
    }

    private static void HandleHit(TSPlayer player)
    {
        TShock.Log.ConsoleWarn($"[警告]玩家 {player.Name} 使用修改后的客户端进入服务器！");
        if (Config.Instance.KickCheater)
        {
            player.Kick(Config.Instance.KickCheaterText);
        }
    }

    private static string? ExtractNative(string resourceName, string extension)
    {
        using var stream = typeof(ModifyClientDetect).Assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            return null;
        }

        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);

        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var directory = GetCacheDirectory();
        var path = Path.Combine(directory, $"detector-{hash[..16]}{extension}");

        if (!File.Exists(path) || new FileInfo(path).Length != bytes.Length)
        {
            var temporary = Path.Combine(directory, $"{Guid.NewGuid():N}{extension}");
            File.WriteAllBytes(temporary, bytes);
            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(temporary,
                    UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }

            File.Move(temporary, path, true);
        }

        return path;
    }

    private static string? FindExternalLibrary()
    {
        var names = OperatingSystem.IsWindows()
            ? new[] { "detector.dll" }
            : ["detector.so", "libdetector.so"];

        var directories = new List<string> { AppContext.BaseDirectory };

        var assemblyDir = Path.GetDirectoryName(typeof(ModifyClientDetect).Assembly.Location);
        if (!string.IsNullOrEmpty(assemblyDir))
        {
            directories.Add(assemblyDir);
            directories.Add(Path.Combine(assemblyDir, "ServerPlugins"));
        }

        directories.Add(Path.Combine(AppContext.BaseDirectory, "ServerPlugins"));

        foreach (var directory in directories)
        {
            foreach (var name in names)
            {
                var candidate = Path.Combine(directory, name);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    private static string GetCacheDirectory()
    {
        var configured = Environment.GetEnvironmentVariable("DETECTOR_CACHE");
        return !string.IsNullOrWhiteSpace(configured) && TryPrepare(configured) ? configured : Path.GetTempPath();
    }

    private static bool TryPrepare(string directory)
    {
        Directory.CreateDirectory(directory);
        var probe = Path.Combine(directory, Guid.NewGuid().ToString("N"));
        File.WriteAllBytes(probe, []);
        File.Delete(probe);
        return true;
    }
}
