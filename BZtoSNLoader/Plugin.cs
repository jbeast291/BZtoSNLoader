using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using LzmaNet;
using Nautilus.Handlers;
using ProtoBuf;

namespace BZtoSNLoader;


[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", "1.0.0.57")]
internal sealed class Plugin : BaseUnityPlugin
{
    internal new static ManualLogSource Logger { get; private set; }
    internal new static ConfigFile Config { get; private set; }
    internal static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

    private void Awake()
    {
        Logger = base.Logger;
        Config = base.Config;
        LoadAllEmbeddedDlls();
        Assembly.GetTypes();
        BZGameData.InitDependencyData();
        BZLocalizationLoader.Register();
        Harmony.CreateAndPatchAll(Assembly, MyPluginInfo.PLUGIN_GUID);
        ConsoleCommandsHandler.RegisterConsoleCommands(typeof(AudioCommands));
        ConsoleCommandsHandler.RegisterConsoleCommands(typeof(AssetCommands));
        ConsoleCommandsHandler.RegisterConsoleCommands(typeof(GenerateLookupCachesCommand));

        BZAudioLoader.Register();
        Logger.LogInfo("Finished Loading!");
        AppDomain.CurrentDomain.AssemblyLoad += ScanAllAssemblies;
        ScanAllAssemblies(null, null);
    }
    
    private void ScanAllAssemblies(object sender, AssemblyLoadEventArgs args)
    {
        var assemblies = args?.LoadedAssembly != null
            ? new[] { args.LoadedAssembly }
            : AppDomain.CurrentDomain.GetAssemblies();

        foreach (var assembly in assemblies.Where(a => a != null))
        {
            try
            {
                Logger.LogInfo($"[OK] {assembly.GetName().Name}: {assembly.GetTypes().Length} types");
            }
            catch (ReflectionTypeLoadException ex)
            {
                var loadedCount = ex.Types?.Count(t => t != null) ?? 0;
                Logger.LogWarning($"[PARTIAL] {assembly.GetName().Name}: {loadedCount} types loaded");

                if (ex.LoaderExceptions == null) continue;
                foreach (var loaderEx in ex.LoaderExceptions.Where(e => e != null))
                {
                    Logger.LogError($"  LoaderException: {loaderEx.GetType().Name}: {loaderEx.Message}");
                }
            }
        }
    }

    private static void LoadAllEmbeddedDlls()
    {
        string[] names = Assembly.GetManifestResourceNames();
        foreach (string resourceName in names)
        {
            if (!resourceName.EndsWith(".dll")) continue;
            using Stream stream = Assembly.GetManifestResourceStream(resourceName);
            using BinaryReader br = new(stream!);
            byte[] bytes = br.ReadBytes((int)stream.Length);
            Assembly.Load(bytes);
            Logger.LogInfo("Loaded Resource Assembly: " + resourceName);
        }
    }

    internal static T DeserializeFromCompressedResource<T>(string assetName)
    {
        using Stream stream = Assembly.GetManifestResourceStream($"BZtoSNLoader.Resources.{assetName}");
        if (stream == null) throw new FileNotFoundException($"Embedded resource '{assetName}' not found!");
        using XzDecompressStream fmodCompressedStream = new(stream);
        return Serializer.Deserialize<T>(fmodCompressedStream);
    }
    
    /// <remarks>The caller owns the stream</remarks>
    internal static Stream DecompressFromResource(string assetName)
    {
        using Stream stream = Assembly.GetManifestResourceStream($"BZtoSNLoader.Resources.{assetName}");
        if (stream == null) throw new FileNotFoundException($"Embedded resource '{assetName}' not found!");
        using XzDecompressStream xzStream = new(stream);
        MemoryStream bufferStream = new();
        xzStream.CopyTo(bufferStream);
        bufferStream.Position = 0;
        return bufferStream;
    }

    internal static void SerializeNextToPlugin<T>(string fileName, T data)
    {
        using FileStream exportStream = File.Create(GetFilePathNextToPlugin(fileName));
        using XzCompressStream xzStream = new(exportStream, new() {
            Extreme = true,
            Preset = 9,
        });
        Serializer.Serialize(xzStream, data);
    }

    internal static string GetFilePathNextToPlugin(string assetName) 
        => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, assetName);
} 