using REPX.Helpers;
using System.Reflection;
using UnityEngine;

namespace REPX;

public static class Loader
{
    private static CheatGUI? cheatGUI;
    private static readonly string[] EmbeddedDependencies =
    {
        "0Harmony.dll",
        "MonoMod.RuntimeDetour.dll",
        "MonoMod.Utils.dll",
        "Mono.Cecil.dll"
    };

    public static void Load()
    {
        Log.Clear();
        AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbeddedAssembly;
        SetupMenu();
        MonoHelper.Init();
        Log.LogInfo("Injection successful!");
    }

    private static void SetupMenu()
    {
        var obj = new GameObject("REPXLoader");
        cheatGUI = obj.AddComponent<CheatGUI>();
        UnityEngine.Object.DontDestroyOnLoad(cheatGUI);
    }

    public static void Unload()
    {
        if (cheatGUI != null)
        {
            UnityEngine.Object.DestroyImmediate(cheatGUI.gameObject);
        }
        MonoHelper.Dispose();
        PurgeAssembly();
        AppDomain.CurrentDomain.AssemblyResolve -= ResolveEmbeddedAssembly;
    }

    public static void PurgeAssembly()
    {
        var assembly = typeof(Loader).Assembly;

        foreach (var type in assembly.GetTypes())
        {
            foreach (var field in type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
            {
                if (!field.IsInitOnly && field.FieldType.IsClass)
                {
                    try
                    {
                        field.SetValue(null, null);
                    }
                    catch { }
                }
            }
        }
    }

    private static Assembly? ResolveEmbeddedAssembly(object sender, ResolveEventArgs args)
    {
        var assemblyName = new AssemblyName(args.Name);

        foreach (var dep in EmbeddedDependencies)
        {
            if (assemblyName.Name == Path.GetFileNameWithoutExtension(dep))
            {
                string resourceName = $"REPX.Resources.{dep}";
                using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);

                if (stream == null)
                {
                    Log.LogError($"Failed to find embedded resource: {resourceName}");
                    return null;
                }

                try
                {
                    byte[] buffer = new byte[stream.Length];
                    stream.Read(buffer, 0, buffer.Length);
                    return Assembly.Load(buffer);
                }
                catch (Exception ex)
                {
                    Log.LogError($"Failed to load assembly {resourceName}: {ex}");
                    return null;
                }
            }
        }

        return null;
    }
}