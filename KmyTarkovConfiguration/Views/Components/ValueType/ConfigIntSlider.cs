using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigIntSlider : ConfigSliderRange
    {
        public ConfigIntSlider(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(intValue))] private Il2CppReferenceField<TMP_InputField> intValue;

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
                slider.Value.value = intNum;
            });
            intValue.Value.interactable = !readOnly;

            slider.Value.onValueChanged.AddListener(value =>
            {
                var intNum = (int)value;

                onValueChanged(intNum);

                intValue.Value.text = intNum.ToString();
                slider.Value.value = intNum;
            });
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<int>();

            intValue.Value.text = currentValue.ToString();
            slider.Value.value = currentValue;
        }
    }
}
