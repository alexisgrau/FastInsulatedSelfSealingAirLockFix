using System.Collections.Generic;
using HarmonyLib;

namespace FastInsulatedSelfSealingAirLock
{
    // Patches the game's Door.SetSimState so that, for this specific airlock,
    // the occupied cells are flagged as fully sealed/insulated when the door is
    // closed (AUTO or LOCKED) and unsealed when it is open.
    [HarmonyPatch(typeof(Door), "SetSimState")]
    public class Door_SetSimState
    {
        public static void Prefix(Door __instance, bool is_door_open, IList<int> cells)
        {
            // Only act on our custom airlock, never on vanilla doors.
            if (KPrefabIDExtensions.PrefabID(__instance) != FastInsulatedSelfSealingAirLockConfig.ID)
            {
                return;
            }

            for (int i = 0; i < cells.Count; i++)
            {
                int cell = cells[i];
                SimMessages.SetInsulation(cell, 0f);

                // Read the door's current control state via reflection (private field).
                if (Traverse.Create(__instance).Field("controlState").GetValue<Door.ControlState>() != Door.ControlState.Opened)
                {
                    // FIX (U59+): SimMessages.SetCellProperties / ClearCellProperties
                    // gained a third "callbackIdx" parameter. Passing -1 means
                    // "no callback", matching what the base game now does. The old
                    // two-argument overload no longer exists, which caused the
                    // MissingMethodException this mod was crashing with.
                    SimMessages.SetCellProperties(cell, 7, -1);
                }
                else
                {
                    SimMessages.ClearCellProperties(cell, 7, -1);
                }
            }
        }
    }
}
