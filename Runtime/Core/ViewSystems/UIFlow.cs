using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using SUIF.Attributes;

namespace SUIF.ViewSystems
{
    public class UIFlow : IUIFlow, IDisposable
    {
        private readonly IViewFactory _viewFactory;
        private readonly IViewCache _viewCache;
        private readonly IUIWindowManager _windowManager;
        private readonly IUISurfaceRegistry _surfaceRegistry;
        private readonly List<ViewData> _surfaceViewsBuffer = new();

        public UIFlow(
            IViewFactory viewFactory,
            IViewCache viewCache,
            IUIWindowManager windowManager,
            IUISurfaceRegistry surfaceRegistry)
        {
            _viewFactory = viewFactory ?? throw new ArgumentNullException(nameof(viewFactory));
            _viewCache = viewCache ?? throw new ArgumentNullException(nameof(viewCache));
            _windowManager = windowManager ?? throw new ArgumentNullException(nameof(windowManager));
            _surfaceRegistry = surfaceRegistry ?? throw new ArgumentNullException(nameof(surfaceRegistry));
            _surfaceRegistry.SurfaceUnregistered += OnSurfaceUnregistered;
        }

        public UniTask<TView> OpenViewAsync<TView>(CancellationToken ct = default) where TView : class, IView
        {
            return OpenAsync<TView>(ct);
        }

        public UniTask<TView> OpenAsync<TView>(CancellationToken ct = default) where TView : class, IView
        {
            var surface = _surfaceRegistry.GetRequiredSurface();
            return OpenAsync<TView>(surface, ct);
        }

        public UniTask<TView> OpenAsync<TView>(string surfaceId, CancellationToken ct = default) where TView : class, IView
        {
            var surface = _surfaceRegistry.GetRequiredSurface(surfaceId);
            return OpenAsync<TView>(surface, ct);
        }

        public async UniTask<TView> OpenAsync<TView>(IUISurface surface, CancellationToken ct = default) where TView : class, IView
        {
            ct.ThrowIfCancellationRequested();
            var targetSurface = surface ?? _surfaceRegistry.GetRequiredSurface();
            var surfaceId = targetSurface.SurfaceId;
            var type = typeof(TView);

            if (_viewCache.TryGetView(type, surfaceId, out var viewData))
            {
                viewData.View.Show();
                await _windowManager.OnViewOpenedAsync(viewData, ct);
                return (TView)viewData.View;
            }

            var view = await _viewFactory.CreateAsync<TView>(targetSurface, ct);
            ct.ThrowIfCancellationRequested();

            var attr = UIViewAttributeCache<TView>.Attribute;

            viewData = new ViewData
            {
                ViewType = type,
                View = view,
                LoadingMode = attr?.LoadingMode ?? UILoadingMode.Destroy,
                Layer = attr?.Layer ?? UILayer.Default,
                IsModal = attr?.IsModal ?? false,
                ViewKey = attr?.ViewKey,
                SurfaceId = surfaceId
            };

            _viewCache.Register(new ViewCacheKey(type, surfaceId), viewData);

            view.Show();
            await _windowManager.OnViewOpenedAsync(viewData, ct);

            return view;
        }

        public void Close<TView>() where TView : class, IView
        {
            var surfaceId = _surfaceRegistry.DefaultSurface?.SurfaceId ?? UISurfaceRegistry.DefaultOverlayId;
            Close<TView>(surfaceId);
        }

        public void Close<TView>(IUISurface surface) where TView : class, IView
        {
            var surfaceId = surface != null
                ? surface.SurfaceId
                : (_surfaceRegistry.DefaultSurface?.SurfaceId ?? UISurfaceRegistry.DefaultOverlayId);
            Close<TView>(surfaceId);
        }

        public void Close<TView>(string surfaceId) where TView : class, IView
        {
            var type = typeof(TView);
            var targetId = string.IsNullOrEmpty(surfaceId)
                ? (_surfaceRegistry.DefaultSurface?.SurfaceId ?? UISurfaceRegistry.DefaultOverlayId)
                : surfaceId;

            if (_viewCache.TryGetView(type, targetId, out var viewData))
            {
                CloseOrDestroy(viewData);
            }
        }

        public async UniTask CloseViewAsync<TView>(CancellationToken ct = default) where TView : class, IView
        {
            Close<TView>();
            await UniTask.Yield(ct);
        }

        public void CloseSurface(IUISurface surface, bool destroy = false)
        {
            if (surface == null)
            {
                return;
            }

            CloseSurface(surface.SurfaceId, destroy);
        }

        public void CloseSurface(string surfaceId, bool destroy = false)
        {
            if (string.IsNullOrEmpty(surfaceId))
            {
                return;
            }

            _viewCache.GetViewsForSurface(surfaceId, _surfaceViewsBuffer);
            for (var i = _surfaceViewsBuffer.Count - 1; i >= 0; i--)
            {
                var viewData = _surfaceViewsBuffer[i];
                if (destroy)
                {
                    DestroyView(viewData);
                }
                else
                {
                    CloseOrDestroy(viewData);
                }
            }
            _surfaceViewsBuffer.Clear();
        }

        public void CloseAll()
        {
            var views = _viewCache.GetAllViews();
            for (var i = views.Count - 1; i >= 0; i--)
            {
                CloseOrDestroy(views[i]);
            }
        }

        public void Dispose()
        {
            _surfaceRegistry.SurfaceUnregistered -= OnSurfaceUnregistered;
        }

        private void OnSurfaceUnregistered(IUISurface surface)
        {
            if (surface != null)
            {
                CloseSurface(surface.SurfaceId, true);
            }
        }

        private void CloseOrDestroy(ViewData viewData)
        {
            if (viewData.LoadingMode == UILoadingMode.Cached)
            {
                viewData.View.Hide();
                _windowManager.OnViewClosed(viewData);
            }
            else
            {
                DestroyView(viewData);
            }
        }

        private void DestroyView(ViewData viewData)
        {
            _windowManager.OnViewDestroyed(viewData);
            viewData.View.Dispose();
            viewData.View.VisualElement?.RemoveFromHierarchy();

            _viewCache.Unregister(new ViewCacheKey(viewData.ViewType, viewData.SurfaceId));

            if (!string.IsNullOrEmpty(viewData.ViewKey))
            {
                _viewFactory.ReleaseAsset(viewData.ViewKey);
            }
        }
    }
}
