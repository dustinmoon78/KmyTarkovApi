using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Helpers;
using KmyTarkovConfiguration.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Version = SemanticVersioning.Version;

namespace KmyTarkovConfiguration.Views
{
    public class EFTConfigurationView : MonoBehaviour
    {
        public EFTConfigurationView(IntPtr ptr) : base(ptr)
        {
        }

        private static readonly ManualLogSource Logger =
            BepInEx.Logging.Logger.CreateLogSource(nameof(EFTConfigurationView));

        private readonly Dictionary<PluginInfo, Config> _configuration = new Dictionary<PluginInfo, Config>();

        private KeyValuePair<PluginInfo, Config> _currentConfiguration;

        private string CurrentModName => _currentConfiguration.Key.modName;

        [Il2CppFieldName(nameof(pluginInfosRoot))] private Il2CppReferenceField<Transform> pluginInfosRoot;

        [Il2CppFieldName(nameof(configsRoot))] private Il2CppReferenceField<Transform> configsRoot;

        [Il2CppFieldName(nameof(modName))] private Il2CppReferenceField<TMP_Text> modName;

        [Il2CppFieldName(nameof(closeButton))] private Il2CppReferenceField<Button> closeButton;

        [Il2CppFieldName(nameof(pluginInfosToggleGroup))]
        private Il2CppReferenceField<ToggleGroup> pluginInfosToggleGroup;

        [Il2CppFieldName(nameof(scrollRect))] private Il2CppReferenceField<ScrollRect> scrollRect;

        [Il2CppFieldName(nameof(windowRoot))] private Il2CppReferenceField<Transform> windowRoot;

        [Il2CppFieldName(nameof(search))] private Il2CppReferenceField<TMP_InputField> search;

        [Il2CppFieldName(nameof(advancedName))] private Il2CppReferenceField<TMP_Text> advancedName;

        [Il2CppFieldName(nameof(advanced))] private Il2CppReferenceField<Toggle> advanced;

        [Il2CppFieldName(nameof(searchButton))] private Il2CppReferenceField<Button> searchButton;

        [Il2CppFieldName(nameof(description))] private Il2CppReferenceField<Description> description;

        private Transform _searchPanelTransform;

        private RectTransform _windowRect;

        internal static Action<string> EnableDescription;

        internal static Action DisableDescription;

        private bool State
        {
            get => windowRoot.Value.gameObject.activeSelf;
            set
            {
                if (State == value)
                    return;

                if (value)
                {
                    _windowRect.anchoredPosition = SettingsModel.Instance.KeyDefaultPosition.Value;

                    CheckPluginInfo(advanced.Value.isOn);
                }

                windowRoot.Value.gameObject.SetActive(value);
            }
        }

        internal static Action<PluginInfo> SwitchPluginInfo;

        private void Awake()
        {
            var settingsModel = SettingsModel.Instance;

            _windowRect = windowRoot.Value.GetComponent<RectTransform>();

            _searchPanelTransform = search.Value.transform.parent;

            search.Value.text = settingsModel.KeySearch.Value;
            advanced.Value.isOn = settingsModel.KeyAdvanced.Value;

            settingsModel.KeySearch.SettingChanged += (value1, value2) =>
                search.Value.text = settingsModel.KeySearch.Value;
            settingsModel.KeyAdvanced.SettingChanged += (value1, value2) =>
                advanced.Value.isOn = settingsModel.KeyAdvanced.Value;

            search.Value.onValueChanged.AddListener(value =>
            {
                settingsModel.KeySearch.Value = value;
                Filter(advanced.Value.isOn, value);
            });

            advanced.Value.onValueChanged.AddListener(value =>
            {
                settingsModel.KeyAdvanced.Value = value;
                Filter(value, search.Value.text);
            });

            searchButton.Value.onClick.AddListener(() =>
            {
                var searchPanel = _searchPanelTransform.gameObject;

                searchPanel.SetActive(!searchPanel.activeSelf);
            });

            closeButton.Value.onClick.AddListener(() => State = false);

            SwitchPluginInfo = SwitchConfiguration;

            EnableDescription = description.Value.Enable;
            DisableDescription = description.Value.Disable;

            LocalizedHelper.LanguageChange += UpdateLocalized;

            EFTConfigurationModel.Instance.CreateUI = CreateUI;
        }

        private void Update()
        {
            if (SettingsModel.Instance.KeyConfigurationShortcut.Value.IsDown())
            {
                State = !State;
            }
        }

        private void CreateUI()
        {
            var eftConfigurationModel = EFTConfigurationModel.Instance;

            foreach (var configuration in eftConfigurationModel.Configurations)
            {
                var pluginInfo = Instantiate(eftConfigurationModel.PrefabManager.pluginInfo.Value, pluginInfosRoot.Value)
                    .GetComponent<PluginInfo>();

                pluginInfo.isCore = configuration.IsCore;
                pluginInfo.modName = configuration.ModName;

                var modURL = configuration.ConfigurationPluginAttributes.ModURL;

                var hasURL = Uri.IsWellFormedUriString(modURL, UriKind.Absolute);

                pluginInfo.hasModURL = hasURL;
                pluginInfo.modURL = modURL;
                pluginInfo.toggleGroup = pluginInfosToggleGroup.Value;

                pluginInfo.Init(configuration.ModVersion);

                if (hasURL && modURL.StartsWith("https://hub.sp-tarkov.com/files/file"))
                {
                    BindWeb(modURL, pluginInfo.BindIcon, pluginInfo.BindURL, pluginInfo.BindDownloads,
                        pluginInfo.BindVersion);
                }

                var config = Instantiate(eftConfigurationModel.PrefabManager.config.Value, configsRoot.Value)
                    .GetComponent<Config>();

                config.Init(configuration);

                _configuration.Add(pluginInfo, config);
            }

            _currentConfiguration = _configuration.First(x => !x.Key.isCore);

            _currentConfiguration.Key.fistPluginInfo = true;

            _currentConfiguration.Value.State = true;

            UpdateLocalized();
        }

        [HideFromIl2Cpp]
        private static async void BindWeb(string modURL, Action<Sprite> bindIcon, Action<string> bindURL,
            Action<int> bindDownloads, Action<Version> bindVersion)
        {
            //Nobody can catch the exceptions of an async void method
            try
            {
                var doc = await CrawlerHelper.CreateHtmlDocument(modURL);

                if (doc == null)
                    return;

                var url = CrawlerHelper.GetModDownloadURL(doc);

                if (!string.IsNullOrEmpty(url))
                {
                    bindURL(url);
                }

                var downloadCount = CrawlerHelper.GetModDownloadCount(doc);

                if (downloadCount > -1)
                {
                    bindDownloads(downloadCount);
                }

                var version = CrawlerHelper.GetModVersion(doc);

                if (version != null)
                {
                    bindVersion(version);
                }

                var icon = await CrawlerHelper.GetModIcon(doc, modURL);

                if (icon != null)
                {
                    bindIcon(icon);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Can't read {modURL}: {ex.Message}");
            }
        }

        private void SwitchConfiguration(PluginInfo pluginInfo)
        {
            SwitchConfiguration(_configuration.Single(x => x.Key == pluginInfo), false);
        }

        [HideFromIl2Cpp]
        private void SwitchConfiguration(KeyValuePair<PluginInfo, Config> keyValuePair, bool changeIsOn)
        {
            scrollRect.Value.verticalNormalizedPosition = 1;

            _currentConfiguration.Value.State = false;

            _currentConfiguration = keyValuePair;

            if (changeIsOn)
            {
                keyValuePair.Key.IsOn = true;
            }

            keyValuePair.Value.State = true;

            keyValuePair.Value.Filter(advanced.Value.isOn, search.Value.text);

            UpdateLocalized();
        }

        private void UpdateLocalized()
        {
            var eftConfigurationModel = EFTConfigurationModel.Instance;

            modName.Value.text = LocalizedHelper.Localized(CurrentModName);

            search.Value.placeholder.Cast<TMP_Text>().text =
                LocalizedHelper.Localized(eftConfigurationModel.ModName, "EnterText");

            advancedName.Value.text = LocalizedHelper.Localized(eftConfigurationModel.ModName, "Advanced");
        }

        private void Filter(bool isAdvanced, string searchName)
        {
            CheckPluginInfo(isAdvanced);
            _currentConfiguration.Value.Filter(isAdvanced, searchName);
        }

        private void CheckPluginInfo(bool isAdvanced)
        {
            var eftConfigurationModel = EFTConfigurationModel.Instance;

            var configurations = _configuration.ToArray();

            var needShowList = new List<bool>();
            foreach (var configurationData in eftConfigurationModel.Configurations)
            {
                var attributes = configurationData.ConfigurationPluginAttributes;

                var show = !(attributes.HidePlugin || !attributes.AlwaysDisplay && configurationData.ConfigCount == 0);

                if (configurationData.Configs.All(x =>
                        x.ConfigurationAttributes.HideSetting || !isAdvanced && x.ConfigurationAttributes.Advanced))
                {
                    show = false;
                }

                needShowList.Add(show);
            }

            for (var i = 0; i < needShowList.Count; i++)
            {
                var needShow = needShowList[i];
                var configuration = configurations[i];

                if (!needShow && configuration.Key == _currentConfiguration.Key)
                {
                    var fistIndex = i == needShowList.Count - 1
                        ? needShowList.FindLastIndex(x => x)
                        : needShowList.FindIndex(x => x);

                    if (fistIndex > -1)
                    {
                        SwitchConfiguration(configurations[fistIndex], true);
                    }
                }

                configuration.Key.gameObject.SetActive(needShow);
            }
        }
    }
}
