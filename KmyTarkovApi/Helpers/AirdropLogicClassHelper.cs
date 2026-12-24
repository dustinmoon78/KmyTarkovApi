using System;
using EFT.Airdrop;
using KmyTarkovReflection;

// ReSharper disable MemberHidesStaticFromOuterClass
// ReSharper disable NotAccessedField.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovApi.Helpers
{
    public class AirdropLogicClassHelper
    {
        private static readonly Lazy<AirdropLogicClassHelper> Lazy =
            new Lazy<AirdropLogicClassHelper>(() => new AirdropLogicClassHelper());

        public static AirdropLogicClassHelper Instance => Lazy.Value;

        /// <summary>
        ///     ClientAirDrop.CheckSurface, looks for the ground below the airdrop
        /// </summary>
        public readonly RefHelper.HookRef RaycastGround;

        private AirdropLogicClassHelper()
        {
            var airdropLogicClassType = typeof(ClientAirDrop);

            RaycastGround = RefHelper.HookRef.Create(airdropLogicClassType, "CheckSurface");
        }
    }
}