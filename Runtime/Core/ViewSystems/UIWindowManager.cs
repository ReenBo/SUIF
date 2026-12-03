using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    public class UIWindowManager : IUIWindowManager
    {
        private readonly struct SurfaceLayerKey : IEquatable<SurfaceLayerKey>
        {
            public readonly string SurfaceId;
            public readonly UILayer Layer;

            public SurfaceLayerKey(string surfaceId, UILayer layer)
            {
                SurfaceId = string.IsNullOrEmpty(surfaceId) ? UISurfaceRegistry.DefaultOverlayId : surfaceId;
                Layer = layer;
            }

            public bool Equals(SurfaceLayerKey other)
            {
                return Layer == other.Layer && string.Equals(SurfaceId, other.SurfaceId, StringComparison.Ordinal);
            }

            public override bool Equals(object obj)
            {
                return obj is SurfaceLayerKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(SurfaceId, Layer);
            }
        }

        private const string WindowClass = "c-window";
        private const string ActiveClass = "is-active";
        private const string InactiveClass = "is-inactive";
        private const string HiddenClass = "is-hidden";

        private readonly IUISurfaceRegistry _surfaceRegistry;

        private readonly Dictionary<SurfaceLayerKey, List<IView>> _windowsByLayer = new();
        private readonly Dictionary<VisualElement, IView> _viewsByElement = new();
        private readonly Dictionary<IView, SurfaceLayerKey> _viewLayers = new();
        private readonly Dictionary<SurfaceLayerKey, IView> _activeWindowsByLayer = new();
        private readonly Dictionary<IView, VisualElement> _modalBlockers = new();

        public UIWindowManager(IUISurfaceRegistry surfaceRegistry)
        {
            _surfaceRegistry = surfaceRegistry ?? throw new ArgumentNullException(nameof(surfaceRegistry));
        }

        public UIWindowManager(IUISurfaceRegistry surfaceRegistry, IUIAssetProvider assetProvider)
            : this(surfaceRegistry)
        {
        }

        public UniTask OnViewOpenedAsync(ViewData viewData, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (viewData.IsModal)
            {
                CreateModalBlocker(viewData);
            }

            if (viewData.Layer is UILayer.Windows or UILayer.Popups)
            {
                RegisterWindowFocus(viewData);
                FocusWindow(viewData);
            }

            return UniTask.CompletedTask;
        }

        public void OnViewClosed(ViewData viewData)
        {
            if (viewData.IsModal)
            {
                RemoveModalBlocker(viewData);
            }

            if (viewData.Layer is UILayer.Windows or UILayer.Popups)
            {
                RemoveWindowFocus(viewData);
            }
        }

        public void OnViewDestroyed(ViewData viewData)
        {
            if (viewData.IsModal)
            {
                DestroyModalBlocker(viewData);
            }

            if (viewData.Layer is UILayer.Windows or UILayer.Popups)
            {
                UnregisterWindowFocus(viewData);
            }
        }

        private void CreateModalBlocker(ViewData viewData)
        {
            if (_modalBlockers.TryGetValue(viewData.View, out var existingBlocker))
            {
                existingBlocker.RemoveFromClassList(HiddenClass);
                existingBlocker.style.display = StyleKeyword.Null;
                existingBlocker.pickingMode = PickingMode.Position;
                existingBlocker.BringToFront();
                viewData.View.VisualElement.BringToFront();
                return;
            }

            if (!_surfaceRegistry.TryGetSurface(viewData.SurfaceId, out var surface))
            {
                return;
            }

            var targetLayer = surface.ResolveMountContainer(viewData.Layer);
            if (targetLayer == null)
            {
                return;
            }

            var blocker = CreateDefaultModalBlocker();
            targetLayer.Add(blocker);
            blocker.BringToFront();
            viewData.View.VisualElement.BringToFront();
            _modalBlockers[viewData.View] = blocker;
        }

        private static VisualElement CreateDefaultModalBlocker()
        {
            var blocker = new VisualElement
            {
                name = "fw-modal-blocker",
                pickingMode = PickingMode.Position
            };
            blocker.AddToClassList("fw-modal-blocker");
            blocker.style.position = Position.Absolute;
            blocker.style.left = 0;
            blocker.style.right = 0;
            blocker.style.top = 0;
            blocker.style.bottom = 0;
            return blocker;
        }

        private void RemoveModalBlocker(ViewData viewData)
        {
            if (_modalBlockers.TryGetValue(viewData.View, out var blocker))
            {
                blocker.AddToClassList(HiddenClass);
                blocker.style.display = DisplayStyle.None;
                blocker.pickingMode = PickingMode.Ignore;
            }
        }

        private void DestroyModalBlocker(ViewData viewData)
        {
            if (_modalBlockers.Remove(viewData.View, out var blocker))
            {
                blocker.RemoveFromHierarchy();
            }
        }

        private void RegisterWindowFocus(ViewData viewData)
        {
            var key = new SurfaceLayerKey(viewData.SurfaceId, viewData.Layer);

            if (!_windowsByLayer.TryGetValue(key, out var layerWindows))
            {
                layerWindows = new List<IView>();
                _windowsByLayer[key] = layerWindows;
            }

            if (!layerWindows.Contains(viewData.View))
            {
                layerWindows.Add(viewData.View);
            }

            _viewLayers[viewData.View] = key;
            var visualElement = viewData.View.VisualElement;
            if (visualElement == null) return;

            _viewsByElement[visualElement] = viewData.View;
            visualElement.RegisterCallback<PointerDownEvent>(OnWindowPointerDown, TrickleDown.TrickleDown);
        }

        private void UnregisterWindowFocus(ViewData viewData)
        {
            var key = new SurfaceLayerKey(viewData.SurfaceId, viewData.Layer);

            if (_windowsByLayer.TryGetValue(key, out var layerWindows))
            {
                layerWindows.Remove(viewData.View);
            }
            _viewLayers.Remove(viewData.View);

            if (_activeWindowsByLayer.TryGetValue(key, out var activeView) && ReferenceEquals(activeView, viewData.View))
            {
                _activeWindowsByLayer.Remove(key);
            }

            var visualElement = viewData.View.VisualElement;
            if (visualElement == null) return;

            _viewsByElement.Remove(visualElement);
            visualElement.UnregisterCallback<PointerDownEvent>(OnWindowPointerDown, TrickleDown.TrickleDown);
        }

        private void RemoveWindowFocus(ViewData viewData)
        {
            var element = viewData.View.VisualElement;
            if (element != null)
            {
                element.RemoveFromClassList(ActiveClass);
                element.AddToClassList(InactiveClass);
            }
            FocusTopmostWindow(new SurfaceLayerKey(viewData.SurfaceId, viewData.Layer));
        }

        private void OnWindowPointerDown(PointerDownEvent evt)
        {
            if (evt.currentTarget is VisualElement visualElement &&
                _viewsByElement.TryGetValue(visualElement, out var view))
            {
                FocusWindow(view);
            }
        }

        private void FocusWindow(IView view)
        {
            var targetElement = view.VisualElement;
            if (targetElement == null) return;

            var parent = targetElement.parent;
            if (parent != null && parent[parent.childCount - 1] != targetElement)
            {
                if (_modalBlockers.TryGetValue(view, out var blocker))
                {
                    blocker.BringToFront();
                }
                targetElement.BringToFront();
            }

            var key = _viewLayers.TryGetValue(view, out var resolvedKey)
                ? resolvedKey
                : new SurfaceLayerKey(UISurfaceRegistry.DefaultOverlayId, UILayer.Default);

            if (_activeWindowsByLayer.TryGetValue(key, out var currentActiveView))
            {
                if (currentActiveView == view) return;
                var currentElement = currentActiveView.VisualElement;
                if (currentElement != null)
                {
                    currentElement.RemoveFromClassList(ActiveClass);
                    currentElement.AddToClassList(InactiveClass);
                }
            }

            targetElement.RemoveFromClassList(InactiveClass);
            targetElement.AddToClassList(ActiveClass);
            _activeWindowsByLayer[key] = view;
        }

        private void FocusWindow(ViewData viewData) => FocusWindow(viewData.View);

        private void FocusTopmostWindow(SurfaceLayerKey key)
        {
            if (!_surfaceRegistry.TryGetSurface(key.SurfaceId, out var surface))
            {
                return;
            }

            var layer = surface.ResolveMountContainer(key.Layer);
            if (layer == null) return;

            for (var i = layer.childCount - 1; i >= 0; i--)
            {
                var child = layer[i];
                if (child.ClassListContains(HiddenClass) ||
                    child.style.display == DisplayStyle.None ||
                    (!child.ClassListContains(WindowClass) && !child.ClassListContains(InactiveClass)))
                {
                    continue;
                }

                child.RemoveFromClassList(InactiveClass);
                child.AddToClassList(ActiveClass);

                if (_viewsByElement.TryGetValue(child, out var topmostView))
                {
                    _activeWindowsByLayer[key] = topmostView;
                }
                break;
            }
        }
    }
}
