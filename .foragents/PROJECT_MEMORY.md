# 🧠 Project Memory & Active Status: SUIF (Scalable UI Framework)

> **Note:** This file is read by Antigravity agents first. It stores high-level architectural decisions, active features, and gotchas for SUIF.
> Maintained in `.foragents/` at the root of the SUIF repository.

---

## 📌 1. Active Status & Task Tracker

- [x] Cloned `https://github.com/ReenBo/SUIF.git` and configured `develop` branch.
- [x] Connected `.agents` (AI Workflow v1.1.0) as submodule.
- [x] Initialized `.foragents/` infrastructure.
- [x] Setup UPM package structure (`package.json`, `Runtime/Core`, `Runtime/Integrations`, `Editor`, `Documentation~`, `Samples~`).
- [x] Ported and modularized proven UIFramework source files into `SUIF.Core`, `SUIF.VContainer`, `SUIF.Addressables`, and `SUIF.R3`.
- [x] Elevated **UniTask** to Gold Standard with mandatory `CancellationToken` passing throughout all async APIs.
- [x] Integrated all accumulated knowledge base instructions (ROADMAP, 8 Zero-Allocation rules, SMACSS guidelines & engine gotchas) into `Documentation~/`.
- [x] Implemented 1-click Window Wizard Editor tool (`Tools > SUIF > Create UI Window Wizard...`).
- [x] Created all 5 UPM Samples in `Samples~/`.
- [x] **feature/suif-autonomy-universality**: Audited and enforced complete UPM autonomy: eliminated host project leaks in USS/TSS, made Window Generator universal, removed unused InputSystem dependency in Core, provided separate RegisterDirectAssetProvider extension to prevent scope shadowing.
- [x] **Universal Data & Zero-Realloc UI Standard (`84986e8`, `d81b0c0`, `12e1243`, `377751c`, `e08ef91`)**:
  - Replaced rigid `IViewDto`/`BaseDtoView` with constraint-free `BaseDataView<TViewModel, TData>`, `IReactiveDataViewModel<TData>`, `BaseReactiveDataView<TViewModel, TData>`, and `DataBindingExtensions.ToData` (supporting `struct`, `class`, and `ScriptableObject`).
  - Added `ViewBinder.FixedSlot`, `FixedSlotLabel.Slot` + `IDisposable`, zero-closure `LabelBindingExtensions.ToFixedWritten`, `AttachToPanelEvent` deferral in `FixedTextSlot` (eliminating detached string-fallback warnings), and kept `ViewFactory` / Views strictly container-agnostic (zero `[Inject]` inside Views).
  - Updated official docs in `Documentation~/DTO_Standard_And_ZeroAlloc_UI.md`, `Documentation~/AI_Guidelines_DTO_And_ZeroAlloc.md`, and `Architecture.md`.
- [x] **feature/3d-ui-surfaces (`v1.1.0`)**:
  - Renamed `UIRoot` -> `OverlayUISurface` (preserving asset GUID) and removed `IUIRoot` in favor of `IUISurface` (`UISurfaceKind.Overlay2D`, `WorldSpace3D`, `RenderTexture3D`) + POCO `IUISurfaceRegistry` / `UISurfaceRegistry`.
  - Implemented `BaseUISurface`, `WorldSpaceUISurface`, `TextureUISurface`, `UISurfaceMeshRaycastInput`, `ViewCacheKey`, surface-aware `UIFlow`/`ViewFactory`/`ViewCache`/`UIThemeService`/`UIWindowManager`, `RegisterUISurface`/`RegisterSceneUISurfaces` (`ScopedUISurfaceBinder`), and `ButtonBindingExtensions.ToHold`.
- [ ] **Next**: Keep `SUIF` docs and primitives synced with theme/formatting evolutions in host showcase.

---

## 📐 2. Architectural Decisions Record (ADR)

* **Architecture**: Declarative MVVM + UI Toolkit + SMACSS CSS Architecture for Unity 6+.
* **Async Engine**: **UniTask as Gold Standard**:
  * Struct-based value-type async/await throughout.
  * Mandatory `CancellationToken ct = default` across all async APIs (`IUIFlow`, `IUIAssetProvider`, `IViewFactory`, `IUIThemeService`, `IUIWindowManager`).
  * Modal dialogs and confirmations use `UniTaskCompletionSource<T>`.
  * Startup initialization uses VContainer `IAsyncStartable`.
* **Dependency Strategy**: **Inverted Dependencies with Version Defines & Clean UPM Autonomy**:
  * `SUIF.Core` (asmdef: `SUIF.Core`): Zero-dependency core contracts (`IUIWindow`, `IUIView`, `IUIViewModel`, `IUISurface`, `IUISurfaceRegistry`, `IUIAssetProvider`, `IUIDependencyResolver`) and surface presenters (`OverlayUISurface`, `BaseUISurface`, `WorldSpaceUISurface`, `TextureUISurface`, `UISurfaceMeshRaycastInput`). Only minimal runtime dependencies (`UniTask`, `ZString`).
  * `SUIF.VContainer` (asmdef: `SUIF.VContainer`): First-class VContainer support, auto-activated via `versionDefines` (`jp.hadashikick.vcontainer`). Provides `RegisterDirectAssetProvider()`, `RegisterUISurface<TSurface>()`, and `RegisterSceneUISurfaces()` (`ScopedUISurfaceBinder`).
  * `SUIF.Addressables` (asmdef: `SUIF.Addressables`): First-class Addressables support, auto-activated via `versionDefines` (`com.unity.addressables`).
  * `SUIF.R3` (asmdef: `SUIF.R3`): Reactive UI Toolkit bindings, auto-activated via `R3`.
* **Standalone Assets & Themes**:
  * All fonts and style sheets inside SUIF use relative paths (`Fonts/...`) and standard `unity-theme://default` import, with 0 dependencies on host project assets.
* **8 Mandatory Zero-Allocation Rules**:
  1. Strings & Enums: Switch expressions with string constants (no `.ToString()` or `$"..."`).
  2. Dictionaries over loops: O(1) state tracking.
  3. No idle UI Toolkit calls: Check before `BringToFront()` or `RemoveFromClassList()`.
  4. No over-engineering for raw visuals: Lightweight direct element loading for `ModalBlocker`.
  5. No allocations for debugger aesthetics: Static names only.
  6. Strict restriction on `static`: Only stateless generic caches (`UIViewAttributeCache<T>`).
  7. No magic strings: Extracted into constants.
  8. Strict prohibition of LINQ: Manual indexed loops and break statements.
  9. Constant-capacity text & DOM pools: Dynamic text MUST use `Binder.FixedSlot` / `FixedTextSlot` / `FixedSlotLabel` / `ToFixedWritten` and `FixedTextWriter<TState>`; repeated lists MUST use `FixedElementPool<TElement>` with `DisplayStyle.None` (`BaseView.Hide()` MUST NOT use `Visibility.Hidden`).
  10. Optional Universal Data & Thin MVVM: ViewModels delegate math/data to Domain Services / `ScriptableObject`s and emit any `TData` via `ToData` / `BaseReactiveDataView` (no forced `IViewDto` marker); UI formatting lives in injectable DI Formatter Singletons.
* **UI Toolkit Engine Gotchas**:
  * `TemplateContainer` 0x0 collapse fix: `.l-layer > * { flex-grow: 1; }`.
  * `picking-mode` is a UXML attribute, NOT a USS property: set `picking-mode="Ignore"` inline in UXML.

---

## 📜 4. Last Session Log

* **Date**: 2026-12-03
* **Role**: Primary Agent / Code Architect & Code Writer
* **Summary**: Version 1.1.0 (`feature/3d-ui-surfaces`) replaced `UIRoot`/`IUIRoot` with the multi-surface 2D+3D UI system (`IUISurface`, `IUISurfaceRegistry`, `OverlayUISurface`, `WorldSpaceUISurface`, `TextureUISurface`, `UISurfaceMeshRaycastInput`, `ViewCacheKey`), added surface-aware `UIFlow`/`ViewFactory`/`ViewCache`/`UIThemeService`/`UIWindowManager` + `RegisterSceneUISurfaces` (`ScopedUISurfaceBinder`) and `ButtonBindingExtensions.ToHold`, and updated package documentation and changelog.
