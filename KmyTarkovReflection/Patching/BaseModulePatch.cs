using System;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

// ReSharper disable UnusedMember.Global

namespace KmyTarkovReflection.Patching
{
    //SPT disables mods that patch without its ModulePatch, and ModulePatch looks for its own attributes.
    //These derive from them, so patches written against KmyTarkovReflection.Patching keep compiling and are found

    /// <inheritdoc />
    [AttributeUsage(AttributeTargets.Method)]
    public class PatchReverseAttribute : SPTushonka.Reflection.Patching.PatchReverseAttribute
    {
        public PatchReverseAttribute(HarmonyReversePatchType type = HarmonyReversePatchType.Original) : base(type)
        {
        }
    }

    /// <inheritdoc />
    [AttributeUsage(AttributeTargets.Method)]
    public class PatchPrefixAttribute : SPTushonka.Reflection.Patching.PatchPrefixAttribute
    {
    }

    /// <inheritdoc />
    [AttributeUsage(AttributeTargets.Method)]
    public class PatchPostfixAttribute : SPTushonka.Reflection.Patching.PatchPostfixAttribute
    {
    }

    /// <inheritdoc />
    [AttributeUsage(AttributeTargets.Method)]
    public class PatchFinalizerAttribute : SPTushonka.Reflection.Patching.PatchFinalizerAttribute
    {
    }

    [Obsolete("Game methods are native code on SPT 5.0, there is no IL to change. Use a prefix or a postfix", true)]
    [AttributeUsage(AttributeTargets.Method)]
    public class PatchTranspilerAttribute : Attribute
    {
    }

    [Obsolete("Game methods are native code on SPT 5.0, there is no IL to change. Use a prefix or a postfix", true)]
    [AttributeUsage(AttributeTargets.Method)]
    public class PatchILManipulatorAttribute : Attribute
    {
    }

    /// <summary>
    ///     A <see cref="ModulePatch" />, kept so patches that derive from this class still compile
    /// </summary>
    public abstract class BaseModulePatch : ModulePatch
    {
        protected BaseModulePatch()
        {
        }

        protected BaseModulePatch(string name = null) : base(name)
        {
        }
    }
}
