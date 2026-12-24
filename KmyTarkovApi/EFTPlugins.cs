using System.IO;
using System.Reflection;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using KmyTarkovReflection;

// ReSharper disable NotAccessedField.Global

namespace KmyTarkovApi
{
    public static class EFTPlugins
    {
        private static readonly ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource(nameof(EFTPlugins));

        /// <summary>
        ///     com.sptushonka.core
        /// </summary>
        public static readonly BasePlugin SPTCore;

        /// <summary>
        ///     com.sptushonka.custom
        /// </summary>
        public static readonly BasePlugin SPTCustom;

        /// <summary>
        ///     com.sptushonka.debugging
        /// </summary>
        public static readonly BasePlugin SPTDebugging;

        /// <summary>
        ///     com.sptushonka.singleplayer
        /// </summary>
        public static readonly BasePlugin SPTSinglePlayer;

        /// <summary>
        ///     com.fika.core
        /// </summary>
        public static readonly BasePlugin FikaCore;

        /// <summary>
        ///     SPTushonka.Common.dll
        /// </summary>
        public static readonly Assembly SPTCommon;

        /// <summary>
        ///     SPTushonka.Reflection.dll
        /// </summary>
        public static readonly Assembly SPTReflection;

        static EFTPlugins()
        {
            if (!RefTool.TryGetPlugin("com.sptushonka.core", out SPTCore))
            {
                Logger.LogWarning("Can't get com.sptushonka.core plugin(SPTushonka.Core.dll)");
            }

            if (!RefTool.TryGetPlugin("com.sptushonka.custom", out SPTCustom))
            {
                Logger.LogWarning("Can't get com.sptushonka.custom plugin(SPTushonka.Custom.dll)");
            }

            if (!RefTool.TryGetPlugin("com.sptushonka.debugging", out SPTDebugging))
            {
                Logger.LogWarning("Can't get com.sptushonka.debugging plugin(SPTushonka.Debugging.dll)");
            }

            if (!RefTool.TryGetPlugin("com.sptushonka.singleplayer", out SPTSinglePlayer))
            {
                Logger.LogWarning("Can't get com.sptushonka.singleplayer plugin(SPTushonka.SinglePlayer.dll)");
            }

            RefTool.TryGetPlugin("com.fika.core", out FikaCore);

            if (!TryLoadAssembly("SPTushonka.Common", out SPTCommon))
            {
                Logger.LogWarning("Can't get SPTushonka.Common.dll");
            }

            if (!TryLoadAssembly("SPTushonka.Reflection", out SPTReflection))
            {
                Logger.LogWarning("Can't get SPTushonka.Reflection.dll");
            }
        }

        /// <summary>
        ///     .NET loads an assembly when something uses it for the first time, which may not have happened yet
        /// </summary>
        private static bool TryLoadAssembly(string name, out Assembly assembly)
        {
            if (RefTool.TryGetAssembly(name, out assembly))
                return true;

            try
            {
                assembly = Assembly.Load(name);
            }
            catch (IOException)
            {
                return false;
            }

            return assembly != null;
        }
    }
}
