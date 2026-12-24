using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigFloat : ConfigNum
    {
        public ConfigFloat(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(floatValue))] private Il2CppReferenceField<TMP_InputField> floatValue;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            floatValue.Value.onEndEdit.AddListener(value =>
            {
                if (!float.TryParse(value, out var floatNum))
                {
                    floatNum = 0;
                }

                onValueChanged(floatNum);

                floatValue.Value.text = floatNum.ToString("F2");
            });
            floatValue.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue, IConvertible min, IConvertible max)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue, min, max);

            floatValue.Value.onEndEdit.AddListener(value =>
            {
                if (!float.TryParse(value, out var floatNum))
                {
                    floatNum = 0;
                }

                floatNum = Mathf.Clamp(floatNum, min.ToSingle(null), max.ToSingle(null));

                onValueChanged(floatNum);

                floatValue.Value.text = floatNum.ToString("F2");
            });
            floatValue.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<float>();

            floatValue.Value.text = currentValue.ToString("F2");
        }
    }
}
