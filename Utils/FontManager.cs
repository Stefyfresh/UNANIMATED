using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace UNANIMATED.Utils
{
    public static class FontManager
    {
        private static List<TMP_FontAsset> discoveredFonts;

        public static void InitializeFonts()
        {
            discoveredFonts ??= Resources.FindObjectsOfTypeAll<TMP_FontAsset>().ToList();
        }


        public static bool TryGetFont(FontOption fontToSearch, out TMP_FontAsset font)
        {
            if (discoveredFonts == null)
            {
                font = null;
                return false;
            }

            string fontName = FontOptionToName(fontToSearch);
            font = discoveredFonts.FirstOrDefault(f => f.name.Equals(fontName, System.StringComparison.Ordinal));

            if (font == null) return false;
            else return true;
        }


        private static string FontOptionToName(FontOption fontOption)
        {
            return fontOption switch
            {
                FontOption.LiberationSans => "LiberationSans SDF",
                FontOption.Mostwasted => "Mostwasted SDF",
                FontOption.PermanentMarker => "PermanentMarker-Regular SDF",
                FontOption.LondrinaSolid => "LondrinaSolid-Regular SDF",
                FontOption.NikkyouSans => "NikkyouSans-B6aV SDF",
                FontOption.RubikMonoOne => "RubikMonoOne-Regular SDF",
                FontOption.ZCOOLKuaiLe => "ZCOOLKuaiLe-Regular SDF",
                FontOption.MochiyPopOne => "MochiyPopOne-Regular SDF",
                FontOption.Jua => "Jua-Regular SDF",
                _ => ""
            };
        }
    }
}