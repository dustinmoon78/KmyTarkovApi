using System.ComponentModel;
using System.Reflection;
using SPTushonka.Reflection.Patching;

namespace KmyTarkovReflection.Patching
{
    /// <summary>
    ///     Base class of the patches <see cref="HookPatch" /> generates, not meant for your own patches
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public abstract class HookModulePatch : ModulePatch
    {
        internal MethodBase OriginalMethod { get; set; }

        protected override MethodBase GetTargetMethod()
        {
            return OriginalMethod;
        }
    }
}
