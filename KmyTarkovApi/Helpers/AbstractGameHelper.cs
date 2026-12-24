using System;
using Comfort.Common;
using EFT;

// ReSharper disable MemberCanBePrivate.Global

namespace KmyTarkovApi.Helpers
{
    public class AbstractGameHelper
    {
        private static readonly Lazy<AbstractGameHelper> Lazy =
            new Lazy<AbstractGameHelper>(() => new AbstractGameHelper());

        public static AbstractGameHelper Instance => Lazy.Value;

        /// <summary>
        ///     Current game, null outside of one
        /// </summary>
        /// <remarks>
        ///     Read from the game's own singleton. Don't hook the constructor of <see cref="EFT.AbstractGame" />:
        ///     an injected subclass such as Fika's CoopGame has no managed object yet while it runs, so the
        ///     hook fails and the original constructor is skipped along with it
        /// </remarks>
        public AbstractGame AbstractGame =>
            Singleton<AbstractGame>.Instantiated ? Singleton<AbstractGame>.Instance : null;

        private AbstractGameHelper()
        {
        }
    }
}