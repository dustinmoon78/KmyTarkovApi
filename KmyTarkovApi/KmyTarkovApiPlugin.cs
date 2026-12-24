using BepInEx;
using BepInEx.Unity.IL2CPP;
using KmyTarkovApi.Patches;

namespace KmyTarkovApi
{
    [BepInPlugin("com.kmyuhkyuk.kmytarkovapi", "KmyTarkovApi", "3.0.0")]
    [BepInDependency("com.kmyuhkyuk.kmytarkovreflection", ">=3.0.0")]
    //Only 5.0.x support
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    //BepInEx only lists plugins that are already loaded, so EFTPlugins needs these to load first
    [BepInDependency("com.sptushonka.custom", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.sptushonka.debugging", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.sptushonka.singleplayer", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
    public class KmyTarkovApiPlugin : BasePlugin
    {
        public override void Load()
        {
            EFTVersion.WriteVersionLog();

            //Init EFTHelpers Hooks
            EFTHelpers.InitHooks();

            //Player
            new GamePlayerOwnerPatchs().Enable();

            //GameWorld
            new TriggerWithIdPatchs().Enable();
        }
    }
}
