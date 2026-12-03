# 🚀 Getting Started with SUIF

---

## 📦 1. Installation

### Option A: Install via Git URL (Unity Package Manager)
1. Open Unity Editor -> **Window > Package Manager**.
2. Click **+** -> **Add package from git URL...**.
3. Enter:
   ```text
   https://github.com/ReenBo/SUIF.git
   ```

### Option B: Git Submodule
In your Unity project root:
```bash
git submodule add https://github.com/ReenBo/SUIF.git Packages/com.reenbo.suif
```

---

## 🛠️ 2. Quick Setup with VContainer

1. In your `LifetimeScope`:
   ```csharp
   using SUIF.VContainer;
   using SUIF.ViewSystems;
   using UnityEngine;
   using VContainer;
   using VContainer.Unity;

   public class GameLifetimeScope : LifetimeScope
   {
       [SerializeField] private OverlayUISurface _overlaySurface;

       protected override void Configure(IContainerBuilder builder)
       {
           // Registers all SUIF core systems in one line!
           builder.RegisterSUIF();
           builder.RegisterUISurface(_overlaySurface);

           // Register additive scene 2D/3D surfaces with automatic cleanup on scope dispose
           builder.RegisterSceneUISurfaces(transform);

           // Register your ViewModels
           builder.Register<MyWindowViewModel>(Lifetime.Transient);
       }
   }
   ```

2. Open windows on the default overlay or target a specific 3D surface:
   ```csharp
   using System.Threading;
   using Cysharp.Threading.Tasks;
   using SUIF.API;

   public class GameController
   {
       private readonly IUIFlow _uiFlow;
       private readonly IUISurfaceRegistry _surfaces;

       public GameController(IUIFlow uiFlow, IUISurfaceRegistry surfaces)
       {
           _uiFlow = uiFlow;
           _surfaces = surfaces;
       }

       public async UniTask ShowMainMenu(CancellationToken ct = default)
       {
           var overlayView = await _uiFlow.OpenAsync<MyWindowView>(ct);

           if (_surfaces.TryGetSurface("world-terminal", out var surface3D))
           {
               var view3D = await _uiFlow.OpenAsync<My3DView>(surface3D, ct);
           }
       }
   }
   ```

---

## 🧙‍♂️ 3. Window Creation Wizard
In Unity Editor, click **Tools > SUIF > Create UI Window Wizard...** to automatically generate your View, ViewModel, UXML, and USS template files.
