using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovReflection.Patching
{
    public static class HookPatch
    {
        private static readonly object Lock = new object();

        private static readonly ManualLogSource LogSource = Logger.CreateLogSource(nameof(HookPatch));

        private static readonly Dictionary<(MethodBase, MethodInfo, HarmonyPatchType), HookModulePatch>
            HookDictionary = new Dictionary<(MethodBase, MethodInfo, HarmonyPatchType), HookModulePatch>();

        /// <summary>
        ///     Add a Hook Patch by <see cref="Delegate" />
        /// </summary>
        /// <remarks>It can make your method parameter still output null if Original Method does not exist parameter</remarks>
        /// <param name="originalMethod"></param>
        /// <param name="hookDelegate"></param>
        /// <param name="patchType"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="Exception"></exception>
        public static void Add(MethodBase originalMethod, Delegate hookDelegate,
            HarmonyPatchType patchType = HarmonyPatchType.Postfix)
        {
            if (hookDelegate == null)
            {
                throw new ArgumentNullException(nameof(hookDelegate));
            }

            Add(originalMethod, hookDelegate.Method, patchType);
        }

        /// <summary>
        ///     Add a Hook Patch by <see cref="MethodInfo" />
        ///     <para>Adding the same hook twice does nothing</para>
        /// </summary>
        /// <remarks>It can make your method parameter still output null if Original Method does not exist parameter</remarks>
        /// <param name="originalMethod"></param>
        /// <param name="hookMethod"></param>
        /// <param name="patchType">Only Prefix, Postfix and Finalizer exist on IL2CPP</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="NotSupportedException"></exception>
        /// <exception cref="Exception"></exception>
        public static void Add(MethodBase originalMethod, MethodInfo hookMethod,
            HarmonyPatchType patchType = HarmonyPatchType.Postfix)
        {
            Check(originalMethod, hookMethod);

            switch (patchType)
            {
                case HarmonyPatchType.Prefix:
                case HarmonyPatchType.Postfix:
                case HarmonyPatchType.Finalizer:
                    break;
                case HarmonyPatchType.All:
                    throw new Exception("Can't Patch All Type");
                case HarmonyPatchType.Transpiler:
                case HarmonyPatchType.ILManipulator:
                    throw new NotSupportedException(
                        $"{Describe(hookMethod)}: {patchType} can't change {Describe(originalMethod)}, game methods are native code on SPT 5.0. Use a prefix or a postfix");
                case HarmonyPatchType.ReversePatch:
                    throw new NotSupportedException(
                        $"{Describe(hookMethod)}: a hook can't be a reverse patch, use a ModulePatch with [PatchReverse]");
                default:
                    throw new ArgumentOutOfRangeException(nameof(patchType), patchType, null);
            }

            lock (Lock)
            {
                var key = (originalMethod, hookMethod, patchType);

                if (!HookDictionary.TryGetValue(key, out var patch))
                {
                    patch = HookPatchBuilder.Create(originalMethod, hookMethod, patchType, out var warnings);

                    foreach (var warning in warnings)
                    {
                        LogSource.LogWarning(
                            $"{Describe(hookMethod)}, hooked to {Describe(originalMethod)}: {warning}");
                    }

                    HookDictionary.Add(key, patch);
                }

                if (!patch.IsActive)
                {
                    patch.Enable();
                }
            }
        }

        /// <summary>
        ///     Remove a Hook Patch by <see cref="Delegate" />
        /// </summary>
        /// <param name="originalMethod"></param>
        /// <param name="hookDelegate"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="Exception"></exception>
        public static void Remove(MethodBase originalMethod, Delegate hookDelegate)
        {
            if (hookDelegate == null)
            {
                throw new ArgumentNullException(nameof(hookDelegate));
            }

            Remove(originalMethod, hookDelegate.Method);
        }

        /// <summary>
        ///     Remove a Hook Patch by <see cref="MethodInfo" />
        /// </summary>
        /// <param name="originalMethod"></param>
        /// <param name="hookMethod"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="Exception"></exception>
        public static void Remove(MethodBase originalMethod, MethodInfo hookMethod)
        {
            Check(originalMethod, hookMethod);

            lock (Lock)
            {
                foreach (var pair in HookDictionary.Where(x =>
                             x.Key.Item1 == originalMethod && x.Key.Item2 == hookMethod && x.Value.IsActive))
                {
                    pair.Value.Disable();
                }
            }
        }

        private static void Check(MethodBase originalMethod, MethodInfo hookMethod)
        {
            if (originalMethod == null)
            {
                throw new ArgumentNullException(nameof(originalMethod));
            }

            if (originalMethod.DeclaringType == null)
            {
                throw new ArgumentNullException(nameof(originalMethod.DeclaringType));
            }

            if (hookMethod == null)
            {
                throw new ArgumentNullException(nameof(hookMethod));
            }

            if (hookMethod.DeclaringType == null)
            {
                throw new ArgumentNullException(nameof(hookMethod.DeclaringType));
            }

            if (!hookMethod.IsStatic)
            {
                throw new Exception($"{hookMethod.DeclaringType.Name}_{hookMethod.Name} is not Static");
            }
        }

        private static string Describe(MethodBase method)
        {
            return $"{method.DeclaringType?.FullName}.{method.Name}";
        }
    }
}
