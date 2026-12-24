using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using KmyTarkovConfiguration.Attributes;
using KmyTarkovConfiguration.Helpers;
using KmyTarkovConfiguration.Models;
using UnityEngine;
using PluginInfo = BepInEx.PluginInfo;

namespace KmyTarkovConfiguration.Controllers
{
    public class EFTConfigurationController : MonoBehaviour
    {
        private static Dictionary<string, PluginInfo> PluginInfos => IL2CPPChainloader.Instance.Plugins;

        private static readonly FieldInfo[] EFTConfigurationPluginAttributesFields =
            typeof(EFTConfigurationPluginAttributes).GetFields();

        private static readonly ManualLogSource KmyTarkovConfigurationLogger =
            BepInEx.Logging.Logger.CreateLogSource("KmyTarkovConfiguration");

        public EFTConfigurationController(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            var eftConfigurationModel = EFTConfigurationModel.Instance;

            var configurationList = new List<ConfigurationModel>
                { GetCoreConfigurationData() };

            if (TryGetConfigurationData(eftConfigurationModel.Info, out var selfConfigurationData))
            {
                configurationList.Add(selfConfigurationData);
            }

            foreach (var pluginInfo in PluginInfos.Values)
            {
                var pluginVersion = pluginInfo.Metadata.Version;

                var fileVersion = FileVersionInfo.GetVersionInfo(pluginInfo.Location).FileVersion;

                var crc32 = Crc32CHelper.Compute(pluginInfo.Location).ToString("X");

                KmyTarkovConfigurationLogger.LogMessage(
                    $"{Path.GetFileNameWithoutExtension(pluginInfo.Location)} PluginVersion:{pluginVersion}{(!string.IsNullOrEmpty(fileVersion) ? $" FileVersion:{fileVersion}" : string.Empty)} CRC32:{crc32}");

                if (pluginInfo == eftConfigurationModel.Info)
                    continue;

                if (TryGetConfigurationData(pluginInfo, out var configurationData))
                {
                    configurationList.Add(configurationData);
                }
            }

            eftConfigurationModel.Configurations = configurationList.ToArray();

            eftConfigurationModel.CreateUI();
        }

        private static bool TryGetConfigurationData(PluginInfo pluginInfo, out ConfigurationModel configurationData)
        {
            configurationData = null;

            if (pluginInfo.Instance is not BasePlugin instance)
                return false;

            var configFile = instance.Config;

            if (configFile == null)
                return false;

            var metaData = pluginInfo.Metadata;

            var type = instance.GetType();

            var eftConfigurationPluginAttributes = new EFTConfigurationPluginAttributes(string.Empty);

            var hasAttributes = false;
            foreach (var attribute in type.GetCustomAttributes())
            {
                var attributeType = attribute.GetType();

                if (attributeType.Name != nameof(EFTConfigurationPluginAttributes))
                    continue;

                var eftConfigurationPluginExternalAttributesFieldInfos = attributeType.GetFields();

                foreach (var eftConfigurationPluginAttributesFieldInfo in
                         EFTConfigurationPluginAttributesFields)
                {
                    var eftConfigurationPluginExternalAttributesFieldInfo =
                        eftConfigurationPluginExternalAttributesFieldInfos.SingleOrDefault(x =>
                            x.Name == eftConfigurationPluginAttributesFieldInfo.Name && x.FieldType ==
                            eftConfigurationPluginAttributesFieldInfo.FieldType);

                    if (eftConfigurationPluginExternalAttributesFieldInfo == null)
                        continue;

                    eftConfigurationPluginAttributesFieldInfo.SetValue(eftConfigurationPluginAttributes,
                        eftConfigurationPluginExternalAttributesFieldInfo.GetValue(attribute));
                }

                hasAttributes = true;

                break;
            }

            if (!hasAttributes)
            {
                eftConfigurationPluginAttributes.ModURL =
                    FileVersionInfo.GetVersionInfo(pluginInfo.Location).CompanyName;
                eftConfigurationPluginAttributes.HidePlugin =
                    type.GetCustomAttributes<BrowsableAttribute>().Any(x => !x.Browsable);
            }

            LocalizedHelper.LanguageDictionary[metaData.Name] =
                GetLanguageDictionary(pluginInfo, eftConfigurationPluginAttributes.LocalizedPath);

            configurationData = new ConfigurationModel(configFile, metaData, eftConfigurationPluginAttributes);

            return true;
        }

        private static ConfigurationModel GetCoreConfigurationData()
        {
            var metaData = new BepInPlugin("BepInEx", "BepInEx", BepInEx.Paths.BepInExVersion.ToString());

            return new ConfigurationModel(ConfigFile.CoreConfig, metaData, new EFTConfigurationPluginAttributes(string.Empty),
                true);
        }

        private static Dictionary<string, Dictionary<string, string>> GetLanguageDictionary(PluginInfo pluginInfo,
            string localizedPath)
        {
            var localizedDictionary = new Dictionary<string, Dictionary<string, string>>();

            if (pluginInfo == null)
                return localizedDictionary;

            if (string.IsNullOrEmpty(localizedPath))
                return localizedDictionary;

            var assemblyDirectoryPath = Path.GetDirectoryName(pluginInfo.Location);

            if (string.IsNullOrEmpty(assemblyDirectoryPath))
                return localizedDictionary;

            var localizedDirectory = new DirectoryInfo(Path.Combine(assemblyDirectoryPath, localizedPath));

            if (!localizedDirectory.Exists)
                return localizedDictionary;

            foreach (var localized in localizedDirectory.EnumerateFiles("*.json"))
            {
                localizedDictionary.Add(Path.GetFileNameWithoutExtension(localized.Name),
                    JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(localized.FullName)));
            }

            return localizedDictionary;
        }
    }
}
