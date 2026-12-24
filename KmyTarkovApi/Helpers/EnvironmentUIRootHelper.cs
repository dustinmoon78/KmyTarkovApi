using System;
using EFT.UI;
using KmyTarkovReflection;

// ReSharper disable MemberCanBePrivate.Global

namespace KmyTarkovApi.Helpers
{
    public class EnvironmentUIRootHelper
    {
        private static readonly Lazy<EnvironmentUIRootHelper> Lazy =
            new Lazy<EnvironmentUIRootHelper>(() => new EnvironmentUIRootHelper());

        public static EnvironmentUIRootHelper Instance => Lazy.Value;

        public EnvironmentUIRoot EnvironmentUIRoot { get; private set; }

        /// <summary>
        ///     Init Action
        /// </summary>
        public readonly RefHelper.HookRef Init;

        /// <summary>
        ///     Init Action of the environments with a video background, they don't call <see cref="Init" />
        /// </summary>
        public readonly RefHelper.HookRef VideoInit;

        private EnvironmentUIRootHelper()
        {
            Init = RefHelper.HookRef.Create(typeof(EnvironmentUIRoot), "Init");
            VideoInit = RefHelper.HookRef.Create(typeof(VideoEnvironmentUIRoot), "Init");
        }

        [EFTHelperHook]
        private void Hook()
        {
            Init.Add(this, nameof(OnInit));
            VideoInit.Add(this, nameof(OnInit));
        }

        private static void OnInit(EnvironmentUIRoot __instance)
        {
            Instance.EnvironmentUIRoot = __instance;
        }
    }
}
