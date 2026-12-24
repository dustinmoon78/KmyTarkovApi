using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime.InteropTypes;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovReflection
{
    /// <summary>
    ///     A game field, seen as a <see cref="FieldInfo" />
    ///     <para>
    ///         The IL2CPP interop turns every game field into a property, so <see cref="Type.GetField(string)" /> finds
    ///         nothing on a game type. This class makes such a property usable where a <see cref="FieldInfo" /> is expected
    ///     </para>
    /// </summary>
    public sealed class InteropField : FieldInfo
    {
        private const BindingFlags Everything = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                                BindingFlags.Static;

        /// <summary>
        ///     The property that reads and writes the game field
        /// </summary>
        public PropertyInfo Property { get; }

        private readonly MethodInfo _accessor;

        public InteropField(PropertyInfo property)
        {
            Property = property ?? throw new ArgumentNullException(nameof(property));

            _accessor = property.GetGetMethod(true) ?? property.GetSetMethod(true) ??
                        throw new ArgumentException($"{property.Name} has no accessor", nameof(property));
        }

        public override Type DeclaringType => Property.DeclaringType;

        public override Type ReflectedType => Property.ReflectedType;

        public override string Name => Property.Name;

        public override Type FieldType => Property.PropertyType;

        public override Module Module => Property.Module;

        public override int MetadataToken => Property.MetadataToken;

        public override FieldAttributes Attributes =>
            FieldAttributes.Public | (_accessor.IsStatic ? FieldAttributes.Static : 0) |
            (Property.CanWrite ? 0 : FieldAttributes.InitOnly);

        public override RuntimeFieldHandle FieldHandle =>
            throw new NotSupportedException($"{Name} is a game field, it has no .NET field handle");

        public override object GetValue(object obj)
        {
            return Property.GetValue(obj);
        }

        public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder,
            CultureInfo culture)
        {
            Property.SetValue(obj, value, invokeAttr, binder, null, culture);
        }

        public override object[] GetCustomAttributes(bool inherit)
        {
            return Property.GetCustomAttributes(inherit);
        }

        public override object[] GetCustomAttributes(Type attributeType, bool inherit)
        {
            return Property.GetCustomAttributes(attributeType, inherit);
        }

        public override bool IsDefined(Type attributeType, bool inherit)
        {
            return Property.IsDefined(attributeType, inherit);
        }

        public override bool Equals(object obj)
        {
            return obj is InteropField other && Property.Equals(other.Property);
        }

        public override int GetHashCode()
        {
            return Property.GetHashCode();
        }

        public override string ToString()
        {
            return $"{FieldType} {Name}";
        }

        /// <summary>
        ///     Find a field by name, on a game type or on a .NET type
        /// </summary>
        /// <param name="type"></param>
        /// <param name="fieldName">The name in the game, <c>&lt;Name&gt;k__BackingField</c> works too</param>
        /// <param name="declaredOnly">Don't look at base types</param>
        /// <returns><see langword="null" /> if there is no such field</returns>
        public static FieldInfo Find(Type type, string fieldName, bool declaredOnly = false)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            //The interop replaces every character C# doesn't allow in a name
            var interopName = Regex.Replace(fieldName, @"[^\w]", "_");

            for (var current = type; current != null; current = declaredOnly ? null : current.BaseType)
            {
                var field = current.GetField(fieldName, Everything | BindingFlags.DeclaredOnly);
                if (field != null)
                    return field;

                if (!IsInteropType(current))
                    continue;

                var property = current.GetProperties(Everything | BindingFlags.DeclaredOnly).FirstOrDefault(x =>
                    (x.Name == fieldName || x.Name == interopName) && x.GetIndexParameters().Length == 0);
                if (property != null)
                    return new InteropField(property);
            }

            return null;
        }

        /// <summary>
        ///     Get all fields, of a game type or of a .NET type
        /// </summary>
        /// <param name="type"></param>
        /// <param name="declaredOnly">Leave out the fields of base types</param>
        /// <returns></returns>
        public static IEnumerable<FieldInfo> FindAll(Type type, bool declaredOnly = false)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            for (var current = type; current != null; current = declaredOnly ? null : current.BaseType)
            {
                var fields = current.GetFields(Everything | BindingFlags.DeclaredOnly);

                if (!IsInteropType(current))
                {
                    foreach (var field in fields)
                    {
                        //GetFields of a derived type leaves the private fields of its base types out
                        if (current == type || !field.IsPrivate)
                            yield return field;
                    }

                    continue;
                }

                foreach (var field in fields)
                {
                    //The pointers the interop keeps to the native members
                    if (!field.Name.StartsWith("Native", StringComparison.Ordinal))
                        yield return field;
                }

                foreach (var property in current.GetProperties(Everything | BindingFlags.DeclaredOnly))
                {
                    if (property.IsDefined(typeof(FieldAccessorAttribute), false))
                        yield return new InteropField(property);
                }
            }
        }

        /// <summary>
        ///     If <see cref="Type" /> stands for a game class then return <see langword="true" />
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsInteropType(Type type)
        {
            return typeof(IIl2CppObjectBase).IsAssignableFrom(type) || typeof(Il2CppObjectBase).IsAssignableFrom(type);
        }
    }
}
