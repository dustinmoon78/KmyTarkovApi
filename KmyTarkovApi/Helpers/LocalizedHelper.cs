using System;
using EFT;

// ReSharper disable MemberCanBeMadeStatic.Global
// ReSharper disable UnusedMember.Global

namespace KmyTarkovApi.Helpers
{
    public class LocalizedHelper
    {
        private static readonly Lazy<LocalizedHelper> Lazy = new Lazy<LocalizedHelper>(() => new LocalizedHelper());

        public static LocalizedHelper Instance => Lazy.Value;

        private LocalizedHelper()
        {
        }

        public string Localized(string id, string prefix = null)
        {
            return LocalizationExtensions.Localized(id, prefix);
        }

        public string Localized(string id, EStringCase @case)
        {
            return LocalizationExtensions.Localized(id, @case);
        }

        public string Transliterate(string text)
        {
            return Transliteration.Transliterate(text);
        }
    }
}
