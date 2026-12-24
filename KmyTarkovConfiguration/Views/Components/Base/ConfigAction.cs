using System;
using Il2CppInterop.Runtime.Attributes;

namespace KmyTarkovConfiguration.Views.Components.Base
{
    public abstract class ConfigAction : ConfigBase
    {
        protected Action ButtonAction;

        protected ConfigAction(IntPtr ptr) : base(ptr)
        {
        }

        [HideFromIl2Cpp]
        public virtual void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            Action buttonAction)
        {
            Init(modName, configNameKey, descriptionNameKey, isAdvanced);

            ButtonAction = buttonAction;
        }
    }
}
