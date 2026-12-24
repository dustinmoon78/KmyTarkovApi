using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Views.Components.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KmyTarkovConfiguration.Views.Components.ClassType
{
    public class ConfigStringAction : ConfigAction, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public ConfigStringAction(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(background))] private Il2CppReferenceField<Image> background;

        private bool _isPointer;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isPointer)
            {
                ButtonAction();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isPointer = true;

            background.Value.color = new Color(0.772549f, 0.7647059f, 0.6980392f, 0.7333333f);
            configName.Value.color = Color.black;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isPointer = false;

            background.Value.color = Color.black;
            configName.Value.color = IsAdvanced ? Color.yellow : Color.white;
        }
    }
}
