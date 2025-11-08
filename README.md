# Samurai Duel

"Samurai Duel" is a third-person katana duel prototype built with Unity 2022 LTS. The project focuses on stamina-driven sword combat, parry timing, and simple AI behaviours suitable for quick iteration.

## 1. Prerequisites
- **Unity**: 2022.3 LTS (or any 2022+ editor with built-in render pipeline)
- **Visual Studio**: 2022 with Game development with Unity workload (for C# editing and debugging)

## 2. Opening, Running, and Building (Windows)
1. Clone or extract the repository.
2. Open Unity Hub, click **Open**, and select the project root (`samurai-game-beta`).
3. Allow Unity to import assets; once ready, open `Assets/Scenes/MainMenu.unity`.
4. Press **Play** inside Unity to try the game. The **Play** button in the main menu loads the `Arena` scene.
5. To build a Windows executable:
   - In Unity, go to **File → Build Settings…**
   - Add `Assets/Scenes/MainMenu.unity` and `Assets/Scenes/Arena.unity` to the build list (if not already present).
   - Select **Target Platform: Windows**, **Architecture: x86_64**.
   - Click **Build** and choose the `Build/Windows/` directory. Name the executable `SamuraiDuel.exe`.
   - Unity will produce `Build/Windows/SamuraiDuel.exe` with the required data folder.

## 3. Controls
- **Move**: `WASD` / `ZQSD`
- **Camera**: Mouse
- **Lock-on**: `Left Ctrl` or Middle Mouse Button
- **Sprint**: `Left Shift`
- **Dodge/Roll**: `Space`
- **Light Attack**: Left Mouse Button
- **Heavy Attack**: Right Mouse Button
- **Block / Parry**: Hold `F` (quick tap for parry)
- **Finisher**: `R`
- **Pause**: `Esc`

## 4. Tuning Combat Stats
- ScriptableObjects located in `Assets/Data/Balance/` drive tuning:
  - `PlayerStats.asset` – player health, stamina, poise, roll cost, etc.
  - `EnemyStats.asset` – AI health, stamina usage, patrol/engage behaviour.
  - `WeaponStats.asset` – light/heavy damage, stamina costs, hit stop timings.
- Assign these assets to the appropriate components (PlayerController, SamuraiAI, Weapon) in Unity to propagate changes.

## 5. Quick Troubleshooting
1. **Scripts fail to compile (`Balance` namespace missing)** – Ensure the `Assets/Scripts/Balance/` folder and its scripts are imported; if Unity cannot locate them, reimport the `Assets/Scripts` folder.
2. **Input not working in Play Mode** – Confirm the scene contains `SystemMenu` prefab to process pause and options. Without it, `Esc` might not unpause, preventing controls.
3. **Missing references after import** – Reopen `Player.prefab`, `EnemySamurai.prefab`, and reassign ScriptableObjects (Unity strips placeholder GUIDs on new import). Use the assets in `Assets/Data/Balance/`.

## Repository Contents Overview
```
Assets/
  Scenes/
    MainMenu.unity
    Arena.unity
  Scripts/
    Balance/
    Combat/
    Enemy/
    Player/
    System/
    UI/
  Data/Balance/
  Prefabs/
Build/
  Windows/ (add build output here)
SamuraiDuel.sln
Assembly-CSharp.csproj
```

## Build Output
If you generate a Windows build through Unity, place it at `Build/Windows/SamuraiDuel.exe`. A ready-made executable is not included in the repository.
