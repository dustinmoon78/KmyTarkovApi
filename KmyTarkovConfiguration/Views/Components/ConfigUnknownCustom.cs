using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views.Components
{
    public class ConfigUnknownCustom : ConfigObjectCustom
    {
        public ConfigUnknownCustom(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(unknownCustomValue))] private Il2CppReferenceField<TMP_InputField> unknownCustomValue;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue, Func<object, string> customToString, Func<string, object> customToObject)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue, customToString, customToObject);

            unknownCustomValue.Value.onEndEdit.AddListener(value =>
            {
                var objectValue = customToObject(value);

                onValueChanged(objectValue);
            });
            unknownCustomValue.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<object>();

            unknownCustomValue.Value.text = CustomToString(currentValue);
        }
    }
}
