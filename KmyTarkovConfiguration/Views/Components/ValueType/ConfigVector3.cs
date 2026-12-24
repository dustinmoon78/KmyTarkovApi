using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigVector3 : ConfigGetValue
    {
        public ConfigVector3(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(x))] private Il2CppReferenceField<TMP_InputField> x;

        [Il2CppFieldName(nameof(y))] private Il2CppReferenceField<TMP_InputField> y;

        [Il2CppFieldName(nameof(z))] private Il2CppReferenceField<TMP_InputField> z;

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

                onValueChanged(new Vector3(xNum, float.Parse(y.Value.text), float.Parse(z.Value.text)));

                x.Value.text = xNum.ToString("F2");
            });
            x.Value.interactable = !readOnly;

            y.Value.onEndEdit.AddListener(value =>
            {
                if (!float.TryParse(value, out var yNum))
                {
                    yNum = 0;
                }

                onValueChanged(new Vector3(float.Parse(x.Value.text), yNum, float.Parse(z.Value.text)));

                y.Value.text = yNum.ToString("F2");
            });
            y.Value.interactable = !readOnly;

            z.Value.onEndEdit.AddListener(value =>
            {
                if (!float.TryParse(value, out var zNum))
                {
                    zNum = 0;
                }

                onValueChanged(new Vector3(float.Parse(x.Value.text), float.Parse(y.Value.text), zNum));

                z.Value.text = zNum.ToString("F2");
            });
            z.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<Vector3>();

            x.Value.text = currentValue.x.ToString("F2");
            y.Value.text = currentValue.y.ToString("F2");
            z.Value.text = currentValue.z.ToString("F2");
        }
    }
}
