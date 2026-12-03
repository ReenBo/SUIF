# 🏛️ SUIF Architecture Manual

> **SUIF (Scalable UI Framework)** is an ultra-performant, modular, declarative MVVM UI Toolkit framework engineered specifically for **Unity 6+**.

---

## 📐 High-Level Architecture Overview

```mermaid
graph TD
    App["Application / Game Systems"] --> UIFlow["IUIFlow (Window Orchestrator)"]
    UIFlow --> SurfaceRegistry["IUISurfaceRegistry"]
    UIFlow --> ViewFactory["IViewFactory"]
    UIFlow --> ViewCache["IViewCache (ViewCacheKey)"]
    UIFlow --> WindowManager["IUIWindowManager (Focus, Stacking, Modals)"]
    
    ViewFactory --> AssetProvider["IUIAssetProvider (Addressables / Direct)"]
    ViewFactory --> Resolver["IUIDependencyResolver (VContainer / Standalone)"]
    
    ViewFactory --> View["View (BaseView<TViewModel>)"]
    View --> ViewModel["ViewModel (BaseViewModel)"]
    View --> Surface["IUISurface (Overlay2D / WorldSpace3D / RenderTexture3D)"]
    SurfaceRegistry --> Overlay["OverlayUISurface"]
    SurfaceRegistry --> World3D["WorldSpaceUISurface"]
    SurfaceRegistry --> Texture3D["TextureUISurface + UISurfaceMeshRaycastInput"]
```

---

## 🧱 Core Subsystems

### 1. MVVM, Optional Data Contracts & Separation of Concerns
* **Domain Services & `ScriptableObject`s**: Own all business logic, counters, catalogs, calculations, and parallel `UniTask.WhenAll` preloading.
* **Data Contracts (Optional)**: Any `readonly struct`, POCO `class`, or `ScriptableObject` representing UI state—zero forced dependency on `SUIF` interfaces.
* **Thin ViewModel (`BaseViewModel` / `IReactiveDataViewModel<TData>`)**: Pure C# POCO facade forwarding reactive streams and commands to Domain Services without calculations or UI strings.
* **Injectable Text Formatter (`Singleton`)**: Instance service pre-caching `FixedTextWriter<T>` delegates at startup to format data spans zero-alloc.
* **Thin View (`BaseReactiveDataView<TViewModel, TData>` / `BaseDataView<TViewModel, TData>` / `BaseView<TViewModel>`)**: Container-agnostic UI binding layer declaring `[UQuery]` fields, registering `Binder.FixedSlot(...)` and `FixedElementPool<TElement>`, and binding strictly to `ViewModel` (zero `[Inject]` or DI container references).
* **Binding Layer (`ViewBinder`)**: Zero-allocation reactive bridge (`DataBindingExtensions.ToData`, `LabelBindingExtensions.ToFixedText` / `ToFixedWritten`).
* **Detailed Guide**: See [Universal Data & Zero-Realloc UI Architecture](DTO_Standard_And_ZeroAlloc_UI.md) and [AI Agent Specification](AI_Guidelines_DTO_And_ZeroAlloc.md).

### 2. Multi-Surface 2D & 3D Orchestration (`IUISurface` / `IUISurfaceRegistry`)
Views stay decoupled from physical presentation: surface targeting is chosen at call sites via `IUIFlow`:
* **`OverlayUISurface` (`UISurfaceKind.Overlay2D`)**: Default screen-space overlay container holding `ViewBox` layers (`Background`..`Topmost`).
* **`WorldSpaceUISurface` (`UISurfaceKind.WorldSpace3D`)**: Flat 3D spatial `UIDocument` configured for `PanelRenderMode.WorldSpace`.
* **`TextureUISurface` (`UISurfaceKind.RenderTexture3D`)**: Binds `PanelSettings.targetTexture` onto any 3D `Renderer` material (`_BaseMap` / `mainTexture`) and pairs with `UISurfaceMeshRaycastInput` (`PanelSettings.SetScreenToPanelSpaceFunction`) for interactive curved meshes via `Collider` UV raycasting.
* **Per-Surface Caching (`ViewCacheKey`)**: Views are keyed by `(ViewType, SurfaceId)`, enabling the same View class (e.g. `ReactiveCounterView`) to run on a 2D overlay or concurrently on a 3D world surface.
* **Theme Isolation**: Each surface exposes `InheritGlobalTheme`, allowing `UIThemeService` to update themed surfaces while keeping specialized 3D diegetic hardware displays untouched.

### 3. Scoped Window Lifecycle & Layers
Windows are assigned to distinct layers via the `[UIView]` attribute:
* `UILayer.Background`: Underlays and background canvases.
* `UILayer.Screens`: Fullscreen views (HUD, Main Menu, Inventory screen).
* `UILayer.Windows`: Floating, stackable windows (Character stats, Quest log).
* `UILayer.Popups`: Modals, confirmation dialogs, alerts.
* `UILayer.Topmost`: Tooltips, notifications, loading spinners.

### 4. Focus & Modal Management
The `UIWindowManager` tracks window focus automatically per surface:
* Brings clicked windows to the front within their respective layer.
* Manages `is-active` and `is-inactive` USS states for visual elevation.
* Automatically creates and animates `ModalBlocker` overlays inside the active surface for modal views.

### 5. Dependency Inversion & Modularity
The framework isolates external dependencies using modular assembly definitions:
* **`SUIF.Core`**: Pure zero-dependency baseline.
* **`SUIF.VContainer`**: Activates automatically when `jp.hadashikick.vcontainer` is present.
* **`SUIF.Addressables`**: Activates automatically when `com.unity.addressables` is present.
* **`SUIF.R3`**: Activates reactive extensions when `R3` is available.
