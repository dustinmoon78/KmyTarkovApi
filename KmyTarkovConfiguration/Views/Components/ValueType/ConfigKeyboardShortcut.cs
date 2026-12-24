using System;
using System.Collections;
using System.Linq;
using BepInEx;
using BepInEx.Unity.IL2CPP.Configuration;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Helpers;
using KmyTarkovConfiguration.Models;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigKeyboardShortcut : ConfigGetValue
    {
        public ConfigKeyboardShortcut(IntPtr ptr) : base(ptr)
        {
        }

        private const string ClearNameKey = "Clear";

        private const string PressNameKey = "Press";

        [Il2CppFieldName(nameof(bind))] private Il2CppReferenceField<Button> bind;

        [Il2CppFieldName(nameof(bindName))] private Il2CppReferenceField<TMP_Text> bindName;

        [Il2CppFieldName(nameof(clear))] private Il2CppReferenceField<Button> clear;

        [Il2CppFieldName(nameof(clearName))] private Il2CppReferenceField<TMP_Text> clearName;

        private static readonly KeyCode[] AllKeyCodes =
            UnityInput.Current.SupportedKeyCodes.Where(x => x != KeyCode.None && x != KeyCode.Mouse0).ToArray();

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            bind.Value.onClick.AddListener(() => StartCoroutine(Bind(onValueChanged)));
            bind.Value.interactable = !readOnly;

            clear.Value.onClick.AddListener(() =>
            {
                onValueChanged(KeyboardShortcut.Empty);

                bindName.Value.text = KeyboardShortcut.Empty.ToString();
            });
            clear.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        private IEnumerator Bind(Action<object> onValueChanged)
        {
            var bindKeyCode = KeyCode.None;

            bindName.Value.text = LocalizedHelper.Localized(EFTConfigurationModel.Instance.ModName, PressNameKey);

            while (bindKeyCode == KeyCode.None)
            {
                foreach (var keyCode in AllKeyCodes)
                {
                    if (Input.GetKeyUp(keyCode))
                    {
                        bindKeyCode = keyCode;
                    }
                }

                yield return null;
            }

            onValueChanged(new KeyboardShortcut(bindKeyCode));

            bindName.Value.text = bindKeyCode.ToString();
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<KeyboardShortcut>();

            bindName.Value.text = currentValue.ToString();
        }

        protected override void UpdateLocalized()
        {
            base.UpdateLocalized();

            clearName.Value.text = LocalizedHelper.Localized(EFTConfigurationModel.Instance.ModName, ClearNameKey);
        }
    }
}
