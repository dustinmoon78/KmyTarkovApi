using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;

namespace KmyTarkovConfiguration.Views.Components.ClassType
{
    public class ConfigString : ConfigGetValue
    {
        public ConfigString(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(stringValue))] private Il2CppReferenceField<TMP_InputField> stringValue;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            stringValue.Value.onEndEdit.AddListener(value => onValueChanged(value));
            stringValue.Value.readOnly = readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<string>();

            stringValue.Value.text = currentValue;
        }
    }
}
