using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KmyTarkovConfiguration.Views
{
    public class Drag : MonoBehaviour, IDragHandler, IBeginDragHandler
    {
        public Drag(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(targetRoot))] private Il2CppReferenceField<RectTransform> targetRoot;

        private Vector2 _startPosition;

        public void OnDrag(PointerEventData eventData)
        {
            var vector2 = eventData.position - _startPosition;
            targetRoot.Value.position = new Vector2((float)Math.Round(vector2.x), (float)Math.Round(vector2.y));
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _startPosition = eventData.position - (Vector2)targetRoot.Value.position;
        }
    }
}
