using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Helpers;
using TMPro;
using UnityEngine;

// ReSharper disable MemberCanBePrivate.Global

namespace KmyTarkovConfiguration.Views.Components.Base
{
    /// <remarks>
    ///     The classes of this hierarchy are injected into il2cpp, which doesn't support generic base classes. Values are
    ///     passed as <see cref="object" />, the way <see cref="BepInEx.Configuration.ConfigEntryBase.BoxedValue" /> has them
    /// </remarks>
    public abstract class ConfigBase : MonoBehaviour
    {
        public bool IsAdvanced { get; private set; }

        public string LocalizedName => configName.Value.text;

        protected string ModName;

        protected string ConfigNameKey;

        [Il2CppFieldName(nameof(configName))] protected Il2CppReferenceField<TMP_Text> configName;

        [Il2CppFieldName(nameof(description))] protected Il2CppReferenceField<ConfigDescription> description;

        protected ConfigBase(IntPtr ptr) : base(ptr)
        {
        }

        protected void Start()
        {
            LocalizedHelper.LanguageChange += UpdateLocalized;
        }

        public void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced)
        {
            ModName = modName;
            ConfigNameKey = configNameKey;
            IsAdvanced = isAdvanced;

            if (!string.IsNullOrEmpty(descriptionNameKey))
            {
                description.Value.modName = modName;
                description.Value.descriptionNameKey = descriptionNameKey;
            }
            else
            {
                description.Value.enabled = false;
            }

            if (isAdvanced)
            {
                configName.Value.color = Color.yellow;
            }

            UpdateLocalized();
        }

        protected virtual void UpdateLocalized()
        {
            configName.Value.text = LocalizedHelper.Localized(ModName, ConfigNameKey);
        }

        protected virtual void OnDestroy()
        {
            LocalizedHelper.LanguageChange -= UpdateLocalized;
        }
    }
}
