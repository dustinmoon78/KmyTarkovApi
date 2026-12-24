using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Helpers;
using KmyTarkovConfiguration.Models;
using TMPro;
using UnityEngine.UI;

namespace KmyTarkovConfiguration.Views.Components.Base
{
    public abstract class ConfigReset : ConfigBase
    {
        private const string ResetNameKey = "Reset";

        [Il2CppFieldName(nameof(resetName))] protected Il2CppReferenceField<TMP_Text> resetName;

        [Il2CppFieldName(nameof(reset))] protected Il2CppReferenceField<Button> reset;

        protected ConfigReset(IntPtr ptr) : base(ptr)
        {
        }

        [HideFromIl2Cpp]
        public void Init(string modName, string configNameKey, string descriptionNameKey, bool isAdvanced,
            bool readOnly, object defaultValue, Action<object> onValueChanged, bool hideReset)
        {
            Init(modName, configNameKey, descriptionNameKey, isAdvanced);

            reset.Value.onClick.AddListener(() => onValueChanged(defaultValue));
            reset.Value.interactable = !readOnly;

            if (hideReset)
            {
                reset.Value.gameObject.SetActive(false);
            }
        }

        protected override void UpdateLocalized()
        {
            base.UpdateLocalized();

            resetName.Value.text = LocalizedHelper.Localized(EFTConfigurationModel.Instance.ModName, ResetNameKey);
        }

        [HideFromIl2Cpp]
        public abstract void UpdateCurrentValue();
    }
}
