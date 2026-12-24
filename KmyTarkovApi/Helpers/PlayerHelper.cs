using System;
using System.Collections.Generic;
using AnimationSystem;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppSystem.Threading.Tasks;
using KmyTarkovReflection;
using UnityEngine;
using Grid = EFT.InventoryLogic.Grid;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable MemberCanBeMadeStatic.Global
// ReSharper disable MemberHidesStaticFromOuterClass
// ReSharper disable NotAccessedField.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovApi.Helpers
{
    public class PlayerHelper
    {
        private static readonly Lazy<PlayerHelper> Lazy = new Lazy<PlayerHelper>(() => new PlayerHelper());

        public static PlayerHelper Instance => Lazy.Value;

        public Player Player { get; private set; }

        public FirearmControllerData FirearmControllerHelper => FirearmControllerData.Instance;

        public WeaponData WeaponHelper => WeaponData.Instance;

        public ArmorComponentData ArmorComponentHelper => ArmorComponentData.Instance;

        public InventoryData InventoryHelper => InventoryData.Instance;

        public HealthControllerData HealthControllerHelper => HealthControllerData.Instance;

        public QuestControllerData AbstractQuestControllerClassHelper =>
            QuestControllerData.Instance;

        public ConditionCounterCreatorData ConditionCounterCreatorHelper => ConditionCounterCreatorData.Instance;

        public ConditionCounterTemplateData ConditionCounterTemplateHelper => ConditionCounterTemplateData.Instance;

        public GamePlayerOwnerData GamePlayerOwnerHelper => GamePlayerOwnerData.Instance;

        /// <summary>
        ///     Init Action
        /// </summary>
        public readonly RefHelper.HookRef Init;

        /// <summary>
        ///     Dispose Action
        /// </summary>
        public readonly RefHelper.HookRef Dispose;

        public readonly RefHelper.HookRef OnDead;

        public readonly RefHelper.HookRef ApplyDamageInfo;

        /// <summary>
        ///     Fika.Core.Main.Players.ObservedPlayer.ApplyShot, <see langword="null" /> without Fika
        /// </summary>
        public readonly RefHelper.HookRef ObservedCoopApplyShot;

        /// <summary>
        ///     Fika.Core.Main.Players.ObservedPlayer.ApplyClientShot, <see langword="null" /> without Fika
        /// </summary>
        /// <remarks>
        ///     Runs instead of <see cref="ObservedCoopApplyShot" /> when this client isn't the host
        /// </remarks>
        public readonly RefHelper.HookRef ObservedCoopApplyClientShot;

        public readonly RefHelper.HookRef OnBeenKilledByAggressor;

        public readonly RefHelper.HookRef OnPhraseTold;

        /// <summary>
        ///     Fika.Core.Main.Players.ObservedPlayer.OnPhraseTold, <see langword="null" /> without Fika
        /// </summary>
        public readonly RefHelper.HookRef ObservedCoopOnPhraseTold;

        public readonly RefHelper.HookRef SetPropVisibility;

        private PlayerHelper()
        {
            var playerType = typeof(Player);

            Init = RefHelper.HookRef.Create(playerType, "Init");
            Dispose = RefHelper.HookRef.Create(playerType, "Dispose");
            OnDead = RefHelper.HookRef.Create(playerType, "OnDead");
            ApplyDamageInfo = RefHelper.HookRef.Create(playerType, "ApplyDamageInfo");
            OnBeenKilledByAggressor = RefHelper.HookRef.Create(playerType, "OnBeenKilledByAggressor");
            OnPhraseTold = RefHelper.HookRef.Create(playerType, "OnPhraseTold");
            SetPropVisibility = RefHelper.HookRef.Create(playerType, "SetPropVisibility");

            if (EFTVersion.IsFika)
            {
                var observedCoopPlayerType = RefTool.GetPluginType(EFTPlugins.FikaCore,
                    "Fika.Core.Main.Players.ObservedPlayer");

                ObservedCoopApplyShot = RefHelper.HookRef.Create(observedCoopPlayerType, "ApplyShot");
                ObservedCoopApplyClientShot = RefHelper.HookRef.Create(observedCoopPlayerType, "ApplyClientShot");
                ObservedCoopOnPhraseTold = RefHelper.HookRef.Create(observedCoopPlayerType, "OnPhraseTold");
            }
        }

        [EFTHelperHook]
        private void Hook()
        {
            Init.Add(this, nameof(OnInit));
        }

        private static void OnInit(Player __instance, Task __result)
        {
            HookTask.Then(__result, () =>
            {
                if (__instance.IsYourPlayer)
                {
                    Instance.Player = __instance;
                }
            });
        }

        public bool CoopGetBleedBlock(Player instance, EBodyPartColliderType colliderType)
        {
            return instance.IsBleedingBlockedByLightArmor(colliderType);
        }

        public class FirearmControllerData
        {
            private static readonly Lazy<FirearmControllerData> Lazy =
                new Lazy<FirearmControllerData>(() => new FirearmControllerData());

            public static FirearmControllerData Instance => Lazy.Value;

            public Player.FirearmController FirearmController =>
                PlayerHelper.Instance.Player?.HandsController as Player.FirearmController;

            public readonly RefHelper.HookRef InitiateShot;

            private FirearmControllerData()
            {
                var playerFirearmControllerType = typeof(Player.FirearmController);

                InitiateShot = RefHelper.HookRef.Create(playerFirearmControllerType, "InitiateShot");
            }
        }

        public class ArmorComponentData
        {
            private static readonly Lazy<ArmorComponentData> Lazy =
                new Lazy<ArmorComponentData>(() => new ArmorComponentData());

            public static ArmorComponentData Instance => Lazy.Value;

            public readonly RefHelper.HookRef ApplyDamage;

            private ArmorComponentData()
            {
                var armorComponentType = typeof(ArmorComponent);

                ApplyDamage = RefHelper.HookRef.Create(armorComponentType, "ApplyDamage");
            }
        }

        public class InventoryData
        {
            private static readonly Lazy<InventoryData> Lazy = new Lazy<InventoryData>(() => new InventoryData());

            public static InventoryData Instance => Lazy.Value;

            public Inventory Inventory => PlayerHelper.Instance.Player?.Inventory;

            public List<Grid> EquipmentGrids
            {
                get
                {
                    var equipment = Inventory?.Equipment;

                    if (equipment == null)
                        return null;

                    var list = new List<Grid>();

                    foreach (var slotName in new[]
                             {
                                 EquipmentSlot.TacticalVest, EquipmentSlot.SecuredContainer, EquipmentSlot.Backpack,
                                 EquipmentSlot.Pockets
                             })
                    {
                        if (equipment.GetSlot(slotName)?.ContainedItem is CompoundItem gear)
                        {
                            foreach (var grid in gear.Grids)
                            {
                                list.Add(grid);
                            }
                        }
                    }

                    return list;
                }
            }

            public List<Item> EquipmentItems
            {
                get
                {
                    var equipmentGrids = EquipmentGrids;

                    if (equipmentGrids == null)
                        return null;

                    var list = new List<Item>();

                    foreach (var grid in equipmentGrids)
                    {
                        foreach (var item in grid.Items)
                        {
                            list.Add(item);
                        }
                    }

                    return list;
                }
            }

            public HashSet<MongoID> EquipmentItemHashSet
            {
                get
                {
                    var equipmentGrids = EquipmentGrids;

                    if (equipmentGrids == null)
                        return null;

                    var hashSet = new HashSet<MongoID>();

                    // ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
                    foreach (var grid in equipmentGrids)
                    {
                        foreach (var item in grid.Items)
                        {
                            hashSet.Add(item.TemplateId);
                        }
                    }

                    return hashSet;
                }
            }

            public List<Grid> QuestRaidItemsGrids
            {
                get
                {
                    var questRaidItems = Inventory?.QuestRaidItems;

                    if (questRaidItems == null)
                        return null;

                    var list = new List<Grid>();

                    // ReSharper disable once LoopCanBeConvertedToQuery
                    foreach (var grid in questRaidItems.Grids)
                    {
                        list.Add(grid);
                    }

                    return list;
                }
            }

            public List<Item> QuestRaidItemsItems
            {
                get
                {
                    var questRaidItemsGrids = QuestRaidItemsGrids;

                    if (questRaidItemsGrids == null)
                        return null;

                    var list = new List<Item>();

                    foreach (var grid in questRaidItemsGrids)
                    {
                        foreach (var item in grid.Items)
                        {
                            list.Add(item);
                        }
                    }

                    return list;
                }
            }

            public HashSet<MongoID> QuestRaidItemHashSet
            {
                get
                {
                    var questRaidItemsGrids = QuestRaidItemsGrids;

                    if (questRaidItemsGrids == null)
                        return null;

                    var hashSet = new HashSet<MongoID>();

                    // ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
                    foreach (var grid in questRaidItemsGrids)
                    {
                        foreach (var item in grid.Items)
                        {
                            hashSet.Add(item.TemplateId);
                        }
                    }

                    return hashSet;
                }
            }

            private InventoryData()
            {
            }
        }

        public class WeaponData
        {
            private static readonly Lazy<WeaponData> Lazy = new Lazy<WeaponData>(() => new WeaponData());

            public static WeaponData Instance => Lazy.Value;

            public Weapon Weapon => FirearmControllerData.Instance.FirearmController?.Item;

            public Launcher UnderbarrelWeapon =>
                FirearmControllerData.Instance.FirearmController?.UnderbarrelWeapon;

            public Animator WeaponAnimator =>
                RefAnimator.GetValue(PlayerHelper.Instance.Player?.ArmsAnimatorCommon);

            public Animator LauncherAnimator =>
                RefAnimator.GetValue(PlayerHelper.Instance.Player?.UnderbarrelWeaponArmsAnimator);

            /// <summary>
            ///     UnityAnimatorWrapper.Animator
            /// </summary>
            public readonly RefHelper.PropertyRef<object, Animator> RefAnimator;

            private WeaponData()
            {
                RefAnimator = RefHelper.PropertyRef<object, Animator>.Create(typeof(UnityAnimatorWrapper), "Animator");
            }
        }

        public class HealthControllerData
        {
            private static readonly Lazy<HealthControllerData> Lazy =
                new Lazy<HealthControllerData>(() => new HealthControllerData());

            public static HealthControllerData Instance => Lazy.Value;

            public IHealthController HealthController => PlayerHelper.Instance.Player?.HealthController;

            public readonly RefHelper.PropertyRef<IHealthController, ValueStruct> RefHydration;

            public readonly RefHelper.PropertyRef<IHealthController, ValueStruct> RefEnergy;

            /// <summary>
            ///     Fika.Core.Main.ClientClasses.ClientHealthController, <see langword="null" /> without Fika
            /// </summary>
            private readonly Type _coopHealthControllerType;

            private HealthControllerData()
            {
                var baseHealthControllerType = typeof(IBaseHealthController);

                RefHydration =
                    RefHelper.PropertyRef<IHealthController, ValueStruct>.Create(baseHealthControllerType, "Hydration");
                RefEnergy =
                    RefHelper.PropertyRef<IHealthController, ValueStruct>.Create(baseHealthControllerType, "Energy");

                if (!EFTVersion.IsFika)
                    return;

                _coopHealthControllerType = RefTool.GetPluginType(EFTPlugins.FikaCore,
                    "Fika.Core.Main.ClientClasses.ClientHealthController");
            }

            public ValueStruct GetBodyPartHealth(IHealthController instance, EBodyPart bodyPart, bool rounded = false)
            {
                return instance.GetBodyPartHealth(bodyPart, rounded);
            }

            public float CoopApplyDamage(ActiveHealthController instance, EBodyPart bodyPart, float damage,
                DamageInfo damageInfo)
            {
                return instance.ApplyDamage(bodyPart, damage, damageInfo);
            }

            public ActiveHealthController CoopHealthControllerCreate(Profile.HealthInfo healthInfo,
                Player player, InventoryController inventoryController,
                SkillManager skillManager, bool aiHealth)
            {
                if (_coopHealthControllerType == null)
                {
                    throw new InvalidOperationException("Fika is not installed");
                }

                return (ActiveHealthController)Activator.CreateInstance(_coopHealthControllerType, healthInfo, player,
                    inventoryController,
                    skillManager, aiHealth);
            }

            /// <summary>
            ///     Fika.Core.Main.ObservedClasses.ObservedHealthController overrides Store
            /// </summary>
            public Profile.HealthInfo ObservedCoopStore(NetworkHealthController instance,
                Profile.HealthInfo healthInfo = null)
            {
                return instance.Store(healthInfo);
            }
        }

        public class QuestControllerData
        {
            private static readonly Lazy<QuestControllerData> Lazy =
                new Lazy<QuestControllerData>(() => new QuestControllerData());

            public static QuestControllerData Instance => Lazy.Value;

            public QuestController AbstractQuestControllerClass =>
                RefAbstractQuestControllerClass.GetValue(PlayerHelper.Instance.Player);

            public QuestBook Quests => RefQuests.GetValue(AbstractQuestControllerClass);

            public readonly RefHelper.PropertyRef<Player, QuestController> RefAbstractQuestControllerClass;

            public readonly RefHelper.PropertyRef<QuestController, QuestBook> RefQuests;

            public readonly RefHelper.HookRef OnConditionValueChanged;

            private QuestControllerData()
            {
                RefAbstractQuestControllerClass =
                    RefHelper.PropertyRef<Player, QuestController>.Create("QuestController");

                RefQuests =
                    RefHelper.PropertyRef<QuestController, QuestBook>.Create("Quests");

                var abstractQuestControllerClassBaseType = typeof(QuestController).BaseType;

                OnConditionValueChanged =
                    RefHelper.HookRef.Create(abstractQuestControllerClassBaseType, "OnConditionValueChanged");
            }
        }

        public class ConditionCounterCreatorData
        {
            private static readonly Lazy<ConditionCounterCreatorData> Lazy =
                new Lazy<ConditionCounterCreatorData>(() => new ConditionCounterCreatorData());

            public static ConditionCounterCreatorData Instance => Lazy.Value;

            public readonly
                RefHelper.FieldRef<ConditionCounterCreator, ConditionCounterCreator.ConditionCounterTemplate>
                RefTemplateConditions;

            private ConditionCounterCreatorData()
            {
                RefTemplateConditions =
                    RefHelper.FieldRef<ConditionCounterCreator, ConditionCounterCreator.ConditionCounterTemplate>
                        .Create("_templateConditions");
            }
        }

        public class ConditionCounterTemplateData
        {
            private static readonly Lazy<ConditionCounterTemplateData> Lazy =
                new Lazy<ConditionCounterTemplateData>(() => new ConditionCounterTemplateData());

            public static ConditionCounterTemplateData Instance => Lazy.Value;

            public readonly RefHelper.FieldRef<ConditionCounterCreator.ConditionCounterTemplate, ConditionCollection>
                RefConditions;

            private ConditionCounterTemplateData()
            {
                RefConditions =
                    RefHelper.FieldRef<ConditionCounterCreator.ConditionCounterTemplate, ConditionCollection>.Create(
                        "Conditions");
            }
        }

        public class GamePlayerOwnerData
        {
            private static readonly Lazy<GamePlayerOwnerData> Lazy =
                new Lazy<GamePlayerOwnerData>(() => new GamePlayerOwnerData());

            public static GamePlayerOwnerData Instance => Lazy.Value;

            public GamePlayerOwner GamePlayerOwner { get; internal set; }

            private GamePlayerOwnerData()
            {
            }
        }
    }
}