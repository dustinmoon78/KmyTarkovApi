using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovConfiguration.Models;
using TMPro;
using UnityEngine;

namespace KmyTarkovConfiguration.Views
{
    public class Description : MonoBehaviour
    {
        public Description(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(description))] private Il2CppReferenceField<TMP_Text> description;

        private void Update()
        {
            UpdatePosition();
        }

        private void UpdatePosition()
        {
            transform.position = (Vector2)Input.mousePosition +
                                 SettingsModel.Instance.KeyDescriptionPositionOffset.Value;
        }

        public void Enable(string text)
        {
            description.Value.text = text;
            UpdatePosition();
            gameObject.SetActive(true);
        }

        public void Disable()
        {
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            gameObject.SetActive(false);
        }
    }
}
