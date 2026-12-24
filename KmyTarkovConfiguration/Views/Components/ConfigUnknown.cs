using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views.Components
{
    public class ConfigUnknown : ConfigObject
    {
        public ConfigUnknown(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(unknownValue))] private Il2CppReferenceField<TMP_InputField> unknownValue;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue,
            Type type)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue, type);

            unknownValue.Value.onEndEdit.AddListener(value =>
            {
                var objectValue = Convert.ChangeType(value, type);

                onValueChanged(objectValue);
            });
            unknownValue.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<object>();

            unknownValue.Value.text = currentValue.ToString();
        }
    }
}
