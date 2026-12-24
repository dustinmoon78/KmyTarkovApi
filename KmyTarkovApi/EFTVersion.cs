using System;
using System.Collections.Generic;
using System.Diagnostics;
using BepInEx;
using BepInEx.Logging;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovApi
{
    public static class EFTVersion
    {
        private static readonly ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource(nameof(EFTVersion));

        public static readonly bool IsFika = EFTPlugins.FikaCore != null;

        /// <summary>
        ///     Current Game File Version
        /// </summary>
        public static readonly Version GameVersion;

        /// <summary>
        ///     Current SPT Version
        /// </summary>
        public static readonly Version SPTVersion;

        /// <summary>
        ///     Current Fika Version
        /// </summary>
        public static readonly Version FikaVersion;

        private static readonly Dictionary<string, Version> SaveVersions =
            new Dictionary<string, Version>();

        static EFTVersion()
        {
            var processModule = Process.GetCurrentProcess().MainModule;

            if (processModule == null)
            {
                throw new ArgumentNullException(nameof(processModule));
            }

            var exeInfo = processModule.FileVersionInfo;

            var gameVersion = new Version(exeInfo.FileMajorPart, exeInfo.FileMinorPart, exeInfo.FileBuildPart,
                exeInfo.FilePrivatePart);

            GameVersion = gameVersion;

            SPTVersion = GetSPTVersion();

            FikaVersion = GetFikaVersion();
        }

        public static Version Parse(string version)
        {
            if (SaveVersions.TryGetValue(version, out var saveVersion))
                return saveVersion;

            saveVersion = Version.Parse(version);

            SaveVersions.Add(version, saveVersion);

            return saveVersion;
        }

        private static Version GetSPTVersion()
        {
            if (EFTPlugins.SPTCore != null)
            {
                var version = MetadataHelper.GetMetadata(EFTPlugins.SPTCore).Version;

                return new Version(version.Major, version.Minor, version.Patch);
            }

            Logger.LogError("Can't get com.sptushonka.core plugin, please run on SPT 5.0");

            return Parse("0.0.0");
        }

        private static Version GetFikaVersion()
        {
            return EFTPlugins.FikaCore != null
                ? EFTPlugins.FikaCore.GetType().Assembly.GetName().Version
                : Parse("0.0.0.0");
        }

        /// <summary>
        ///     Game Version greater or equal Min Version and less Max Version
        /// </summary>
        /// <param name="minVersion"></param>
        /// <param name="maxVersion"></param>
        /// <returns></returns>
        public static bool GameVersionRange(string minVersion, string maxVersion)
        {
            return GameVersionRange(Parse(minVersion), Parse(maxVersion));
        }

        /// <summary>
        ///     Game Version greater or equal Min Version and less Max Version
        /// </summary>
        /// <param name="minVersion"></param>
        /// <param name="maxVersion"></param>
        /// <returns></returns>
        public static bool GameVersionRange(Version minVersion, Version maxVersion)
        {
            return VersionRange(GameVersion, minVersion, maxVersion);
        }

        /// <summary>
        ///     SPT Version greater or equal Min Version and less Max Version
        /// </summary>
        /// <param name="minVersion"></param>
        /// <param name="maxVersion"></param>
        /// <returns></returns>
        public static bool SPTVersionRange(string minVersion, string maxVersion)
        {
            return SPTVersionRange(Parse(minVersion), Parse(maxVersion));
        }

        /// <summary>
        ///     SPT Version greater or equal Min Version and less Max Version
        /// </summary>
        /// <param name="minVersion"></param>
        /// <param name="maxVersion"></param>
        /// <returns></returns>
        public static bool SPTVersionRange(Version minVersion, Version maxVersion)
        {
            return VersionRange(SPTVersion, minVersion, maxVersion);
        }

        /// <summary>
        ///     Target Version greater or equal Min Version and less Max Version
        /// </summary>
        /// <param name="targetVersion"></param>
        /// <param name="minVersion"></param>
        /// <param name="maxVersion"></param>
        /// <returns></returns>
        public static bool VersionRange(Version targetVersion, Version minVersion, Version maxVersion)
        {
            return targetVersion >= minVersion && targetVersion < maxVersion;
        }

        internal static void WriteVersionLog()
        {
            var baseVersion = $"GameVersion:{GameVersion} SPTVersion:{SPTVersion}";

            Logger.LogMessage(EFTPlugins.FikaCore != null ? $"{baseVersion} FikaVersion:{FikaVersion}" : baseVersion);
        }
    }
}