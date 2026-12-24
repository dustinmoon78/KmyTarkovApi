#if !UNITY_EDITOR

using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using KmyTarkovConfiguration.Attributes;
using KmyTarkovConfiguration.Models;
using KmyTarkovConfiguration.Patches;
using SPTushonka.Reflection.Il2Cpp;

namespace KmyTarkovConfiguration
{
    [BepInPlugin(PluginGuid, "KmyTarkovConfiguration", "3.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/1215-kmy-tarkov-api")]
    public class KmyTarkovConfigurationPlugin : BasePlugin
    {
        private const string PluginGuid = "com.kmyuhkyuk.kmytarkovconfiguration";

        public override void Load()
        {
            BepInEx.Logging.Logger.Listeners.Add(new EFTDiskLogListener("FullLogOutput.log"));

            SettingsModel.Create(Config);

            //The bundle contains components of this assembly, Unity only finds them when they are registered before
            Il2CppInjection.RegisterAll(typeof(KmyTarkovConfigurationPlugin).Assembly, Log);

            new CursorPatch().Enable();

            //The window lists all plugins, so it has to wait until the last one is loaded
            IL2CPPChainloader.Instance.Finished += LoadConfiguration;
        }

        private void LoadConfiguration()
        {
            try
            {
                EFTConfigurationModel
                    .Create("KmyTarkovConfiguration", IL2CPPChainloader.Instance.Plugins[PluginGuid])
                    .LoadConfiguration();
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to load the configuration window: {ex}");
            }
        }
    }
}

#endif
