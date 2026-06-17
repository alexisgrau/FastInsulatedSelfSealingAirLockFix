using HarmonyLib;

namespace FastInsulatedSelfSealingAirLock
{
    // Registers the building's strings, tech unlock and build-menu entry while the
    // game's database is being initialised.
    [HarmonyPatch(typeof(Db), "Initialize")]
    public class Db_Initialize
    {
        public static void Prefix()
        {
            string prefix = "STRINGS.BUILDINGS.PREFABS." + FastInsulatedSelfSealingAirLockConfig.ID.ToUpper() + ".";
            Strings.Add(new string[] { prefix + "NAME", ModStrings.Building.NAME });
            Strings.Add(new string[] { prefix + "EFFECT", ModStrings.Building.EFFECT });
            Strings.Add(new string[] { prefix + "DESC", ModStrings.Building.DESC });
        }

        public static void Postfix()
        {
            // Unlock the building with the Temperature Modulation research.
            Tech tech = Db.Get().Techs.TryGet(FastInsulatedSelfSealingAirLockConfig.tech);
            if (tech != null)
            {
                tech.unlockedItemIDs.Add(FastInsulatedSelfSealingAirLockConfig.ID);
            }

            // Place the building in the Base/Doors category, after the Pressure Door.
            ModUtil.AddBuildingToPlanScreen(
                new HashedString(FastInsulatedSelfSealingAirLockConfig.category),
                FastInsulatedSelfSealingAirLockConfig.ID,
                "doors",
                FastInsulatedSelfSealingAirLockConfig.afterBuildingId,
                (ModUtil.BuildingOrdering)1);
        }
    }
}
