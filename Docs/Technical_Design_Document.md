# Technical Design Document (TDD) — Graduation Project

| Field | Value |
| :--- | :--- |
| **Project Name** | `Graduation Project` |
| **Bundle Version** | `0.1.0` |
| **Company Name** | `DefaultCompany` *(placeholder — update before release)* |
| **Genre / Perspective** | 3D First-Person Narrative Horror |
| **Network Architecture** | Single-player offline architecture — **Networking N/A** |
| **Engine Version** | Unity `6000.3.17f1` (`cf0352b38e81`) |
| **Render Pipeline** | Universal Render Pipeline (URP) `17.3.0` — Forward+ |
| **Target Platform** | Windows Standalone (64-bit) |
| **Document Path** | `Docs/Technical_Design_Document.md` |
| **Audit Date** | 2026-12-27 |
| **Status** | Draft — Based on Read-Only Repository & Live Editor Audit |

> **Scope Note:** This document is generated strictly from verified files on disk (`ProjectSettings/`, `Packages/manifest.json`, `Assets/`, `.git`/`.gitignore`/`.gitattributes`) and read-only telemetry captured from the connected Unity `6000.3.17f1` Editor (`Game.unity`). No unimplemented systems are assumed; gaps between authored code and active scene setup are flagged explicitly.

---

## 1. Engine & Tech Stack

### 1.1 Engine & Active Build Settings

Configuration extracted from `ProjectSettings/ProjectVersion.txt`, `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/QualitySettings.asset`, and live Editor settings queries:

| Setting | Verified Value | Source |
| :--- | :--- | :--- |
| **Unity Editor Version** | `6000.3.17f1` (rev. `cf0352b38e81`) | `ProjectVersion.txt` |
| **Origin Template** | `com.unity.template.urp-blank@17.0.14` | `ProjectSettings.asset` |
| **Active Build Target** | Windows Standalone (`Standalone`) | Player Settings |
| **Scripting Backend** | `Mono2x` | Player Settings |
| **API Compatibility Level** | `.NET Standard 2.0` | Player Settings |
| **Color Space** | Linear (`m_ActiveColorSpace: 1`) | `ProjectSettings.asset` |
| **Multithreaded Rendering** | Enabled (`m_MTRendering: 1`) | `ProjectSettings.asset` |
| **GPU Skinning** | Enabled (`gpuSkinning: 1`) | `ProjectSettings.asset` |
| **Flip-Model Swapchain** | Enabled (`useFlipModelSwapchain: 1`) | `ProjectSettings.asset` |
| **Engine Code Stripping** | Enabled (`stripEngineCode: 1`) | `ProjectSettings.asset` |
| **Default Fullscreen Mode** | Fullscreen Window (`fullscreenMode: 1`, `defaultIsNativeResolution: 1`, fallback `1024×768`) | `ProjectSettings.asset` |
| **Run in Background** | Disabled (`runInBackground: 0`) | `ProjectSettings.asset` |
| **Physics Gravity** | `(0.0, -9.81, 0.0)` m/s², 6 solver iterations, bounce threshold `2.0` | Physics Settings |
| **Fixed Timestep** | `0.02 s` (50 Hz), Max Delta Time `0.333 s` | Time Settings |
| **Tags** | Default Unity tags (`Untagged`, `Respawn`, `Finish`, `EditorOnly`, `MainCamera`, `Player`, `GameController`) | TagManager |
| **Custom Layers** | Index `7`: `Map` (Index `3`: `PostProcessing`, Index `6`: `..` placeholder) | TagManager |

### 1.2 Render Pipeline (URP) & Quality Assets

The project uses **Universal Render Pipeline (URP) `17.3.0`** configured through `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/QualitySettings.asset`, and `Assets/Settings/`:

- **Quality Levels (`QualitySettings.asset`):**
  - **Level 0 — `Mobile`**: Uses `Assets/Settings/Mobile_RPAsset.asset` (`RenderScale: 0.8`, `ShadowCascadeCount: 1`, `MainLightShadowmapResolution: 1024`, Additional Light Shadows off, `skinWeights: 2`). **Excluded from Standalone.**
  - **Level 1 — `PC` *(Active for Standalone)***: Uses `Assets/Settings/PC_RPAsset.asset` (`vSyncCount: 0`, `antiAliasing: 0`, `skinWeights: 4`, `lodBias: 2`, `maximumLODLevel: 0`, `enableLODCrossFade: 1`). **Excluded from Android/iPhone.**
- **Active Pipeline Asset (`Assets/Settings/PC_RPAsset.asset`):**
  - **Renderer Data**: `Assets/Settings/PC_Renderer.asset` (`m_RenderingMode: 2` = **Forward+**).
  - **Render Graph / Native Render Pass**: `m_EnableRenderCompatibilityMode: 0` (Render Graph active in `UniversalRenderPipelineGlobalSettings.asset`) and `m_UseNativeRenderPass: 1` in `PC_Renderer.asset`.
  - **Batching**: SRP Batcher **enabled** (`m_UseSRPBatcher: 1`); Dynamic Batching **disabled**.
  - **Frame Buffers**: HDR enabled (`m_SupportsHDR: 1`), MSAA **disabled** (`m_MSAA: 1`), Render Scale `1.0`, Depth Texture & Opaque Texture required (`m_RequireDepthTexture: 1`, `m_RequireOpaqueTexture: 1`, `m_OpaqueDownsampling: 1`).
  - **Shadows**: Main Light shadows `2048×2048`, `4` cascades (`0.123 / 0.293 / 0.536`), Shadow Distance `50 m`, Soft Shadows quality `3`, Additional Lights per-object limit `4`, Additional Lights shadow atlas `2048×2048` (tiers: Low `256`, Medium `512`, High `1024`).
  - **Color Grading**: LUT size `32`, HDR range mode (`m_ColorGradingMode: 0`).
  - **Active Renderer Feature (`PC_Renderer.asset`)**: `ScreenSpaceAmbientOcclusion` (Source: `DepthNormals`, `Downsample: 0`, `Intensity: 2.0`, `DirectLightingStrength: 0.5`, `Radius: 4.8`, `Falloff: 100`, `NormalSamples: 1`, `Samples: 1`, `BlurQuality: 0`).

> Note: `m_EnableRenderGraph: 0` exists as a legacy serialized field on `UniversalRenderPipelineGlobalSettings.asset`, while the active URP 17 `RenderGraphSettings` object specifies `m_EnableRenderCompatibilityMode: 0` (Render Graph mode enabled by default in Unity 6).

### 1.3 Installed Packages & Third-Party Libraries

Directly verified from `Packages/manifest.json` and `Assets/Thirdparty/`:

#### Active Runtime & Gameplay UPM Packages
| Package ID | Version | Purpose in Project |
| :--- | :--- | :--- |
| `com.unity.render-pipelines.universal` | `17.3.0` | Primary rendering pipeline (Forward+, URP/Lit materials, Volume post-processing, SSAO) |
| `com.unity.ai.navigation` | `2.0.16` | `NavMeshSurface` baking (`MomNavMesh`) and runtime pathfinding for `MomChase` |
| `com.unity.inputsystem` | `1.19.0` | Player movement/sprint actions (`InputSystem_Actions.inputactions`), UI input module, direct keyboard/mouse polling |
| `com.unity.ugui` | `2.0.0` | Canvas UI, buttons, scroll views, and integrated TextMeshPro (`TMPro`) |

#### Tooling, IDE & Testing UPM Packages
| Package ID | Version | Purpose in Project |
| :--- | :--- | :--- |
| `com.unity.pipeline` | `1.2.0` | Local Editor automation / Unity CLI bridge |
| `com.unity.ide.visualstudio` | `2.0.26` | Visual Studio `.csproj` / `.slnx` integration |
| `com.unity.ide.rider` | `3.0.40` | JetBrains Rider integration |
| `com.unity.collab-proxy` | `2.12.4` | Unity Version Control package (repository currently uses Git) |
| `com.unity.test-framework` | `1.6.0` | Unity Test Runner support (no custom test assemblies authored yet) |

#### Installed but Currently Unused / Legacy UPM Packages
| Package ID | Version | Observed Status |
| :--- | :--- | :--- |
| `com.unity.postprocessing` | `3.5.4` | Legacy Post-Processing Stack v2. Only referenced by `Assets/Scenes/Game_Profiles/PostPro Profile.asset` (inactive; `Game.unity` uses URP native `Volume` instead). |
| `com.unity.timeline` | `1.8.12` | No `.playable` Timeline assets exist in `Assets/`. |
| `com.unity.visualscripting` | `1.9.11` | No visual scripting graphs exist in `Assets/`. |
| `com.unity.multiplayer.center` | `1.0.1` | Default Unity 6 Editor onboarding package only — **no netcode or multiplayer runtime exists**. |

#### Built-in Engine Modules (`1.0.0`)
Enabled in `Packages/manifest.json`: `accessibility`, `adaptiveperformance`, `ai`, `androidjni`, `animation`, `assetbundle`, `audio`, `cloth`, `director`, `imageconversion`, `imgui`, `jsonserialize`, `particlesystem`, `physics`, `physics2d`, `screencapture`, `terrain`, `terrainphysics`, `tilemap`, `ui`, `uielements`, `umbra`, `unityanalytics`, `unitywebrequest`, `unitywebrequestassetbundle`, `unitywebrequestaudio`, `unitywebrequesttexture`, `unitywebrequestwww`, `vectorgraphics`, `vehicles`, `video`, `vr`, `wind`, `xr`.

#### Third-Party Assets (`Assets/Thirdparty/`)
- **Ciathyza — Gridbox Prototype Materials** (`Assets/Thirdparty/Ciathyza/Gridbox Prototype Materials/`): Prototype grid textures, URP materials, PSD template, and demo scene used for blockout/prototyping.

### 1.4 Data Serialization & Persistence Stack

- **Runtime Save Files (`UnityEngine.JsonUtility`):**
  - Uses `JsonUtility.ToJson(data, true)` (pretty-printed JSON) and `JsonUtility.FromJson<T>(json)`.
  - Stored in `Application.persistentDataPath` as two separate files:
    - `PlayerProfile.json` (`PlayerProfileData`) — cross-run permanent unlocks/discoveries.
    - `CurrentRun.json` (`CurrentRunData`) — active run state, flags, and choices.
- **Authored Static Data (`ScriptableObject` `.asset` files):**
  - Narrative graph: `StoryTimelineDatabase`, `StoryNodeData`, `StoryStateSnapshot`.
  - Endings: `EndingData`.
  - Dialogue: `DialogueSequence` containing serialized `DialogueLine` lists.
- **Input Configuration:** JSON-based `Assets/InputSystem_Actions.inputactions` registered in `EditorBuildSettings.asset`.

### 1.5 Development Environment & Tooling

- **Language & Solution:** C# compiled into `Assembly-CSharp.csproj` and `Assembly-CSharp-Editor.csproj`, opened via `Graduation Project.slnx` and `.vsconfig` (Visual Studio / Rider).
- **CLI Automation:** Unity CLI connected to the running Editor through `com.unity.pipeline` (`1.2.0`) on local port `7800`.
- **Version Control:** Git `2.55.0.windows.3`, remote `origin` at `https://github.com/xanorade/Graduation-Project.git`. `git-lfs 3.7.1` is installed locally but **0 files are currently LFS-tracked**.
- **3D Authoring:** Autodesk Maya source file (`.mb`) and exported `.fbx` models/animations (see Turkish export notes in `Assets/3D/Character_ANNE/ANNE KARAKTERİ – UNITY EXPORT ETME.txt`).

---

## 2. System Architecture

### 2.1 Folder & Code Organization (`Assets/Scripts/`)

All **39 C# scripts** currently reside in the global namespace (no custom `namespace` declarations and no `.asmdef` assembly definition files — all scripts compile into `Assembly-CSharp`).

```text
Assets/Scripts/
├── BathroomExitTrigger.cs        # Post-toilet chase activator, sprint unlock, checkpoint set
├── BedInteractable.cs            # Ending trigger resolving Quiet Sleep vs. Escape
├── DoorInteractable.cs           # Interactive rotating door + OpenByAI() + 3D audio + lock state
├── HideSpot.cs                   # Anchor transforms (hide/camera/exit) for hiding spots
├── InspectableObject.cs          # Dual-mode Inspect (dialogue) / Take (inventory pickup) prop
├── ToiletInteractable.cs         # 5s blackout beat, dolls check, mirror decision / quiet-sleep flag
├── WakeupIntro.cs                # Opening lying-to-standing camera lerp + DS_WakeUp playback (class: WakeUpIntro)
├── Audio/
│   ├── AudioManager.cs           # DontDestroyOnLoad AudioMixer controller (5 exposed dB params)
│   ├── MomAudio.cs               # Dual-source 3D walking/chase crossfade driven by MomChase
│   ├── ObjectAudio.cs            # Looping idle + one-shot interaction 3D audio helper
│   └── WindowAudio.cs            # Custom distance-based ambient fade toward player
├── Dialogue/
│   ├── DialogueLine.cs           # Serializable line data (speaker, text, reveal, timing, voiceClip)
│   ├── DialogueManager.cs        # Priority-preempting playback coordinator & player lock manager
│   ├── DialogueRevealMode.cs     # Enum: Instant, CharacterByCharacter, WordByWord
│   ├── DialogueSequence.cs       # ScriptableObject container for lines, priority, freeze, range cancel
│   ├── DialogueType.cs           # Enum: InnerMonologue, Inspection, Conversation
│   └── Dialogue Data/            # 17 DS_*.asset files (Doors/, Events/, Objects/, root)
├── EndingSystem/
│   ├── EndingData.cs             # ScriptableObject (endingID, endingName, description, endingImage)
│   └── EndingManager.cs          # Scene singleton driving ending unlock & 5-stage UI sequence
├── Inventory/
│   ├── CollectedItemVisual.cs    # Hides world pickup prop if item already owned on scene load
│   └── StoryInventory.cs         # DontDestroyOnLoad flag-backed wrapper ("item_<id>" via SaveManager)
├── Mom/
│   ├── MomChase.cs               # NavMeshAgent AI, vision cone, wander sampling, door opening, anim sync
│   └── MomTouch.cs               # Jumpscare trigger & death/checkpoint reload (class: MomTouchDeath)
├── Player/
│   ├── PlayerController.cs       # CharacterController FPS movement, crouch, stamina/sprint unlock
│   ├── PlayerHiding.cs           # Hide-spot teleport, clamped peeking camera, E-key exit guard
│   ├── PlayerInteractor.cs       # 2.5m center-screen raycast & prompt/priority dispatcher
│   └── PlayerUI.cs               # Stamina fill bar & HSV exhaustion color feedback
├── SaveSystem/
│   ├── MainMenuController.cs     # Title menu New Game, Timeline toggle, Snapshot launch, Quit
│   ├── SaveData.cs               # Serializable PlayerProfileData & CurrentRunData POCOs
│   └── SaveManager.cs            # Auto-bootstrapped DontDestroyOnLoad JSON persistence singleton
├── Story/
│   ├── BathroomMirrorDecision.cs # Choice UI (1/2 or buttons) branching Mirror Ending vs. Chase
│   └── StoryDialogueTrigger.cs   # One-shot trigger selecting dolls/no-dolls dialogue (not placed yet)
├── StoryTimeline/
│   ├── PlayerSpawnManager.cs     # Snapshot-driven spawn & world-state sync (redlights, mom, sprint, toilet)
│   ├── StoryLaunchData.cs        # Static cross-scene launch/checkpoint carrier with SubsystemRegistration reset
│   ├── StoryNodeData.cs          # ScriptableObject node (type, secret flag, connections, position, snapshot)
│   ├── StoryPoint.cs             # Scene transform marker matched by spawnPointID
│   ├── StoryStateSnapshot.cs     # ScriptableObject encoding flags, choices, spawnPointID, world booleans
│   ├── StoryTimelineController.cs# Procedural UI graph renderer for timeline nodes & connectors
│   ├── StoryTimelineDatabase.cs  # ScriptableObject registry of startingNode and allNodes[]
│   └── Story Nodes/              # 11 SN_*.asset nodes (+ 3 SSS_*.asset & STD_StoryTimelineDatabase.asset)
└── UI/
    └── DialogueUI.cs             # Typewriter / word / instant TMP renderer for 3 dialogue panels
```

### 2.2 Core Component Interaction Diagram

```mermaid
classDiagram
    class SaveManager {
        +static Instance
        +PlayerProfileData ProfileData
        +CurrentRunData CurrentRunData
        +StartNewRun()
        +ReplayChapter(snapshot)
        +RestoreCheckpoint(snapshot)
        +SetFlag(flagID)
        +SetChoice(choiceID)
        +DiscoverNode(nodeID)
        +UnlockEnding(endingID)
        +CompleteRun()
    }

    class StoryLaunchData {
        <<static>>
        +SelectedSnapshot StoryStateSnapshot
        +ActiveCheckpointSnapshot StoryStateSnapshot
        +SkipWakeUpIntro bool
        +SetCheckpoint(snapshot)
        +ClearAll()
    }

    class StoryTimelineDatabase {
        +StartingNode StoryNodeData
        +AllNodes StoryNodeData[]
    }

    class StoryNodeData {
        +NodeID string
        +NodeType StoryNodeType
        +NextNodes StoryNodeData[]
        +ReplaySnapshot StoryStateSnapshot
    }

    class StoryStateSnapshot {
        +chapterID string
        +startNodeID string
        +spawnPointID string
        +startingFlags string[]
        +startingChoices string[]
        +redLightsActive bool
        +momActive bool
        +sprintUnlocked bool
        +toiletAlreadyUsed bool
    }

    class MainMenuController {
        +PlayGame()
        +LaunchSnapshot(snapshot)
        +OpenStoryTimeline()
    }

    class StoryTimelineController {
        -GenerateTimeline()
    }

    class PlayerSpawnManager {
        -SpawnPlayer()
        -ResolveWorldReferences()
        -ApplyWorldState(snapshot)
    }

    class EndingManager {
        +static Instance
        +CompleteEnding(endingData)
        +ReturnToTitle()
    }

    class DialogueManager {
        +IsPlaying bool
        +PlayDialogue(sequence, source, onComplete)
        +CancelCurrentDialogue()
    }

    class PlayerController {
        +IsCrouching bool
        +IsExhausted bool
        +CanSprint bool
        +UnlockSprint()
        +PrepareForHiding()
        +SyncLookAngleFromCamera()
    }

    class PlayerInteractor {
        +IsInteractionLocked bool
        +SetInteractionLocked(locked)
    }

    class PlayerHiding {
        +IsHiding bool
        +EnterHide(spot)
        +ExitHide()
    }

    class MomChase {
        +IsPlayerVisible bool
        +OnCaught()
        -CanSeePlayer()
        -TryOpenNearbyDoors()
        -TryChooseRandomDestination()
    }

    class MomTouchDeath {
        -OnTriggerEnter(other)
        -DeathSequence(player)
        -CatchCameraSequence(player)
    }

    class DoorInteractable {
        +CanOpen bool
        +IsOpen bool
        +Interact(interactor)
        +OpenByAI()
        +ForceCloseAndLock()
    }

    StoryTimelineDatabase --> StoryNodeData : contains
    StoryNodeData --> StoryStateSnapshot : replaySnapshot
    StoryTimelineController --> StoryTimelineDatabase : reads
    StoryTimelineController --> SaveManager : queries state
    StoryTimelineController --> MainMenuController : LaunchSnapshot()
    MainMenuController --> SaveManager : StartNewRun / ReplayChapter
    MainMenuController --> StoryLaunchData : sets Selected & Checkpoint

    PlayerSpawnManager --> StoryLaunchData : reads & clears SelectedSnapshot
    PlayerSpawnManager --> StoryStateSnapshot : applies world booleans
    PlayerSpawnManager --> PlayerController : UnlockSprint()
    PlayerSpawnManager --> MomChase : activates momObject

    PlayerInteractor --> PlayerHiding : EnterHide()
    PlayerInteractor --> DoorInteractable : Interact()
    PlayerHiding --> PlayerController : disables / syncs look

    DialogueManager --> PlayerController : freezes when flagged
    DialogueManager --> PlayerInteractor : locks interaction

    MomChase --> PlayerController : reads IsCrouching
    MomChase --> PlayerHiding : reads IsHiding
    MomChase --> DoorInteractable : OpenByAI()

    MomTouchDeath --> MomChase : OnCaught()
    MomTouchDeath --> PlayerController : disables
    MomTouchDeath --> PlayerInteractor : locks
    MomTouchDeath --> PlayerHiding : disables
    MomTouchDeath --> StoryLaunchData : reads ActiveCheckpointSnapshot
    MomTouchDeath --> SaveManager : RestoreCheckpoint / StartNewRun

    EndingManager --> SaveManager : UnlockEnding / DiscoverNode / CompleteRun
    EndingManager --> DialogueManager : CancelCurrentDialogue()
    EndingManager --> PlayerController : disables
    EndingManager --> PlayerInteractor : locks & disables
    EndingManager --> PlayerHiding : disables
    EndingManager --> MomChase : stops & disables
    EndingManager --> MomTouchDeath : disables
```

### 2.3 State Machine Diagrams

#### A. Overall Game & Narrative Progression Flow

```mermaid
stateDiagram-v2
    [*] --> TitleScreen

    state TitleScreen {
        [*] --> MainMenu
        MainMenu --> StoryTimelinePanel : Open Story Timeline
        StoryTimelinePanel --> MainMenu : Back
    }

    TitleScreen --> NewGameBoot : PlayGame()
    TitleScreen --> SnapshotReplayBoot : LaunchSnapshot(SSS_*)

    NewGameBoot --> Exploration_Chapter01 : SaveManager.StartNewRun + WakeUpIntro
    SnapshotReplayBoot --> DollsDecisionArea : SSS_DollsDecision / SSS_Route_TakeDolls (SkipWakeUpIntro=true)
    SnapshotReplayBoot --> ChaseSequence : SSS_ChaseStart (SkipWakeUpIntro=true)

    state Exploration_Chapter01 {
        [*] --> FreeExplore
        FreeExplore --> DollsDecisionArea : Approach Toys_Placeholder
    }

    DollsDecisionArea --> ToiletSequence_NoDolls : Use Toilet (item_dolls absent)
    DollsDecisionArea --> ToiletSequence_HasDolls : Take dolls -> Use Toilet (item_dolls set)

    ToiletSequence_NoDolls --> QuietSleepExplore : Set leave_dolls & quiet_sleep_ready
    QuietSleepExplore --> Ending_QuietSleep : BedInteractable.Interact()

    ToiletSequence_HasDolls --> BathroomMirrorChoice : ForceCloseAndLock BathroomDoor
    BathroomMirrorChoice --> Ending_Mirror : Choice 1 (Look at Mirror / Key 1)
    BathroomMirrorChoice --> ChasePrep : Choice 2 (Yell at Dolls / Key 2)

    ChasePrep --> ChaseSequence : redlights ON, door unlocked, SSS_ChaseStart set, BathroomExitTrigger activates Mom & Sprint

    state ChaseSequence {
        [*] --> EvadingMom
        EvadingMom --> Hiding : PlayerHiding.EnterHide()
        Hiding --> EvadingMom : ExitHide (E key)
    }

    ChaseSequence --> CheckpointRespawn : MomTouchDeath Trigger
    CheckpointRespawn --> ChaseSequence : RestoreCheckpoint(SSS_ChaseStart) + Reload Game.unity

    ChaseSequence --> Ending_Escape : BedInteractable.Interact() (chase_ready)

    Ending_QuietSleep --> EndingScreenSequence
    Ending_Mirror --> EndingScreenSequence
    Ending_Escape --> EndingScreenSequence

    EndingScreenSequence --> TitleScreen : Return button or Enter key
```

#### B. Mom AI Behavior State Machine (`MomChase` + `MomTouchDeath`)

```mermaid
stateDiagram-v2
    [*] --> Inactive

    Inactive --> Search_LostSight : SetActive(true) by BathroomExitTrigger or PlayerSpawnManager

    state ActiveAI {
        [*] --> Search_LostSight

        Search_LostSight --> Chase : canSeePlayer == true (LOS + visionAngle + not hiding)
        Chase --> Search_LostSight : canSeePlayer == false (LOS lost / PlayerHiding.IsHiding)

        Search_LostSight --> Wander : wanderCountdown <= 0 (after 5.0s)
        Wander --> Chase : canSeePlayer == true

        Chase : Speed = 6.0 m/s
        Chase : Reset wanderCountdown = 5.0s
        Chase : SetDestination(player.position)

        Search_LostSight : Speed = 2.0 m/s
        Search_LostSight : Decrement wanderCountdown
        Search_LostSight : Follow player if not hiding, else keep last path

        Wander : Speed = 2.0 m/s
        Wander : Sample random NavMesh triangle (max 30 attempts)

        note right of ActiveAI
            Concurrent Door Check every 0.15s:
            OverlapSphere(r=0.9m) ahead ->
            if door.CanOpen && !IsOpen && !IsAnimating
            call DoorInteractable.OpenByAI()
        end note
    }

    ActiveAI --> Catch_Jumpscare : MomTouchDeath.OnTriggerEnter(Player)
    Catch_Jumpscare --> DeathFadeAndReload : MomChase.OnCaught() + CatchCameraSequence (1.5s)
    DeathFadeAndReload --> [*] : Reload Game.unity
```

### 2.4 Lifecycle Management

| System | Lifetime Scope | Initialization / Reset Mechanism | Scene Presence |
| :--- | :--- | :--- | :--- |
| **`SaveManager`** | Persistent (`DontDestroyOnLoad`) | `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` resets static refs; `AfterSceneLoad` ensures instance exists even when launching `Game.unity` directly from Editor. | Placed in `title screen.unity`; auto-created if missing in `Game.unity`. |
| **`StoryInventory`** | Persistent (`DontDestroyOnLoad`) | `Awake()` enforces singleton and destroys duplicates. Stores state via `SaveManager` flags (`item_<id>`), so persistence is safe across reloads. | Placed in `Game.unity`. |
| **`AudioManager`** | Persistent (`DontDestroyOnLoad`) | `Awake()` enforces singleton and destroys duplicates. | Script authored; **not yet instantiated in either build scene**. |
| **`EndingManager`** | Scene-scoped singleton | `Awake()` sets static `Instance`; destroyed on scene unload. | Placed in `Game.unity`. |
| **`StoryLaunchData`** | Static (process-wide) | `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` calls `ClearAll()` to prevent stale snapshots when Enter Play Mode Domain Reload is disabled. | N/A (static class). |

**Scene Transition Flow:**
1. **`title screen.unity` (Index `0`) → `Game.unity` (Index `1`)**:
   - *New Game*: `MainMenuController.PlayGame()` calls `SaveManager.StartNewRun()`, `StoryLaunchData.ClearAll()`, then `SceneManager.LoadScene("Game")`.
   - *Timeline Snapshot Replay*: `MainMenuController.LaunchSnapshot(snapshot)` validates `snapshot.spawnPointID`, calls `SaveManager.ReplayChapter(snapshot)`, populates `StoryLaunchData.SelectedSnapshot` & `ActiveCheckpointSnapshot`, sets `SkipWakeUpIntro = true`, and loads `Game`.
2. **`Game.unity` → `Game.unity` (Checkpoint Respawn)**:
   - On `MomTouchDeath`, if `StoryLaunchData.ActiveCheckpointSnapshot != null`, calls `SaveManager.RestoreCheckpoint(...)`, reassigns `SelectedSnapshot`, sets `SkipWakeUpIntro = true`, and reloads active scene. Otherwise starts a fresh run and clears `StoryLaunchData`.
3. **`Game.unity` → `title screen.unity`**:
   - `EndingManager.ReturnToTitle()` calls `StoryLaunchData.ClearAll()` and loads `"title screen"`.

---

## 3. Core Technical Systems

### 3.1 AI Behavior (`MomChase`, `MomTouchDeath`, `Anne_AnimatorController`)

- **Navigation Setup:**
  - `MomNavMesh` (`NavMeshSurface` component in `Game.unity`) uses Agent Type `Player` (ID `-1372625422`, radius `0.3`, height `1.8`, slope `45°`, climb `0.4`, voxel size `0.1667`), collecting `All` `RenderMeshes` across all layers.
  - Baked data: `Assets/Scenes/Game/NavMesh-MomNavMesh.asset` (`1,373` vertices, `625` triangles).
  - `Mom`'s `NavMeshAgent` component uses `radius = 0.5`, `height = 2.0`, `acceleration = 8`, `angularSpeed = 120`, `agentTypeID = -1372625422` (note radius/height mismatch with baked `0.3`/`1.8` agent profile — verify narrow doorways during QA).
- **Vision & Stealth Detection (`MomChase.CanSeePlayer()`):**
  - Evaluated every `updateInterval = 0.1 s` (script default `0.15 s`).
  - Scene overrides on `Mom`: `visionDistance = 50 m` (default `20 m`), `visionAngle = 75°` (default `60°`), horizontal cone angle check via `Vector3.ProjectOnPlane(..., Vector3.up)`.
  - Target point is computed from `CharacterController.bounds`: height ratio switches dynamically between `standingSightHeightPercent = 0.8` and `crouchingSightHeightPercent = 0.55`.
  - Line-of-sight uses `Physics.Linecast` against `obstructionMask` with `QueryTriggerInteraction.Ignore`.
  - If `PlayerHiding.IsHiding` is `true`, `canSeePlayer` is immediately cleared to `false`.
- **Movement Speeds & Animation Scaling:**
  - Speeds: `visibleSpeed = 6.0 m/s`, `hiddenSpeed = 2.0 m/s`, `wanderingSpeed = 2.0 m/s`.
  - `UpdateAnimatorSpeed()` writes hashed float parameter `SpeedMultiplier`: `0f` when `agent.velocity.magnitude < 0.1`, otherwise `Mathf.Clamp(velocity / 6.0f, 0.35f, 2.0f)`.
  - Drives the single `RunWalk` motion state in `Anne_AnimatorController.controller` (combining fast walk and run in one clip, per character export notes).
- **Door Opening (`TryOpenNearbyDoors()`):**
  - Every `doorCheckInterval = 0.15 s`, casts `Physics.OverlapSphere` centered at `transform.position + transform.forward * (1.6 * 0.6) + Vector3.up * 1.0` with `doorCheckRadius = 0.9 m`.
  - Any collider whose parent has `DoorInteractable` with `CanOpen && !IsOpen && !IsAnimating` triggers `door.OpenByAI()`.
- **Jumpscare & Catch Camera Sequence (`MomTouch.cs` → `MomTouchDeath`):**
  - `TouchTrigger` child collider triggers `OnTriggerEnter(Collider)`.
  - Calls `mom.OnCaught()`, which stops/resets the `NavMeshAgent`, snaps `Mom` horizontally toward the player, fires Animator trigger `Catch` (AnyState transition, `0.05 s` duration), and disables `MomChase`.
  - Disables `PlayerController`, locks `PlayerInteractor`, and disables `PlayerHiding`.
  - `CatchCameraSequence` resolves `CameraPivot` and `momHead` (serialized `head` transform, falling back to `momAnimator.GetBoneTransform(HumanBodyBones.Head)`). Over `catchAnimDelay = 1.5 s`, smoothly moves (`cameraMoveDuration = 0.6 s`) toward `momHead.position + (0, 0.1, 0)` with horizontal approach clamped to `flatDist - 0.2 m` (scene value `cameraApproachDistance = 3.0`, script default `0.45`; `cameraHeightLift = 0.2`).
  - Fades `DeathScreen` `CanvasGroup` over `0.25 s`, waits `2.0 s` realtime, restores checkpoint or restarts run, and reloads `Game.unity`.

### 3.2 Physics, Player Movement & Interaction

- **Player Movement (`PlayerController.cs`):**
  - `CharacterController` (`Game.unity`): `radius = 0.3`, `height = 1.8`, `slopeLimit = 45°`, `stepOffset = 0.3`. *(Note: `Assets/Prefabs/Player.prefab` still has older `r=0.4, h=1.5` values — scene instance overrides them.)*
  - Tuned values (`Game.unity`): `SlowWalkSpeed = 2.0` (exhausted recovery), `WalkSpeed = 4.0`, `RunSpeed = 7.0`, `RunDuration = 3.0 s`, `Gravity = 20.0`, `LookSensitivity = 0.075`, `LookAngleLimit = 60°`.
  - Crouching: `Left/Right Ctrl` transitions `CharacterController.height` to `1.1 m`, drops camera `0.55 m`, applies `0.55×` speed multiplier at transition rate `4.0 m/s`. `CanStandUp()` runs `Physics.OverlapCapsule` (`radius * 0.95`) ignoring self/children and `Ignore` triggers to prevent standing into low ceilings/desks.
  - Stamina & Sprint Unlock: `canSprint` starts `false` and unlocks only via `UnlockSprint()` (called by `BathroomExitTrigger` or `PlayerSpawnManager`). `PlayerUI` updates `staminaBarImage.fillAmount` and shifts HSV hue from red (`0°`) to yellow (`50°`) while exhausted.
  - Jumping: input subscription and `Jumped` handler are commented out (`JumpForce = 8` unused).
  - Input pattern note: `Move` and `Sprint` read from `InputSystem.actions`, whereas look, crouch, interact, dialogue skip, and mirror choice poll `Mouse.current` / `Keyboard.current` directly.
- **Hiding System (`PlayerHiding.cs` & `HideSpot.cs`):**
  - `Game.unity` contains 3 `HideSpot` objects: `OfficeDeskHideSpot` (active), `WardrobeHideSpot` (active), `BedHideSpot` (inactive).
  - Each `HideSpot` supplies `hidePoint`, `cameraPoint`, and `exitPoint`. Entering disables `PlayerController`, toggles `CharacterController` off/on to teleport safely, clamps hidden camera look (`±25°` yaw, `±12°` pitch, sensitivity `0.15`), and optionally toggles `hideMask` *(currently `null` in scene)*.
  - Pressing `E` exits (protected by `canExitHide` key-release guard so the enter press cannot immediately exit).
- **Interaction Contracts (`PlayerInteractor.cs`):**
  - Casts a center-viewport ray (`0.5, 0.5, 0`) to `interactionDistance = 2.5 m` with `QueryTriggerInteraction.Collide` across `Physics.DefaultRaycastLayers`.
  - Target resolution priority order:
    1. `HideSpot`
    2. `ToiletInteractable`
    3. `BedInteractable`
    4. `DoorInteractable`
    5. `InspectableObject`
  - **Note:** `FindTarget()` checks `currentHideSpot == null && currentBed == null && currentDoor == null` before `InspectableObject`, omitting `currentToilet == null` (minor edge-case if a toilet and inspectable share a collider hierarchy).
  - **Interactable Summary (`Game.unity`):**
    - **`DoorInteractable` (11 total)**:
      - *Openable (`canOpen = true`)*: `BathroomDoor`, `ChildRoomDoor`, `DressingRoomDoor`, `OfficeRoomDoor`.
      - *Locked / Inspect-only (`canOpen = false`)*: `TwinsRoomDoor`, `GarageRoomDoor`, `MomRoomDoor`, `GuestRoomDoor`, `StorageDoor`, `diskapi`, `dis_kapi (1)`.
      - Slerps `doorPivot` over `0.5 s`, plays 3D open/close clips (`1–10 m` logarithmic), supports `OpenByAI()`, `ForceCloseAndLock()`, and `onFirstOpened` UnityEvent (fires once after toilet used).
    - **`ToiletInteractable` (1 — `toilet_bathroom_UVDONE`)**: Fades `blackoutCanvasGroup` to black for `5.0 s`. If `item_dolls` is owned, calls `bathroomDoor.ForceCloseAndLock()` and hands off to `BathroomMirrorDecision.BeginDecision()`. Otherwise records `decision_dolls`, `route_no_dolls`, choice `leave_dolls`, and flag `quiet_sleep_ready`, then plays `DS_UsedToilet`.
    - **`InspectableObject` (4 total)**: `Toys_Placeholder` (`Take`, `itemID = "dolls"` — paired with `CollectedItemVisual`), `Family_Portrait_5` (`Inspect`, `DS_FamilyPhoto`), `tv_tvunit_livingroom` (`Inspect`, `DS_OldTV`), `refrigerator_kitchen_UVDONE` (`Inspect`, `DS_Fridge`).
    - **`BedInteractable` (1)**: Checks `chase_ready` → `ED_Ending_Escape`, else `quiet_sleep_ready` → `ED_Ending_QuietSleep`. Disables player/AI, fades `1.2 s` (auto-creates a temporary `ScreenSpaceOverlay` canvas if unassigned), then invokes `EndingManager.CompleteEnding()`.

### 3.3 Narrative, Save & Checkpoint Architecture

- **Split Persistence Schema (`Assets/Scripts/SaveSystem/SaveData.cs`):**
  - **`PlayerProfile.json` (`PlayerProfileData` — permanent across runs):** `unlockedEndingIDs`, `unlockedChapterIDs`, `completedChapterIDs`, `discoveredNodeIDs`, `discoveredChoiceIDs`.
  - **`CurrentRun.json` (`CurrentRunData` — reset on New Game / Replay / Checkpoint Restore):** `isRunActive`, `isRunCompleted`, `currentChapterID`, `currentNodeID`, `choices`, `discoveredFlags`.
  - Active flags used across scripts: `item_dolls`, `quiet_sleep_ready`, `chase_ready` (and `trigger_<id>` inside `StoryDialogueTrigger`).
  - Active choices: `take_dolls`, `leave_dolls`, `look_mirror`, `ignore_mirror`.
- **Story Timeline Database & Snapshots (`STD_StoryTimelineDatabase.asset`):**
  - **11 `StoryNodeData` assets:**

    | Node Asset | `nodeID` | Type | Pos `(x, y)` | Replay Snapshot |
    | :--- | :--- | :--- | :--- | :--- |
    | `SN_Chapter_01_Bedroom` | `chapter_01` | Chapter | `(-900, 0)` | *(none)* |
    | `SN_Decision_Dolls` | `decision_dolls` | Decision | `(-600, 0)` | `SSS_DollsDecision` |
    | `SN_Route_LeaveDolls` | `route_no_dolls` | Route | `(-300, -160)` | *(none)* |
    | `SN_Route_TakeDolls` | `route_dolls` | Route | `(-300, 160)` | `SSS_Route_TakeDolls` |
    | `SN_Decision_Mirror` | `decision_mirror` | Decision | `(0, 160)` | *(none)* |
    | `SN_Route_NoMirror` | `route_no_mirror` | Route | `(300, 0)` | `SSS_ChaseStart` |
    | `SN_Route_Mirror` | `route_mirror` | Route | `(300, 300)` | *(none)* |
    | `SN_Ending_QuietSleep` | `ending_quiet_sleep` | Ending | `(600, -160)` | *(none)* |
    | `SN_Ending_Escape` | `ending_escape` | Ending | `(600, 0)` | *(none)* |
    | `SN_Ending_Mirror` | `ending_mirror` | Ending | `(600, 300)` | *(none)* |
    | `SN_Chapter_02` | `chapter_02` | Chapter | `(900, 0)` | *(placeholder)* |

  - **3 `StoryStateSnapshot` assets:**

    | Snapshot Asset | `startNodeID` | `spawnPointID` | Flags | Choices | `redLights` / `mom` / `sprint` / `toilet` |
    | :--- | :--- | :--- | :--- | :--- | :--- |
    | `SSS_DollsDecision` | `decision_dolls` | `dolls_decision_start` | `[]` | `[]` | `false / false / false / false` |
    | `SSS_Route_TakeDolls` | `route_dolls` | `dolls_decision_start` | `item_dolls` | `take_dolls` | `false / false / false / false` |
    | `SSS_ChaseStart` | `route_no_mirror` | `chase_start` | `item_dolls`, `chase_ready` | `take_dolls` | `true / true / true / true` |

- **World State Synchronization (`PlayerSpawnManager.cs`):** On `Start()`, if `StoryLaunchData.SelectedSnapshot != null`, finds the matching `StoryPoint` (`StoryPoint_Decision_Dolls` or `StoryPoint_Chase_Start`), teleports the player (toggling `CharacterController`), resolves missing references via `FindFirstObjectByType` and `FindSceneObjectByName("redlights")`, applies `redLightsActive`, `momActive`, `sprintUnlocked` (calls `UnlockSprint()` + `ShowStaminaUI()`), and `toiletAlreadyUsed` (calls `ForceSetUsed()` + `ForceSetTriggered()`), then clears `SelectedSnapshot`.
- **Dialogue Priority System (`DialogueManager.cs` + `DialogueUI.cs`):**
  - Supports 3 `DialogueType` panels (`InnerMonologue`, `Inspection`, `Conversation`) and 3 `DialogueRevealMode`s (`Instant`, `CharacterByCharacter`, `WordByWord`).
  - Preemption rule: incoming `sequence.Priority` must be strictly greater than `currentSequence.Priority` to interrupt; lower or equal priority requests are rejected.
  - Observed asset priorities across 17 `DS_*.asset` files: `DS_WakeUp = 20`, core story & primary object inspections = `10` (`DS_BathroomMirrorDolls`, `DS_LookMirror`, `DS_YellAtDolls`, `DS_BathroomExitTrigger`, `DS_FamilyPhoto`, `DS_Fridge`, `DS_OldTV`, most doors), ambient/default = `0` (`DS_UsedToilet`, `DS_BathroomDoor`, `DS_GuestRoomDoor`, `DS_NewDialogue`).
  - Note: `StoryDialogueTrigger.cs` is implemented but currently has `0` instances placed in `Game.unity`.
- **Mirror Choice Flow (`BathroomMirrorDecision.cs`):** Locks player, plays `DS_BathroomMirrorDolls`, unlocks cursor, activates `MirrorChoicePanel` (UI buttons or keys `1`/`2`). Choice `1` records `look_mirror`, plays `DS_LookMirror`, fades `1.2 s`, triggers `ED_Ending_Mirror`. Choice `2` records `ignore_mirror` + `chase_ready`, plays `DS_YellAtDolls`, enables `redlights`, unlocks `BathroomDoor`, assigns `SSS_ChaseStart` checkpoint, and restores controls.
- **Ending Sequence (`EndingManager.cs`):** Unlocks ending + discovers node + completes run in `SaveManager`, stops dialogue/player/AI, unlocks cursor, and runs an unscaled-time 5-stage coroutine:
  1. Title fade-in (`1.0 s`)
  2. Post-title pause (`0.35 s`)
  3. Description typewriter (`0.03 s/char`, skippable with Left Click / Space)
  4. Post-typewriter pause (`0.3 s`)
  5. Return button fade-in (`0.6 s`, activates button and Enter/Numpad Enter shortcut)

  *Ending assets present in `Assets/` root:* `ED_Ending_Escape.asset`, `ED_Ending_Mirror.asset`, `ED_Ending_QuietSleep.asset`, plus unused test asset `ED_Ending01.asset`.

### 3.4 Rendering & Visual Pipeline

- **Lighting Setup (`Game.unity`):**
  - `38` total `Light` components (`bakedGI: false` — no lightmaps currently baked):
    - `16` active Realtime Soft-Shadow Point Lights (normal exploration lighting)
    - `1` active Realtime No-Shadow Point Light
    - `1` active Baked-mode Soft-Shadow Point Light
    - `1` active Realtime No-Shadow Directional Light + `1` inactive Realtime Soft-Shadow Directional Light
    - `18` inactive Realtime Soft-Shadow Point Lights under root `/redlights` (activated dynamically during the chase route)
  - Environmental particle effects: `DUST SYSTEM` with `2` `ParticleSystem`s (`LightDust`, `FloatingDust`, `300` max particles each).
- **Post-Processing (`Global Volume` → `Assets/Settings/SampleSceneProfile.asset`):**
  - Active overrides: `Tonemapping` (`Neutral`, `maxNits: 647`, `paperWhite: 234`), `Bloom` (`threshold: 2.0`, `intensity: 0.25`, high-quality filtering), `Vignette` (`intensity: 0.45`, `smoothness: 0.4`), `ColorAdjustments` (`postExposure: -0.5`, `contrast: -4`), `ShadowsMidtonesHighlights` (warm shadows/midtones tint). `MotionBlur` is present but disabled (`active: 0`).
  - Unused leftover profiles in `Assets/Scenes/`: `Global Volume (1) Profile.asset` (empty), `VOLUME Profile.asset` (empty), `PostPro Profile.asset` (legacy PPv2).
- **Camera & PS2 Retro 640×480 Target Presentation:**
  - `Main Camera` (`Game.unity`): `FOV = 60°`, `near = 0.01`, `far = 50`, `HDR = true`, `MSAA = true` (URP asset MSAA is `1x`), `occlusionCulling = true`, `renderPostProcessing = true`, `antialiasing = None`, `targetTexture = none`.
  - UI `CanvasScaler` reference resolution: **`640×480`** (`ScaleWithScreenSize`) in `Game.unity`; **`960×540`** in `title screen.unity`.
  - **Current Status:** The game UI is laid out for a **640×480 retro target**, while the 3D scene currently renders directly to the native display resolution (`targetTexture = none`). No `RenderTexture` downsampler or PS2 vertex-jitter/dither shader exists in `Assets/` yet.
- **Character Retargeting & Materials:**
  - `Mom` uses a Humanoid rig (`aa` avatar) shared across `AnneRunning.fbx` and `Anne_Catching.fbx` with `Anne_AnimatorController.controller` (clean un-animated `aa.FBX` backup noted in `ANNE KARAKTERİ – UNITY EXPORT ETME.txt`).
  - All `71` unique materials referenced in `Game.unity` use **`Universal Render Pipeline/Lit`**.
  - Per Maya export documentation, 8 material regions (`EyeWhite`, `EyeBall`, `Body`, `Hair`, `Dress`, `Shoes`, `Dugme`, `Yaka`) supply `BaseMap`, `Normal`, and `MaskMap` textures; because standard `URP/Lit` does not accept an HDRP-style packed `MaskMap` directly, channel packing/mapping should be visually verified against the included Maya reference screenshot (`Ekran görüntüsü 2026-12-21 230822.png`).

### 3.5 Audio & Networking

- **Audio Architecture:**
  - Mixer: `Assets/Audio/GameAudioMixer.mixer` with `Master` → `Ambient`, `SFX`, `Player`, `UI` groups and 5 exposed dB parameters (`MasterVolume`, `AmbientVolume`, `SFXVolume`, `PlayerVolume`, `UIVolume`).
  - Scripts: `AudioManager.cs` (`DontDestroyOnLoad` logarithmic dB setter), `MomAudio.cs` (looping 3D walking/chase crossfade, `1–15 m`), `ObjectAudio.cs` (idle + one-shot 3D SFX, `1–10 m`), `WindowAudio.cs` (custom linear proximity fade, `1–12 m`), `DoorInteractable` built-in 3D open/close `AudioSource`, and reserved `DialogueLine.voiceClip` field.
  - Audio library (`Assets/Audio/SFX/`): `11` clips (`10 .wav`, `1 .mp3`, `53.06 MB` total) — `BathroomSink.wav`, `door_close.wav`, `door_open.wav`, `Empty Room Ambient Noise Sound Effect.mp3`, `fridge.wav`, `garageCar.wav`, `kitchenSink.wav`, `momChase.wav`, `momNormalWalk.wav`, `outsideAmbiancawolves.wav`, `outsideAmbianceWeirdBird.wav`.
  - **Current Scene Integration Status:** Only **4 `AudioSource` components** are currently placed in `Game.unity` (on the 4 openable doors, routed to mixer group `SFX`). `AudioManager`, `MomAudio`, `ObjectAudio`, and `WindowAudio` are implemented in C# but **not yet instantiated/attached** in `Game.unity` or `title screen.unity`.
- **Networking:** **Single-player offline architecture — Networking N/A.** No multiplayer, matchmaking, sync, cloud backend, or telemetry SDK exists in this project (`com.unity.multiplayer.center` is an unused default Editor package).

---

## 4. Performance Budgets

### 4.1 Target Frame Rate, Resolution & Memory Budgets (Indie PC Build)

| Metric | Target | Minimum Floor | Current State / Notes |
| :--- | :--- | :--- | :--- |
| **Frame Rate** | `60 FPS` (`16.67 ms`) | `30 FPS` (`33.33 ms`) | `vSyncCount = 0` in `QualitySettings.asset` (recommend enabling VSync or cap for release) |
| **Internal Render Target** | `640×480` (4:3 retro) | `640×480` | Not yet wired via `RenderTexture`; currently renders at native desktop resolution |
| **Display Output Scaling** | Integer / aspect-preserved scaling to `1920×1080` or `1280×720` | `1024×768` | `Game.unity` CanvasScaler is `640×480`; `title screen.unity` is `960×540` |
| **System RAM Working Set** | `≤ 1.0 GB` | `≤ 2.0 GB` | Raw `Assets/` totals `~278 MB` before import compression |
| **VRAM Budget** | `≤ 512 MB` | `≤ 1.0 GB` | Driven primarily by 195 textures (`199 MB` raw on disk) + shadow atlases |
| **Installed Build Size** | `≤ 800 MB` | `≤ 1.5 GB` | Dependent on texture/audio compression settings |

### 4.2 Observed Scene & Asset Profile (`Game.unity`)

Metrics captured directly from the live Unity `6000.3.17f1` Editor:

| Category | Observed Metric | Detail |
| :--- | :--- | :--- |
| **Build Scenes** | `2` enabled (`5` `.unity` files total) | `title screen.unity`, `Game.unity` |
| **Hierarchy Size** | `1,041` GameObjects | `29` root GameObjects |
| **Renderers** | `671` `MeshRenderer`, `26` `SkinnedMeshRenderer` | `71` unique materials (100% `URP/Lit`) |
| **Geometry** | `147,800` vertices, `174,184` triangles | Sum across `MeshFilter` + `SkinnedMeshRenderer` assets in scene |
| **Lights** | `38` total | `16` active realtime soft-shadow point + `18` `/redlights` inactive realtime soft-shadow point (**34 concurrent during chase**) |
| **Colliders** | `303` total | `159` `MeshCollider`, `139` `BoxCollider`, `4` `CapsuleCollider`, `1` `CharacterController` |
| **Navigation** | `1` `NavMeshSurface`, `1` `NavMeshAgent` | `1,373` NavMesh verts, `625` tris |
| **Particles** | `2` `ParticleSystem`s | `LightDust`, `FloatingDust` (`300` max particles each) |
| **AudioSources** | `4` total | 4 openable doors (`SFX` mixer group) |
| **Occlusion Culling** | `0 bytes` baked (`UmbraDataSize = 0`) | `10` `OccluderStatic`, `10` `OccludeeStatic` |
| **Static Batching / GI** | `10` `BatchingStatic`, `13` `ContributeGI` | `bakedGI = false` (no active lightmaps) |
| **LODs** | `0` `LODGroup`s | No LOD meshes configured |
| **Raw `Assets/` Disk Size** | `~278.2 MB` | `Material/`: `146.89 MB`, `Audio/`: `53.07 MB`, `3D/`: `51.28 MB`, `Scenes/`: `20.80 MB`, `TextMesh Pro/`: `3.91 MB`, `Thirdparty/`: `1.61 MB`, `_Recovery/`: `0.36 MB`, `Scripts/`: `0.20 MB`, `Settings/`: `0.07 MB`, `2D/`: `0.02 MB`, `Prefabs/`: `0.02 MB` |

#### Prioritized Optimization Targets
1. **Realtime Point-Light Shadows (`34` active during chase):** `PC_RPAsset` allocates a single `2048×2048` additional-light shadow atlas. Having 16 base + 18 `/redlights` shadow-casting point lights active simultaneously risks atlas downscaling, flickering, and GPU spikes. *Recommendation:* Bake static room lighting (`Mixed`/`Baked`) or disable shadows on secondary fill and `/redlights` fixtures.
2. **Umbra Occlusion Culling (`0 bytes`):** Indoor multi-room horror spaces benefit strongly from occlusion culling. *Recommendation:* Mark architectural walls/floors/ceilings as `OccluderStatic`/`OccludeeStatic` and bake Umbra data.
3. **Physics Colliders (`159` `MeshCollider`s):** High proportion of mesh colliders increases broadphase/narrowphase overhead. *Recommendation:* Replace simple prop/furniture `MeshCollider`s with `BoxCollider`/`CapsuleCollider` primitives.
4. **Static Batching & LODs:** Only `10` objects are marked `BatchingStatic` and `0` `LODGroup`s exist. Static architectural meshes should be flagged static; props can use simple LODs only if profiling warrants.
5. **Audio & Texture Import Settings:** `11` audio files consume `53.06 MB` (mostly `.wav`). Switch long ambient loops to **Vorbis / Streaming** and short SFX to **ADPCM / Decompress On Load**. Audit `195` textures (`199 MB` raw) for `Max Size` (e.g., `512–1024` for retro presentation) and BC7/DXT compression.

### 4.3 Target Hardware & OS Requirements (Windows — Baseline Pending Team Sign-Off)

| Component | Minimum (Target 30–60 FPS @ 640×480–720p) | Recommended (Locked 60 FPS @ 1080p Scaled) |
| :--- | :--- | :--- |
| **OS** | Windows 10 (64-bit) | Windows 10 / 11 (64-bit) |
| **CPU** | Intel Core i5-8400 / AMD Ryzen 3 3100 | Intel Core i5-10400 / AMD Ryzen 5 3600 |
| **RAM** | 8 GB | 16 GB |
| **GPU** | DirectX 11-capable GPU, 2 GB VRAM (GTX 1050 / RX 560 or equivalent) | GTX 1660 / RX 580 (4–6 GB VRAM) |
| **Storage** | 2 GB available space | 2 GB SSD space |

> *Note:* These specs are recommended indie PC baselines pending formal confirmation and clean-machine build profiling.

---

## 5. Asset & Build Pipelines

### 5.1 File Formats Inventory (`Assets/`, excluding `.meta`)

| Extension | Count | Category / Usage |
| :--- | ---: | :--- |
| `.png` | 189 | Textures (PBR BaseMap/Normal/MaskMap, 2D UI, prototype grids) — `195` total images with `.exr`/`.psd` = `199 MB` |
| `.mat` | 122 | Materials (primarily `URP/Lit`) |
| `.asset` | 53 | ScriptableObjects (`SN_`, `SSS_`, `ED_`, `DS_`, `STD_`), URP settings, volume profiles, NavMesh, LightingData |
| `.fbx` | 42 | 3D environment props, character meshes & animations (`16.17 MB`) |
| `.cs` | 39 | Gameplay, UI, AI, narrative, audio, and save scripts |
| `.prefab` | 15 | Reusable GameObject prefabs (`Mom.prefab`, `Player.prefab`, 3D props/map) |
| `.shader` | 14 | TextMeshPro built-in shaders |
| `.wav` | 10 | SFX & ambient audio clips |
| `.txt` | 6 | Export documentation notes & TextMeshPro text |
| `.unity` | 5 | Scenes (`title screen`, `Game`, `FLOOR2`, demo, recovery) |
| `.exr` | 5 | HDR / lighting textures |
| `.cginc` | 4 | Shader include files (TMP) |
| `.shadergraph` | 4 | TextMeshPro URP/HDRP shader graphs |
| `.giparams`, `.psd`, `.json`, `.hlsl`, `.mb`, `.controller`, `.inputactions`, `.ttf`, `.mp3`, `.mixer` | 1 each | GI settings, grid template, JSON data, HLSL include, Maya source (`Character_ANNE`), `Anne_AnimatorController`, `InputSystem_Actions`, font, ambient MP3, `GameAudioMixer` |

### 5.2 Naming Conventions

#### Observed Conventions
- **ScriptableObject prefixes (consistently applied):**
  - `SN_` — `StoryNodeData` (e.g., `SN_Chapter_01_Bedroom`, `SN_Decision_Dolls`, `SN_Ending_Escape`)
  - `SSS_` — `StoryStateSnapshot` (e.g., `SSS_ChaseStart`, `SSS_DollsDecision`, `SSS_Route_TakeDolls`)
  - `ED_` — `EndingData` (e.g., `ED_Ending_Escape`, `ED_Ending_Mirror`, `ED_Ending_QuietSleep`)
  - `DS_` — `DialogueSequence` (e.g., `DS_WakeUp`, `DS_BathroomMirrorDolls`, `DS_FamilyPhoto`)
  - `STD_` — `StoryTimelineDatabase` (`STD_StoryTimelineDatabase`)
- **Scene hierarchy dividers:** `--- SETUP ---`, `--- MOM ---`, `--- UI ---`, `--- LOGIC ---`, `--- PLAYER ---`, `--- ENVIRONMENT ---`.
- **Story/Art tags:** `StoryPoint_*`, `*_UVDONE`, `AnneB_B_<Region>_<BaseMap|MaskMap|Normal>.png`.

#### Observed Inconsistencies & Recommended Standardization
| Area | Observed Issue | Recommended Rule |
| :--- | :--- | :--- |
| **Scene Names** | Mixed case & spaces (`title screen.unity`, `Game.unity`, `FLOOR2.unity`) | PascalCase without spaces: `TitleScreen.unity`, `Game.unity`, `Floor2.unity` *(update Build Settings & scene name strings together)* |
| **Scene Objects** | Mixed English/Turkish & duplicates (`diskapi`, `dis_kapi (1)`, `map (1)`) | Consistent English PascalCase (`FrontDoor_01`, `HouseMap`), no `(1)` suffixes |
| **Script Filenames** | Filename ≠ class name (`MomTouch.cs` → `MomTouchDeath`; `WakeupIntro.cs` → `WakeUpIntro`) | Match filename exactly to `MonoBehaviour` class name (required for reliable Unity script references) |
| **Asset Placement** | `ED_*.asset` stored at `Assets/` root; `Assets/_Recovery/0.unity` & `ED_Ending01.asset` test leftovers | Move endings into `Assets/Scripts/EndingSystem/EndingData/` (or `Assets/Data/Endings/`); remove unused test/recovery assets before final build |
| **Prefabs** | `Assets/Prefabs/Mom.prefab` & `Player.prefab` lag behind `Game.unity` overrides | Apply intended overrides to prefabs so prefabs remain single source of truth |

### 5.3 Version Control Workflow

#### Current Audited Repository State
- **Remote:** `origin` → `https://github.com/xanorade/Graduation-Project.git`
- **`.gitignore`:** Standard Unity ignore template present (excludes `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, `.vs/`, `*.csproj`, `*.sln`, `*.apk`, `*.unitypackage`).
- **`.gitattributes`:** Contains only `* text=auto`. **No Git LFS rules configured** (`git lfs ls-files` returns empty despite `git-lfs 3.7.1` being installed).
- **Existing Branches:** `main` (checked out), `crouch-and-hide`, `level-design`, remote `origin/game-design`.

#### Recommended Branching & Asset Tracking Rules
- **Branching Model:**
  - `main` — stable, demo-ready / release-ready builds only (protected via pull request).
  - `dev` — integration branch for completed sprint work (recommended addition).
  - `feature/<short-topic>` — gameplay/code features (e.g., `feature/audio-integration`).
  - `fix/<issue>` — bug fixes.
  - `art/<asset>` — 3D models, textures, lighting, and level-design updates.
- **Unity Scene/Prefab Merging:** Configure `UnityYAMLMerge` in Git merge tools to avoid corrupting YAML scene/prefab files; assign single-owner locks mentally or via coordination when editing `Game.unity`.
- **Recommended Git LFS `.gitattributes` Additions** *(binary assets currently committed directly to Git)*:
  ```gitattributes
  *.fbx filter=lfs diff=lfs merge=lfs -text
  *.mb  filter=lfs diff=lfs merge=lfs -text
  *.psd filter=lfs diff=lfs merge=lfs -text
  *.png filter=lfs diff=lfs merge=lfs -text
  *.exr filter=lfs diff=lfs merge=lfs -text
  *.wav filter=lfs diff=lfs merge=lfs -text
  *.mp3 filter=lfs diff=lfs merge=lfs -text
  ```

### 5.4 Build Pipeline & Delivery Workflow

#### `ProjectSettings/EditorBuildSettings.asset` Scene List
| Build Index | Enabled | Scene Path | GUID |
| :---: | :---: | :--- | :--- |
| **0** | Yes | `Assets/Scenes/title screen.unity` | `84f51a0881574e04f8a8fd7abfbfeb86` |
| **1** | Yes | `Assets/Scenes/Game.unity` | `99c9720ab356a0642a771bea13969a05` |
| — | Excluded | `Assets/Scenes/FLOOR2.unity` | *(dev / WIP scene)* |
| — | Excluded | `Assets/Thirdparty/.../Prototype Materials Demo.unity` | *(third-party demo)* |
| — | Excluded | `Assets/_Recovery/0.unity` | *(Editor recovery scene)* |

#### Windows Standalone Build Steps
1. Verify clean `git status` and zero Console errors (`unity command console status` or Unity Console window).
2. Confirm `CompanyName`, `ProductName`, and `BundleVersion` in Player Settings (note: changing `CompanyName`/`ProductName` alters the user save path below).
3. Ensure `PC` quality tier is active and `EditorBuildSettings.asset` lists Index `0` (`title screen.unity`) and Index `1` (`Game.unity`).
4. Build via **File → Build Profiles → Windows (x86_64)** (`Mono2x` currently configured; optional `IL2CPP` for release hardening/performance) or via Unity CLI (`unity build`) outputting to `Builds/Windows/` (already `.gitignore`d).
5. Package executable + `*_Data/` + `MonoBleedingEdge/` + `UnityPlayer.dll` (and `D3D12/` if applicable) as a `.zip` archive for distribution.

#### Runtime Save Data Location (Windows)
```text
%USERPROFILE%\AppData\LocalLow\<CompanyName>\<ProductName>\
├── PlayerProfile.json
└── CurrentRun.json
```
*(Currently resolves to `%USERPROFILE%\AppData\LocalLow\DefaultCompany\Graduation Project\`.)*

#### Pre-Release QA Checklist
- [ ] **Full Narrative Flow:** Complete New Game → WakeUpIntro → all 3 endings (`ED_Ending_QuietSleep`, `ED_Ending_Mirror`, `ED_Ending_Escape`) and verify all 3 unlock and display in `StoryTimelinePanel`.
- [ ] **Snapshot Replay & Checkpoints:** Launch each replayable snapshot (`SSS_DollsDecision`, `SSS_Route_TakeDolls`, `SSS_ChaseStart`) from the Title Screen; verify world flags (`redlights`, `Mom`, sprint unlock, stamina UI, toilet state) sync correctly.
- [ ] **Death & Respawn Loop:** Trigger `MomTouchDeath` during chase; confirm jumpscare camera does not clip inside `Mom`'s head *(verify `cameraApproachDistance = 3.0` in `Game.unity` vs. `0.45` script default)* and reloads cleanly at `chase_start`.
- [ ] **AI Door & Hiding Verification:** Confirm `Mom` opens unlocked doors via `OpenByAI()`, loses sight immediately when hiding in `OfficeDeskHideSpot` / `WardrobeHideSpot`, and resumes wandering after `5.0 s`. Verify `BedHideSpot` (inactive) and `PlayerHiding.hideMask` (`null`) intent.
- [ ] **Audio Hookup:** Place `AudioManager` (assigned `GameAudioMixer.mixer`) in `title screen.unity`, attach `MomAudio` to `Mom`, and attach `ObjectAudio`/`WindowAudio` sources where desired; confirm mixer volume balance and SFX audibility.
- [ ] **Presentation Decision:** Finalize whether `640×480` PS2 rendering (`RenderTexture` + optional shader) will be implemented or whether native desktop resolution with `640×480` UI scaling is final; align `title screen.unity` CanvasScaler (`960×540`) accordingly.
- [ ] **Performance & VSync Pass:** Address `34` realtime shadow-casting point lights during chase, bake Umbra occlusion culling, replace unnecessary `MeshCollider`s, compress `.wav` loops, and decide `vSyncCount` setting.
- [ ] **Hygiene & Clean-Machine Test:** Update `DefaultCompany` metadata, remove unused `ED_Ending01.asset` / `Assets/_Recovery/0.unity` / empty Volume Profiles, verify `PlayerPrefs`/save-file wipe produces a clean first-boot experience, and smoke-test the standalone `.exe` outside the Unity Editor.
