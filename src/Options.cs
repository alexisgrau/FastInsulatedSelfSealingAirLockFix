using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace FastInsulatedSelfSealingAirLock
{
    // Persisted, user-editable mod options (saved to config.json by PLib).
    // Changing a value requires a game restart to take effect.
    [RestartRequired]
    [JsonObject(MemberSerialization.OptIn)]
    public class Options
    {
        // Animation speed multiplier applied to the airlock, relative to the
        // vanilla Manual Airlock speed. Allowed range: 1x .. 20x.
        [Option("ModStrings.Options.MULTIPLIER_TITLE", "ModStrings.Options.MULTIPLIER_TOOLTIPS", null)]
        [Limit(1.0, 20.0)]
        [JsonProperty]
        public int Multiplier { get; set; }

        public Options()
        {
            // Default speed multiplier.
            this.Multiplier = 5;
        }
    }
}
