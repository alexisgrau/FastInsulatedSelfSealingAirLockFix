# Fast Insulated Self Sealing Air Lock (fix)

An unofficial, updated build of the **Fast Insulated Self Sealing AirLock** mod for
*Oxygen Not Included*.

## Installation (players)

1. Download **`FastInsulatedSelfSealingAirLockFix.zip`** from the
   [**Releases**](../../releases) page of this repository.

2. Extract it into your local mods folder:

   ```
   <Documents>\Klei\OxygenNotIncluded\mods\local\FastInsulatedSelfSealingAirLockFix\
   ```

   - `<Documents>` is your Windows Documents folder
     (e.g. `C:\Users\<you>\Documents`).
   - If the `local` folder does not exist, create it.
   - `mod.yaml` and `mod_info.yaml` must sit at the **root** of the
     `FastInsulatedSelfSealingAirLockFix` folder (no extra subfolder).

3. Launch the game → **Mods** menu → enable
   *Fast Insulated Self Sealing Air Lock (fix)* (under **Local**) → restart.

> **Important:** this fix keeps the **same building ID** as the original mod, so
> airlocks already placed in your saves keep working. Because two mods cannot
> register the same building, **disable or unsubscribe from the original Steam
> mod** before enabling this one.

---

The original mod stopped working after a game update with this error:

```
System.MissingMethodException: Method not found: void .SimMessages.SetCellProperties(int,byte)
```

## What was broken

Game build **U59** changed the signature of two `SimMessages` methods by adding a
third `callbackIdx` argument:

| Before                                    | After (U59+)                                       |
| ----------------------------------------- | -------------------------------------------------- |
| `SetCellProperties(int cell, byte props)`   | `SetCellProperties(int cell, byte props, int callbackIdx)`   |
| `ClearCellProperties(int cell, byte props)` | `ClearCellProperties(int cell, byte props, int callbackIdx)` |

The mod still called the old two-argument versions, so the door crashed on spawn.
The fix passes `-1` (meaning "no callback") as the third argument, which is exactly
what the base game does.

## Project layout

```
.
├─ README.md
├─ .gitignore
├─ FastInsulatedSelfSealingAirLockFix.sln   Visual Studio solution
├─ src/                                      C# source (commented)
│   ├─ FastInsulatedSelfSealingAirLockFix.csproj
│   └─ *.cs
└─ mod/                                      Ready-to-copy mod folder
    ├─ mod.yaml  mod_info.yaml  config.json
    ├─ PLib.dll  PLib.xml  preview.gif
    ├─ anim/            building animation
    └─ translations/    zh.po, fr.po
```

After a successful build, the compiled `FastInsulatedSelfSealingAirLockFix.dll` is
dropped automatically into `mod/`, so that folder is always a complete mod.

## Requirements

- Oxygen Not Included installed (for the reference assemblies).
- One of:
  - **Visual Studio 2022/2026** with the *.NET desktop development* workload, or
  - **MSBuild** / the **.NET Framework 4.8 Developer Pack**.

## Building

### Set your game path (only if it is not the default)

The project expects the game's managed assemblies at the default Steam location:

```
D:\Program Files (x86)\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed
```

If yours differs, either edit `<OxygenManagedDir>` in
`src/FastInsulatedSelfSealingAirLockFix.csproj`, or pass it on the command line
(see below).

### Option A — Visual Studio

1. Open `FastInsulatedSelfSealingAirLockFix.sln`.
2. Set the configuration to **Release**.
3. Build (Ctrl+Shift+B).

### Option B — Command line

```powershell
msbuild src\FastInsulatedSelfSealingAirLockFix.csproj /p:Configuration=Release
# with a custom game path:
msbuild src\FastInsulatedSelfSealingAirLockFix.csproj /p:Configuration=Release /p:OxygenManagedDir="X:\path\to\OxygenNotIncluded_Data\Managed"
```

The build copies the resulting DLL into `mod/`.

## Installing from source

After building, the complete mod sits in the `mod/` folder. Copy it into your
local mods directory and rename it to `FastInsulatedSelfSealingAirLockFix`:

```
<Documents>\Klei\OxygenNotIncluded\mods\local\FastInsulatedSelfSealingAirLockFix\
```

Then enable it the same way as the [player install](#installation-players) above.

## Options

In the mod's options screen you can set the **Speed Multiplier** (1x–20x),
relative to the vanilla Manual Airlock speed. A restart is required after changing
it.

## Localization

Translations live in `mod/translations/` as gettext `.po` files
(`zh.po`, `fr.po`). To add a language, copy an existing file to
`<language-code>.po` and translate the `msgstr` lines.

## Credits

- Original mod: **neavo** (Steam Workshop: *Fast Insulated Self Sealing AirLock*).
- Uses **PLib** by Peter Han.
- Compatibility fix for U59+.
