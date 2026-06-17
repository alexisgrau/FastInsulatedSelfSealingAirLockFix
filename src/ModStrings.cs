namespace FastInsulatedSelfSealingAirLock
{
    // Localizable strings for the mod. The key paths generated from these nested
    // classes (e.g. "FastInsulatedSelfSealingAirLock.ModStrings.Building.NAME")
    // are the msgctxt values used by the .po files in the "translations" folder.
    public class ModStrings
    {
        // Strings shown on the mod's options screen.
        public class Options
        {
            public static LocString MULTIPLIER_TITLE = "Speed Multiplier";

            public static LocString MULTIPLIER_TOOLTIPS = "The multiplier base is the speed of the game's native Manual Airlock.";
        }

        // Strings describing the building itself (build menu, tooltips).
        public class Building
        {
            public static LocString NAME = "Fast Insulated Self Sealing AirLock";

            public static LocString EFFECT = "When set to AUTO or LOCKED, the airlock can be completely isolated from gas, liquid and temperature exchanges on both sides of the airlock.";

            public static LocString DESC = "Nothing special, just SUPER FAST!";
        }
    }
}
