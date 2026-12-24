using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigVector2 : ConfigGetValue
    {
        public ConfigVector2(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(x))] private Il2CppReferenceField<TMP_InputField> x;

        [Il2CppFieldName(nameof(y))] private Il2CppReferenceField<TMP_InputField> y;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            x.Value.onEndEdit.AddListener(value =>
            {
                if (!float.TryParse(value, out var xNum))
                {
                    xNum = 0;
                }

                onValueChanged(new Vector2(xNum, float.Parse(y.Value.text)));

                x.Value.text = xNum.ToString("F2");
            });
            x.Value.interactable = !readOnly;

            y.Value.onEndEdit.AddListener(value =>
            {
                if (!float.TryParse(value, out var yNum))
                {
                    yNum = 0;
                }

                onValueChanged(new Vector2(float.Parse(x.Value.text), yNum));

                y.Value.text = yNum.ToString("F2");
            });
            y.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<Vector2>();

            x.Value.text = currentValue.x.ToString("F2");
            y.Value.text = currentValue.y.ToString("F2");
        }
    }
}
