using System;
using System.Reflection;
using System.Reflection.Emit;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovReflection
{
    /// <summary>
    ///     Casts that also work where C# casts fail on IL2CPP objects, which is generic game classes and arrays
    /// </summary>
    public static class Il2CppCast
    {
        private static readonly MethodInfo CastMethod = typeof(Il2CppCast).GetMethod(nameof(Cast));

        private static readonly MethodInfo AsMethod = typeof(Il2CppCast).GetMethod(nameof(As));

        /// <summary>
        ///     Cast, <see langword="null" /> stays <see langword="null" />
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="InvalidCastException">If <paramref name="value" /> is another type</exception>
        public static T Cast<T>(object value) where T : class
        {
            if (value == null)
                return null;

            return As<T>(value) ??
                   throw new InvalidCastException($"Can't cast object of type {value.GetType()} to type {typeof(T)}");
        }

        /// <summary>
        ///     Cast, or <see langword="null" /> if <paramref name="value" /> is another type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static T As<T>(object value) where T : class
        {
            if (value is T result)
                return result;

            return value is Il2CppObjectBase il2CppObject &&
                   (InteropField.IsInteropType(typeof(T)) || typeof(T) == typeof(string))
                ? il2CppObject.TryCast<T>()
                : null;
        }

        /// <summary>
        ///     If <paramref name="value" /> can be cast to <paramref name="type" /> then return <see langword="true" />
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsInstance(Type type, object value)
        {
            if (type.IsInstanceOfType(value))
                return true;

            if (!(value is Il2CppObjectBase il2CppObject) || !InteropField.IsInteropType(type))
                return false;

            var nativeClass = Il2CppClassPointerStore.GetNativeClassPointer(type);

            return nativeClass != IntPtr.Zero &&
                   IL2CPP.il2cpp_class_is_assignable_from(nativeClass, il2CppObject.ObjectClass);
        }

        /// <summary>
        ///     If <see cref="EmitConvert" /> can turn <paramref name="from" /> into <paramref name="to" /> then return
        ///     <see langword="true" />
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        internal static bool CanConvert(Type from, Type to)
        {
            if (to.IsAssignableFrom(from) || from.IsAssignableFrom(to))
                return true;

            if (from.IsValueType || to.IsValueType)
                return false;

            return from.IsInterface || to.IsInterface ||
                   InteropField.IsInteropType(from) && InteropField.IsInteropType(to) &&
                   (IsGenericOrArray(from) || IsGenericOrArray(to));
        }

        private static bool IsGenericOrArray(Type type)
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                if (current.IsGenericType)
                    return true;
            }

            return false;
        }

        /// <summary>
        ///     Convert the value on top of the stack
        /// </summary>
        /// <param name="ilGen"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="nullOnFailure">Leave <see langword="null" /> instead of throwing if the object is another type</param>
        internal static void EmitConvert(ILGenerator ilGen, Type from, Type to, bool nullOnFailure = false)
        {
            if (from == to)
                return;

            if (from.IsValueType)
            {
                //object, or an interface the struct implements
                ilGen.Emit(OpCodes.Box, from);
            }
            else if (to.IsValueType)
            {
                ilGen.Emit(OpCodes.Unbox_Any, to);
            }
            else if (!to.IsAssignableFrom(from))
            {
                ilGen.Emit(OpCodes.Call, (nullOnFailure ? AsMethod : CastMethod).MakeGenericMethod(to));
            }
        }
    }
}
