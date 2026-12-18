# Healthy Cooking Simulator — VR

An immersive VR cooking simulation built in Unity with the XR Interaction Toolkit. It trains users in kitchen hygiene, ingredient selection and food preparation.

![Healthy Cooking Simulator](https://umiasanagi.github.io/hasif-portfolio/images/cooking-1.png)

## ▶ Play it

[Play on Unity Play](https://play.unity.com/api/v1/games/game/6ca54eb2-cd72-4a06-898a-5351b43f531e/build/latest/frame) in your browser.

## Features

- **Grab & teleport:** direct and ray-based grab interactors, with teleportation using anchor rugs.
- **Chopping:** a grabbable knife chops ingredients when swung fast enough, swapping in a sliced prefab with a sound and controller haptics.
- **Mesh slicing:** real-time slicing with [EzySlice](https://github.com/DavidArayan/ezy-slice). The knife cuts sliceable objects into two physics-enabled halves along its blade.
- **Instructional UI:** step-by-step panels that the player toggles on and off.

![Kitchen](https://umiasanagi.github.io/hasif-portfolio/images/cooking-2.png)

## Code

The custom C# scripts are in [`Scripts/`](Scripts):

| Script | What it does |
|---|---|
| `chop.cs` (`ChoppingInteraction`) | XR grab knife that chops on a fast swing, plus sound and haptics |
| `chopped.cs` (`IngredientChop`) | Swaps an ingredient for its chopped prefab when it touches the knife |
| `slicable.cs` (`MeshCutter`) | Slices a mesh into upper and lower hulls with colliders and rigidbodies |
| `slice.cs` (`KnifeCutter`) | Triggers a slice along the knife's plane |
| `toggleonoff.cs` (`ToogleOnOff`) | Shows or hides UI panels |

The XR Interaction Toolkit samples, course library scripts and 3D asset packs aren't included because they aren't my code.

## Tech

- Unity 2022.3.61f1
- C#
- XR Interaction Toolkit
- EzySlice

## Credits

Group project for the Virtual Reality course, Universiti Malaysia Pahang Al-Sultan Abdullah.
