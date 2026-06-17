using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Database;
using PeterHan.PLib.Options;

namespace FastInsulatedSelfSealingAirLock
{
    // Mod entry point. Oxygen Not Included discovers the nested UserMod2 class
    // and calls OnLoad exactly once, right after the assembly is loaded.
    internal class OnLoad
    {
        public class Patch : UserMod2
        {
            public override void OnLoad(Harmony harmony)
            {
                // Apply every [HarmonyPatch] class found in this assembly.
                base.OnLoad(harmony);

                // Initialise PLib; required before using its options/localization helpers.
                PUtil.InitLibrary(true);

                // Load the .po translation files shipped in the "translations" folder.
                new PLocalization().Register(null);

                // Register the localized string keys declared in ModStrings.
                LocString.CreateLocStringKeys(typeof(ModStrings), "");

                // Wire up the in-game mod options screen (see Options).
                new POptions().RegisterOptions(this, typeof(Options));
            }
        }
    }
}
