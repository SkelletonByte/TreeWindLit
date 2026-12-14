# Tree Wind Lit — Documentation

A single URP Lit–based shader that bends trees and other tall vegetation using Unity's built-in **Wind Zone** component. No custom wind system, no extra setup per tree: add one component to your Wind Zone, assign the material, done.

> **Version:** 1.0.0  
> **Publisher:** [SkelletonByte]  
> **Support:** [(https://www.patreon.com/cw/SkelletonByte)]

---

## Table of contents

1. [Features](#1-features)
2. [Requirements and compatibility](#2-requirements-and-compatibility)
3. [Quick start](#3-quick-start)
4. [Material properties](#4-material-properties)
5. [How the Wind Zone is used](#5-how-the-wind-zone-is-used)
6. [Preparing your own tree models](#6-preparing-your-own-tree-models)
7. [Performance notes](#7-performance-notes)
8. [Limitations](#8-limitations)
9. [Troubleshooting / FAQ](#9-troubleshooting--faq)
10. [Package contents](#10-package-contents)
11. [Third-party notices](#11-third-party-notices)
12. [Changelog](#12-changelog)

---

## 1. Features

- Reacts to the standard Unity **Wind Zone** (Directional and Spherical modes).
- Uses the Wind Zone's **Main**, **Turbulence**, **Pulse Magnitude** and **Pulse Frequency** values.
- Smooth bending from the roots to the top: rigid lower trunk, gradual bend, small flutter at the crown.
- Wind strength is defined as a fraction of the tree height, so the same settings work for small and large trees and for scaled objects.
- Soft maximum bend limit, so strong wind never breaks the shape of the tree.
- Works regardless of the mesh axis orientation (for example FBX files with *Bake Axis Conversion* disabled).
- Shadows, depth and depth-normals passes follow the wind, so shadows move together with the tree.
- Full URP Lit feature set: albedo, normal map, metallic/smoothness, occlusion, emission, detail maps, alpha clipping, GPU instancing, Forward and Deferred rendering.

## 2. Requirements and compatibility

| | |
|---|---|
| Render pipeline | Universal Render Pipeline (URP) |
| Unity version | [fill in: minimum tested version] or newer |
| URP version | [fill in: tested versions] |
| Tested platforms | [fill in: for example Windows, macOS, Android, iOS] |

> The shader reuses the pass code of the installed URP package. Always test your project's Unity/URP version before relying on it in production.

## 3. Quick start

1. Make sure your project uses **URP**.
2. In your scene, create a Wind Zone: **GameObject → 3D Object → Wind Zone**.
3. Select the Wind Zone and add the component **Tree Wind Lit → Wind Zone To Shader**.
4. Create a material: **Assets → Create → Material**, then choose the shader **Tree Wind Lit / URP Lit Wind**.
5. Assign your tree textures to the material and assign the material to the tree.
6. Select your tree and click **Auto-detect Height From Selected Object** in the material Inspector (or use **Tools → Tree Wind Lit → Set Tree Height From Selection**). See [section 6](#6-preparing-your-own-tree-models).
7. Increase **Main** on the Wind Zone (for example to 1–2) and press Play.

> To preview the wind in the Scene view without entering Play mode, enable **Always Refresh** in the Scene view effects drop-down.

## 4. Material properties

### Wind

| Property | Description | Typical value |
|---|---|---|
| **Wind Lean** | How far the top of the tree is pushed, as a fraction of the tree height, at Wind Zone *Main* = 1. | 0.02 |
| **Tree Height** | Height of the tree in meters at scale 1. | Your model height |
| **Height Offset** | Height of the tree base relative to the object pivot, in meters at scale 1. Use a negative value if the mesh extends below the pivot. | 0 |
| **Max Lean** | Soft limit for the displacement of the top, as a fraction of the tree height. The bend slows down as it approaches this value, but never freezes. | 0.2 |
| **Rigid Trunk Part** | The lower part of the tree (0–1 of its height) that stays almost still. | 0.3 |
| **Bend Curve Power** | Shape of the bend from the roots to the top. Higher = more of the movement concentrated at the top. | 2.5 |
| **Wind Speed** | Speed multiplier for all wind animation. | 0.7 |

### Surface

All other properties follow the standard URP Lit shader:

- **Albedo / Color**, **Alpha Clipping** with **Alpha Cutoff** (use it for leaf and needle cards).
- **Metallic**, **Smoothness** (optionally from albedo alpha).
- **Normal Map**, **Occlusion**, **Emission**, **Height Map (parallax)**, **Detail maps**.
- **Render Face (Cull)**: set to *Off* for double-sided foliage.
- **Specular Highlights**, **Environment Reflections**, **Receive Shadows**.

Material keywords (normal map, emission, alpha clipping and so on) are updated automatically when you edit the material in the Inspector. If you assign textures through a script, open the material in the Inspector once so that the keywords are refreshed, or enable the keywords in code.

## 5. How the Wind Zone is used

The component **Wind Zone To Shader** copies the values from the Wind Zone to global shader variables every frame:

| Wind Zone value | Effect in the shader |
|---|---|
| **Transform forward direction** (Directional mode) | Direction of the wind. The wind is applied horizontally. |
| **Mode = Spherical**, **Radius** | Wind blows away from the center of the zone and fades out towards the radius. Trees outside the radius are not affected. |
| **Main** | Overall strength. Multiplied by **Wind Lean** on the material. `0` = no wind. |
| **Turbulence** | Adds a faster secondary movement. |
| **Pulse Magnitude** | Strength of the gusts. |
| **Pulse Frequency** | Speed of the gusts. |

Notes:

- Use **one** Wind Zone with this component per scene. If you need different strength for different trees, change **Wind Lean** on their materials.
- Disabling the component or the Wind Zone stops the wind for all materials using the shader.
- If no Wind Zone is present, trees stay still.

## 6. Preparing your own tree models

**Automatic (recommended).** Select the tree in the scene, or a prefab in the Project window, and either click **Auto-detect Height From Selected Object** in the material Inspector, or run **Tools → Tree Wind Lit → Set Tree Height From Selection**. The tool measures the height of the mesh once and writes **Tree Height** and **Height Offset** into the material. It works in the Editor only; nothing is calculated at runtime. If you change the mesh, run it again. If several trees share one material, select all of them: the tool uses the lowest and the highest point of the whole selection.

**Manual.** **Tree Height** and **Height Offset** are measured in meters, at object scale 1:

- Check the height of your model, for example in the **Mesh Renderer → Bounds** of an instance at scale 1.
- Set **Tree Height** to that height.
- If the mesh starts below the object pivot, set **Height Offset** to a negative value. If the pivot is at the base of the trunk, use `0`.
- Scaling the object in the scene does not require changing these values.

Recommendations:

- Put the pivot at the **bottom center** of the trunk. The wind uses the position of the object as the phase of the movement, so every tree moves slightly differently.
- Do not mark wind-animated trees as **Static** (or at least do not enable **Batching Static**). Static batching merges meshes, so the shader can no longer know where each tree is and the result is wrong.
- Use enough vertices along the trunk. Wind moves vertices, so a trunk made of very few segments will look angular when bending.
- Use **Alpha Clipping** for leaves and needles.

## 7. Performance notes

- The wind is calculated in the vertex shader. There is no extra texture sampling and no extra pass.
- Vertex cost is added to the forward/deferred pass, the shadow pass, the depth pass and the depth-normals pass.
- When the Wind Zone **Main** value or **Wind Lean** is 0, the wind calculation is skipped.
- GPU instancing is supported.

## 8. Limitations

- **URP only.** Built-in render pipeline and HDRP are not supported.
- **SRP Batcher:** the wind parameters are not part of the URP Lit constant buffer, so materials using this shader are not SRP Batcher compatible. Enable **GPU Instancing** on the material for trees that use the same mesh.
- **Motion vectors:** the shader does not write wind movement into the motion vector pass. Temporal anti-aliasing and motion blur will not see the wind movement.
- **Transparent surface type** (alpha blending) is not provided. Use Alpha Clipping.
- **Normals** are not recalculated for the bent mesh. For normal tree sway this is not visible.
- **DOTS / Entities Graphics** is not supported.
- **Static batching** is not supported (see section 6).

## 9. Troubleshooting / FAQ

**The trees do not move.**
- Is **Wind Zone To Shader** on the same GameObject as the Wind Zone, and is it enabled?
- Is Wind Zone **Main** greater than 0, and **Wind Lean** on the material greater than 0?
- Is the object marked **Static**? Disable static batching.
- Is the material using the shader *Tree Wind Lit / URP Lit Wind*?
- In the Scene view, enable **Always Refresh**.

**Only a part of the tree moves / the bottom of the trunk moves.**
- Check **Tree Height** and **Height Offset**. If **Tree Height** is smaller than the real height, the bend reaches its maximum too early.
- Increase **Rigid Trunk Part**.

**The bend looks too sharp.**
- Decrease **Wind Lean** or **Max Lean**.
- Increase **Rigid Trunk Part** and **Bend Curve Power**.
- Decrease Wind Zone **Pulse Magnitude**.

**The tree looks always leaning to one side.**
- The wind pushes the tree in the direction of the Wind Zone, with the movement oscillating around a leaning position. Rotate the Wind Zone to change the direction. Decrease **Pulse Magnitude** for a calmer motion.

**The material is pink.**
- Check that URP is active in **Project Settings → Graphics**, and check the shader errors in the Inspector of the shader file.

**Shadows do not move with the tree.**
- Make sure **Cast Shadows** is enabled on the renderer and that the material uses this shader (the shadow pass contains the same wind).

## 10. Package contents

```
Tree Wind Lit/
├─ Documentation/        This documentation
├─ Editor/               Material inspector
├─ Scripts/              Wind Zone To Shader component
├─ Shaders/              URP Lit Wind shader
└─ Demo/                 Demo scene, materials and sample trees
```

*(Adjust this list to match your final package.)*

## 11. Third-party notices

[List any third-party models, textures, fonts or code and their licenses here. If there are none, write: "This package contains no third-party components."]

## 12. Changelog

**1.0.0**
- Initial release.

---

*Support: [your email / website]. When you contact support, please include your Unity version, URP version, and a short description or screenshot of the problem.*
