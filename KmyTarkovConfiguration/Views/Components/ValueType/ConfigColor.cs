using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KmyTarkovConfiguration.Views.Components.ValueType
{
    public class ConfigColor : ConfigGetValue
    {
        public ConfigColor(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(r))] private Il2CppReferenceField<Slider> r;

        [Il2CppFieldName(nameof(g))] private Il2CppReferenceField<Slider> g;

        [Il2CppFieldName(nameof(b))] private Il2CppReferenceField<Slider> b;

        [Il2CppFieldName(nameof(a))] private Il2CppReferenceField<Slider> a;

        [Il2CppFieldName(nameof(colorImage))] private Il2CppReferenceField<Image> colorImage;

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            r.Value.onValueChanged.AddListener(value =>
            {
                var color = new Color(value, g.Value.value, b.Value.value, a.Value.value);

                onValueChanged(color);

                colorImage.Value.color = color;
            });
            r.Value.interactable = !readOnly;

            g.Value.onValueChanged.AddListener(value =>
            {
                var color = new Color(r.Value.value, value, b.Value.value, a.Value.value);

                onValueChanged(color);

                colorImage.Value.color = color;
            });
            g.Value.interactable = !readOnly;

            b.Value.onValueChanged.AddListener(value =>
            {
                var color = new Color(r.Value.value, g.Value.value, value, a.Value.value);

                onValueChanged(color);

                colorImage.Value.color = color;
            });
            b.Value.interactable = !readOnly;

            a.Value.onValueChanged.AddListener(value =>
            {
                var color = new Color(r.Value.value, g.Value.value, b.Value.value, value);

                onValueChanged(color);

                colorImage.Value.color = color;
            });
            a.Value.interactable = !readOnly;
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<Color>();

            r.Value.value = currentValue.r;
            g.Value.value = currentValue.g;
            b.Value.value = currentValue.b;
            a.Value.value = currentValue.a;

            colorImage.Value.color = currentValue;
        }
    }
}
