using System;
using TMPro;
using UnityEngine;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable Unity.UnknownResource
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovUtils
{
    public static class EFTFontHelper
    {
        private static TMP_FontAsset _benderNormal;

        public static TMP_FontAsset BenderNormal =>
            Load(ref _benderNormal, "ui/fonts/jovanny lemonad - bender normal sdf");

        private static TMP_FontAsset _benderOutline;

        public static TMP_FontAsset BenderOutline =>
            Load(ref _benderOutline, "ui/fonts/jovanny lemonad - bender outline sdf");

        private static TMP_FontAsset _benderOverlay;

        public static TMP_FontAsset BenderOverlay =>
            Load(ref _benderOverlay, "ui/fonts/jovanny lemonad - bender overlay sdf");

        private static TMP_FontAsset _benderShadowed;

        public static TMP_FontAsset BenderShadowed =>
            Load(ref _benderShadowed, "ui/fonts/jovanny lemonad - bender shadowed sdf");

        private static TMP_FontAsset Load(ref TMP_FontAsset fontAsset, string path)
        {
            if (fontAsset == null)
            {
                fontAsset = Resources.Load<TMP_FontAsset>(path);
            }

            return fontAsset;
        }

        public static GameObject ReplaceAllFont(this GameObject parent, TMP_FontAsset toFontAsset)
        {
            return parent.ReplaceAllFont(_ => true, toFontAsset);
        }

        public static GameObject ReplaceAllFont(this GameObject parent,
            Func<TMP_Text, bool> predicate, TMP_FontAsset toFontAsset)
        {
            foreach (var tmpText in parent.GetComponentsInChildren<TMP_Text>(true))
            {
                if (predicate(tmpText))
                {
                    tmpText.font = toFontAsset;
                }
            }

            return parent;
        }
    }
}