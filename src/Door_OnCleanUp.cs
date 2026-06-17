using HarmonyLib;

namespace FastInsulatedSelfSealingAirLock
{
    // When the airlock is deconstructed/removed, clear the sealed-cell flags it
    // set, so the freed cells return to normal simulation behaviour.
    [HarmonyPatch(typeof(Door), "OnCleanUp")]
    public class Door_OnCleanUp
    {
        public static void Prefix(Door __instance)
        {
            int[] placementCells = __instance.building.PlacementCells;
            for (int i = 0; i < placementCells.Length; i++)
            {
                // FIX (U59+): third "callbackIdx" parameter added by the game; -1 = no callback.
                SimMessages.ClearCellProperties(placementCells[i], 7, -1);
            }
        }
    }
}
