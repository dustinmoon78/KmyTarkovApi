using System;
using Il2CppInterop.Runtime.Attributes;

namespace KmyTarkovConfiguration.Views.Components.Base
{
    public abstract class ConfigGetValue : ConfigReset
    {
        private Func<object> _currentValue;

        protected ConfigGetValue(IntPtr ptr) : base(ptr)
        {
        }

        [HideFromIl2Cpp]
        public virtual void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue)
        {
            Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset);

            _currentValue = currentValue;

            UpdateCurrentValue();
        }

        [HideFromIl2Cpp]
        protected T GetValue<T>()
        {
            return (T)_currentValue();
        }
    }
}
