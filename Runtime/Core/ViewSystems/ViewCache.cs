using System;
using System.Collections.Generic;
using SUIF.API;

namespace SUIF.ViewSystems
{
    public class ViewCache : IViewCache
    {
        private readonly Dictionary<ViewCacheKey, ViewData> _views = new();
        private readonly List<ViewData> _viewsList = new();

        public bool TryGetView(Type type, out ViewData viewData)
        {
            return TryGetView(type, UISurfaceRegistry.DefaultOverlayId, out viewData);
        }

        public bool TryGetView(Type type, string surfaceId, out ViewData viewData)
        {
            return _views.TryGetValue(new ViewCacheKey(type, surfaceId), out viewData);
        }

        public void Register(Type type, ViewData viewData)
        {
            Register(new ViewCacheKey(type, viewData.SurfaceId), viewData);
        }

        public void Register(ViewCacheKey key, ViewData viewData)
        {
            if (_views.TryAdd(key, viewData))
            {
                _viewsList.Add(viewData);
            }
        }

        public void Unregister(Type type)
        {
            Unregister(new ViewCacheKey(type, UISurfaceRegistry.DefaultOverlayId));
        }

        public void Unregister(ViewCacheKey key)
        {
            if (_views.Remove(key, out var viewData))
            {
                _viewsList.Remove(viewData);
            }
        }

        public IReadOnlyList<ViewData> GetAllViews()
        {
            return _viewsList;
        }

        public void GetViewsForSurface(string surfaceId, List<ViewData> results)
        {
            results.Clear();
            var targetId = string.IsNullOrEmpty(surfaceId) ? UISurfaceRegistry.DefaultOverlayId : surfaceId;
            for (var i = 0; i < _viewsList.Count; i++)
            {
                var viewData = _viewsList[i];
                var itemSurfaceId = string.IsNullOrEmpty(viewData.SurfaceId)
                    ? UISurfaceRegistry.DefaultOverlayId
                    : viewData.SurfaceId;
                if (string.Equals(itemSurfaceId, targetId, StringComparison.Ordinal))
                {
                    results.Add(viewData);
                }
            }
        }

        public TView Get<TView>() where TView : class, IView
        {
            return TryGetView(typeof(TView), out var data) ? (TView)data.View : null;
        }

        public TView Get<TView>(string surfaceId) where TView : class, IView
        {
            return TryGetView(typeof(TView), surfaceId, out var data) ? (TView)data.View : null;
        }

        public void Add<TView>(TView view) where TView : class, IView
        {
        }

        public void Remove<TView>(TView view) where TView : class, IView
        {
            Unregister(typeof(TView));
        }

        public bool TryGet<TView>(out TView view) where TView : class, IView
        {
            if (TryGetView(typeof(TView), out var data))
            {
                view = (TView)data.View;
                return true;
            }
            view = null;
            return false;
        }
    }
}
