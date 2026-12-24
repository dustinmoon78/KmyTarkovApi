using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigInt : ConfigNum
    {
        public ConfigInt(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(intValue))] private Il2CppReferenceField<TMP_InputField> intValue;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            intValue.Value.onEndEdit.AddListener(value =>
            {
                if (!int.TryParse(value, out var intNum))
                {
                    intNum = 0;
                }

                onValueChanged(intNum);

                intValue.Value.text = intNum.ToString();
            });
            intValue.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue, IConvertible min, IConvertible max)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue, min, max);

            intValue.Value.onEndEdit.AddListener(value =>
            {
                if (!int.TryParse(value, out var intNum))
                {
                    intNum = 0;
                }

                intNum = Mathf.Clamp(intNum, min.ToInt32(null), max.ToInt32(null));

                onValueChanged(intNum);

                intValue.Value.text = intNum.ToString();
            });
            intValue.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<int>();

            intValue.Value.text = currentValue.ToString();
        }
    }
}
