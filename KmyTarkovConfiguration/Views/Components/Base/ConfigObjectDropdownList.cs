using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using TMPro;

namespace KmyTarkovConfiguration.Views.Components.Base
{
    public abstract class ConfigObjectDropdownList : ConfigGetValue
    {
        [Il2CppFieldName(nameof(dropdown))] protected Il2CppReferenceField<TMP_Dropdown> dropdown;

        // ReSharper disable once NotAccessedField.Global
        protected Array Values;

        protected ConfigObjectDropdownList(IntPtr ptr) : base(ptr)
        {
        }

        [HideFromIl2Cpp]
        public virtual void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue,
            Array values)
        {
            Values = values;

            var dropdownValue = dropdown.Value;

            foreach (var value in values)
            {
                dropdownValue.options.Add(new TMP_Dropdown.OptionData(value.ToString()));
            }

            dropdownValue.interactable = !readOnly;

            Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);

            dropdownValue.onValueChanged.AddListener(value => onValueChanged(values.GetValue(value)));
        }

        [HideFromIl2Cpp]
        public override void UpdateCurrentValue()
        {
            var currentValue = GetValue<object>()?.ToString();

            var dropdownValue = dropdown.Value;

            var options = dropdownValue.options;

            for (var i = 0; i < options.Count; i++)
            {
                if (options[i].text != currentValue)
                    continue;

                dropdownValue.value = i;

                break;
            }
        }
    }
}
