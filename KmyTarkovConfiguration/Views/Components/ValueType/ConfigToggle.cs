using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using UnityEngine.UI;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigToggle : ConfigGetValue
    {
        public ConfigToggle(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(toggle))] private Il2CppReferenceField<Toggle> toggle;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            toggle.Value.onValueChanged.AddListener(value => onValueChanged(value));
            toggle.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            toggle.Value.isOn = GetValue<bool>();
        }
    }
}
