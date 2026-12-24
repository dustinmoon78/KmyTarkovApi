using System;
using KmyTarkovConfiguration.Models;
using UnityEngine;

namespace KmyTarkovConfiguration.Views
{
    public class UnlockCursor : MonoBehaviour
    {
        private CursorLockMode _oldLockState;
        private bool _oldVisible;

        public UnlockCursor(IntPtr ptr) : base(ptr)
        {
        }

        private void OnEnable()
        {
            _oldLockState = Cursor.lockState;
            _oldVisible = Cursor.visible;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            EFTConfigurationModel.Instance.Unlock = true;
        }

        private void OnDisable()
        {
            EFTConfigurationModel.Instance.Unlock = false;

            Cursor.lockState = _oldLockState;
            Cursor.visible = _oldVisible;
        }
    }
}
