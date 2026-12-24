using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using HarmonyLib;

namespace KmyTarkovReflection.Patching
{
    /// <summary>
    ///     Generates the <see cref="HookModulePatch" /> that calls a hook method
    ///     <para>
    ///         SPT only allows patches that derive from its ModulePatch, so each hook gets a class of its own with one patch
    ///         method. That method has the parameters Harmony expects for the original method and hands them to the hook, which
    ///         can ask for less than Harmony allows: a game field, a parameter the original method no longer has, or a base type
    ///     </para>
    /// </summary>
    internal sealed class HookPatchBuilder
    {
        private const BindingFlags AnyInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        private static readonly string[] HarmonyNames =
        {
            "__args", "__exception", "__originalMethod", "__resultRef", "__runOriginal", "__state"
        };

        private readonly MethodBase _originalMethod;

        private readonly Type _originalType;

        private readonly ParameterInfo[] _originalParameters;

        private readonly MethodInfo _hookMethod;

        private readonly HarmonyPatchType _patchType;

        private readonly List<string> _warnings = new List<string>();

        //Parameters of the patch method, one for each value Harmony has to provide
        private readonly List<(string Name, Type Type)> _patchParameters = new List<(string, Type)>();

        //How to load each parameter of the hook
        private readonly List<Action<ILGenerator>> _loads = new List<Action<ILGenerator>>();

        //What to do after the hook returned, to write ref fields back
        private readonly List<Action<ILGenerator>> _afterCall = new List<Action<ILGenerator>>();

        private HookPatchBuilder(MethodBase originalMethod, MethodInfo hookMethod, HarmonyPatchType patchType)
        {
            _originalMethod = originalMethod;
            _originalType = originalMethod.DeclaringType;
            _originalParameters = originalMethod.GetParameters();
            _hookMethod = hookMethod;
            _patchType = patchType;
        }

        public static HookModulePatch Create(MethodBase originalMethod, MethodInfo hookMethod,
            HarmonyPatchType patchType, out IReadOnlyList<string> warnings)
        {
            var builder = new HookPatchBuilder(originalMethod, hookMethod, patchType);

            var patchClass = builder.Build();

            warnings = builder._warnings;

            var patch = (HookModulePatch)Activator.CreateInstance(patchClass);

            patch.OriginalMethod = originalMethod;

            return patch;
        }

        private Type Build()
        {
            var hookParameters = _hookMethod.GetParameters();

            for (var i = 0; i < hookParameters.Length; i++)
            {
                AddParameter(hookParameters[i], i == 0);
            }

            var hookType = _hookMethod.DeclaringType ?? throw new ArgumentNullException(nameof(_hookMethod));

            //The name shows up in the log. Harmony shares __state between patches whose classes have the same name,
            //which has to be the case for the prefix and the postfix of one hook class
            var name = Clean($"Hook_{_originalType.Name}_{_originalMethod.Name}__{hookType.Name}");
            var nameSpace = hookType.FullName == hookType.Name
                ? "KmyTarkovHooks"
                : $"KmyTarkovHooks.{Clean(hookType.FullName)}";

            var assemblyBuilder =
                AssemblyBuilder.DefineDynamicAssembly(new AssemblyName(name), AssemblyBuilderAccess.Run);

            //Hooks are mostly private methods
            foreach (var assembly in GetUsedAssemblies())
            {
                assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(
                    typeof(IgnoresAccessChecksToAttribute).GetConstructor(new[] { typeof(string) })!,
                    new object[] { assembly }));
            }

            var typeBuilder = assemblyBuilder.DefineDynamicModule("module").DefineType($"{nameSpace}.{name}",
                TypeAttributes.Public | TypeAttributes.Class | TypeAttributes.Sealed, typeof(HookModulePatch));

            typeBuilder.DefineDefaultConstructor(MethodAttributes.Public);

            var patchMethod = typeBuilder.DefineMethod(_hookMethod.Name,
                MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, _hookMethod.ReturnType,
                _patchParameters.Select(x => x.Type).ToArray());

            for (var i = 0; i < _patchParameters.Count; i++)
            {
                patchMethod.DefineParameter(i + 1, ParameterAttributes.None, _patchParameters[i].Name);
            }

            patchMethod.SetCustomAttribute(
                new CustomAttributeBuilder(GetPatchAttribute().GetConstructor(Type.EmptyTypes)!, Array.Empty<object>()));

            var ilGen = patchMethod.GetILGenerator();

            foreach (var load in _loads)
            {
                load(ilGen);
            }

            ilGen.Emit(OpCodes.Call, _hookMethod);

            foreach (var action in _afterCall)
            {
                action(ilGen);
            }

            ilGen.Emit(OpCodes.Ret);

            return typeBuilder.CreateType();
        }

        private Type GetPatchAttribute()
        {
            switch (_patchType)
            {
                case HarmonyPatchType.Prefix:
                    return typeof(PatchPrefixAttribute);
                case HarmonyPatchType.Postfix:
                    return typeof(PatchPostfixAttribute);
                case HarmonyPatchType.Finalizer:
                    return typeof(PatchFinalizerAttribute);
                default:
                    throw new ArgumentOutOfRangeException(nameof(_patchType), _patchType, null);
            }
        }

        private void AddParameter(ParameterInfo parameter, bool isFirst)
        {
            var name = parameter.Name ?? string.Empty;
            var type = parameter.ParameterType;

            if (isFirst && _patchType == HarmonyPatchType.Postfix && _hookMethod.ReturnType != typeof(void) &&
                _hookMethod.ReturnType == type)
            {
                //A postfix that returns a new result gets the old one as first parameter
                PassThrough(name, type);
            }
            else if (name == "__instance")
            {
                if (_originalMethod.IsStatic)
                {
                    LoadDefault(parameter, "the method is static");
                }
                else if (type.IsByRef || _originalType.IsValueType)
                {
                    PassThrough(name, type);
                }
                else
                {
                    Convert(parameter, name, _originalType);
                }
            }
            else if (name == "__result")
            {
                var returnType = AccessTools.GetReturnedType(_originalMethod);

                if (returnType == typeof(void))
                {
                    LoadDefault(parameter, "the method returns nothing");
                }
                else
                {
                    Convert(parameter, name, returnType);
                }
            }
            else if (name.StartsWith("___", StringComparison.Ordinal))
            {
                AddField(parameter, name.Substring(3));
            }
            else if (name.StartsWith("__", StringComparison.Ordinal))
            {
                //__0, __1 ... are the parameters of the original method
                if (int.TryParse(name.Substring(2), NumberStyles.None, CultureInfo.InvariantCulture, out var index))
                {
                    if (index < _originalParameters.Length)
                    {
                        Convert(parameter, name, _originalParameters[index].ParameterType);
                    }
                    else
                    {
                        LoadDefault(parameter, "the method has fewer parameters");
                    }
                }
                else if (HarmonyNames.Contains(name))
                {
                    PassThrough(name, type);
                }
                else
                {
                    LoadDefault(parameter, "Harmony has no such parameter");
                }
            }
            else
            {
                var originalParameter = _originalParameters.FirstOrDefault(x => x.Name == name);

                if (originalParameter == null)
                {
                    LoadDefault(parameter, "the method has no such parameter");
                }
                else
                {
                    Convert(parameter, name, originalParameter.ParameterType);
                }
            }
        }

        private void AddField(ParameterInfo parameter, string fieldName)
        {
            var type = parameter.ParameterType;

            var field = InteropField.Find(_originalType, fieldName);

            if (field == null)
            {
                LoadDefault(parameter, $"{_originalType.Name} has no field {fieldName}");
                return;
            }

            var fieldType = field.FieldType;

            if (!field.IsStatic && _originalMethod.IsStatic)
            {
                LoadDefault(parameter, "the method is static and the field is not");
                return;
            }

            if (!(field is InteropField interopField))
            {
                //A .NET field, which Harmony can load
                Convert(parameter, parameter.Name, fieldType);
                return;
            }

            if (type.IsByRef ? type.GetElementType() != fieldType : !Il2CppCast.CanConvert(fieldType, type))
            {
                LoadDefault(parameter, $"the field is {fieldType}");
                return;
            }

            var property = interopField.Property;
            var getMethod = property.GetGetMethod(true);
            var setMethod = property.GetSetMethod(true);
            var instanceIndex = field.IsStatic ? -1 : AddPatchParameter("__instance", _originalType);

            void LoadField(ILGenerator ilGen)
            {
                if (instanceIndex >= 0)
                {
                    ilGen.Emit(OpCodes.Ldarg, (short)instanceIndex);
                }

                ilGen.Emit(OpCodes.Call, getMethod);
            }

            if (!type.IsByRef)
            {
                _loads.Add(ilGen =>
                {
                    LoadField(ilGen);

                    Il2CppCast.EmitConvert(ilGen, fieldType, type, true);
                });
                return;
            }

            LocalBuilder local = null;

            _loads.Add(ilGen =>
            {
                local = ilGen.DeclareLocal(fieldType);

                LoadField(ilGen);

                ilGen.Emit(OpCodes.Stloc, local);
                ilGen.Emit(OpCodes.Ldloca, local);
            });

            if (setMethod == null || parameter.IsIn)
                return;

            _afterCall.Add(ilGen =>
            {
                if (instanceIndex >= 0)
                {
                    ilGen.Emit(OpCodes.Ldarg, (short)instanceIndex);
                }

                ilGen.Emit(OpCodes.Ldloc, local);
                ilGen.Emit(OpCodes.Call, setMethod);
            });
        }

        /// <summary>
        ///     Take a value from Harmony as the type it has in the game, and convert it to the type the hook wants
        /// </summary>
        private void Convert(ParameterInfo parameter, string patchParameterName, Type originalType)
        {
            var type = parameter.ParameterType;
            var valueType = originalType.IsByRef ? originalType.GetElementType() : originalType;

            if (type.IsByRef)
            {
                //Nothing can be converted behind a reference
                if (type.GetElementType() == valueType)
                {
                    PassThrough(patchParameterName, type);
                }
                else
                {
                    LoadDefault(parameter, $"it is {valueType}, a ref parameter needs exactly that type");
                }

                return;
            }

            if (!Il2CppCast.CanConvert(valueType, type))
            {
                LoadDefault(parameter, $"it is {valueType}");
                return;
            }

            var index = AddPatchParameter(patchParameterName, valueType);

            _loads.Add(ilGen =>
            {
                var patchParameterType = _patchParameters[index].Type;

                ilGen.Emit(OpCodes.Ldarg, (short)index);

                //Two parameters of the hook can use the same value, one of them as ref
                if (patchParameterType.IsByRef)
                {
                    ilGen.Emit(OpCodes.Ldobj, valueType!);
                }

                Il2CppCast.EmitConvert(ilGen, valueType, type, true);
            });
        }

        private void PassThrough(string name, Type type)
        {
            var index = AddPatchParameter(name, type);

            _loads.Add(ilGen =>
                ilGen.Emit(
                    type.IsByRef && !_patchParameters[index].Type.IsByRef ? OpCodes.Ldarga : OpCodes.Ldarg,
                    (short)index));
        }

        private int AddPatchParameter(string name, Type type)
        {
            var index = _patchParameters.FindIndex(x => x.Name == name);

            if (index < 0)
            {
                _patchParameters.Add((name, type));

                return _patchParameters.Count - 1;
            }

            if (type.IsByRef)
            {
                _patchParameters[index] = (name, type);
            }

            return index;
        }

        private void LoadDefault(ParameterInfo parameter, string reason)
        {
            _warnings.Add($"parameter {parameter.Name} is always {(IsNullable(parameter) ? "null" : "default")}, {reason}");

            var type = parameter.ParameterType;

            _loads.Add(ilGen =>
            {
                if (!type.IsByRef && !type.IsValueType)
                {
                    ilGen.Emit(OpCodes.Ldnull);
                    return;
                }

                var local = ilGen.DeclareLocal(type.IsByRef ? type.GetElementType()! : type);

                ilGen.Emit(type.IsByRef ? OpCodes.Ldloca : OpCodes.Ldloc, local);
            });
        }

        private static bool IsNullable(ParameterInfo parameter)
        {
            var type = parameter.ParameterType;

            return !(type.IsByRef ? type.GetElementType()! : type).IsValueType;
        }

        private HashSet<string> GetUsedAssemblies()
        {
            var assemblies = new HashSet<string>
            {
                typeof(HookModulePatch).Assembly.GetName().Name
            };

            void Add(Type type)
            {
                if (type == null)
                    return;

                if (type.HasElementType)
                {
                    Add(type.GetElementType());
                    return;
                }

                assemblies.Add(type.Assembly.GetName().Name);

                foreach (var argument in type.GetGenericArguments())
                {
                    Add(argument);
                }
            }

            Add(_hookMethod.DeclaringType);
            Add(_hookMethod.ReturnType);
            Add(_originalType);

            foreach (var parameter in _hookMethod.GetParameters())
            {
                Add(parameter.ParameterType);
            }

            foreach (var parameter in _patchParameters)
            {
                Add(parameter.Type);
            }

            return assemblies;
        }

        private static string Clean(string name)
        {
            return Regex.Replace(name, @"[^\w]", "_");
        }
    }
}
