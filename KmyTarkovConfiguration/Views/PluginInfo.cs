using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Helpers;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Version = SemanticVersioning.Version;

namespace KmyTarkovConfiguration.Views
{
    public class PluginInfo : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public PluginInfo(IntPtr ptr) : base(ptr)
        {
        }

        public bool IsOn
        {
            get => toggle.Value.isOn;
            set => toggle.Value.isOn = value;
        }

        public bool isCore;

        public bool fistPluginInfo;

        public bool hasModURL;

        public string modName;

        public string modURL;

        public ToggleGroup toggleGroup;

        private Version _modVersion;

        [Il2CppFieldName(nameof(background))] private Il2CppReferenceField<Image> background;

        [Il2CppFieldName(nameof(icon))] private Il2CppReferenceField<Image> icon;

        [Il2CppFieldName(nameof(pluginName))] private Il2CppReferenceField<TMP_Text> pluginName;

        [Il2CppFieldName(nameof(version))] private Il2CppReferenceField<TMP_Text> version;

        [Il2CppFieldName(nameof(downloads))] private Il2CppReferenceField<TMP_Text> downloads;

        [Il2CppFieldName(nameof(mod))] private Il2CppReferenceField<Button> mod;

        [Il2CppFieldName(nameof(modDownload))] private Il2CppReferenceField<Button> modDownload;

        [Il2CppFieldName(nameof(toggle))] private Il2CppReferenceField<Toggle> toggle;

        private bool _isPointer;

        private void Start()
        {
            toggle.Value.group = toggleGroup;

            toggle.Value.onValueChanged.AddListener(value =>
            {
                if (value)
                {
                    Pressed();
                    EFTConfigurationView.SwitchPluginInfo(this);
                }
                else
                {
                    Disabled();
                }
            });

            if (hasModURL)
            {
                mod.Value.onClick.AddListener(() => Application.OpenURL(modURL));
            }

            if (fistPluginInfo)
            {
                IsOn = true;
            }

            UpdateLocalized();

            LocalizedHelper.LanguageChange += UpdateLocalized;
        }

        private void UpdateLocalized()
        {
            pluginName.Value.text = LocalizedHelper.Localized(modName);
        }

        private void Pressed()
        {
            background.Value.color = new Color(0.772549f, 0.7647059f, 0.6980392f, 0.7333333f);
            pluginName.Value.color = Color.black;
            downloads.Value.color = Color.black;
            modDownload.Value.colors = new ColorBlock
            {
                normalColor = Color.black,
                highlightedColor = new Color(0.9607843f, 0.9607843f, 0.9607843f),
                pressedColor = new Color(0.7843137f, 0.7843137f, 0.7843137f),
                selectedColor = new Color(0.9607843f, 0.9607843f, 0.9607843f),
                disabledColor = new Color(0.7843137f, 0.7843137f, 0.7843137f, 0.5019608f),
                colorMultiplier = 1f,
                fadeDuration = 0.1f
            };
        }

        private void Selected()
        {
            background.Value.color = new Color(0.8897059f, 0.8835083f, 0.8308283f, 0.172f);
        }

        private void Disabled()
        {
            background.Value.color = Color.black;
            pluginName.Value.color = Color.white;
            downloads.Value.color = Color.white;
            modDownload.Value.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = new Color(0.9607843f, 0.9607843f, 0.9607843f),
                pressedColor = new Color(0.7843137f, 0.7843137f, 0.7843137f),
                selectedColor = new Color(0.9607843f, 0.9607843f, 0.9607843f),
                disabledColor = new Color(0.7843137f, 0.7843137f, 0.7843137f, 0.5019608f),
                colorMultiplier = 1f,
                fadeDuration = 0.1f
            };
        }

        [HideFromIl2Cpp]
        public void Init(Version modVersion)
        {
            _modVersion = modVersion;

            version.Value.text = modVersion?.ToString();
        }

        public void BindIcon(Sprite modIcon)
        {
            icon.Value.sprite = modIcon;
        }

        public void BindURL(string modDownloadURL)
        {
            modDownload.Value.onClick.AddListener(() => Application.OpenURL(modDownloadURL));
        }

        public void BindDownloads(int modDownloads)
        {
            downloads.Value.text = modDownloads.ToString();
        }

        [HideFromIl2Cpp]
        public void BindVersion(Version modVersion)
        {
            if (_modVersion != null && modVersion > _modVersion)
            {
                toggle.Value.onValueChanged.AddListener(value =>
                    version.Value.text =
                        $"<color=yellow>{_modVersion}</color><color={(value ? "black" : "white")}><</color><color=green>{modVersion}</color>");
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isPointer && !IsOn)
            {
                IsOn = true;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isPointer = true;

            if (!IsOn)
            {
                Selected();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isPointer = false;

            if (!IsOn)
            {
                Disabled();
            }
        }
    }
}
