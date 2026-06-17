using PeterHan.PLib.Options;
using TUNING;
using UnityEngine;

namespace FastInsulatedSelfSealingAirLock
{
    // Building definition for the custom airlock. Oxygen Not Included discovers
    // every IBuildingConfig implementation by reflection, so the class name is
    // free to choose; the building is identified at runtime by the ID constant.
    //
    // NOTE: this class is intentionally NOT named "Door" so that unqualified
    // references to the game's own "Door" type below resolve correctly. (The
    // decompiled source named it "Door", which collided with the game type.)
    internal class FastInsulatedSelfSealingAirLockConfig : IBuildingConfig
    {
        // Stable prefab ID. Kept identical to the original mod so airlocks already
        // placed in existing saves keep working with this fixed build.
        public const string ID = "FastInsulatedSelfSealingAirLock";

        public const string category = "Base";

        public const string afterBuildingId = "PressureDoor";

        public const string tech = "TemperatureModulation";

        // Animation speed multiplier, read from the mod options.
        private readonly int Multiplier = SingletonOptions<Options>.Instance.Multiplier;

        public override BuildingDef CreateBuildingDef()
        {
            BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(
                ID, 1, 2, "Insulated_door_manual_kanim", 30, 60f,
                BUILDINGS.CONSTRUCTION_MASS_KG.TIER3, MATERIALS.ALL_METALS, 1600f,
                (BuildLocationRule)6, BUILDINGS.DECOR.PENALTY.TIER2, NOISE_POLLUTION.NONE, 1f);

            // Perfect insulator: blocks heat exchange entirely.
            buildingDef.ThermalConductivity = 0f;
            buildingDef.BaseMeltingPoint = 9999f;
            buildingDef.Overheatable = false;
            buildingDef.Floodable = false;
            buildingDef.Entombable = false;
            buildingDef.IsFoundation = true;
            buildingDef.TileLayer = (ObjectLayer)9;
            buildingDef.AudioCategory = "Metal";
            buildingDef.PermittedRotations = (PermittedRotations)1;
            buildingDef.SceneLayer = (Grid.SceneLayer)30;
            buildingDef.ForegroundLayer = (Grid.SceneLayer)16;

            SoundEventVolumeCache.instance.AddVolume("door_manual_kanim", "ManualPressureDoor_gear_LP", NOISE_POLLUTION.NOISY.TIER1);
            SoundEventVolumeCache.instance.AddVolume("door_manual_kanim", "ManualPressureDoor_open", NOISE_POLLUTION.NOISY.TIER2);
            SoundEventVolumeCache.instance.AddVolume("door_manual_kanim", "ManualPressureDoor_close", NOISE_POLLUTION.NOISY.TIER2);
            return buildingDef;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            // Configure the game's Door component to behave as a fast manual airlock.
            Door door = EntityTemplateExtensions.AddOrGet<Door>(go);
            door.hasComplexUserControls = true;
            door.poweredAnimSpeed = 1f * (float)this.Multiplier;
            door.unpoweredAnimSpeed = 1f * (float)this.Multiplier;
            door.doorType = (Door.DoorType)1;

            EntityTemplateExtensions.AddOrGet<Insulator>(go);
            EntityTemplateExtensions.AddOrGet<ZoneTile>(go);
            EntityTemplateExtensions.AddOrGet<AccessControl>(go);
            EntityTemplateExtensions.AddOrGet<KBoxCollider2D>(go);
            Prioritizable.AddRef(go);
            EntityTemplateExtensions.AddOrGet<CopyBuildingSettings>(go).copyGroupTag = GameTags.Door;
            EntityTemplateExtensions.AddOrGet<Workable>(go).workTime = 5f;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<BuildingEnabledButton>());
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            go.GetComponent<AccessControl>().controlEnabled = true;
            go.GetComponent<KBatchedAnimController>().initialAnim = "closed";
        }
    }
}
