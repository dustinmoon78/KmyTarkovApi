using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine.UI;

namespace KmyTarkovConfiguration.Views.Components.Base
{
    public abstract class ConfigSliderRange : ConfigNum
    {
        [Il2CppFieldName(nameof(slider))] protected Il2CppReferenceField<Slider> slider;

        protected ConfigSliderRange(IntPtr ptr) : base(ptr)
        {
        }

        [HideFromIl2Cpp]
        public override void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue, IConvertible min, IConvertible max)
        {
            slider.Value.minValue = min.ToSingle(null);
            slider.Value.maxValue = max.ToSingle(null);
            slider.Value.interactable = !readOnly;

            base.Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue, min, max);
        }
    }
}
