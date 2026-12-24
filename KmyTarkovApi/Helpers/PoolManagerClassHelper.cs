using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Diz.Jobs;
using EFT;
using KmyTarkovReflection;
using SPTushonka.Reflection.Il2Cpp;
using CancellationToken = Il2CppSystem.Threading.CancellationToken;

// ReSharper disable MemberCanBeMadeStatic.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovApi.Helpers
{
    public class PoolManagerClassHelper
    {
        private static readonly Lazy<PoolManagerClassHelper> Lazy =
            new Lazy<PoolManagerClassHelper>(() => new PoolManagerClassHelper());

        public static PoolManagerClassHelper Instance => Lazy.Value;

        public static JobPriorityData JobPriorityHelper => JobPriorityData.Instance;

        public ObjectsFactory PoolManagerClass { get; private set; }

        public readonly RefHelper.HookRef Constructor;

        private PoolManagerClassHelper()
        {
            //The interop adds constructors of its own, one takes the pointer to the object
            Constructor = RefHelper.HookRef.Create(typeof(ObjectsFactory).GetConstructors()
                .Single(x => x.GetParameters().FirstOrDefault()?.Name == "easyAssets"));
        }

        [EFTHelperHook]
        private void Hook()
        {
            Constructor.Add(this, nameof(OnConstructor));
        }

        private static void OnConstructor(ObjectsFactory __instance)
        {
            Instance.PoolManagerClass = __instance;
        }

        public Task LoadBundlesAndCreatePools(ObjectsFactory instance, ObjectsFactory.PoolsCategory poolsCategory,
            ObjectsFactory.AssemblyType assemblyType, ICollection<ResourceKey> resources, YieldDelegate yield,
            Il2CppSystem.IProgress<InitLevelProgress> progress = null, CancellationToken ct = null)
        {
            return instance.LoadBundlesAndCreatePools(poolsCategory, assemblyType,
                resources.ToIl2CppList().Cast<Il2CppSystem.Collections.Generic.ICollection<ResourceKey>>(), yield,
                progress, ct ?? CancellationToken.None).AsManaged();
        }

        public class JobPriorityData
        {
            private static readonly Lazy<JobPriorityData> Lazy =
                new Lazy<JobPriorityData>(() => new JobPriorityData());

            public static JobPriorityData Instance => Lazy.Value;

            public YieldDelegate General => JobYieldPriority.General;

            public YieldDelegate Low => JobYieldPriority.Low;

            public YieldDelegate Immediate => JobYieldPriority.Immediate;
        }
    }
}
