# Changelog

All notable changes to this package are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the package uses [Semantic Versioning](https://semver.org/).

## [0.1.11] - 2027-01-02

### Changed
- Procedural shapes and images now allocate their two large triangle buffers only when a partial fill first needs clipping. Subsequent mesh rebuilds reuse the buffers. Simple shapes and images avoid reserving space for 768 UI vertices per component.

## [0.1.10] - 2027-01-01

### Fixed
- Fixed Unity 6.7 compilation errors in procedural shapes and SoftMask by excluding legacy mesh APIs on Unity 6.7 and newer. Earlier Unity versions retain their existing mesh handling.

## [0.1.9] - 2026-11-18

### Fixed
- ProceduralShapeGraphic fill properties skip vertex-dirty notifications when the stored value is unchanged, comparing fill amounts and method-specific origins after clamping.
- BorderWidth and FalloffDistance skip redundant vertex, material, and geometry-change notifications after clamping. Exact comparisons preserve small animation changes.

## [0.1.8] - 2026-11-09

### Added
- UIAnimation Rotation foldout with an optional Transform target, local XYZ Euler From/To angles in degrees, and independent duration. Direct angle interpolation supports full and multiple turns.
- Rotation supports easing, forward/reverse playback, repeat intervals, automatic playback, and multi-object editor previews that restore original rotations on Stop.

## [0.1.7] - 2026-11-06

### Added
- UIAnimation Settings foldout with selectable easing (OutQuad by default), a custom curve, Repeat, Repeat Interval, and Always Play.
- Repeated playback waits for the longest enabled channel and the configured interval before restarting in the same direction, in Play Mode and editor previews.
- Always Play starts automatically on enable in Play Mode. Stop and disable cancel repeating playback, including its wait interval.

## [0.1.6] - 2026-11-05

### Fixed
- ProceduralShape raycast-padding preview no longer calls EditorGUIUtility.IsGizmosAllowedForObject, which is unavailable in some supported Unity versions. The preview uses Handles.selectedColor and continues to respect Raycast Target and the Scene view Gizmos toggle.

## [0.1.5] - 2026-11-05

### Added
- Selected ProceduralShapes display their padded rectangular raycast area in the Scene view, including multi-object selections. The preview respects Raycast Target and Scene view gizmo visibility.
- UIAnimation and UIPulse support multi-object inspector editing and Play, Play Reverse, and Stop across all selected components in edit mode and Play Mode.
- Batch previews capture original values before starting any selected animation, restore the entire selection on Stop, and continue when another selected component is disabled or removed.
- UIAnimation shows editable channel controls and scale-axis fields for mixed selections, with target warnings checked across all selected components.

## [0.1.4] - 2026-11-04

### Added
- ProceduralShape supports multi-object inspector editing. Add Outline creates an outline for each selected shape in one undo group, and conditional controls account for all selected shape modes.

## [0.1.3] - 2026-11-04

### Changed
- Adding UIGradient to an object without a Graphic creates a ProceduralShape and CanvasRenderer. Existing graphics keep their type.
- New procedural outlines default to 0.5 falloff, including outlines created through Add Outline.

### Fixed
- UIAnimation inspector previews hand off shared targets before capturing their original values, preventing competing previews and stale restores when alternating forward/reverse playback between inspectors.

## [0.1.2] - 2026-11-03

### Added
- UIAnimation Size foldout with its own RectTransform target, independent width/height switches and From/To values, and duration. Actual dimensions animate correctly with stretched anchors.
- Size supports forward/reverse playback and restores the original size after editor preview.

## [0.1.1] - 2026-11-03

### Fixed
- Outline transform tracking compares source references directly, avoiding the obsolete GetInstanceID API and supporting earlier Unity 6 versions without requiring GetEntityId.

## [0.1.0] - 2026-11-03

### Changed
- Restarted package versioning at 0.1.0 to reflect pre-1.0 development, carrying forward all features and fixes through 4.2.10. Future development releases use 0.x versions.
- Updated the installation URL to v0.1.0. Earlier release tags remain available for existing package references.

## [4.2.10] - 2026-11-03

### Fixed
- ProceduralShapeOutline refreshes before canvas rendering when its source-to-outline transform or pixel conversion changes. Scale and position animations, including animations starting at zero scale, no longer require an editor nudge to refresh the outline.
- Transform invalidation propagates through chained outlines and stops when the outline is disabled. Unchanged transforms reuse the existing mesh.

## [4.2.9] - 2026-11-03

### Changed
- UIAnimation uses independent Fade Target, Scale Target and Position Target fields inside their channel foldouts. Empty targets use the attached object.
- Shared targets saved by 4.2.7 and 4.2.8 are migrated to channel targets, preserving explicit Fade Target assignments.
- Preview restores each target separately. Destroying one channel's target allows the remaining channels to finish.

## [4.2.8] - 2026-11-03

### Added
- UIAnimation Scale has a Separate Axes option with independent XYZ From/To values. Existing uniform scale values remain supported.

### Changed
- UIAnimation inspector uses UI Toolkit with boxed Fade, Scale and Position foldouts, separate enable switches, and grouped playback controls.

## [4.2.7] - 2026-11-03

### Added
- UIAnimation Target supports animating another object's scale, position and alpha for entry and exit playback. Empty uses the component's own Transform, and Fade Target can override the alpha destination.
- Editor preview restores the assigned target's original values when stopped or when settings change. Playback stops safely if its target is destroyed.

## [4.2.6] - 2026-11-03

### Added
- UIPulse Restart checkbox repeats each pass from its starting value, with a selectable Ease including OutQuad. The default is ping-pong with InOutQuad.
- Restart works for Alpha, Scale, reverse playback and Edit Mode preview.

## [4.2.5] - 2026-10-19

### Added
- `bool PlayReverse()` on UIAnimation and UIPulse restarts from To toward From with existing durations and easing. UIAnimation reverses Fade, Scale and Position; UIPulse continues to yoyo in either Alpha or Scale mode.
- Play Reverse inspector buttons support runtime playback and Edit Mode preview without changing serialized From/To values.

## [4.2.4] - 2026-10-17

### Added
- UIAnimation Position channel: animates anchored position (local position without a RectTransform) From/To with its own duration and OutQuad easing. New components start Position at their current spot.
- UIAnimation Fade Target field accepts a CanvasGroup or any Graphic (ProceduralShape, Image, RawImage). Left empty, it uses this GameObject's CanvasGroup, then its Graphic.

### Changed
- UIAnimation Fade no longer requires a CanvasGroup or Image; procedural shapes and RawImages fade through Graphic color alpha. Edit Mode preview restores the original position as well as alpha and scale.

## [4.2.3] - 2026-10-16

### Added
- UIPulse Mode enum selects Alpha (default) or Scale while retaining duration, yoyo InOutQuad, Always Play, and Play/Stop controls.
- Alpha automatically targets CanvasGroup or falls back to UI Graphic color alpha, including procedural shapes and images, without requiring CanvasGroup.
- Edit Mode preview restores original graphic color, CanvasGroup alpha and scale.

## [4.2.2] - 2026-10-16

### Added
- `Zeraveene.BetterUGUI.UIPulse`: repeating uniform scale from 1 to 0.5 and back, with InOutQuad easing and a configurable 0.3-second duration per direction.
- Always Play starts pulsing on enable; bool-returning Play/Stop methods and inspector preview match UIAnimation. Edit Mode preview restores the original scale when stopped or deselected.

## [4.2.1] - 2026-10-16

### Added
- Simple `Zeraveene.BetterUGUI.UIAnimation` component with optional Fade and Scale foldouts, independent durations, OutQuad easing, and bool-returning Play/Stop methods.
- Inspector Play/Stop preview in Edit Mode, restoring original alpha and scale when stopped or deselected. Fade uses CanvasGroup first, then Image.

## [4.2.0] - 2026-10-16

### Added
- Bundled Mob Sakai SoftMaskForUGUI 3.6.5, including inspectors, masking shapes, shaders, MIT license and active Unity 6 TMP support.
- Optional URP integration for soft-mask render scaling without requiring URP in built-in renderer projects.
- Integration coverage for mask buffers, automatic child discovery, UIEffect/TMP shader composition and disabling masks.

### Fixed
- UIEffect shader stripping recognizes bundled SoftMask and retains combined shader variants in player builds.
- Core mask-drawing shaders are registered automatically, including in builds made without previewing masks in the Editor.
- Bundled modules retain distinct optional-shader registry identifiers so combined shaders resolve correctly.

## [4.1.1] - 2026-10-16

### Fixed
- Procedural shapes and outlines use the modern VertexHelper mesh-modifier path so UIEffect receives their geometry and does not make them disappear.
- Regression coverage checks that UIEffect writes valid UV masks on procedural shape meshes.

## [4.1.0] - 2026-10-16

### Added
- Bundled Mob Sakai UIEffect 5.11.7 and UI Particle 4.14.1 inside Better uGUI, including inspectors, shaders, UIEffect presets and MIT license notices.
- Unity 6 TextMeshPro UIEffect shaders are active without a support-sample import.
- Integration checks for shader/preset resolution, procedural/TMP effect materials and Overlay particle mesh/lifetime behavior.

### Changed
- Adapted package-relative resources for the combined package while preserving upstream namespaces, assemblies and asset GUIDs.
- Timeline integrations use optional assemblies; no Timeline package is required.
- ParticleSystem engine module is declared as a package dependency.

## [4.0.0] - 2026-10-15

### Changed
- Renamed the package to Better uGUI (`com.zeraveene.better-ugui`) with repository `zeraveene/better-ugui`.
- Renamed assemblies and animation namespaces to `Zeraveene.BetterUGUI`.
- Preserved component names and asset GUIDs. Update package dependencies, assembly references and animation imports when migrating from 3.x.
- Positioned procedural graphics, gradients and animations as the first modules of the broader uGUI extension package. Soft masking and Canvas particle support are planned, not included.

## [3.0.1] - 2026-10-15

### Changed
- Renamed the UPM identifier and embedded folder to `com.zeraveene.procedural-ui`.
- Updated installation examples, release tooling, package lock and authoring helper paths.
- Preserved asset GUIDs and legacy type migration attributes. Remove the previous package installation before installing under the new identifier.

## [3.0.0] - 2026-10-15

### Changed
- Renamed the namespace and assembly prefix from MaxsusWorks to Zeraveene throughout runtime, editor, tests and authoring helpers.
- Added type migration attributes and preserved script/assembly asset GUIDs.
- Updated documentation, release tooling and package author branding. The UPM identifier remains unchanged.

## [2.0.0] - 2026-10-15

### Added
- Shared animation runner with reusable struct records, stable handles, O(1) cancellation/removal, capacity reservation, scaled/unscaled clocks, easing and custom curves.
- Combined panel property animation; cached view-sequence and shape-track playback buffers.
- Unity tests for animation lifecycle, migration settings, playback and managed allocation behavior.

### Changed
- Panel, button, view sequence and custom shape animations use the built-in runner.
- Shape editor previews use EditorApplication.update and restore authored points on stop.
- Interrupted transitions cancel without firing stale completion callbacks; transition-free panels complete immediately.
- Animation API now exposes UIEase and UIAnimationHandle (see migration guide).
- Button release outside the hovered area returns to its original scale; BackToStart consistently uses anchored coordinates.

### Removed
- DOTween runtime/editor dependencies and assembly references. No external tween installation is required.

## [1.0.1] - 2026-10-15

### Fixed
- Preset save dialogs start in `Assets` instead of using the original project's `_ProjectData` paths.
- Cancelling preset creation no longer creates project folders.
- Gradient and transition preset creation participates in Undo; gradient preset assignment records prefab overrides.

### Added
- Repository release tool validates package metadata, assembly boundaries and asset GUIDs before creating a deterministic UPM tarball with a SHA-256 checksum.

## [1.0.0] - 2026-10-15

### Added
- Initial UPM package (`com.maxsusworks.procedural-ui`), converted from the in-house `Assets/_ProjectData/Scripts/UI` tools.
- Assembly definitions `MaxsusWorks.ProceduralUI` (runtime) and `MaxsusWorks.ProceduralUI.Editor` (editor).
- Convex fast path for procedural shape meshing.
- Adaptive circle tessellation (segment count scales with on-screen radius).

### Changed
- Script GUIDs are unchanged, so existing scenes, prefabs and presets rebind to the package.

### Removed
- Odin Inspector dependency; the inspectors use the package's own lightweight attributes (`MaxsusWorks.Shared.Inspector`).
- Example scenes, prefabs, presets and the old `.unitypackage` export tooling. The package ships no samples.
