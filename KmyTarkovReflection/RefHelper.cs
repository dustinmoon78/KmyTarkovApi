using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using KmyTarkovReflection.Patching;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovReflection
{
    public static class RefHelper
    {
        /// <summary>
        ///     Create Object Field GetValue Delegate, It usually used by <see cref="FieldRef{T, F}" />
        /// </summary>
        /// <typeparam name="T">Instance</typeparam>
        /// <typeparam name="TF">Return</typeparam>
        /// <param name="fieldInfo">A .NET field or an <see cref="InteropField" /></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException">If the field can't be read as <typeparamref name="TF" /></exception>
        public static Func<T, TF> ObjectFieldGetAccess<T, TF>(FieldInfo fieldInfo)
        {
            if (fieldInfo == null)
            {
                throw new ArgumentNullException(nameof(fieldInfo));
            }

            if (fieldInfo is InteropField interopField)
            {
                return ObjectMethodDelegate<Func<T, TF>>(interopField.Property.GetGetMethod(true) ??
                                                         throw new ArgumentException(
                                                             $"{fieldInfo.DeclaringType} {fieldInfo.Name} can't be read",
                                                             nameof(fieldInfo)));
            }

            var delegateInstanceType = typeof(T);
            var delegateReturnType = typeof(TF);

            var declaringType = fieldInfo.DeclaringType;
            if (declaringType == null)
            {
                throw new ArgumentNullException(nameof(declaringType));
            }

            CheckConvert(fieldInfo.FieldType, delegateReturnType, fieldInfo);

            var dmd = new DynamicMethod($"__get_{declaringType.Name}_fi_{fieldInfo.Name}", delegateReturnType,
                new[] { delegateInstanceType }, typeof(RefHelper).Module, true);

            var ilGen = dmd.GetILGenerator();

            if (!fieldInfo.IsStatic)
            {
                CheckConvert(delegateInstanceType, declaringType, fieldInfo);

                EmitInstance(ilGen, delegateInstanceType, declaringType);

                ilGen.Emit(OpCodes.Ldfld, fieldInfo);
            }
            else
            {
                ilGen.Emit(OpCodes.Ldsfld, fieldInfo);
            }

            Il2CppCast.EmitConvert(ilGen, fieldInfo.FieldType, delegateReturnType);

            ilGen.Emit(OpCodes.Ret);

            return (Func<T, TF>)dmd.CreateDelegate(typeof(Func<T, TF>));
        }

        /// <summary>
        ///     Create Object Field SetValue Delegate, It usually used by <see cref="FieldRef{T, F}" />
        /// </summary>
        /// <typeparam name="T">Instance</typeparam>
        /// <typeparam name="TF">Target</typeparam>
        /// <param name="fieldInfo">A .NET field or an <see cref="InteropField" /></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException">If the field can't be written as <typeparamref name="TF" /></exception>
        public static Action<T, TF> ObjectFieldSetAccess<T, TF>(FieldInfo fieldInfo)
        {
            if (fieldInfo == null)
            {
                throw new ArgumentNullException(nameof(fieldInfo));
            }

            if (fieldInfo is InteropField interopField)
            {
                return ObjectMethodDelegate<Action<T, TF>>(interopField.Property.GetSetMethod(true) ??
                                                           throw new ArgumentException(
                                                               $"{fieldInfo.DeclaringType} {fieldInfo.Name} can't be written",
                                                               nameof(fieldInfo)));
            }

            var delegateInstanceType = typeof(T);
            var delegateParameterType = typeof(TF);

            var declaringType = fieldInfo.DeclaringType;
            if (declaringType == null)
            {
                throw new ArgumentNullException(nameof(declaringType));
            }

            CheckConvert(delegateParameterType, fieldInfo.FieldType, fieldInfo);

            var dmd = new DynamicMethod($"__set_{declaringType.Name}_fi_{fieldInfo.Name}", null,
                new[] { delegateInstanceType, delegateParameterType }, typeof(RefHelper).Module, true);

            var ilGen = dmd.GetILGenerator();

            if (!fieldInfo.IsStatic)
            {
                CheckConvert(delegateInstanceType, declaringType, fieldInfo);

                EmitInstance(ilGen, delegateInstanceType, declaringType);
            }

            ilGen.Emit(OpCodes.Ldarg_1);

            Il2CppCast.EmitConvert(ilGen, delegateParameterType, fieldInfo.FieldType);

            ilGen.Emit(!fieldInfo.IsStatic ? OpCodes.Stfld : OpCodes.Stsfld, fieldInfo);

            ilGen.Emit(OpCodes.Ret);

            return (Action<T, TF>)dmd.CreateDelegate(typeof(Action<T, TF>));
        }

        /// <summary>
        ///     Create Object Method Delegate
        ///     <para>More convenient and fast Invoke Method</para>
        /// </summary>
        /// <remarks>
        ///     Solve <see cref="AccessTools.MethodDelegate{DelegateType}" /> Cannot create delegate with object parameters,
        ///     the first parameter of the delegate is the instance unless the method is static
        /// </remarks>
        /// <typeparam name="TDelegateType"></typeparam>
        /// <param name="methodInfo"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException">If the delegate doesn't fit the method</exception>
        public static TDelegateType ObjectMethodDelegate<TDelegateType>(MethodInfo methodInfo)
            where TDelegateType : Delegate
        {
            if (methodInfo == null)
            {
                throw new ArgumentNullException(nameof(methodInfo));
            }

            var declaringType = methodInfo.DeclaringType;
            if (declaringType == null)
            {
                throw new ArgumentNullException(nameof(declaringType));
            }

            var delegateType = typeof(TDelegateType);
            var delegateMethod = delegateType.GetMethod("Invoke");
            if (delegateMethod == null)
            {
                throw new ArgumentNullException(nameof(delegateMethod));
            }

            var isStatic = methodInfo.IsStatic;

            var parameterTypes = methodInfo.GetParameters().Select(x => x.ParameterType).ToArray();
            var delegateParameterTypes = delegateMethod.GetParameters().Select(x => x.ParameterType).ToArray();
            var delegateReturnType = delegateMethod.ReturnType;

            //A static property still gets an instance from PropertyRef and FieldRef
            var num = delegateParameterTypes.Length - parameterTypes.Length;
            if (num != 1 && !(isStatic && num == 0))
            {
                throw new ArgumentException($"{delegateType} has the wrong number of parameters for {methodInfo}",
                    nameof(methodInfo));
            }

            var dmd = new DynamicMethod($"OpenInstanceDelegate_{methodInfo.Name}", delegateReturnType,
                delegateParameterTypes, typeof(RefHelper).Module, true);

            var ilGen = dmd.GetILGenerator();

            if (!isStatic)
            {
                CheckConvert(delegateParameterTypes[0], declaringType, methodInfo);

                EmitInstance(ilGen, delegateParameterTypes[0], declaringType);
            }

            for (var i = 0; i < parameterTypes.Length; i++)
            {
                var delegateParameterType = delegateParameterTypes[i + num];

                CheckConvert(delegateParameterType, parameterTypes[i], methodInfo);

                ilGen.Emit(OpCodes.Ldarg, (short)(i + num));

                Il2CppCast.EmitConvert(ilGen, delegateParameterType, parameterTypes[i]);
            }

            ilGen.Emit(!isStatic && !declaringType.IsValueType ? OpCodes.Callvirt : OpCodes.Call, methodInfo);

            var returnType = methodInfo.ReturnType;

            if (delegateReturnType == typeof(void))
            {
                if (returnType != typeof(void))
                {
                    ilGen.Emit(OpCodes.Pop);
                }
            }
            else
            {
                CheckConvert(returnType, delegateReturnType, methodInfo);

                Il2CppCast.EmitConvert(ilGen, returnType, delegateReturnType);
            }

            ilGen.Emit(OpCodes.Ret);

            return (TDelegateType)dmd.CreateDelegate(delegateType);
        }

        private static void EmitInstance(ILGenerator ilGen, Type instanceType, Type declaringType)
        {
            if (!declaringType.IsValueType)
            {
                ilGen.Emit(OpCodes.Ldarg_0);

                Il2CppCast.EmitConvert(ilGen, instanceType, declaringType);
            }
            else if (instanceType.IsValueType)
            {
                ilGen.Emit(OpCodes.Ldarga_S, (byte)0);
            }
            else
            {
                ilGen.Emit(OpCodes.Ldarg_0);

                ilGen.Emit(OpCodes.Unbox, declaringType);
            }
        }

        private static void CheckConvert(Type from, Type to, MemberInfo member)
        {
            if (from == typeof(void) || to == typeof(void) || !Il2CppCast.CanConvert(from, to))
            {
                throw new ArgumentException($"{member.DeclaringType} {member.Name}: can't convert {from} to {to}");
            }
        }

        /// <summary>
        ///     Reflection Wrapper Interface
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TF"></typeparam>
        public interface IRef<in T, TF>
        {
            Type RefDeclaringType { get; }

            Type RefType { get; }

            bool IsStatic { get; }

            TF GetValue(T instance);

            void SetValue(T instance, TF value);
        }

        /// <summary>
        ///     A Wrapper Property Delegate Class
        ///     <para>More convenient and fast Get or Set Property Value</para>
        ///     <para>Used <see cref="ObjectMethodDelegate{DelegateType}" /> Generate Delegate</para>
        /// </summary>
        /// <typeparam name="T">Instance</typeparam>
        /// <typeparam name="TF">Return</typeparam>
        [SuppressMessage("ReSharper", "SuggestBaseTypeForParameterInConstructor")]
        public class PropertyRef<T, TF> : IRef<T, TF>
        {
            private Func<T, TF> _refGetValue;

            private Action<T, TF> _refSetValue;

            private PropertyInfo _propertyInfo;

            private MethodInfo _getMethodInfo;

            private MethodInfo _setMethodInfo;

            private T _instance;

            public Type DeclaringType { get; private set; }

            public Type PropertyType => _propertyInfo.PropertyType;

            public bool IsStatic => (_getMethodInfo?.IsStatic ?? false) || (_setMethodInfo?.IsStatic ?? false);

            [Obsolete("Used DeclaringType", true)] public Type RefDeclaringType => DeclaringType;

            [Obsolete("Used PropertyType", true)] public Type RefType => PropertyType;

            public PropertyRef(PropertyInfo propertyInfo, object instance = null)
            {
                if (propertyInfo == null)
                {
                    throw new ArgumentNullException(nameof(propertyInfo));
                }

                Init(propertyInfo, instance);
            }

            public PropertyRef(Type type, string propertyName, bool declaredOnly = false, object instance = null)
            {
                var flags = declaredOnly ? AccessTools.allDeclared : AccessTools.all;

                var propertyInfo = type.GetProperty(propertyName, flags) ??
                                   throw new Exception($"{type} {propertyName} Property not exist");

                Init(propertyInfo, instance);
            }

            public PropertyRef(Type type, Func<PropertyInfo, bool> propertyPredicate, bool declaredOnly = false,
                object instance = null)
            {
                var flags = declaredOnly ? AccessTools.allDeclared : AccessTools.all;

                var propertyInfo = type.GetProperties(flags).SingleOrDefault(propertyPredicate) ??
                                   throw new Exception($"{type} {nameof(propertyPredicate)} Property not exist");

                Init(propertyInfo, instance);
            }

            private void Init(PropertyInfo propertyInfo, object instance)
            {
                _propertyInfo = propertyInfo;

                DeclaringType = propertyInfo.DeclaringType;

                if (instance != null)
                {
                    _instance = (T)instance;
                }

                if (propertyInfo.CanRead)
                {
                    _getMethodInfo = propertyInfo.GetGetMethod(true);

                    _refGetValue = ObjectMethodDelegate<Func<T, TF>>(_getMethodInfo);
                }

                if (!propertyInfo.CanWrite)
                    return;

                _setMethodInfo = propertyInfo.GetSetMethod(true);

                _refSetValue = ObjectMethodDelegate<Action<T, TF>>(_setMethodInfo);
            }

            public static PropertyRef<T, TF> Create(PropertyInfo propertyInfo, object instance)
            {
                return new PropertyRef<T, TF>(propertyInfo, instance);
            }

            public static PropertyRef<T, TF> Create(string propertyName, bool declaredOnly = false,
                object instance = null)
            {
                return new PropertyRef<T, TF>(typeof(T), propertyName, declaredOnly, instance);
            }

            public static PropertyRef<T, TF> Create(Func<PropertyInfo, bool> propertyPredicate,
                bool declaredOnly = false,
                object instance = null)
            {
                return new PropertyRef<T, TF>(typeof(T), propertyPredicate, declaredOnly, instance);
            }

            public static PropertyRef<T, TF> Create(Type type, string propertyName, bool declaredOnly = false,
                object instance = null)
            {
                return new PropertyRef<T, TF>(type, propertyName, declaredOnly, instance);
            }

            public static PropertyRef<T, TF> Create(Type type, Func<PropertyInfo, bool> propertyPredicate,
                bool declaredOnly = false,
                object instance = null)
            {
                return new PropertyRef<T, TF>(type, propertyPredicate, declaredOnly, instance);
            }

            public TF GetValue(T instance)
            {
                if (_refGetValue == null)
                {
                    throw new ArgumentNullException(nameof(_refGetValue));
                }

                if (IsStatic || instance != null && Il2CppCast.IsInstance(DeclaringType, instance))
                    return _refGetValue(instance);

                if (_instance != null && instance == null)
                    return _refGetValue(_instance);

                return default;
            }

            public void SetValue(T instance, TF value)
            {
                if (_refSetValue == null)
                {
                    throw new ArgumentNullException(nameof(_refSetValue));
                }

                if (IsStatic || instance != null && Il2CppCast.IsInstance(DeclaringType, instance))
                {
                    _refSetValue(instance, value);
                }
                else if (_instance != null && instance == null)
                {
                    _refSetValue(_instance, value);
                }
            }
        }

        /// <summary>
        ///     A Wrapper Field Delegate Class
        ///     <para>More convenient and fast Get or Set Field Value</para>
        ///     <para>
        ///         Used <see cref="ObjectFieldGetAccess{T,F}" /> and <see cref="ObjectFieldSetAccess{T,F}" /> Generate Delegate
        ///     </para>
        ///     <para>Game fields are properties in the interop, they are found by their field name, see <see cref="InteropField" /></para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TF"></typeparam>
        [SuppressMessage("ReSharper", "SuggestBaseTypeForParameterInConstructor")]
        public class FieldRef<T, TF> : IRef<T, TF>
        {
            private Func<T, TF> _refGetValue;

            private Action<T, TF> _refSetValue;

            private FieldInfo _fieldInfo;

            private T _instance;

            public Type DeclaringType { get; private set; }

            public Type FieldType => _fieldInfo.FieldType;

            public bool IsStatic => _fieldInfo.IsStatic;

            [Obsolete("Used DeclaringType", true)] public Type RefDeclaringType => DeclaringType;

            [Obsolete("Used FieldType", true)] public Type RefType => FieldType;

            public FieldRef(FieldInfo fieldInfo, object instance = null)
            {
                if (fieldInfo == null)
                {
                    throw new ArgumentNullException(nameof(fieldInfo));
                }

                Init(fieldInfo, instance);
            }

            public FieldRef(Type type, string fieldName, bool declaredOnly = false, object instance = null)
            {
                var fieldInfo = InteropField.Find(type, fieldName, declaredOnly) ??
                                throw new Exception($"{type} {fieldName} Field not exist");

                Init(fieldInfo, instance);
            }

            public FieldRef(Type type, Func<FieldInfo, bool> fieldPredicate, bool declaredOnly = false,
                object instance = null)
            {
                var fieldInfo = InteropField.FindAll(type, declaredOnly).SingleOrDefault(fieldPredicate) ??
                                throw new Exception($"{type} {nameof(fieldPredicate)} Field not exist");

                Init(fieldInfo, instance);
            }

            public static FieldRef<T, TF> Create(FieldInfo fieldInfo, object instance = null)
            {
                return new FieldRef<T, TF>(fieldInfo, instance);
            }

            public static FieldRef<T, TF> Create(string fieldName, bool declaredOnly = false, object instance = null)
            {
                return new FieldRef<T, TF>(typeof(T), fieldName, declaredOnly, instance);
            }

            public static FieldRef<T, TF> Create(Func<FieldInfo, bool> fieldPredicate, bool declaredOnly = false,
                object instance = null)
            {
                return new FieldRef<T, TF>(typeof(T), fieldPredicate, declaredOnly, instance);
            }

            public static FieldRef<T, TF> Create(Type type, string fieldName, bool declaredOnly = false,
                object instance = null)
            {
                return new FieldRef<T, TF>(type, fieldName, declaredOnly, instance);
            }

            public static FieldRef<T, TF> Create(Type type, Func<FieldInfo, bool> fieldPredicate,
                bool declaredOnly = false,
                object instance = null)
            {
                return new FieldRef<T, TF>(type, fieldPredicate, declaredOnly, instance);
            }

            private void Init(FieldInfo fieldInfo, object instance)
            {
                _fieldInfo = fieldInfo;

                DeclaringType = fieldInfo.DeclaringType;

                if (instance != null)
                {
                    _instance = (T)instance;
                }

                _refGetValue = ObjectFieldGetAccess<T, TF>(fieldInfo);

                if (!(fieldInfo is InteropField { IsInitOnly: true }))
                {
                    _refSetValue = ObjectFieldSetAccess<T, TF>(fieldInfo);
                }
            }

            public TF GetValue(T instance)
            {
                if (_refGetValue == null)
                {
                    throw new ArgumentNullException(nameof(_refGetValue));
                }

                if (IsStatic || instance != null && Il2CppCast.IsInstance(DeclaringType, instance))
                    return _refGetValue(instance);

                if (_instance != null && instance == null)
                    return _refGetValue(_instance);

                return default;
            }

            public void SetValue(T instance, TF value)
            {
                if (_refSetValue == null)
                {
                    throw new ArgumentNullException(nameof(_refSetValue));
                }

                if (IsStatic || instance != null && Il2CppCast.IsInstance(DeclaringType, instance))
                {
                    _refSetValue(instance, value);
                }
                else if (_instance != null && instance == null)
                {
                    _refSetValue(_instance, value);
                }
            }
        }

        /// <summary>
        ///     A Wrapper HookPatch Class
        /// </summary>
        [SuppressMessage("ReSharper", "SuggestBaseTypeForParameterInConstructor")]
        public class HookRef
        {
            public readonly MethodBase TargetMethod;

            public HookRef(MethodBase targetMethod)
            {
                TargetMethod = targetMethod ?? throw new ArgumentNullException(nameof(targetMethod));
            }

            public HookRef(Type targetType, string targetMethodName, bool declaredOnly = true)
            {
                var flags = declaredOnly ? AccessTools.allDeclared : AccessTools.all;

                TargetMethod = targetType.GetMethod(targetMethodName, flags) ??
                               throw new Exception($"{targetType} {targetMethodName} Method not exist");
            }

            public HookRef(Type targetType, Func<MethodInfo, bool> targetMethodPredicate, bool declaredOnly = true)
            {
                var flags = declaredOnly ? AccessTools.allDeclared : AccessTools.all;

                TargetMethod = targetType.GetMethods(flags).SingleOrDefault(targetMethodPredicate) ??
                               throw new Exception($"{targetType} {nameof(targetMethodPredicate)} Method not exist");
            }

            public static HookRef Create(MethodBase targetMethod)
            {
                return new HookRef(targetMethod);
            }

            public static HookRef Create(Type targetType, string targetMethodName, bool declaredOnly = true)
            {
                return new HookRef(targetType, targetMethodName, declaredOnly);
            }

            public static HookRef Create(Type targetType, Func<MethodInfo, bool> targetMethodPredicate,
                bool declaredOnly = true)
            {
                return new HookRef(targetType, targetMethodPredicate, declaredOnly);
            }

            public void Add(object hookObject, string hookMethodName,
                HarmonyPatchType patchType = HarmonyPatchType.Postfix)
            {
                Add(hookObject.GetType().GetMethod(hookMethodName, AccessTools.allDeclared), patchType);
            }

            public void Add(Type hookType, string hookMethodName,
                HarmonyPatchType patchType = HarmonyPatchType.Postfix)
            {
                Add(hookType.GetMethod(hookMethodName, AccessTools.allDeclared), patchType);
            }

            public void Add(Delegate hookDelegate, HarmonyPatchType patchType = HarmonyPatchType.Postfix)
            {
                Add(hookDelegate.Method, patchType);
            }

            public void Add(MethodInfo hookMethod, HarmonyPatchType patchType = HarmonyPatchType.Postfix)
            {
                HookPatch.Add(TargetMethod, hookMethod, patchType);
            }

            public void Remove(Delegate hookDelegate)
            {
                Remove(hookDelegate.Method);
            }

            public void Remove(MethodBase hookMethod)
            {
                HookPatch.Remove(TargetMethod, (MethodInfo)hookMethod);
            }
        }
    }
}