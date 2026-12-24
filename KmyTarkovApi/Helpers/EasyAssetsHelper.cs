using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Diz.DependencyManager;
using Diz.Resources;
using EFT;
using KmyTarkovReflection;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using CancellationToken = Il2CppSystem.Threading.CancellationToken;
using Object = UnityEngine.Object;

// ReSharper disable UnusedMember.Global

namespace KmyTarkovApi.Helpers
{
    public class EasyAssetsHelper
    {
        private static readonly Lazy<EasyAssetsHelper> Lazy =
            new Lazy<EasyAssetsHelper>(() => new EasyAssetsHelper());

        public static EasyAssetsHelper Instance => Lazy.Value;

        public static EasyAssetsExtensionData EasyAssetsExtensionHelper => EasyAssetsExtensionData.Instance;

        public EasyAssets EasyAssets { get; private set; }

        /// <summary>
        ///     Init Action
        /// </summary>
        public readonly RefHelper.HookRef Create;

        private EasyAssetsHelper()
        {
            var easyAssetsType = typeof(EasyAssets);

            Create = RefHelper.HookRef.Create(easyAssetsType, "Create");
        }

        [EFTHelperHook]
        private void Hook()
        {
            Create.Add(this, nameof(OnCreate));
        }

        private static void OnCreate(Il2CppSystem.Threading.Tasks.Task<EasyAssets> __result)
        {
            HookTask.Then(__result, easyAssets => Instance.EasyAssets = easyAssets);
        }

        public class EasyAssetsExtensionData
        {
            private static readonly Lazy<EasyAssetsExtensionData> Lazy =
                new Lazy<EasyAssetsExtensionData>(() => new EasyAssetsExtensionData());

            public static EasyAssetsExtensionData Instance => Lazy.Value;

            private EasyAssetsExtensionData()
            {
            }

            public DependencyGraph<IEasyBundle>.Token Retain(EasyAssets easyAssets, IEnumerable<string> keys,
                Il2CppSystem.IProgress<float> progress = null, CancellationToken ct = null)
            {
                return EasyAssetsExtensions.Retain(easyAssets,
                    keys.ToIl2CppList().Cast<Il2CppSystem.Collections.Generic.IEnumerable<string>>(), progress,
                    ct ?? CancellationToken.None);
            }

            public Task LoadBundles(DependencyGraph<IEasyBundle>.Token bundles)
            {
                return EasyAssetsExtensions.LoadBundles(bundles).AsManaged();
            }

            public GameObject GetAsset(EasyAssets easyAssets, ResourceKey key)
            {
                return GetAsset(easyAssets, key.path, key.rcid);
            }

            public GameObject GetAsset(EasyAssets easyAssets, string key, string assetName = null)
            {
                return EasyAssetsExtensions.GetAsset<GameObject>(easyAssets, key, assetName);
            }

            public Func<EasyAssets, string, string, T> GetAssetDelegate<T>() where T : Object
            {
                return (easyAssets, key, assetName) => EasyAssetsExtensions.GetAsset<T>(easyAssets, key, assetName);
            }
        }
    }
}
