using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;

namespace BasicOverlayMod
{
    public static class Main
    {
        private static object? bridge;
        private static Type? bridgeType;
        private static bool enabled;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            ModDependencyResolver.Install(modEntry.Path);

            Assembly sdkAssembly = Assembly.LoadFrom(Path.Combine(modEntry.Path, "ADOFAIWebBridge.dll"));
            Type optionsType = sdkAssembly.GetType("ADOFAIWebBridge.WebBridgeOptions", true);
            Type modeType = sdkAssembly.GetType("ADOFAIWebBridge.BridgeMode", true);
            bridgeType = sdkAssembly.GetType("ADOFAIWebBridge.WebBridge", true);

            object options = Activator.CreateInstance(optionsType);
            Set(options, "ModId", "com.lk130.basic-overlay-mod");
            Set(options, "DisplayName", "Basic Overlay Mod");
            Set(options, "WebRoot", Path.Combine(modEntry.Path, "webui", "dist"));
            Set(options, "PreferredPort", 39800);
            Set(options, "DevServerUrl", "http://127.0.0.1:5173/");
            Set(options, "Mode", Enum.Parse(modeType, "Production"));
            Set(options, "OpenKey", "F8");
            Set(options, "UseSteamOverlay", true);
            Set(options, "RequireToken", true);

            bridge = bridgeType
                .GetMethod("ForUMM", BindingFlags.Public | BindingFlags.Static)
                .Invoke(null, new[] { modEntry, options });

            RegisterCommand("bridge.getInfo", parameters => DemoCommands.GetBridgeInfo(bridge));
            RegisterCommand("game.getStatus", parameters => DemoCommands.GetGameStatus());
            RegisterCommand("demo.echo", DemoCommands.Echo);
            RegisterCommand("demo.emit", parameters =>
            {
                InvokeBridge("Emit", "demo.message", new
                {
                    text = "Hello from C#",
                    time = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                });

                return new { ok = true };
            });
            InvokeBridge("Start");
            modEntry.Logger.Log($"Bridge mode: {GetOptionValue("Mode")}");
            modEntry.Logger.Log($"Bridge web root: {GetOptionValue("WebRoot")}");
            modEntry.Logger.Log($"Bridge port: {GetBridgeValue("Port")}");

            modEntry.OnToggle = OnToggle;
            modEntry.OnUpdate = OnUpdate;
            modEntry.OnGUI = OnGUI;

            modEntry.Logger.Log("Basic Overlay Mod loaded.");
            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            enabled = value;
            return true;
        }

        private static void OnUpdate(UnityModManager.ModEntry modEntry, float dt)
        {
            if (!enabled || bridge == null)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.F8))
            {
                InvokeBridge("OpenSteamOverlay");
            }
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.Label("ADOFAIWebBridge 示例模组");
            GUILayout.Label("按 F8 在 Steam 叠加层打开 WebUI。");

            if (bridge == null)
            {
                GUILayout.Label("Bridge 未启动。");
                return;
            }

            GUILayout.Label($"模式：{GetOptionValue("Mode")}");
            GUILayout.Label($"端口：{GetBridgeValue("Port")}");

            if (GUILayout.Button("打开 WebUI", GUILayout.Width(160)))
            {
                InvokeBridge("OpenSteamOverlay");
            }
        }

        private static void Set(object target, string property, object value)
        {
            target.GetType().GetProperty(property)?.SetValue(target, value);
        }

        private static object? InvokeBridge(string method, params object[] args)
        {
            if (bridge == null || bridgeType == null)
            {
                return null;
            }

            foreach (MethodInfo candidate in bridgeType.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                ParameterInfo[] parameters = candidate.GetParameters();
                if (candidate.Name == method &&
                    parameters.Length == args.Length &&
                    ParametersMatch(parameters, args))
                {
                    return candidate.Invoke(bridge, args);
                }
            }

            throw new MissingMethodException(bridgeType.FullName, method);
        }

        private static void RegisterCommand(string name, Func<Newtonsoft.Json.Linq.JToken?, object> handler)
        {
            if (bridge == null || bridgeType == null)
            {
                return;
            }

            foreach (MethodInfo candidate in bridgeType.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                ParameterInfo[] parameters = candidate.GetParameters();
                if (candidate.Name == "RegisterCommand" &&
                    parameters.Length == 2 &&
                    parameters[0].ParameterType == typeof(string) &&
                    parameters[1].ParameterType == typeof(Func<Newtonsoft.Json.Linq.JToken, object>))
                {
                    candidate.Invoke(bridge, new object[] { name, handler });
                    return;
                }
            }

            throw new MissingMethodException(bridgeType.FullName, "RegisterCommand");
        }

        private static bool ParametersMatch(ParameterInfo[] parameters, object[] args)
        {
            for (int i = 0; i < parameters.Length; i++)
            {
                if (args[i] == null)
                {
                    if (parameters[i].ParameterType.IsValueType)
                    {
                        return false;
                    }

                    continue;
                }

                if (!parameters[i].ParameterType.IsInstanceOfType(args[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static object? GetBridgeValue(string property)
        {
            return bridge?.GetType().GetProperty(property)?.GetValue(bridge);
        }

        private static object? GetOptionValue(string property)
        {
            object? options = GetBridgeValue("Options");
            return options?.GetType().GetProperty(property)?.GetValue(options);
        }
    }
}
