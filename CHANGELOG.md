# Changelog

All notable changes to the `SUIF` package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.0] - 2026-12-03

### Added
- **Multi-Surface 2D & 3D UI Architecture**:
  - Added `IUISurface` (`UISurfaceKind.Overlay2D`, `WorldSpace3D`, `RenderTexture3D`), `BaseUISurface`, and POCO `IUISurfaceRegistry` / `UISurfaceRegistry` for hosting concurrent 2D overlays and 3D surfaces inside one scene or across additive scenes.
  - Added `WorldSpaceUISurface` (flat 3D `PanelRenderMode.WorldSpace` `UIDocument`) and `TextureUISurface` (binds `PanelSettings.targetTexture` onto a target `Renderer` for curved/custom 3D meshes).
  - Added `UISurfaceMeshRaycastInput` to map screen pointer rays via `Collider` texture coordinates into `PanelSettings.SetScreenToPanelSpaceFunction`.
  - Added `ViewCacheKey` so views can be instantiated and cached cleanly per `(ViewType, SurfaceId)`.
  - Added `IUIFlow.OpenAsync<TView>(IUISurface, ct)`, `OpenAsync<TView>(string surfaceId, ct)`, `Close<TView>(IUISurface)`, `Close<TView>(string surfaceId)`, and `CloseSurface(...)`.
  - Added `SUIFVContainerExtensions.RegisterUISurface<TSurface>` and `RegisterSceneUISurfaces(Transform root)` (`ScopedUISurfaceBinder`) for scoped registration and clean additive scene unregistration.
- **Hold Button Binding (`SUIF.R3`)**:
  - Added `ButtonBindingExtensions.ToHold(Action<bool> onHoldChanged, string pressedClass = "is-pressed")` handling pointer capture, cancel/leave release, and automatic USS class toggling.

### Changed
- **Surface Naming (`UIRoot` -> `OverlayUISurface`)**:
  - Renamed `UIRoot` to `OverlayUISurface` while preserving its Unity asset `.meta` GUID (`7e3d4d56e8b911140ab7d6b7d0de108f`).
  - Removed `IUIRoot` in favor of `IUISurface` and `IUISurfaceRegistry` across `IViewFactory`, `IViewCache`, `IUIWindowManager`, `IUIThemeService`, and `SUIFLifetimeScope`.

## [1.0.3] - 2026-10-29

### Fixed
- **R3 Assembly References**: Added missing `R3.Unity` assembly definition reference and `com.cysharp.r3` version defines to `SUIF.R3.asmdef`.
- **R3 Namespace Resolution**: Standardized `global::R3` across all reactive binding extensions (`LabelBindingExtensions`, `ButtonBindingExtensions`, `ToggleBindingExtensions`, `ListViewBindingExtensions`) to resolve type lookup collisions with `SUIF.R3`.
- **USS Syntax Warning**: Removed invalid `-unity-font: none;` property from `typography-schiffbauer.uss`.

## [1.0.2] - 2026-10-20

### Improved
- **Autonomy & Universality**:
  - Eliminated hardcoded host project paths (`Assets/_project/...`) across USS themes and font definition references.
  - Switched `TSS.tss` to standard `unity-theme://default` import, removing external asset dependencies.
  - Made `UIWindowGenerator` (Window Wizard) fully autonomous: dynamic folder selection from Project view, folder browsing modal, and configurable C# namespace.
  - Removed unused `Unity.InputSystem` assembly reference from `SUIF.Core.asmdef`, ensuring compatibility with legacy and custom input systems.
  - Added `RegisterDirectAssetProvider()` extension to `SUIFVContainerExtensions` for standalone direct asset resolution without shadowing parent lifetime scopes.
  - Eliminated external asset lookup for 'ModalBlocker'; procedural modal backdrop is now instantiated directly with `PickingMode.Position` per Zero-Allocation Rule 4, preventing `InvalidKeyException` in Addressables.

## [1.0.1] - 2026-10-08

### Added
- **UniTask Gold Standard Integration**:
  - Full propagation of `CancellationToken ct = default` across all asynchronous APIs (`IUIFlow`, `IUIAssetProvider`, `IViewFactory`, `IUIThemeService`, `IUIWindowManager`).
  - Added dedicated architectural guide: `Documentation~/UniTask_Gold_Standard.md` covering value-type structs, cancellation tokens, `UniTaskCompletionSource` modals, and `IAsyncStartable`.
- **Knowledge Base Documentation Integration**:
  - Added `Documentation~/ROADMAP.md` covering the 7 core pillars and long-term milestones.
  - Enhanced `Documentation~/CSS_Architecture_SMACSS.md` with layout gotchas (`TemplateContainer` 0x0 collapse fix, UXML `picking-mode="Ignore"` rule).
  - Enhanced `Documentation~/Performance_And_Optimization.md` with the 8 mandatory Zero-Allocation rules (Enum strings, O(1) dictionary lookups, avoiding idle UI Toolkit calls, LINQ prohibition).

## [1.0.0] - 2026-10-08

### Added
- **Core Architecture (`SUIF.Core`)**:
  - Declarative MVVM framework with `BaseView<TViewModel>` and `BaseViewModel`.
  - Scoped window management with `UIWindowManager` supporting stacking, focus elevation, and modal blocking.
  - Inverted dependency contracts: `IUIDependencyResolver` and `IUIAssetProvider`.
  - Fallback zero-dependency implementations: `DefaultDependencyResolver` and `DirectAssetProvider`.
  - Cached reflection element resolver (`UQueryResolver`).
  - 5-layer SMACSS styling system with baseline styles and typography.
- **VContainer Integration (`SUIF.VContainer`)**:
  - First-class VContainer support with `VContainerUIDependencyResolver` and `builder.RegisterSUIF()` extensions.
  - Auto-activated conditionally via Unity `versionDefines` for `jp.hadashikick.vcontainer`.
- **Addressables Integration (`SUIF.Addressables`)**:
  - High-performance asset streaming via `AddressablesUIAssetProvider`.
  - Auto-activated conditionally via Unity `versionDefines` for `com.unity.addressables`.
- **R3 Reactive Extensions (`SUIF.R3`)**:
  - Zero-allocation data binding for Buttons, Labels, Toggles, and virtualized `ListView`.
- **Editor Tooling (`SUIF.Editor`)**:
  - 1-click window generator wizard (`Tools > SUIF > Create UI Window Wizard...`).
- **Comprehensive Documentation Suite**:
  - Full manuals covering Architecture, Performance, SMACSS, Trade-offs, and Getting Started.
- **UPM Samples**:
  - Samples for Basic Window, Data Binding, Virtualized Lists, Dynamic Theming, and Modals.
