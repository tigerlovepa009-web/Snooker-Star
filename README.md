This is a small, original Unity snooker-table prototype generated entirely from Unity primitives. It is not affiliated with or copied from any commercial snooker game. No external art assets are needed.

## Unity version

The repository did not previously declare an editor version. The project baseline added here is **Unity 2022.3.62f1 LTS**. Open it with that editor version or a compatible newer 2022.3 LTS patch. Built-in render pipeline is used for broad compatibility; the runtime material code also attempts an URP shader fallback.

## Open and run

1. Install Unity Hub and Unity **2022.3.62f1** (include a desktop build module if you want to build a standalone player).
2. Clone this repository and check out branch `copilot/unity-snooker-prototype`.
3. In Unity Hub choose **Add > Add project from disk**, select the repository root (the folder containing `Assets`, `Packages`, and `ProjectSettings`) and open it.
4. In the Project window open `Assets/Scenes/SnookerTablePrototype.unity`.
5. Press **Play**. The scene's `SnookerTableGenerator` builds the complete table, balls, room, lighting, and camera at runtime. Check the Console for the success message confirming six pockets and 22 balls.

## Prototype contents

- 3.56 m × 1.78 m green playing bed, six pocket openings, divided walnut rails, green cushions, brass details, cabinet, apron, and four legs.
- Baulk line and segmented D marking; one cue ball, 15 reds, and the six colours (22 equal-radius balls total).
- Rigidbody/SphereCollider balls with a shared mass, restitution, and friction settings; no scoring, rules, AI, or multiplayer.
- Dark-blue venue backdrop, two soft directional lights, and an orbit camera.
- Every model/material is created from built-in primitives and runtime materials; there are no downloaded assets, logos, or screenshots.

## Controls

- **Desktop:** drag with the left mouse button to orbit; mouse wheel to zoom. Hold and release the left mouse button to charge and shoot the cue ball toward the pointer.
- **Touch:** one-finger drag to orbit; two-finger pinch to zoom.
- Camera elevation and distance are clamped to keep the table in view.

## Validation

- Open the named scene and enter Play mode; it should load without missing-script errors and log `Snooker prototype ready: table built with 6 pockets and 22 equal-radius Rigidbody balls.`
- In the Hierarchy expand `Snooker Table Prototype`: confirm six children named `Corner Pocket`/`Side Pocket`, 22 ball objects with SphereCollider and Rigidbody, the baulk line and D markings, plus rails, cushions, fittings, legs, camera, and lights.
- Drag/pinch or use the mouse wheel; the view should orbit and zoom while staying focused on the table. Zoom and elevation are bounded.
- Run **Window > General > Test Runner > EditMode > Run All** for the scene validation test.

## Build

1. Choose **File > Build Settings** (or **Build Profiles** in newer Unity versions).
2. Confirm `Assets/Scenes/SnookerTablePrototype.unity` is included in Scenes In Build (it is listed in `ProjectSettings/EditorBuildSettings.asset`).
3. Select a desktop target, choose **Switch Platform** if needed, then **Build** and select an output folder.

The prototype uses Unity's built-in legacy input axes for mouse orbit and Unity touch APIs. If the project is changed to the Input System package's exclusive mode, set **Active Input Handling** to **Both** or adapt the controllers.
