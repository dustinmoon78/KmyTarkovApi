using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace KmyTarkovConfiguration
{
    /// <remarks>
    ///     Unity fills the fields from the asset bundle by name, don't rename them
    /// </remarks>
    public class PrefabManager : ScriptableObject
    {
        public Il2CppReferenceField<GameObject> eftConfiguration;

        public Il2CppReferenceField<GameObject> pluginInfo;

        public Il2CppReferenceField<GameObject> config;

        public Il2CppReferenceField<GameObject> header;

        public Il2CppReferenceField<GameObject> toggle;

        public Il2CppReferenceField<GameObject> vector2;

        public Il2CppReferenceField<GameObject> vector3;

        public Il2CppReferenceField<GameObject> vector4;

        public Il2CppReferenceField<GameObject> quaternion;

        public Il2CppReferenceField<GameObject> @int;

        public Il2CppReferenceField<GameObject> intSlider;

        public Il2CppReferenceField<GameObject> @float;

        public Il2CppReferenceField<GameObject> floatSlider;

        public Il2CppReferenceField<GameObject> color;

        public Il2CppReferenceField<GameObject> @string;

        public Il2CppReferenceField<GameObject> stringDropdown;

        public Il2CppReferenceField<GameObject> @enum;

        public Il2CppReferenceField<GameObject> keyboardShortcut;

        public Il2CppReferenceField<GameObject> stringAction;

        public Il2CppReferenceField<GameObject> unknown;

        public Il2CppReferenceField<GameObject> unknownCustom;

        public PrefabManager(IntPtr ptr) : base(ptr)
        {
        }

        [HideFromIl2Cpp]
        public GameObject[] AllGameObject => new GameObject[]
        {
            eftConfiguration,
            pluginInfo,
            config,
            header,
            toggle,
            vector2,
            vector3,
            vector4,
            quaternion,
            @int,
            intSlider,
            @float,
            floatSlider,
            color,
            @string,
            stringDropdown,
            @enum,
            keyboardShortcut,
            stringAction,
            unknown,
            unknownCustom
        };
    }
}
