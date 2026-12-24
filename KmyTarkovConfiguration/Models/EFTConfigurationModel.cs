#if !UNITY_EDITOR

using System;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Logging;
using Il2CppInterop.Runtime;
using SPTushonka.Reflection.Il2Cpp;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using PluginInfo = BepInEx.PluginInfo;

// ReSharper disable MemberCanBePrivate.Global

namespace KmyTarkovConfiguration.Models
{
    internal class EFTConfigurationModel
    {
        public static EFTConfigurationModel Instance { get; private set; }

        private static readonly ManualLogSource Logger =
            BepInEx.Logging.Logger.CreateLogSource(nameof(EFTConfigurationModel));

        public ConfigurationModel[] Configurations;

        public readonly PrefabManager PrefabManager;

        public readonly string ModName;

        public readonly GameObject EFTConfigurationPublic = new GameObject("KmyTarkovConfigurationPublic");

        public readonly string ModPath;

        public readonly PluginInfo Info;

        public bool Unlock;

        public Action CreateUI;

        private EFTConfigurationModel(string modName, PluginInfo info)
        {
            Info = info;
            ModName = modName;
            //The bundles are next to the plugin, whatever the folder is called
            ModPath = Path.GetDirectoryName(info.Location);

            var canvas = EFTConfigurationPublic.AddComponent<Canvas>();
            EFTConfigurationPublic.AddComponent<CanvasScaler>();
            EFTConfigurationPublic.AddComponent<GraphicRaycaster>();

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 |
                                              AdditionalCanvasShaderChannels.Normal |
                                              AdditionalCanvasShaderChannels.Tangent;

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
            eventSystem.transform.SetParent(EFTConfigurationPublic.transform);

            Object.DontDestroyOnLoad(EFTConfigurationPublic);

            var assetBundle =
                AssetBundle.LoadFromFile(Path.Combine(ModPath, "bundles", "kmytarkovconfiguration.bundle"));
            if (assetBundle == null)
            {
                Logger.LogError($"{nameof(EFTConfigurationModel)}: Failed to load AssetBundle!");
            }
            else
            {
                PrefabManager = assetBundle.LoadAllAssets(Il2CppType.Of<PrefabManager>())
                    .Select(x => x.TryCast<PrefabManager>())
                    .First(x => x != null)
                    .KeepLoaded();

                // ReSharper disable once Unity.UnknownResource
                var font = Resources.Load<TMP_FontAsset>("ui/fonts/jovanny lemonad - bender normal sdf");

                foreach (var prefab in PrefabManager.AllGameObject)
                {
                    prefab.KeepLoaded();

                    foreach (var tmpText in prefab.GetComponentsInChildren<TMP_Text>(true))
                    {
                        tmpText.font = font;
                    }
                }

                assetBundle.Unload(false);
            }

            var settingsModel = SettingsModel.Instance;

            canvas.sortingOrder = settingsModel.KeySortingOrder.Value;
            settingsModel.KeySortingOrder.SettingChanged +=
                (value, value2) => canvas.sortingOrder = settingsModel.KeySortingOrder.Value;
        }

        // ReSharper disable once UnusedMethodReturnValue.Global
        public GameObject LoadConfiguration()
        {
            return Object.Instantiate(PrefabManager.eftConfiguration.Value, EFTConfigurationPublic.transform);
        }

        // ReSharper disable once UnusedMethodReturnValue.Global
        public static EFTConfigurationModel Create(string modName, PluginInfo info)
        {
            if (Instance != null)
                return Instance;

            return Instance = new EFTConfigurationModel(modName, info);
        }
    }
}

#endif
