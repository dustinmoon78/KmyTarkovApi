using System;
using Il2CppInterop.Runtime.Attributes;

namespace KmyTarkovConfiguration.Views.Components.Base
{
    public abstract class ConfigObject : ConfigGetValue
    {
        protected ConfigObject(IntPtr ptr) : base(ptr)
        {
        }

        [HideFromIl2Cpp]
        public virtual void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset,
            Func<object> currentValue,
            Type type)
        {
            Init(modName, configNameKey, descriptionNameKey, isAdvanced, readOnly, defaultValue, onValueChanged,
                hideReset, currentValue);
        }
    }
}
