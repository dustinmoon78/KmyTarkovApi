using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

// ReSharper disable UnusedMember.Global

namespace KmyTarkovReflection.Patching
{
    /// <summary>
    ///     A patch with more than one original method
    /// </summary>
    /// <remarks>
    ///     Call <see cref="Enable" /> on it yourself, SPT's PatchManager only knows patches with one original method
    /// </remarks>
    public abstract class ModulePatchs : BaseModulePatch
    {
        private readonly List<MethodBase> _enabledTargets = new List<MethodBase>();

        private MethodBase _currentTarget;

        protected ModulePatchs()
        {
        }

        protected ModulePatchs(string name = null) : base(name)
        {
        }

        protected sealed override MethodBase GetTargetMethod()
        {
            return _currentTarget ??
                   throw new InvalidOperationException(
                       $"{GetType().Name}: call Enable() and Disable() on a {nameof(ModulePatchs)}, not on its base type");
        }

        /// <summary>
        ///     Get original methods
        /// </summary>
        /// <returns></returns>
        protected abstract IEnumerable<MethodBase> GetTargetMethods();

        /// <summary>
        ///     Apply patchs to target
        /// </summary>
        public new virtual void Enable()
        {
            var targets = GetTargetMethods()?.Where(x => x != null).Distinct().ToArray();

            if (targets == null || targets.Length == 0)
            {
                throw new InvalidOperationException($"{GetType().Name}: TargetMethods is null");
            }

            foreach (var target in targets)
            {
                if (_enabledTargets.Contains(target))
                    continue;

                ForTarget(target, base.Enable);

                _enabledTargets.Add(target);
            }
        }

        /// <summary>
        ///     Remove applied patchs from target
        /// </summary>
        public new virtual void Disable()
        {
            foreach (var target in _enabledTargets.ToArray())
            {
                ForTarget(target, base.Disable);

                _enabledTargets.Remove(target);
            }
        }

        private void ForTarget(MethodBase target, Action action)
        {
            _currentTarget = target;

            try
            {
                action();
            }
            finally
            {
                _currentTarget = null;
            }
        }
    }
}
